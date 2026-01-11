using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;
using System.Threading;
using System.Collections.Generic;

// EMGU CV
using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.CvEnum;
using Emgu.CV.Face;

namespace FaceServer
{
    public partial class Form1 : Form
    {
        private TcpListener? server;   // Cho phép nullable để tránh warning CS8618
        private bool isRunning = false;

        // Face recognition
        private LBPHFaceRecognizer recognizer = new LBPHFaceRecognizer();
        private List<int> labels = new List<int>();
        private List<string> names = new List<string>();
        
        // User database: userName -> (userId, modelPath)
        private Dictionary<string, (int userId, string modelPath)> userDatabase = new Dictionary<string, (int, string)>();
        private int nextUserId = 1;
        private const string usersDataDir = "users_data";

        // Haarcascade
        private CascadeClassifier haar = new CascadeClassifier("haarcascade_frontalface_default.xml");

        public Form1()
        {
            InitializeComponent();

            btnStart.Click += BtnStart_Click;
            btnStop.Click += BtnStop_Click;
            btnTrain.Click += BtnTrain_Click;
            btnFree.Click += BtnFree_Click;
            this.FormClosing += Form1_FormClosing;

            // Create users data directory if not exists
            if (!Directory.Exists(usersDataDir))
                Directory.CreateDirectory(usersDataDir);

            LoadUserDatabase();
            LoadTrainedData();
        }

        // Match threshold (lower = stricter). Adjust as needed.
        private int matchThreshold = 60;

        private void LoadUserDatabase()
        {
            try
            {
                userDatabase.Clear();
                string metaFile = Path.Combine(usersDataDir, "users_meta.txt");
                
                if (File.Exists(metaFile))
                {
                    foreach (string line in File.ReadAllLines(metaFile))
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        
                        var parts = line.Split('|');
                        if (parts.Length == 3 && int.TryParse(parts[0], out int userId))
                        {
                            string userName = parts[1];
                            string modelPath = parts[2];
                            // Normalize stored path to absolute if it's relative
                            if (!Path.IsPathRooted(modelPath))
                                modelPath = Path.GetFullPath(Path.Combine(usersDataDir, modelPath));
                            userDatabase[userName] = (userId, modelPath);
                            
                            if (userId >= nextUserId)
                                nextUserId = userId + 1;
                        }
                    }
                    
                    AppendLog($"✓ Đã tải {userDatabase.Count} người dùng từ cơ sở dữ liệu");
                }
            }
            catch (Exception ex)
            {
                AppendLog($"Lỗi load user database: {ex.Message}");
            }
        }

        private void SaveUserDatabase()
        {
            try
            {
                string metaFile = Path.Combine(usersDataDir, "users_meta.txt");
                using (var writer = File.CreateText(metaFile))
                {
                    foreach (var entry in userDatabase)
                    {
                        writer.WriteLine($"{entry.Value.userId}|{entry.Key}|{entry.Value.modelPath}");
                    }
                }
            }
            catch (Exception ex)
            {
                AppendLog($"Lỗi save user database: {ex.Message}");
            }
        }

        private void LoadTrainedData()
        {
            try
            {
                if (File.Exists("trained_data.xml"))
                {
                    recognizer.Read("trained_data.xml");

                    names.Add("Nguyen Van A");
                    names.Add("Tran Thi B");
                    names.Add("Le Van C");

                    AppendLog("Đã tải mô hình nhận diện thành công!");
                }
                else
                {
                    TrainSampleFaces();
                }
            }
            catch (Exception ex)
            {
                AppendLog("Lỗi load model: " + ex.Message);
            }
        }

        private void BtnTrain_Click(object? sender, EventArgs e)
        {
            TrainSampleFaces();
        }

