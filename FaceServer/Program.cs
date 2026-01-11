using System;
using System.Windows.Forms;

// DÙNG NAMESPACE ĐÚNG CỦA FORM1 CỦA BẠN
using FaceServer;

namespace FaceServer // ← Phải cùng namespace với Form1
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Cực kỳ quan trọng: cho WinForms .NET 5/6/7/8
            ApplicationConfiguration.Initialize();

            // Chạy Form1 trong namespace FaceAuthServer
            Application.Run(new Form1());
        }
    }
}