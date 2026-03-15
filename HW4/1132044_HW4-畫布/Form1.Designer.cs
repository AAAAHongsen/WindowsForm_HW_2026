namespace _1132044_HW4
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lastBtn = new System.Windows.Forms.Button();
            this.nextBtn = new System.Windows.Forms.Button();
            this.choiceBtn = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.label1 = new System.Windows.Forms.Label();
            this.pathText = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(12, 43);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(979, 655);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // lastBtn
            // 
            this.lastBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lastBtn.Location = new System.Drawing.Point(252, 704);
            this.lastBtn.Name = "lastBtn";
            this.lastBtn.Size = new System.Drawing.Size(140, 48);
            this.lastBtn.TabIndex = 1;
            this.lastBtn.Text = "上一張";
            this.lastBtn.UseVisualStyleBackColor = true;
            this.lastBtn.Click += new System.EventHandler(this.lastBtn_Click);
            // 
            // nextBtn
            // 
            this.nextBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.nextBtn.Location = new System.Drawing.Point(537, 704);
            this.nextBtn.Name = "nextBtn";
            this.nextBtn.Size = new System.Drawing.Size(140, 48);
            this.nextBtn.TabIndex = 2;
            this.nextBtn.Text = "下一張";
            this.nextBtn.UseVisualStyleBackColor = true;
            this.nextBtn.Click += new System.EventHandler(this.nextBtn_Click);
            // 
            // choiceBtn
            // 
            this.choiceBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.choiceBtn.Location = new System.Drawing.Point(828, 704);
            this.choiceBtn.Name = "choiceBtn";
            this.choiceBtn.Size = new System.Drawing.Size(140, 48);
            this.choiceBtn.TabIndex = 3;
            this.choiceBtn.Text = "選擇資料夾";
            this.choiceBtn.UseVisualStyleBackColor = true;
            this.choiceBtn.Click += new System.EventHandler(this.choiceBtn_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label1.Location = new System.Drawing.Point(755, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 20);
            this.label1.TabIndex = 5;
            this.label1.Text = "張數：";
            // 
            // pathText
            // 
            this.pathText.AutoSize = true;
            this.pathText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.pathText.Location = new System.Drawing.Point(98, 9);
            this.pathText.Name = "pathText";
            this.pathText.Size = new System.Drawing.Size(82, 20);
            this.pathText.TabIndex = 6;
            this.pathText.Text = "目前路徑:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1003, 764);
            this.Controls.Add(this.pathText);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.choiceBtn);
            this.Controls.Add(this.nextBtn);
            this.Controls.Add(this.lastBtn);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "簡易看圖程式";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button lastBtn;
        private System.Windows.Forms.Button nextBtn;
        private System.Windows.Forms.Button choiceBtn;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label pathText;
    }
}

