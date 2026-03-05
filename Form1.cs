namespace MyBusinessCard
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rd = new Random();// 0~255 사이의R, G, B 값을무작위로생성하여배경색에적용
            this.BackColor = Color.FromArgb(rd.Next(256), rd.Next(256), rd.Next(256));
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "https://www.instagram.com/mangmoo2",
                UseShellExecute = true
            };
            System.Diagnostics.Process.Start(psi);
        }

        bool isImage1 = true;

        private void button3_Click(object sender, EventArgs e)
        {
            if (isImage1)
            {
                pictureBox1.Image = Properties.Resources.image2;
            }
            else
            {
                pictureBox1.Image = Properties.Resources.image1;
            }
            isImage1 = !isImage1;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            pictureBox1.BorderStyle = BorderStyle.None;
        }
    }
}
