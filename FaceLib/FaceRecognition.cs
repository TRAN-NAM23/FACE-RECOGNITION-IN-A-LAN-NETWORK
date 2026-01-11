using System;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Collections.Generic;
using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.CvEnum;
using Emgu.CV.Util;
// using Emgu.CV.Face; // Removed: we create LBPH via reflection/dynamic

namespace FaceLib
{
    public enum CommandType
    {
        Register = 1,
        Verify = 2,
        Result = 3
    }

    [Serializable]
    public class FacePacket
    {
        public CommandType Command { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public byte[]? FaceImageBytes { get; set; }
        public byte[]? ModelBytes { get; set; }
        public bool Success { get; set; }
        public double Confidence { get; set; }
        public string? Message { get; set; }
    }

    public class FaceRecognition : IDisposable
    {
        private readonly CascadeClassifier _faceCascade;
        private readonly dynamic? _recognizer;

        public FaceRecognition()
        {
            string cascadePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "haarcascade_frontalface_default.xml");
            if (!File.Exists(cascadePath))
                throw new FileNotFoundException("Không tìm thấy file: haarcascade_frontalface_default.xml");

            _faceCascade = new CascadeClassifier(cascadePath);

            // Tạo LBPH bằng reflection để tránh phụ thuộc biên dịch trực tiếp vào Emgu.CV.Face
            var lbphType = Type.GetType("Emgu.CV.Face.LBPHFaceRecognizer, Emgu.CV.Face");
            if (lbphType != null)
            {
                _recognizer = Activator.CreateInstance(lbphType, 1, 8, 8, 8, 80);
            }
            else
            {
                // Nếu không tìm thấy assembly Emgu.CV.Face thì tạo giá trị null
                _recognizer = null;
            }
        }

        // =============== EXTRACT FACE =====================
        /// <summary>
        /// Trích xuất khuôn mặt từ ảnh gốc (byte array), chuẩn hóa và trả về byte array của khuôn mặt đã xử lý.
        /// </summary>
        /// <param name="originalImageBytes">Mảng byte của ảnh gốc (JPEG/PNG).</param>
        /// <param name="faceFound">Output: true nếu tìm thấy khuôn mặt, false nếu không.</param>
        /// <returns>Byte array của khuôn mặt đã xử lý (PNG), hoặc null nếu không tìm thấy.</returns>
        public byte[]? ExtractFace(byte[] originalImageBytes, out bool faceFound)
        {
            // Khởi tạo flag tìm thấy khuôn mặt
            faceFound = false;

            // Kiểm tra đầu vào: nếu null hoặc rỗng, trả về null
            if (originalImageBytes == null || originalImageBytes.Length == 0)
                return null;

            // Chuyển đổi byte[] thành Bitmap và Mat (sử dụng using để tự động dispose)
            using var msIn = new MemoryStream(originalImageBytes);  // Tạo stream từ byte array
            using var bmpIn = new Bitmap(msIn);  // Chuyển stream thành Bitmap (.NET)
            using var imgDecodedIn = bmpIn.ToImage<Bgr, byte>();  // Chuyển Bitmap thành Image<Bgr, byte> (Emgu.CV)
            using var mat = imgDecodedIn.Mat.Clone();  // Lấy Mat (ma trận ảnh OpenCV) và clone để sao chép

            // Phát hiện khuôn mặt bằng Haar Cascade Classifier
            // Tham số: scaleFactor=1.1 (tăng tốc quét), minNeighbors=3 (tránh false positive), minSize=50x50
            Rectangle[] faceArray = _faceCascade.DetectMultiScale(mat, 1.1, 3, new Size(50, 50));

            // Nếu không tìm thấy khuôn mặt nào, trả về null
            if (faceArray == null || faceArray.Length == 0)
                return null;

            // Chọn khuôn mặt lớn nhất (dựa trên diện tích) nếu có nhiều khuôn mặt
            Rectangle biggestFace = faceArray[0];
            for (int i = 1; i < faceArray.Length; i++)
            {
                var f = faceArray[i];
                if (f.Width * f.Height > biggestFace.Width * biggestFace.Height)
                    biggestFace = f;
            }

            // Extract ROI (Region of Interest): Cắt vùng khuôn mặt từ ảnh gốc
            // Sử dụng Image<> helper để tránh lỗi constructor overload của Mat
            using var imgBgr = mat.ToImage<Bgr, byte>();  // Chuyển Mat thành Image để thao tác
            using var subImg = imgBgr.GetSubRect(biggestFace);  // Cắt vùng con theo Rectangle
            using var faceRoi = subImg.Mat.Clone();  // Lấy Mat của vùng cắt và clone

            // Chuẩn hóa khuôn mặt: chuyển sang grayscale, cân bằng histogram, resize
            using var gray = new Mat();  // Tạo Mat mới cho ảnh xám
            CvInvoke.CvtColor(faceRoi, gray, ColorConversion.Bgr2Gray);  // Chuyển BGR → Grayscale
            CvInvoke.EqualizeHist(gray, gray);  // Cân bằng histogram để cải thiện độ tương phản
            CvInvoke.Resize(gray, gray, new Size(100, 100));  // Resize về 100x100 để chuẩn hóa kích thước

            // Đánh dấu đã tìm thấy khuôn mặt
            faceFound = true;

            // Chuyển Mat thành Bitmap và trả về byte[] (dưới dạng PNG)
            // Cách an toàn để chuyển Mat → Bitmap
            using var img = gray.ToImage<Gray, byte>();  // Chuyển Mat grayscale thành Image
            using var bitmap = img.ToBitmap();  // Chuyển Image thành Bitmap (.NET)
            using var msOut = new MemoryStream();  // Tạo stream để lưu ảnh
            bitmap.Save(msOut, System.Drawing.Imaging.ImageFormat.Png);  // Lưu Bitmap thành PNG
            return msOut.ToArray();  // Trả về byte array của ảnh khuôn mặt đã xử lý
        }

