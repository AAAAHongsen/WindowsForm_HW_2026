namespace _1132044_HW3
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.ColorMode = new System.Windows.Forms.Label();
            this.ColorModeBox = new System.Windows.Forms.ComboBox();
            this.R_H_name = new System.Windows.Forms.Label();
            this.G_S_name = new System.Windows.Forms.Label();
            this.B_L_name = new System.Windows.Forms.Label();
            this.trackBar_R_H = new System.Windows.Forms.TrackBar();
            this.trackBar_G_S = new System.Windows.Forms.TrackBar();
            this.trackBar_B_L = new System.Windows.Forms.TrackBar();
            this.R_H_value = new System.Windows.Forms.TextBox();
            this.G_S_value = new System.Windows.Forms.TextBox();
            this.B_L_value = new System.Windows.Forms.TextBox();
            this.ColorView = new System.Windows.Forms.PictureBox();
            this.HexBox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_R_H)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_G_S)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_B_L)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ColorView)).BeginInit();
            this.SuspendLayout();
            // 
            // ColorMode
            // 
            this.ColorMode.AutoSize = true;
            this.ColorMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.ColorMode.Location = new System.Drawing.Point(51, 191);
            this.ColorMode.Name = "ColorMode";
            this.ColorMode.Size = new System.Drawing.Size(114, 25);
            this.ColorMode.TabIndex = 0;
            this.ColorMode.Text = "Color Mode";
            // 
            // ColorModeBox
            // 
            this.ColorModeBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this.ColorModeBox.FormattingEnabled = true;
            this.ColorModeBox.Location = new System.Drawing.Point(193, 190);
            this.ColorModeBox.Name = "ColorModeBox";
            this.ColorModeBox.Size = new System.Drawing.Size(121, 30);
            this.ColorModeBox.TabIndex = 1;
            this.ColorModeBox.Text = "RGB";
            this.ColorModeBox.SelectedIndexChanged += new System.EventHandler(this.ColorModeBox_SelectedIndexChanged);
            // 
            // R_H_name
            // 
            this.R_H_name.AutoSize = true;
            this.R_H_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.R_H_name.Location = new System.Drawing.Point(43, 270);
            this.R_H_name.Name = "R_H_name";
            this.R_H_name.Size = new System.Drawing.Size(60, 20);
            this.R_H_name.TabIndex = 2;
            this.R_H_name.Text = "R 紅色";
            // 
            // G_S_name
            // 
            this.G_S_name.AutoSize = true;
            this.G_S_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.G_S_name.Location = new System.Drawing.Point(42, 329);
            this.G_S_name.Name = "G_S_name";
            this.G_S_name.Size = new System.Drawing.Size(61, 20);
            this.G_S_name.TabIndex = 3;
            this.G_S_name.Text = "G 綠色";
            // 
            // B_L_name
            // 
            this.B_L_name.AutoSize = true;
            this.B_L_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.B_L_name.Location = new System.Drawing.Point(42, 386);
            this.B_L_name.Name = "B_L_name";
            this.B_L_name.Size = new System.Drawing.Size(60, 20);
            this.B_L_name.TabIndex = 4;
            this.B_L_name.Text = "B 藍色";
            // 
            // trackBar_R_H
            // 
            this.trackBar_R_H.Location = new System.Drawing.Point(215, 265);
            this.trackBar_R_H.Name = "trackBar_R_H";
            this.trackBar_R_H.Size = new System.Drawing.Size(338, 56);
            this.trackBar_R_H.TabIndex = 8;
            this.trackBar_R_H.Scroll += new System.EventHandler(this.trackBar_R_Scroll);
            // 
            // trackBar_G_S
            // 
            this.trackBar_G_S.Location = new System.Drawing.Point(215, 327);
            this.trackBar_G_S.Name = "trackBar_G_S";
            this.trackBar_G_S.Size = new System.Drawing.Size(338, 56);
            this.trackBar_G_S.TabIndex = 9;
            this.trackBar_G_S.Scroll += new System.EventHandler(this.trackBar_G_Scroll);
            // 
            // trackBar_B_L
            // 
            this.trackBar_B_L.Location = new System.Drawing.Point(215, 384);
            this.trackBar_B_L.Name = "trackBar_B_L";
            this.trackBar_B_L.Size = new System.Drawing.Size(338, 56);
            this.trackBar_B_L.TabIndex = 10;
            this.trackBar_B_L.Scroll += new System.EventHandler(this.trackBar_B_Scroll);
            // 
            // R_H_value
            // 
            this.R_H_value.Location = new System.Drawing.Point(138, 268);
            this.R_H_value.Name = "R_H_value";
            this.R_H_value.Size = new System.Drawing.Size(61, 22);
            this.R_H_value.TabIndex = 11;
            this.R_H_value.Text = "0";
            this.R_H_value.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.R_H_value.TextChanged += new System.EventHandler(this.R_H_value_TextChanged);
            // 
            // G_S_value
            // 
            this.G_S_value.Location = new System.Drawing.Point(138, 327);
            this.G_S_value.Name = "G_S_value";
            this.G_S_value.Size = new System.Drawing.Size(61, 22);
            this.G_S_value.TabIndex = 12;
            this.G_S_value.Text = "0";
            this.G_S_value.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.G_S_value.TextChanged += new System.EventHandler(this.G_S_value_TextChanged);
            // 
            // B_L_value
            // 
            this.B_L_value.Location = new System.Drawing.Point(138, 384);
            this.B_L_value.Name = "B_L_value";
            this.B_L_value.Size = new System.Drawing.Size(61, 22);
            this.B_L_value.TabIndex = 13;
            this.B_L_value.Text = "0";
            this.B_L_value.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.B_L_value.TextChanged += new System.EventHandler(this.B_L_value_TextChanged);
            // 
            // ColorView
            // 
            this.ColorView.BackColor = System.Drawing.Color.White;
            this.ColorView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ColorView.Location = new System.Drawing.Point(37, 28);
            this.ColorView.Name = "ColorView";
            this.ColorView.Size = new System.Drawing.Size(516, 140);
            this.ColorView.TabIndex = 14;
            this.ColorView.TabStop = false;
            this.ColorView.UseWaitCursor = true;
            // 
            // HexBox
            // 
            this.HexBox.Location = new System.Drawing.Point(45, 226);
            this.HexBox.Name = "HexBox";
            this.HexBox.Size = new System.Drawing.Size(154, 22);
            this.HexBox.TabIndex = 15;
            this.HexBox.TextChanged += new System.EventHandler(this.HexBox_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(589, 446);
            this.Controls.Add(this.HexBox);
            this.Controls.Add(this.ColorView);
            this.Controls.Add(this.B_L_value);
            this.Controls.Add(this.G_S_value);
            this.Controls.Add(this.R_H_value);
            this.Controls.Add(this.trackBar_B_L);
            this.Controls.Add(this.trackBar_G_S);
            this.Controls.Add(this.trackBar_R_H);
            this.Controls.Add(this.B_L_name);
            this.Controls.Add(this.G_S_name);
            this.Controls.Add(this.R_H_name);
            this.Controls.Add(this.ColorModeBox);
            this.Controls.Add(this.ColorMode);
            this.Name = "Form1";
            this.Text = "Color Mixer";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_R_H)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_G_S)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_B_L)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ColorView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label ColorMode;
        private System.Windows.Forms.ComboBox ColorModeBox;
        private System.Windows.Forms.Label R_H_name;
        private System.Windows.Forms.Label G_S_name;
        private System.Windows.Forms.Label B_L_name;
        private System.Windows.Forms.TrackBar trackBar_R_H;
        private System.Windows.Forms.TrackBar trackBar_G_S;
        private System.Windows.Forms.TrackBar trackBar_B_L;
        private System.Windows.Forms.TextBox R_H_value;
        private System.Windows.Forms.TextBox G_S_value;
        private System.Windows.Forms.TextBox B_L_value;
        private System.Windows.Forms.PictureBox ColorView;
        private System.Windows.Forms.TextBox HexBox;
    }
}