        private void TrainSampleFaces()
        {
            try
            {
                var images = new List<Mat>();
                labels.Clear();
                names.Clear();

                if (!Directory.Exists("faces"))
                {
                    AppendLog("Không tìm thấy thư mục faces/");
                    return;
                }

                // Expect structure: faces\<UserId>\*.jpg
                string[] userDirs = Directory.GetDirectories("faces");
                if (userDirs.Length == 0)
                {
                    AppendLog("Không có thư mục con trong faces/ (ví dụ faces\\1, faces\\2)");
                    return;
                }

                int label = 0;
                foreach (var userDir in userDirs)
                {
                    string userName = Path.GetFileName(userDir);
                    int addedThisUser = 0;

                    string[] files = Directory.GetFiles(userDir, "*.jpg");
                    foreach (string file in files)
                    {
                        using (Mat imgColor = CvInvoke.Imread(file, ImreadModes.ColorBgr))
                        {
                            if (imgColor == null || imgColor.IsEmpty) continue;

                            Mat gray = new Mat();
                            CvInvoke.CvtColor(imgColor, gray, ColorConversion.Bgr2Gray);

                            Mat? face = DetectFace(gray);

                            if (face != null && !face.IsEmpty)
                            {
                                // normalize size for recognizer
                                Mat resized = new Mat();
                                CvInvoke.Resize(face, resized, new Size(100, 100));
                                CvInvoke.EqualizeHist(resized, resized);

                                // Augment each detected face to increase training samples
                                var augmented = Augment(resized);
                                foreach (var m in augmented)
                                {
                                    images.Add(m);
                                    labels.Add(label);
                                }
                                AppendLog($"    ✳️ Augmented {augmented.Count} mẫu từ 1 ảnh");
                                // dispose the original resized (augmented list contains clones)
                                resized.Dispose();
                                addedThisUser++;
                            }
                        }
                    }

                    if (addedThisUser > 0)
                    {
                        names.Add(userName);
                        AppendLog($"Đã thêm {addedThisUser} mẫu cho user '{userName}' (label={label})");
                        label++;
                    }
                    else
                    {
                        AppendLog($"Không tìm thấy mẫu hợp lệ trong {userDir}");
                    }
                }

                if (images.Count > 0)
                {
                    recognizer.Train(images.ToArray(), labels.ToArray());
                    recognizer.Write("trained_data.xml");

                    AppendLog("Đã train và lưu model thành công!");
                }
                else
                {
                    AppendLog("Không có ảnh mẫu hợp lệ để train.");
                }
            }
            catch (Exception ex)
            {
                AppendLog("Lỗi train model: " + ex.Message);
            }
        }

        private Mat? DetectFace(Mat img)
        {
            Mat gray = img.Clone();
            CvInvoke.EqualizeHist(gray, gray);

            var faces = haar.DetectMultiScale(gray, 1.1, 4, new Size(50, 50), Size.Empty);

            if (faces.Length > 0)
            {
                return new Mat(gray, faces[0]);
            }
            return null;
        }

        // Simple augmentation pipeline: flips, small rotations, brightness adjustments
        private List<Mat> Augment(Mat src)
        {
            var list = new List<Mat>();
            try
            {
                // Ensure input is a clone we can work with
                Mat baseImg = src.Clone();

                // Original
                list.Add(baseImg.Clone());

                // Horizontal flip
                Mat flip = new Mat();
                CvInvoke.Flip(baseImg, flip, FlipType.Horizontal);
                list.Add(flip);

                // Small rotations
                foreach (double angle in new double[] { -10, 10 })
                {
                    Mat rot = new Mat();
                    var center = new System.Drawing.PointF(baseImg.Width / 2f, baseImg.Height / 2f);
                    Mat rotMat = new Mat();
                    CvInvoke.GetRotationMatrix2D(center, angle, 1.0, rotMat);
                    CvInvoke.WarpAffine(baseImg, rot, rotMat, baseImg.Size, Inter.Linear, Warp.Default, BorderType.Constant, new MCvScalar(0));
                    rotMat.Dispose();
                    list.Add(rot);
                }

                // Brightness / contrast variants
                Mat bright = new Mat();
                baseImg.ConvertTo(bright, DepthType.Cv8U, 1.1, 10);
                list.Add(bright);

                Mat dark = new Mat();
                baseImg.ConvertTo(dark, DepthType.Cv8U, 0.9, -10);
                list.Add(dark);

                baseImg.Dispose();
            }
            catch (Exception ex)
            {
                AppendLog($"⚠️ Augment error: {ex.Message}");
            }
            return list;
        }

        private void BtnStart_Click(object? sender, EventArgs e)
        {
            StartServer();
        }

        private void BtnStop_Click(object? sender, EventArgs e)
        {
            StopServer();
        }

        private void BtnFree_Click(object? sender, EventArgs e)
        {
            try
            {
                recognizer?.Dispose();
                recognizer = new LBPHFaceRecognizer();
                labels.Clear();
                names.Clear();
                AppendLog("✓ Đã giải phóng tài nguyên! Cần Train Model lại.");
            }
            catch (Exception ex)
            {
                AppendLog($"Lỗi giải phóng tài nguyên: {ex.Message}");
            }
        }