        // ================= TRAIN MODEL ===================
        public byte[] TrainAndSaveModel(List<byte[]> faceSamples, int userId)
        {
            if (faceSamples == null || faceSamples.Count == 0)
                throw new ArgumentException("Cần ít nhất 1 ảnh mẫu");

            var images = new List<Mat>();
            var labels = new List<int>();

            try
            {
                foreach (var bytes in faceSamples)
                {
                    using var ms2 = new MemoryStream(bytes);
                    using var bmp2 = new Bitmap(ms2);
                    using var imgDecoded2 = bmp2.ToImage<Bgr, byte>();
                    using var mat = imgDecoded2.Mat.Clone();
                    using var gray = new Mat();

                    if (mat.NumberOfChannels == 3)
                        CvInvoke.CvtColor(mat, gray, ColorConversion.Bgr2Gray);
                    else if (mat.NumberOfChannels == 4)
                        CvInvoke.CvtColor(mat, gray, ColorConversion.Bgra2Gray);
                    else
                        mat.CopyTo(gray);

                    CvInvoke.EqualizeHist(gray, gray);
                    CvInvoke.Resize(gray, gray, new Size(100, 100));

                    images.Add(gray.Clone());
                    labels.Add(userId);
                }

                if (_recognizer == null)
                    throw new InvalidOperationException("LBPH recognizer not available. Ensure Emgu.CV.Face is present at runtime.");

                _recognizer.Train(images.ToArray(), labels.ToArray());

                string tempPath = Path.GetTempFileName() + ".yml";
                _recognizer.Write(tempPath);
                byte[] modelData = File.ReadAllBytes(tempPath);
                File.Delete(tempPath);

                return modelData;
            }
            finally
            {
                foreach (var img in images)
                    img?.Dispose();
            }
        }

        // ================= VERIFY ===================
        public (bool success, double distance, int predictedLabel) Verify(byte[] faceImageBytes, byte[] savedModelBytes)
        {
            if (savedModelBytes == null || savedModelBytes.Length == 0)
                return (false, 9999, -1);

            string tempPath = Path.GetTempFileName() + ".yml";

            try
            {
                File.WriteAllBytes(tempPath, savedModelBytes);
                if (_recognizer == null)
                    return (false, 9999, -1);

                _recognizer.Read(tempPath);

                using var ms3 = new MemoryStream(faceImageBytes);
                using var bmp3 = new Bitmap(ms3);
                using var imgDecoded3 = bmp3.ToImage<Bgr, byte>();
                using var mat = imgDecoded3.Mat.Clone();
                using var gray = new Mat();

                if (mat.NumberOfChannels == 3)
                    CvInvoke.CvtColor(mat, gray, ColorConversion.Bgr2Gray);
                else if (mat.NumberOfChannels == 4)
                    CvInvoke.CvtColor(mat, gray, ColorConversion.Bgra2Gray);
                else
                    mat.CopyTo(gray);

                CvInvoke.EqualizeHist(gray, gray);
                CvInvoke.Resize(gray, gray, new Size(100, 100));

                var prediction = _recognizer.Predict(gray);

                bool success = prediction.Distance < 80;

                return (success, prediction.Distance, prediction.Label);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Verify error: " + ex.Message);
                return (false, 9999, -1);
            }
            finally
            {
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }
        }

        // ================= COMPRESS ===================
        public static byte[] Compress(byte[] data)
        {
            using var input = new MemoryStream(data);
            using var output = new MemoryStream();
            using (var gzip = new GZipStream(output, CompressionLevel.Optimal))
                input.CopyTo(gzip);
            return output.ToArray();
        }

        public static byte[] Decompress(byte[] compressed)
        {
            using var input = new MemoryStream(compressed);
            using var gzip = new GZipStream(input, CompressionMode.Decompress);
            using var output = new MemoryStream();
            gzip.CopyTo(output);
            return output.ToArray();
        }

        public void Dispose()
        {
            _faceCascade?.Dispose();
            _recognizer?.Dispose();
        }
    }
}