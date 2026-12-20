namespace YMH219_Chatbot
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private RichTextBox rtbSohbet;
        private TextBox txtMesaj;
        private Button btnGonder;
        private Button btnTemizle;
        private Label lblDurum;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            rtbSohbet = new RichTextBox();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            btnTemizle = new Button();
            lblDurum = new Label();
            SuspendLayout();
            // 
            // rtbSohbet
            // 
            rtbSohbet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            rtbSohbet.BackColor = Color.White;
            rtbSohbet.Location = new Point(14, 16);
            rtbSohbet.Margin = new Padding(3, 4, 3, 4);
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.ReadOnly = true;
            rtbSohbet.Size = new Size(697, 576);
            rtbSohbet.TabIndex = 0;
            rtbSohbet.Text = "";
            // 
            // txtMesaj
            // 
            txtMesaj.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtMesaj.Location = new Point(14, 600);
            txtMesaj.Margin = new Padding(3, 4, 3, 4);
            txtMesaj.Multiline = true;
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(502, 47);
            txtMesaj.TabIndex = 1;
            txtMesaj.KeyDown += txtMesaj_KeyDown;
            // 
            // btnGonder
            // 
            btnGonder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGonder.Location = new Point(527, 600);
            btnGonder.Margin = new Padding(3, 4, 3, 4);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(89, 47);
            btnGonder.TabIndex = 2;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            btnGonder.Click += btnGonder_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnTemizle.Location = new Point(622, 600);
            btnTemizle.Margin = new Padding(3, 4, 3, 4);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(89, 47);
            btnTemizle.TabIndex = 3;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // lblDurum
            // 
            lblDurum.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(14, 651);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(44, 20);
            lblDurum.TabIndex = 4;
            lblDurum.Text = "Hazır";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(725, 687);
            Controls.Add(lblDurum);
            Controls.Add(btnTemizle);
            Controls.Add(btnGonder);
            Controls.Add(txtMesaj);
            Controls.Add(rtbSohbet);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "YMH219 - Gemini Chatbot";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}