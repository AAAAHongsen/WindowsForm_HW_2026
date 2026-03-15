using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1132044_HW4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string[] images;
        int currentIndex = 0;
        private void choiceBtn_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                string selectedPath = folderBrowserDialog1.SelectedPath;
                MessageBox.Show("您選擇的路徑是：" + selectedPath);
                pathText.Text = "目前路徑:" + selectedPath;
                //--------------------------------------------
                string[] extensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif" };
                images = Directory.GetFiles(selectedPath, "*.*")
                    .Where(f => extensions.Contains(Path.GetExtension(f).ToLower()))
                    .ToArray();

                if (images.Length == 0)
                {
                    MessageBox.Show("資料夾內沒有圖片");
                    return;
                }
                currentIndex = 0;
                ShowImage();
            }
        }
        private void ShowImage()
        {
            try
            {
                if (pictureBox1.Image != null)
                {
                    var oldImage = pictureBox1.Image;
                    pictureBox1.Image = null;
                    oldImage.Dispose();
                }

                // 讀成 Bitmap 的「副本」，不鎖檔
                using (var fs = new FileStream(
                    images[currentIndex],
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite))
                {
                    using (var temp = Image.FromStream(fs))
                    {
                        pictureBox1.Image = new Bitmap(temp);
                    }
                }

                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"圖片載入失敗：\n{images[currentIndex]}\n\n{ex.Message}");
            }
            label1.Text = $"張數：{currentIndex + 1} / {images.Length}";
        }
        private void lastBtn_Click(object sender, EventArgs e)
        {
            if (images == null || images.Length == 0) return;

            currentIndex--;

            if (currentIndex < 0)
                currentIndex = images.Length - 1;

            ShowImage();
        }
        private void nextBtn_Click(object sender, EventArgs e)
        {
            if (images == null || images.Length == 0) return;

            currentIndex++;

            if (currentIndex >= images.Length)
                currentIndex = 0; 

            ShowImage();
        }
    }
}
