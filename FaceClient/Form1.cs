using System;
using System.Drawing;
using System.IO;
using System.Net.Sockets;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.Util;

namespace FaceClient
{
    public partial class Form1 : Form
    {
        private VideoCapture? capture;
        private Mat? frame;
        private CascadeClassifier? faceCascade;
        private bool isCameraRunning = false;
        private bool _firstFrameShown = false;
        
        // Server connection state
        private TcpClient? serverConnection = null;
        private bool isConnected = false;
        private string serverIP = "127.0.0.1";
        private int serverPort = 5000;

        // Mode: Register or Verify
        private bool isRegisterMode = false;
        
        // For multi-face registration
        private List<Bitmap> capturedFaces = new List<Bitmap>();
        private bool isCapturingFaces = false;
        private int faceCaptureCount = 0;
        private const int facesToCapture = 5; // Số ảnh cần chụp

        public Form1()
        {
            InitializeComponent();
            frame = new Mat();
            faceCascade = new CascadeClassifier("haarcascade_frontalface_default.xml");

            // Gắn event handlers
            btnStartCam.Click += btnStartCam_Click;
            btnSend.Click += btnSend_Click;
            btnConnect.Click += btnConnect_Click;
            btnDisconnect.Click += btnDisconnect_Click;
            btnRegister.Click += btnRegister_Click;
            this.FormClosing += (s, e) => Form1_FormClosing(s, e);

            // Load server settings từ textbox
            serverIP = txtIP.Text;
            if (int.TryParse(txtPort.Text, out int port))
                serverPort = port;

            // Kiểm tra file cascade có tồn tại không
            if (!File.Exists("haarcascade_frontalface_default.xml"))
            {
                AddLog("LỖI: Không tìm thấy file haarcascade_frontalface_default.xml trong thư mục exe!");
                AddLog("Vui lòng tải tại: https://raw.githubusercontent.com/opencv/opencv/master/data/haarcascades/haarcascade_frontalface_default.xml");
            }
            else
            {
                AddLog("✓ Cascade file found!");
            }
            
            UpdateConnectionUI();
        }

