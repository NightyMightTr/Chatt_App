namespace chat_bot
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.listBox_Sohbet = new System.Windows.Forms.ListBox();
            this.textBox_Mesaj = new System.Windows.Forms.TextBox();
            this.btnGonder = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBox_Sohbet
            // 
            this.listBox_Sohbet.FormattingEnabled = true;
            this.listBox_Sohbet.Location = new System.Drawing.Point(297, 12);
            this.listBox_Sohbet.Name = "listBox_Sohbet";
            this.listBox_Sohbet.Size = new System.Drawing.Size(491, 433);
            this.listBox_Sohbet.TabIndex = 0;
            // 
            // textBox_Mesaj
            // 
            this.textBox_Mesaj.Location = new System.Drawing.Point(73, 73);
            this.textBox_Mesaj.Name = "textBox_Mesaj";
            this.textBox_Mesaj.Size = new System.Drawing.Size(197, 20);
            this.textBox_Mesaj.TabIndex = 1;
            this.textBox_Mesaj.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox_Mesaj_KeyDown);
            // 
            // btnGonder
            // 
            this.btnGonder.Location = new System.Drawing.Point(73, 115);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(75, 23);
            this.btnGonder.TabIndex = 2;
            this.btnGonder.Text = "button1";
            this.btnGonder.UseVisualStyleBackColor = true;
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnGonder);
            this.Controls.Add(this.textBox_Mesaj);
            this.Controls.Add(this.listBox_Sohbet);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBox_Sohbet;
        private System.Windows.Forms.TextBox textBox_Mesaj;
        private System.Windows.Forms.Button btnGonder;
    }
}

