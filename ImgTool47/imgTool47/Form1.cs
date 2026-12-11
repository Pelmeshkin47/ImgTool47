using System.Runtime.InteropServices;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace imgTool47
{
    public partial class ImgTool47 : Form
    {
        [DllImport("user32.dll")]
        static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        static extern IntPtr SendMessage(
            IntPtr hWnd,
            int Msg,
            IntPtr wParam,
            IntPtr lParam
        );
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        private string filePath;

        private void TitlePanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();

                SendMessage(
                    this.Handle,
                    WM_NCLBUTTONDOWN,
                    (IntPtr)HTCAPTION,
                    IntPtr.Zero
                );
            }
        }
        public ImgTool47()
        {
            InitializeComponent();
            TitlePanel.MouseDown += TitlePanel_MouseDown;
            TitlePanel.MouseDown += TitlePanel_MouseDown;
            filename.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

            filePath = files[0];

            string fileName = Path.GetFileNameWithoutExtension(filePath);

            string extension = Path.GetExtension(filePath);

            int width;
            int height;

            using (Image img = Image.FromFile(filePath))
            {
                width = img.Width;
                height = img.Height;
            }
            filename.Text = fileName.Substring(0, Math.Min(13, fileName.Length));
            comboBox1.SelectedItem = extension.Substring(1).ToUpper();
            weight.Value = width;
            heightnum.Value = height;
        }
        private void DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

                string ext = Path.GetExtension(files[0]).ToLower();

                if (ext == ".png" || ext == ".jpg" || ext == ".jpeg" || ext == ".bmp")
                {
                    e.Effect = DragDropEffects.Copy;
                }
                else
                {
                    e.Effect = DragDropEffects.None;
                }
            }
        }

        private void heightnum_ValueChanged(object sender, EventArgs e)
        {

        }
        private void ChangeButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                MessageBox.Show("Select an image first!");
                return;
            }

            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Select a format!");
                return;
            }

            int width = (int)weight.Value;
            int height = (int)heightnum.Value;

            if (width <= 0 || height <= 0)
                return;

            string format = comboBox1.SelectedItem.ToString().ToUpper();

            ImageFormat imageFormat;
            string extension;

            switch (format)
            {
                case "PNG":
                    imageFormat = ImageFormat.Png;
                    extension = "png";
                    break;

                case "JPG":
                case "JPEG":
                    imageFormat = ImageFormat.Jpeg;
                    extension = "jpg";
                    break;

                case "BMP":
                    imageFormat = ImageFormat.Bmp;
                    extension = "bmp";
                    break;
                default:
                    return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = $"{format} Image|*.{extension}";
            saveDialog.DefaultExt = extension;
            saveDialog.AddExtension = true;
            saveDialog.FileName = "Image";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                using (Image original = Image.FromFile(filePath))
                using (Bitmap resized = new Bitmap(width, height))
                using (Graphics graphics = Graphics.FromImage(resized))
                {
                    if (format == "JPG" || format == "JPEG")
                        graphics.Clear(Color.White);

                    graphics.DrawImage(original, 0, 0, width, height);

                    resized.Save(saveDialog.FileName, imageFormat);
                }

                MessageBox.Show("Image saved successfully!");
            }
        }
    }
}