        private void StartServer()
        {
            if (isRunning)
            {
                AppendLog("Server đã chạy rồi!");
                return;
            }

            Thread t = new Thread(() =>
            {
                try
                {
                    server = new TcpListener(IPAddress.Any, 5000);
                    server.Start();
                    isRunning = true;

                    AppendLog("Server đang chạy tại port 5000...");

                    while (isRunning)
                    {
                        if (server.Pending())
                        {
                            TcpClient client = server.AcceptTcpClient();
                            // Log remote endpoint for debugging incoming connections
                            try
                            {
                                var remote = client.Client.RemoteEndPoint as System.Net.IPEndPoint;
                                AppendLog($"➜ Incoming connection from {remote?.Address}:{remote?.Port}");
                            }
                            catch { }
                            Thread clientThread = new Thread(HandleClient);
                            clientThread.IsBackground = true;
                            clientThread.Start(client);
                        }
                        Thread.Sleep(10);
                    }
                }
                catch (Exception ex)
                {
                    if (isRunning)
                        AppendLog("Lỗi server: " + ex.Message);
                }
            });

            t.IsBackground = true;
            t.Start();
        }

        private void StopServer()
        {
            isRunning = false;
            server?.Stop();
            AppendLog("Server đã dừng.");
        }

        private void SaveReceivedImage(byte[] imageBytes)
        {
            try
            {
                // Create authenticated_images folder if not exists
                string folderPath = "authenticated_images";
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Generate filename with timestamp
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss-fff");
                string filename = Path.Combine(folderPath, $"auth_{timestamp}.jpg");

                // Save full image
                File.WriteAllBytes(filename, imageBytes);
                AppendLog($"💾 Đã lưu ảnh gốc: {filename}");
            }
            catch (Exception ex)
            {
                AppendLog($"⚠️ Lỗi lưu ảnh: {ex.Message}");
            }
        }

        private void SaveDetectedFace(Mat faceRegion, string timestamp)
        {
            try
            {
                // Create detected_faces folder if not exists
                string folderPath = "detected_faces";
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                // Save detected face region with timestamp
                string filename = Path.Combine(folderPath, $"face_{timestamp}.jpg");
                CvInvoke.Imwrite(filename, faceRegion);
                AppendLog($"👤 Đã lưu khuôn mặt: {filename}");
            }
            catch (Exception ex)
            {
                AppendLog($"⚠️ Lỗi lưu khuôn mặt: {ex.Message}");
            }
        }