        private void AddLog(string text)
        {
            if (richTextBoxLog.InvokeRequired)
            {
                richTextBoxLog.Invoke(new Action(() => {
                    richTextBoxLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}\r\n");
                    richTextBoxLog.ScrollToCaret();
                }));
            }
            else
            {
                richTextBoxLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}\r\n");
                richTextBoxLog.ScrollToCaret();
            }
        }

        private void btnStartCam_Click(object? sender, EventArgs e)
        {
            if (isCameraRunning)
            {
                try
                {
                    capture?.Stop();
                    capture?.Dispose();
                }
                catch { }
                capture = null;
                isCameraRunning = false;
                btnStartCam.Text = "Start Camera";
                btnSend.Enabled = false;
                AddLog("Camera đã dừng.");
                return;
            }

            // Tạo frame nếu chưa có
            frame ??= new Mat();

            // Thử dò các device index (0..5) bằng cách gọi Open(i)
            int foundIndex = -1;
            AddLog("Đang tìm webcam...");
            for (int i = 0; i < 6; i++)
            {
                try
                {
                    AddLog($"  Probe camera index {i}...");
                    using var temp = new VideoCapture(i);
                    if (temp != null && temp.IsOpened)
                    {
                        foundIndex = i;
                        AddLog($"  ✓ Found camera at index {i}");
                        break;
                    }
                    else
                    {
                        AddLog($"  ✗ Index {i} not opened");
                    }
                }
                catch (Exception ex)
                {
                    AddLog($"  ✗ Probe camera index {i} failed: {ex.Message}");
                }
            }

            if (foundIndex < 0)
            {
                AddLog("❌ Không tìm thấy webcam. Kiểm tra:");
                AddLog("   1. Driver camera có cài đặt không?");
                AddLog("   2. App khác (Teams, Zoom) đang sử dụng camera?");
                AddLog("   3. Cấp quyền camera cho ứng dụng (Windows Settings)?");
                return;
            }

            try
            {
                AddLog($"Khởi tạo VideoCapture(index={foundIndex})...");
                capture = new VideoCapture(foundIndex);
                
                if (capture == null || !capture.IsOpened)
                {
                    AddLog("❌ VideoCapture không mở được mặc dù probe thành công!");
                    capture = null;
                    return;
                }

                AddLog("Cấu hình camera (640x480)...");
                capture.Set(Emgu.CV.CvEnum.CapProp.FrameWidth, 640);
                capture.Set(Emgu.CV.CvEnum.CapProp.FrameHeight, 480);
                
                AddLog("Gắn event ImageGrabbed...");
                capture.ImageGrabbed += Capture_ImageGrabbed;
                
                AddLog("Khởi động capture...");
                capture.Start();
                
                isCameraRunning = true;
                btnStartCam.Text = "Stop Camera";
                btnSend.Enabled = false;
                _firstFrameShown = false;
                
                AddLog($"✓ Camera khởi động thành công (index={foundIndex})");
                AddLog("  Đang đợi frame đầu tiên từ camera...");
            }
            catch (Exception ex)
            {
                AddLog($"❌ Lỗi khởi động camera: {ex.Message}");
                AddLog($"Stack: {ex.StackTrace}");
                capture = null;
                isCameraRunning = false;
            }
        }

        private void Capture_ImageGrabbed(object? sender, EventArgs e)
        {
            try
            {
                if (capture == null)
                {
                    AddLog("⚠️ Capture_ImageGrabbed: capture is null!");
                    return;
                }

                if (!capture.Retrieve(frame))
                {
                    AddLog("⚠️ Capture_ImageGrabbed: Retrieve() returned false!");
                    return;
                }

                if (frame == null || frame.IsEmpty)
                {
                    AddLog("⚠️ Capture_ImageGrabbed: frame is null or empty!");
                    return;
                }

                // Frame received, log once
                if (!_firstFrameShown)
                {
                    _firstFrameShown = true;
                    AddLog($"✓ First frame received! Size={frame.Width}x{frame.Height}");
                }

                using var img = frame!.ToImage<Bgr, byte>();
                using var gray = img.Convert<Gray, byte>();

                // Detect faces
                Rectangle[] faces = Array.Empty<Rectangle>();
                try
                {
                    if (faceCascade == null)
                    {
                        AddLog("⚠️ FaceCascade is null!");
                        return;
                    }

                    faces = faceCascade!.DetectMultiScale(gray, 1.1, 4, new Size(50, 50));
                }
                catch (Exception ex)
                {
                    AddLog($"⚠️ Face detect error: {ex.Message}");
                }

                var imgCopy = img.Copy();
                foreach (var face in faces)
                {
                    imgCopy.Draw(face, new Bgr(Color.Lime), 3);
                }

                // Hiển thị lên PictureBox (thread-safe)
                try
                {
                    var bmp = imgCopy.ToBitmap();
                    if (pictureBoxPreview.InvokeRequired)
                    {
                        pictureBoxPreview.Invoke(new Action(() => 
                        {
                            pictureBoxPreview.Image?.Dispose();
                            pictureBoxPreview.Image = bmp;
                        }));
                    }
                    else
                    {
                        pictureBoxPreview.Image?.Dispose();
                        pictureBoxPreview.Image = bmp;
                    }
                }
                catch (Exception ex)
                {
                    AddLog($"⚠️ Failed to update PictureBox: {ex.Message}");
                }

                // Enable Send when face detected
                if (faces.Length > 0)
                {
                    if (!btnSend.Enabled && !isCapturingFaces)
                    {
                        AddLog($"✓ {faces.Length} face(s) detected - Send enabled!");
                        if (btnSend.InvokeRequired)
                            btnSend.Invoke(new Action(() => btnSend.Enabled = true));
                        else
                            btnSend.Enabled = true;
                    }

                    // Auto-capture if registering
                    if (isCapturingFaces && faceCaptureCount < facesToCapture)
                    {
                        // Capture current frame
                        if (pictureBoxPreview.InvokeRequired)
                        {
                            pictureBoxPreview.Invoke(new Action(() => {
                                if (pictureBoxPreview.Image != null)
                                {
                                    capturedFaces.Add(new Bitmap(pictureBoxPreview.Image));
                                    faceCaptureCount++;
                                    AddLog($"📸 Chụp ảnh {faceCaptureCount}/{facesToCapture}");

                                    if (faceCaptureCount >= facesToCapture)
                                    {
                                        isCapturingFaces = false;
                                        btnSend.Text = "✓ Gửi đăng ký";
                                        btnSend.Enabled = true;
                                        AddLog($"✓ Đã chụp đủ {facesToCapture} ảnh! Bấm nút để gửi.");
                                    }
                                }
                            }));
                        }
                        else
                        {
                            if (pictureBoxPreview.Image != null)
                            {
                                capturedFaces.Add(new Bitmap(pictureBoxPreview.Image));
                                faceCaptureCount++;
                                AddLog($"📸 Chụp ảnh {faceCaptureCount}/{facesToCapture}");

                                if (faceCaptureCount >= facesToCapture)
                                {
                                    isCapturingFaces = false;
                                    btnSend.Text = "✓ Gửi đăng ký";
                                    btnSend.Enabled = true;
                                    AddLog($"✓ Đã chụp đủ {facesToCapture} ảnh! Bấm nút để gửi.");
                                }
                            }
                        }

                        // Wait before next capture (to avoid duplicates)
                        System.Threading.Thread.Sleep(500);
                    }
                }
                else
                {
                    // No face, disable Send (if not capturing)
                    if (!isCapturingFaces && btnSend.Enabled)
                    {
                        if (btnSend.InvokeRequired)
                            btnSend.Invoke(new Action(() => btnSend.Enabled = false));
                        else
                            btnSend.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                AddLog($"❌ Lỗi xử lý frame: {ex.Message}");
                AddLog($"Stack: {ex.StackTrace}");
            }
        }

        private void btnSend_Click(object? sender, EventArgs e)
        {
            if (isRegisterMode)
            {
                SendRegisterRequest();
            }
            else
            {
                SendVerifyRequest();
            }
        }

        private void SendRegisterRequest()
        {
            // Allow sending register without persistent Connect (open fresh connection inside send)

            string userName = txtUserName?.Text?.Trim();
            if (string.IsNullOrEmpty(userName))
            {
                AddLog("❌ Nhập tên người dùng trước!");
                MessageBox.Show("Vui lòng nhập tên người dùng", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (pictureBoxPreview.Image == null)
            {
                AddLog("❌ Chưa có hình ảnh để gửi!");
                return;
            }

            // Start capturing multiple faces (original behavior)
            if (!isCapturingFaces)
            {
                isCapturingFaces = true;
                faceCaptureCount = 0;
                capturedFaces.Clear();
                btnSend.Enabled = false;
                btnSend.Text = "⏹ Dừng chụp";
                AddLog($"📸 Bắt đầu chụp {facesToCapture} ảnh khuôn mặt...");
                AddLog("Vui lòng hướng mặt từ các góc độ khác nhau!");
                return;
            }

            // Already capturing - stop and send
            if (isCapturingFaces && faceCaptureCount < facesToCapture)
            {
                if (faceCaptureCount == 0)
                {
                    AddLog("❌ Cần chụp ít nhất 1 ảnh!");
                    isCapturingFaces = false;
                    btnSend.Text = "📤 Đăng ký";
                    btnSend.Enabled = true;
                    return;
                }
                
                AddLog($"✓ Dừng chụp ({faceCaptureCount}/{facesToCapture} ảnh)");
            }

            isCapturingFaces = false;
            btnSend.Text = "📤 Đăng ký";
            SendCapturedFacesToServer(userName);
        }

        private void SendCapturedFacesToServer(string userName)
        {
            if (capturedFaces.Count == 0)
            {
                AddLog("❌ Không có ảnh để gửi!");
                return;
            }

            try
            {
                // Open a fresh connection per request because server closes client sockets after handling
                using (var client = new System.Net.Sockets.TcpClient())
                {
                    client.Connect(serverIP, serverPort);
                    using (NetworkStream stream = client.GetStream())
                    {
                        // Gửi lệnh REGISTER_MULTI (1 byte: 1 = Register)
                        byte command = 1; // Register
                        stream.WriteByte(command);
                        AddLog("✓ Gửi lệnh: REGISTER");

                        // Gửi độ dài tên (4 byte)
                        byte[] nameBytes = System.Text.Encoding.UTF8.GetBytes(userName);
                        byte[] nameLenBytes = BitConverter.GetBytes(nameBytes.Length);
                        stream.Write(nameLenBytes, 0, 4);

                        // Gửi tên
                        stream.Write(nameBytes, 0, nameBytes.Length);
                        AddLog($"✓ Gửi tên: {userName}");

                        // Gửi số lượng ảnh (4 byte)
                        byte[] countBytes = BitConverter.GetBytes(capturedFaces.Count);
                        stream.Write(countBytes, 0, 4);
                        AddLog($"✓ Gửi {capturedFaces.Count} ảnh");

                        // Gửi từng ảnh
                        for (int i = 0; i < capturedFaces.Count; i++)
                        {
                            using (MemoryStream ms = new MemoryStream())
                            {
                                capturedFaces[i].Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                                byte[] imageBytes = ms.ToArray();

                                // Gửi độ dài ảnh
                                byte[] imageLenBytes = BitConverter.GetBytes(imageBytes.Length);
                                stream.Write(imageLenBytes, 0, 4);

                                // Gửi ảnh
                                stream.Write(imageBytes, 0, imageBytes.Length);
                                AddLog($"  └─ Ảnh {i + 1}/{capturedFaces.Count} ({imageBytes.Length} bytes)");
                            }
                        }

                        // Nhận kết quả
                        byte[] buffer = new byte[4096];
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);
                        string result = System.Text.Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();

                        AddLog($"📨 Kết quả: {result}");
                        MessageBox.Show(result, "Kết quả đăng ký", MessageBoxButtons.OK,
                            result.Contains("thành công") || result.Contains("Success") ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                        capturedFaces.Clear();
                        faceCaptureCount = 0;
                        btnSend.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                AddLog("❌ Lỗi gửi dữ liệu đăng ký: " + ex.Message);
                isCapturingFaces = false;
                btnSend.Text = "📤 Đăng ký";
                btnSend.Enabled = true;
            }
        }

        private void SendVerifyRequest()
        {

            // Allow sending verify without persistent Connect (open fresh connection inside send)

            if (pictureBoxPreview.Image == null)
            {
                AddLog("❌ Chưa có hình ảnh để gửi!");
                return;
            }

            Bitmap? currentFrame = null;
            if (pictureBoxPreview.InvokeRequired)
            {
                pictureBoxPreview.Invoke(new Action(() => currentFrame = (Bitmap)pictureBoxPreview.Image));
            }
            else
            {
                currentFrame = (Bitmap)pictureBoxPreview.Image;
            }

            try
            {
                // Open a fresh connection per request because server closes client sockets after handling
                using (var client = new System.Net.Sockets.TcpClient())
                {
                    client.Connect(serverIP, serverPort);
                    using (NetworkStream stream = client.GetStream())
                    using (MemoryStream ms = new MemoryStream())
                    {
                        currentFrame!.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                        byte[] imageBytes = ms.ToArray();

                        // Gửi lệnh VERIFY (1 byte: 2 = Verify)
                        byte command = 2; // Verify
                        stream.WriteByte(command);
                        AddLog("✓ Gửi lệnh: VERIFY");

                        // Gửi độ dài ảnh (4 byte)
                        byte[] imageLenBytes = BitConverter.GetBytes(imageBytes.Length);
                        stream.Write(imageLenBytes, 0, 4);

                        // Gửi ảnh
                        stream.Write(imageBytes, 0, imageBytes.Length);
                        AddLog($"✓ Gửi ảnh: {imageBytes.Length} bytes");

                        // Nhận kết quả
                        byte[] buffer = new byte[4096];
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);
                        string result = System.Text.Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();

                        AddLog($"📨 Kết quả xác thực: {result}");
                        MessageBox.Show(result, "Kết quả xác thực", MessageBoxButtons.OK,
                            result.Contains("thành công") || result.Contains("Welcome") ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                    }
                }
            }
            catch (SocketException)
            {
                AddLog("❌ Không thể kết nối tới server!");
            }
            catch (Exception ex)
            {
                AddLog("❌ Lỗi gửi ảnh xác thực: " + ex.Message);
            }
        }
        private void btnRegister_Click(object? sender, EventArgs e)
        {
            isRegisterMode = !isRegisterMode;

            if (isRegisterMode)
            {
                btnRegister.Text = "❌ Hủy đăng ký";
                btnRegister.BackColor = Color.FromArgb(231, 76, 60); // Red
                btnSend.Text = "📤 Đăng ký";
                btnSend.BackColor = Color.FromArgb(155, 89, 182);
                if (txtUserName != null)
                {
                    txtUserName.Visible = true;
                    labelUserName.Visible = true;
                }
                AddLog("📝 Chế độ ĐĂNG KÝ - Nhập tên rồi bấm nút để chụp ảnh liên tiếp");
            }
            else
            {
                btnRegister.Text = "🔄 Chế độ: Xác thực (bấm để chuyển Đăng ký)";
                btnRegister.BackColor = Color.FromArgb(46, 204, 113); // Green
                btnSend.Text = "✅ Xác thực";
                btnSend.BackColor = Color.FromArgb(46, 204, 113);
                if (txtUserName != null)
                {
                    txtUserName.Visible = false;
                    labelUserName.Visible = false;
                }
                AddLog("🔐 Chế độ XÁC THỰC - Chỉ cần gửi ảnh để kiểm tra");
            }
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            capture?.Stop();
            capture?.Dispose();
            frame?.Dispose();
            faceCascade?.Dispose();
            serverConnection?.Close();
            serverConnection?.Dispose();
        }

        // ========== Connection Management ==========
        private void btnConnect_Click(object? sender, EventArgs e)
        {
            if (isConnected)
            {
                AddLog("✓ Đã kết nối tới server.");
                return;
            }

            try
            {
                // Cập nhật IP/Port từ UI
                serverIP = txtIP.Text.Trim();
                if (!int.TryParse(txtPort.Text.Trim(), out serverPort))
                {
                    AddLog("❌ Port không hợp lệ!");
                    return;
                }

                AddLog($"Đang kết nối tới {serverIP}:{serverPort}...");

                // Tạo kết nối persistent
                serverConnection = new TcpClient();
                serverConnection.ConnectAsync(serverIP, serverPort).Wait(3000); // timeout 3s

                if (serverConnection.Connected)
                {
                    isConnected = true;
                    AddLog($"✓ Đã kết nối tới server {serverIP}:{serverPort}");
                    UpdateConnectionUI();
                }
                else
                {
                    AddLog("❌ Kết nối thất bại. Server không phản hồi.");
                    serverConnection?.Close();
                    serverConnection = null;
                }
            }
            catch (Exception ex)
            {
                AddLog($"❌ Lỗi kết nối: {ex.Message}");
                serverConnection?.Close();
                serverConnection = null;
            }
        }

        private void btnDisconnect_Click(object? sender, EventArgs e)
        {
            if (serverConnection != null)
            {
                try
                {
                    serverConnection.Close();
                    serverConnection.Dispose();
                    serverConnection = null;
                    isConnected = false;
                    AddLog("✓ Đã ngắt kết nối khỏi server.");
                }
                catch (Exception ex)
                {
                    AddLog($"Lỗi ngắt kết nối: {ex.Message}");
                }
            }
            else
            {
                AddLog("Chưa có kết nối tới server.");
            }

            UpdateConnectionUI();
        }

        private void UpdateConnectionUI()
        {
            if (isConnected)
            {
                btnConnect.Enabled = false;
                btnConnect.BackColor = Color.FromArgb(149, 165, 166); // gray
                btnDisconnect.Enabled = true;
                btnDisconnect.BackColor = Color.FromArgb(231, 76, 60); // red
                btnSend.Enabled = btnSend.Enabled; // Keep current state based on face detection
            }
            else
            {
                btnConnect.Enabled = true;
                btnConnect.BackColor = Color.FromArgb(46, 204, 113); // green
                btnDisconnect.Enabled = false;
                btnDisconnect.BackColor = Color.FromArgb(149, 165, 166); // gray
                btnSend.Enabled = false;
                AddLog("⚠️ Cần kết nối tới server trước.");
            }
        }
    }
}