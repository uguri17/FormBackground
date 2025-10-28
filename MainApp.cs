using System;
using System.Drawing;
using System.Windows.Forms;

namespace FormBackground
{
    class MainApp:Form
    {
        Random rand;        
        
        // 4. 핸들러 2개 // 대리자에 담을 메서드
        void MainApp_MouseWheel(object sender, MouseEventArgs e)
        {
            this.Opacity = this.Opacity + (e.Delta > 0 ? 0.1 : -0.1);
            Console.WriteLine($"Opacity: {this.Opacity}");
        }

        void MainApp_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Color oldColor = this.BackColor;
                this.BackColor = Color.FromArgb(rand.Next(0, 255),
                                                rand.Next(0, 255),
                                                rand.Next(0, 255));
            }
            else if (e.Button == MouseButtons.Right)
            {
                if (this.BackgroundImage != null)
                {
                    this.BackgroundImage = null;
                    return;
                }

                string file = "C:\\Users\\Public\\kyobo\\eLibrary\\B2C\\Contents\\Events\\Images\\5657.jpg";
                if (System.IO.File.Exists(file) == false)
                {
                    MessageBox.Show("이미지 파일이 없습니다.");
                }
                else
                {
                    this.BackgroundImage = Image.FromFile(file);
                }
            }
        }
        
        // 2. Form클래스에 상속받은 MainApp클래스 초기화
        public MainApp()
        {
            rand = new Random();

            // 3. MouseEventHandler대리자에 핸들러 담아서 MouseWheel이라는 이벤트에 등록 // 아래줄도 마찬가지 
            this.MouseWheel += new MouseEventHandler(MainApp_MouseWheel);
            this.MouseDown += new MouseEventHandler(MainApp_MouseDown);
        }

        static void Main(string[] args)
        {
            // 1. 윈도우 응용프로그램 시작
            Application.Run(new MainApp());
        }
    }
}