        private void DisplayFullImage(byte[] imageBytes)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    Bitmap bmp = new Bitmap(ms);
                    if (pictureBoxFull.InvokeRequired)
                        pictureBoxFull.Invoke(new Action(() => {
                            pictureBoxFull.Image?.Dispose();
                            pictureBoxFull.Image = (Bitmap)bmp.Clone();
                        }));
                    else
                    {
                        pictureBoxFull.Image?.Dispose();
                        pictureBoxFull.Image = (Bitmap)bmp.Clone();
                    }
                }
            }
            catch (Exception ex)
            {
                AppendLog($"Lỗi hiển thị ảnh gốc: {ex.Message}");
            }
        }

        private void DisplayDetectedFace(Mat faceRegion)
        {
            try
            {
                using (var image = faceRegion.ToImage<Bgr, byte>())
                {
                    Bitmap bmp = image.ToBitmap();
                    if (pictureBoxFace.InvokeRequired)
                        pictureBoxFace.Invoke(new Action(() => {
                            pictureBoxFace.Image?.Dispose();
                            pictureBoxFace.Image = (Bitmap)bmp.Clone();
                        }));
                    else
                    {
                        pictureBoxFace.Image?.Dispose();
                        pictureBoxFace.Image = (Bitmap)bmp.Clone();
                    }
                }
            }
            catch (Exception ex)
            {
                AppendLog($"Lỗi hiển thị khuôn mặt: {ex.Message}");
            }
        }

        private void HandleClient(object? obj)
        {
            if (obj is not TcpClient client)
                return;

            NetworkStream stream = client.GetStream();

            try
            {
                // Read command (1 byte)
                int commandByte = stream.ReadByte();
                if (commandByte < 0) return;

                byte command = (byte)commandByte;
                try
                {
                    var remote = client.Client.RemoteEndPoint as System.Net.IPEndPoint;
                    AppendLog($"▶ Received command {command} from {remote?.Address}:{remote?.Port}");
                }
                catch { }

                if (command == 1) // REGISTER
                {
                    HandleRegister(stream);
                }
                else if (command == 2) // VERIFY
                {
                    HandleVerify(stream);
                }
                else
                {
                    AppendLog($"❌ Lệnh không hợp lệ: {command}");
                }
            }
            catch (Exception ex)
            {
                AppendLog("Lỗi xử lý client: " + ex.Message);
                try
                {
                    // Try to send an error response to client before closing
                    SendResponse(stream, "❌ Lỗi server: " + ex.Message);
                }
                catch { }
            }
            finally
            {
                client.Close();
            }
        }

        // Read exact number of bytes from stream, return false on EOF
        private bool ReadFull(NetworkStream stream, byte[] buffer, int length)
        {
            int read = 0;
            while (read < length)
            {
                int r = stream.Read(buffer, read, length - read);
                if (r <= 0) return false;
                read += r;
            }
            return true;
        }

        private void HandleRegister(NetworkStream stream)
        {
            try
            {
                // Read username length
                byte[] nameLenBytes = new byte[4];
                if (!ReadFull(stream, nameLenBytes, 4))
                {
                    AppendLog("⚠️ Không đọc được độ dài tên (connection closed)");
                    SendResponse(stream, "❌ Dữ liệu không đầy đủ");
                    return;
                }
                int nameLen = BitConverter.ToInt32(nameLenBytes, 0);

                // Read username
                byte[] nameBytes = new byte[nameLen];
                if (!ReadFull(stream, nameBytes, nameLen))
                {
                    AppendLog("⚠️ Không đọc được tên user (connection closed)");
                    SendResponse(stream, "❌ Dữ liệu không đầy đủ");
                    return;
                }
                string userName = System.Text.Encoding.UTF8.GetString(nameBytes).Trim();

                // Read number of images
                byte[] countBytes = new byte[4];
                if (!ReadFull(stream, countBytes, 4))
                {
                    AppendLog("⚠️ Không đọc được số lượng ảnh (connection closed)");
                    SendResponse(stream, "❌ Dữ liệu không đầy đủ");
                    return;
                }
                int imageCount = BitConverter.ToInt32(countBytes, 0);

                AppendLog($"📝 Yêu cầu REGISTER: {userName} ({imageCount} ảnh)");

                // If username exists, pick a unique variant instead of rejecting
                if (userDatabase.ContainsKey(userName))
                {
                    int suffix = 1;
                    string baseName = userName;
                    while (userDatabase.ContainsKey(userName))
                    {
                        userName = baseName + "_" + suffix++;
                    }
                    AppendLog($"⚠️ Tên đã tồn tại — đổi thành '{userName}' để tiếp tục đăng ký");
                }

                // Read all images
                List<Mat> faceImages = new List<Mat>();
                for (int i = 0; i < imageCount; i++)
                {
                    // Read image length
                        byte[] imageLenBytes = new byte[4];
                        if (!ReadFull(stream, imageLenBytes, 4))
                        {
                            AppendLog("⚠️ Không đọc được độ dài ảnh (connection closed)");
                            break;
                        }
                        int imageLen = BitConverter.ToInt32(imageLenBytes, 0);

                    // Read image
                    byte[] imageBytes = new byte[imageLen];
                    if (!ReadFull(stream, imageBytes, imageLen))
                    {
                        AppendLog($"⚠️ Không đọc được toàn bộ ảnh {i + 1} (expected={imageLen})");
                        break;
                    }
                    AppendLog($"  ▶ Đã nhận ảnh {i + 1}: {imageLen} bytes (read={imageLen})");

                    // Extract and normalize face
                    Mat? faceRegion = ExtractFaceFromBytes(imageBytes);
                    if (faceRegion != null)
                    {
                        Mat normalized = new Mat();
                        CvInvoke.Resize(faceRegion, normalized, new Size(100, 100));
                        CvInvoke.EqualizeHist(normalized, normalized);
                        faceImages.Add(normalized);
                        AppendLog($"  ✓ Ảnh {i + 1}/{imageCount} - Extract face thành công");
                        faceRegion.Dispose();
                    }
                    else
                    {
                        AppendLog($"  ⚠️ Ảnh {i + 1}/{imageCount} - Không tìm thấy khuôn mặt");
                    }
                }

                if (faceImages.Count == 0)
                {
                    string result = "❌ Không tìm thấy khuôn mặt trong bất kỳ ảnh nào!";
                    SendResponse(stream, result);
                    AppendLog(result);
                    return;
                }

                AppendLog($"🧾 Tổng mẫu khuôn mặt thu được để huấn luyện: {faceImages.Count}");

                // Train model with all faces
                int userId = nextUserId++;
                string modelPath = Path.Combine(usersDataDir, $"model_{userId}.xml");
                modelPath = Path.GetFullPath(modelPath);
                
                try
                {
                    var recognizer = new LBPHFaceRecognizer();
                    int[] labels = new int[faceImages.Count];
                    for (int i = 0; i < faceImages.Count; i++)
                        labels[i] = userId;

                    recognizer.Train(faceImages.ToArray(), labels);
                    recognizer.Write(modelPath);
                    recognizer.Dispose();

                    AppendLog($"💾 Model đã lưu tại: {modelPath} (exists={File.Exists(modelPath)})");
                    if (File.Exists(modelPath))
                    {
                        var fi = new FileInfo(modelPath);
                        AppendLog($"   → Kích thước file model: {fi.Length} bytes");

                        try
                        {
                            var r2 = new LBPHFaceRecognizer();
                            r2.Read(modelPath);
                            r2.Dispose();
                            AppendLog("   → Model đọc thử thành công");
                        }
                        catch (Exception rex)
                        {
                            AppendLog($"   ⚠️ Không thể đọc model sau khi lưu: {rex.Message}");
                        }
                    }

                    // Save to database
                    userDatabase[userName] = (userId, modelPath);
                    SaveUserDatabase();

                    // Save sample face image (first one)
                    string faceImagePath = Path.Combine(usersDataDir, $"face_{userId}.jpg");
                    CvInvoke.Imwrite(faceImagePath, faceImages[0]);

                    string result = $"✓ Đăng ký thành công: {userName} ({faceImages.Count} ảnh)";
                    SendResponse(stream, result);
                    AppendLog($"✓ Đã đăng ký '{userName}' (ID={userId}) với {faceImages.Count} ảnh");
                }
                catch (Exception ex)
                {
                    // If training/writing model fails, still persist minimal user info and sample image
                    AppendLog($"⚠️ Lỗi huấn luyện/ghi model nhưng tiếp tục lưu user: {ex.Message}");
                    try
                    {
                        // Save sample face image
                        string faceImagePath = Path.Combine(usersDataDir, $"face_{userId}.jpg");
                        try { CvInvoke.Imwrite(faceImagePath, faceImages[0]); } catch { }

                        // Still register user with expected model path (may not exist)
                        userDatabase[userName] = (userId, modelPath);
                        SaveUserDatabase();

                        string result = $"✓ Đăng ký tạm thành công (model chưa sẵn sàng): {userName} ({faceImages.Count} ảnh)";
                        SendResponse(stream, result);
                        AppendLog($"✓ Đã lưu user '{userName}' (ID={userId}) nhưng model chưa được ghi hoàn chỉnh");
                    }
                    catch (Exception ex2)
                    {
                        string result = $"❌ Lỗi lưu user: {ex2.Message}";
                        SendResponse(stream, result);
                        AppendLog(result);
                    }
                }
                finally
                {
                    foreach (var img in faceImages)
                        img?.Dispose();
                }
            }
            catch (Exception ex)
            {
                AppendLog($"❌ Lỗi xử lý REGISTER: {ex.Message}");
                try
                {
                    SendResponse(stream, "❌ Lỗi server: " + ex.Message);
                }
                catch { }
            }
        }

        private void HandleVerify(NetworkStream stream)
        {
            try
            {
                // Read image length
                byte[] imageLenBytes = new byte[4];
                if (!ReadFull(stream, imageLenBytes, 4))
                {
                    AppendLog("⚠️ Không đọc được độ dài ảnh (connection closed)");
                    SendResponse(stream, "❌ Dữ liệu không đầy đủ");
                    return;
                }
                int imageLen = BitConverter.ToInt32(imageLenBytes, 0);

                // Read image
                byte[] imageBytes = new byte[imageLen];
                int read = 0;
                while (read < imageLen)
                {
                    int r = stream.Read(imageBytes, read, imageLen - read);
                    if (r <= 0) break;
                    read += r;
                }

                AppendLog($"🔐 Yêu cầu VERIFY ({imageLen} bytes)");

                // Save received image
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss-fff");
                SaveReceivedImage(imageBytes);
                DisplayFullImage(imageBytes);

                // Extract face
                Mat? faceRegion = ExtractFaceFromBytes(imageBytes);
                if (faceRegion == null)
                {
                    string verifyResult = "❌ Không tìm thấy khuôn mặt!";
                    SendResponse(stream, verifyResult);
                    AppendLog(verifyResult);
                    return;
                }

                DisplayDetectedFace(faceRegion);
                SaveDetectedFace(faceRegion, timestamp);

                // Normalize face
                Mat normalized = new Mat();
                CvInvoke.Resize(faceRegion, normalized, new Size(100, 100));
                CvInvoke.EqualizeHist(normalized, normalized);

                // Try to match with all registered users
                string bestMatch = null;
                double bestDistance = double.MaxValue;

                foreach (var entry in userDatabase)
                {
                    string userName = entry.Key;
                    string modelPath = entry.Value.modelPath;

                    try
                    {
                        if (!File.Exists(modelPath))
                        {
                            AppendLog($"  ⚠️ Bỏ qua user '{userName}' vì file model không tồn tại: {modelPath}");
                            continue;
                        }
                        var recognizer = new LBPHFaceRecognizer();
                        recognizer.Read(modelPath);

                        var prediction = recognizer.Predict(normalized.ToImage<Gray, byte>());
                        AppendLog($"  Matching '{userName}': Label={prediction.Label}, Distance={prediction.Distance:F1}");

                        if (prediction.Distance < bestDistance)
                        {
                            bestDistance = prediction.Distance;
                            bestMatch = userName;
                        }

                        recognizer.Dispose();
                    }
                    catch (Exception ex)
                    {
                        AppendLog($"  ⚠️ Lỗi match '{userName}': {ex.Message}");
                    }
                }

                string verifyFinalResult;
                int threshold = matchThreshold;
                if (bestMatch != null && bestDistance < threshold)
                {
                    verifyFinalResult = $"✓ Xác thực thành công: {bestMatch}";
                    AppendLog($"✓ {verifyFinalResult} (Distance: {bestDistance:F1})");
                }
                else
                {
                    verifyFinalResult = $"❌ Không nhận diện được (Distance: {bestDistance:F1})";
                    AppendLog(verifyFinalResult);
                }

                SendResponse(stream, verifyFinalResult);
                faceRegion?.Dispose();
                normalized?.Dispose();
            }
            catch (Exception ex)
            {
                AppendLog($"❌ Lỗi xử lý VERIFY: {ex.Message}");
                try
                {
                    SendResponse(stream, "❌ Lỗi server: " + ex.Message);
                }
                catch { }
            }
        }

        private Mat? ExtractFaceFromBytes(byte[] imageBytes)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream(imageBytes))
                using (Bitmap bmp = new Bitmap(ms))
                {
                    Mat mat = bmp.ToImage<Bgr, byte>().Mat;
                    Mat gray = new Mat();
                    CvInvoke.CvtColor(mat, gray, ColorConversion.Bgr2Gray);

                    Rectangle[] faces = haar.DetectMultiScale(gray, 1.1, 4, new Size(50, 50));

                    if (faces.Length == 0)
                    {
                        gray.Dispose();
                        return null;
                    }

                    // Get largest face
                    Rectangle biggestFace = faces[0];
                    for (int i = 1; i < faces.Length; i++)
                    {
                        if (faces[i].Width * faces[i].Height > biggestFace.Width * biggestFace.Height)
                            biggestFace = faces[i];
                    }

                    return new Mat(gray, biggestFace);
                }
            }
            catch (Exception ex)
            {
                AppendLog($"⚠️ Lỗi extract face: {ex.Message}");
                return null;
            }
        }

        private void SendResponse(NetworkStream stream, string message)
        {
            try
            {
                byte[] responseBytes = System.Text.Encoding.UTF8.GetBytes(message);
                stream.Write(responseBytes, 0, responseBytes.Length);
            }
            catch (Exception ex)
            {
                AppendLog($"⚠️ Lỗi gửi response: {ex.Message}");
            }
        }

        private void AppendLog(string text)
        {
            string line = $"{DateTime.Now:HH:mm:ss} - {text}";

            if (richTextBoxLog.InvokeRequired)
            {
                richTextBoxLog.Invoke(new Action(() =>
                {
                    richTextBoxLog.AppendText(line + "\r\n");
                    richTextBoxLog.ScrollToCaret();
                }));
            }
            else
            {
                richTextBoxLog.AppendText(line + "\r\n");
                richTextBoxLog.ScrollToCaret();
            }
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            StopServer();
        }
    }
}
