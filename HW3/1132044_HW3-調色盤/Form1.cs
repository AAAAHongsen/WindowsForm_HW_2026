using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _1132044_HW3
{
    public partial class Form1 : Form
    {
        public int Clamp(int num, int low, int high)
        {
            return Math.Max(low, Math.Min(high, num));
        }
        public Form1()
        {
            InitializeComponent();

            ColorModeBox.Items.Add("RGB");
            ColorModeBox.Items.Add("HSL");
            ColorModeBox.SelectedIndex = 0;

            trackBar_R_H.Minimum = 0; trackBar_R_H.Maximum = 255; trackBar_R_H.Value = 0;
            trackBar_G_S.Minimum = 0; trackBar_G_S.Maximum = 255; trackBar_G_S.Value = 0;
            trackBar_B_L.Minimum = 0; trackBar_B_L.Maximum = 255; trackBar_B_L.Value = 0;
            trackBar_R_H.TickFrequency = 10;
            trackBar_G_S.TickFrequency = 10;
            trackBar_B_L.TickFrequency = 10;

            ColorView.BackColor = Color.FromArgb(0, 0, 0);
            UpdateColor();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
        //選擇ColorMode
        private void ColorModeBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ColorView.BackColor != null)
            {
                Color c = ColorView.BackColor;
                if (ColorModeBox.SelectedItem.ToString() == "RGB")
                {
                    R_H_name.Text = "R 紅色";
                    G_S_name.Text = "G 綠色";
                    B_L_name.Text = "B 藍色";
                    (double h, double s, double l) = RGBtoHSL(c.R, c.G, c.B);
                    trackBar_R_H.Minimum = 0; trackBar_R_H.Maximum = 255;
                    trackBar_R_H.Value = c.R;
                    trackBar_G_S.Minimum = 0; trackBar_G_S.Maximum = 255;
                    trackBar_G_S.Value = c.G;
                    trackBar_B_L.Minimum = 0; trackBar_B_L.Maximum = 255;
                    trackBar_B_L.Value = c.B;
                }
                else if (ColorModeBox.SelectedItem.ToString() == "HSL")
                {
                    R_H_name.Text = "H 色調";
                    G_S_name.Text = "S 飽和度";
                    B_L_name.Text = "L 亮度";
                    (double h, double s, double l) = RGBtoHSL(c.R, c.G, c.B);
                    trackBar_R_H.Minimum = 0; trackBar_R_H.Maximum = 360;
                    trackBar_R_H.Value = (int)Math.Round(h);
                    trackBar_G_S.Minimum = 0; trackBar_G_S.Maximum = 100;
                    trackBar_G_S.Value = (int)Math.Round(s);
                    trackBar_B_L.Minimum = 0; trackBar_B_L.Maximum = 100;
                    trackBar_B_L.Value = (int)Math.Round(l);
                }
            }
            UpdateColor();
        }
        //移動拉桿
        private void trackBar_R_Scroll(object sender, EventArgs e)
        {
            UpdateColor();
        }
        private void trackBar_G_Scroll(object sender, EventArgs e)
        {
            UpdateColor();
        }
        private void trackBar_B_Scroll(object sender, EventArgs e)
        {
            UpdateColor();
        }
        //輸入數值
        private void R_H_value_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(R_H_value.Text, out int value)) return;

            if (ColorModeBox.SelectedItem.ToString() == "RGB")
                value = Clamp(value, 0, 255);
            else if (ColorModeBox.SelectedItem.ToString() == "HSL")
                value = Clamp(value, 0, 360);

            if (value != trackBar_R_H.Value)
                trackBar_R_H.Value = value;
            UpdateColor();
        }
        private void G_S_value_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(G_S_value.Text, out int value)) return;

            if (ColorModeBox.SelectedItem.ToString() == "RGB")
                value = Clamp(value, 0, 255);
            else if (ColorModeBox.SelectedItem.ToString() == "HSL")
                value = Clamp(value, 0, 100);

            if (value != trackBar_G_S.Value)
                trackBar_G_S.Value = value;
            UpdateColor();
        }
        private void B_L_value_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(B_L_value.Text, out int value)) return;

            if (ColorModeBox.SelectedItem.ToString() == "RGB")
                value = Clamp(value, 0, 255);
            else if (ColorModeBox.SelectedItem.ToString() == "HSL")
                value = Clamp(value, 0, 100);

            if (value != trackBar_B_L.Value)
                trackBar_B_L.Value = value;
            UpdateColor();
        }
        //ColorView顏色更新
        private void UpdateColor()
        {
            if (ColorModeBox.SelectedItem.ToString() == "RGB")
            {
                int r = trackBar_R_H.Value;
                int g = trackBar_G_S.Value;
                int b = trackBar_B_L.Value;

                ColorView.BackColor = Color.FromArgb(r, g, b);
            }
            else if (ColorModeBox.SelectedItem.ToString() == "HSL")
            {
                double h = trackBar_R_H.Value;
                double s = trackBar_G_S.Value;
                double l = trackBar_B_L.Value;

                Color rgb = HSLtoRGB(h, s, l);
                ColorView.BackColor = rgb;
            }
            // 更新數值顯示
            R_H_value.Text = trackBar_R_H.Value.ToString();
            G_S_value.Text = trackBar_G_S.Value.ToString();
            B_L_value.Text = trackBar_B_L.Value.ToString();
            UpdateHex();
        }
        //色碼更新
        bool updating = false;
        private void UpdateHex()
        {
            if (updating) return;
            updating = true;

            Color c = ColorView.BackColor;
            HexBox.Text = $"#{c.R:X2}{c.G:X2}{c.B:X2}";

            updating = false;
        }
        //輸入色碼
        private void HexBox_TextChanged(object sender, EventArgs e)
        {
            string hex = HexBox.Text.Trim().Replace("#", "");

            if (hex.Length == 6 && int.TryParse(hex, System.Globalization.NumberStyles.HexNumber, null, out int _))
            {
                ApplyHexColor();
            }
        }
        //色碼變動
        private void ApplyHexColor()
        {
            string hex = HexBox.Text.Trim();
            if (!hex.StartsWith("#")) hex = "#" + hex;

            if (System.Text.RegularExpressions.Regex.IsMatch(hex, "^#?[0-9A-Fa-f]{6}$"))
            {
                Color color = ColorTranslator.FromHtml(hex);
                if (ColorModeBox.SelectedItem.ToString() == "RGB")
                {
                    trackBar_R_H.Value = color.R;
                    trackBar_G_S.Value = color.G;
                    trackBar_B_L.Value = color.B;
                }
                else if(ColorModeBox.SelectedItem.ToString() == "HSL")
                {
                    (double h, double s, double l) = RGBtoHSL(color.R, color.G, color.B);

                    trackBar_R_H.Value = (int)Math.Round(h);
                    trackBar_G_S.Value = (int)Math.Round(s);
                    trackBar_B_L.Value = (int)Math.Round(l);
                }
                UpdateColor();
            }
        }
        //RGB與HSL轉換
        private (double H, double S, double L) RGBtoHSL(int r, int g, int b)
        {
            double R = r / 255.0;
            double G = g / 255.0;
            double B = b / 255.0;

            double max = Math.Max(R, Math.Max(G, B));
            double min = Math.Min(R, Math.Min(G, B));
            double delta = max - min;

            double H = 0;
            double S = 0;
            double L = (max + min) / 2.0;

            if (delta != 0)
            {
                S = delta / (1 - Math.Abs(2 * L - 1));

                if (max == R) H = 60 * (((G - B) / delta) % 6);
                else if (max == G) H = 60 * (((B - R) / delta) + 2);
                else H = 60 * (((R - G) / delta) + 4);
            }

            if (H < 0) H += 360;

            return (H, S * 100, L * 100);
        }
        private Color HSLtoRGB(double h, double s, double l)
        {
            double S = s / 100.0;
            double L = l / 100.0;

            double C = (1 - Math.Abs(2 * L - 1)) * S;
            double X = C * (1 - Math.Abs((h / 60) % 2 - 1));
            double m = L - C / 2;

            double r = 0, g = 0, b = 0;

            if (h < 60) { r = C; g = X; b = 0; }
            else if (h < 120) { r = X; g = C; b = 0; }
            else if (h < 180) { r = 0; g = C; b = X; }
            else if (h < 240) { r = 0; g = X; b = C; }
            else if (h < 300) { r = X; g = 0; b = C; }
            else { r = C; g = 0; b = X; }

            int R = (int)((r + m) * 255);
            int G = (int)((g + m) * 255);
            int B = (int)((b + m) * 255);

            return Color.FromArgb(
                Clamp(R, 0, 255),
                Clamp(G, 0, 255),
                Clamp(B, 0, 255)
            );
        }
    }
}
