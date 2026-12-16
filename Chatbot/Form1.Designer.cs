namespace Chatbot
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtSohbet = new RichTextBox();
            pnlAlt = new Panel();
            txtMesaj = new TextBox();
            btnGonder = new Button();
            statusStrip = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            pnlAlt.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // txtSohbet
            // 
            txtSohbet.BackColor = Color.White;
            txtSohbet.BorderStyle = BorderStyle.None;
            txtSohbet.Dock = DockStyle.Fill;
            txtSohbet.Font = new Font("Segoe UI", 10.5F);
            txtSohbet.Location = new Point(0, 0);
            txtSohbet.Name = "txtSohbet";
            txtSohbet.ReadOnly = true;
            txtSohbet.Size = new Size(800, 502);
            txtSohbet.TabIndex = 2;
            txtSohbet.TabStop = false;
            txtSohbet.Text = "";
            // 
            // pnlAlt
            // 
            pnlAlt.Controls.Add(txtMesaj);
            pnlAlt.Controls.Add(btnGonder);
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Location = new Point(0, 502);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Padding = new Padding(8);
            pnlAlt.Size = new Size(800, 72);
            pnlAlt.TabIndex = 0;
            // 
            // txtMesaj
            // 
            txtMesaj.Dock = DockStyle.Fill;
            txtMesaj.Font = new Font("Segoe UI", 10.5F);
            txtMesaj.Location = new Point(8, 8);
            txtMesaj.Multiline = true;
            txtMesaj.Name = "txtMesaj";
            txtMesaj.PlaceholderText = "Mesajınızı yazın ve Enter'a basın...";
            txtMesaj.ScrollBars = ScrollBars.Vertical;
            txtMesaj.Size = new Size(664, 56);
            txtMesaj.TabIndex = 0;
            txtMesaj.KeyDown += txtMesaj_KeyDown;
            // 
            // btnGonder
            // 
            btnGonder.Dock = DockStyle.Right;
            btnGonder.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnGonder.Location = new Point(672, 8);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(120, 56);
            btnGonder.TabIndex = 1;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            btnGonder.Click += btnGonder_Click;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum });
            statusStrip.Location = new Point(0, 574);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(800, 26);
            statusStrip.TabIndex = 3;
            // 
            // lblDurum
            // 
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(50, 20);
            lblDurum.Text = "Hazır";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 600);
            Controls.Add(txtSohbet);
            Controls.Add(pnlAlt);
            Controls.Add(statusStrip);
            MinimumSize = new Size(500, 400);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 Chatbot";
            Shown += Form1_Shown;
            pnlAlt.ResumeLayout(false);
            pnlAlt.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox txtSohbet;
        private Panel pnlAlt;
        private TextBox txtMesaj;
        private Button btnGonder;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblDurum;
    }
}
