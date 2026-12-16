using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_Chatbot
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlUst;
        private Label lblModel;
        private ComboBox cmbModel;
        private Label lblRol;
        private ComboBox cmbRol;
        private Button btnTemizle;
        private Button btnKaydet;
        private Button btnYukle;

        private RichTextBox rtbSohbet;

        private Panel pnlAlt;
        private Label lblDurum;
        private TextBox txtMesaj;
        private Button btnDosyaYukle;
        private Button btnGonder;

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
            this.pnlUst = new Panel();
            this.lblModel = new Label();
            this.cmbModel = new ComboBox();
            this.lblRol = new Label();
            this.cmbRol = new ComboBox();
            this.btnTemizle = new Button();
            this.btnKaydet = new Button();
            this.btnYukle = new Button();

            this.rtbSohbet = new RichTextBox();

            this.pnlAlt = new Panel();
            this.lblDurum = new Label();
            this.txtMesaj = new TextBox();
            this.btnDosyaYukle = new Button();
            this.btnGonder = new Button();

            this.pnlUst.SuspendLayout();
            this.pnlAlt.SuspendLayout();
            this.SuspendLayout();

            // pnlUst
            this.pnlUst.Dock = DockStyle.Top;
            this.pnlUst.Height = 46;
            this.pnlUst.Padding = new Padding(8);
            this.pnlUst.BackColor = Color.FromArgb(245, 247, 250);

            this.lblModel.Text = "Model:";
            this.lblModel.AutoSize = true;
            this.lblModel.Location = new Point(12, 14);

            this.cmbModel.Location = new Point(58, 10);
            this.cmbModel.Width = 135;
            this.cmbModel.DropDownStyle = ComboBoxStyle.DropDown;
            this.cmbModel.SelectedIndexChanged += new EventHandler(this.cmbModel_SelectedIndexChanged);

            this.lblRol.Text = "Rol:";
            this.lblRol.AutoSize = true;
            this.lblRol.Location = new Point(203, 14);

            this.cmbRol.Location = new Point(233, 10);
            this.cmbRol.Width = 165;
            this.cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbRol.SelectedIndexChanged += new EventHandler(this.cmbRol_SelectedIndexChanged);

            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Location = new Point(408, 9);
            this.btnTemizle.Size = new Size(78, 27);
            this.btnTemizle.Click += new EventHandler(this.btnTemizle_Click);

            this.btnKaydet.Text = "Geçmiş Kaydet";
            this.btnKaydet.Location = new Point(492, 9);
            this.btnKaydet.Size = new Size(102, 27);
            this.btnKaydet.Click += new EventHandler(this.btnKaydet_Click);

            this.btnYukle.Text = "Geçmiş Yükle";
            this.btnYukle.Location = new Point(600, 9);
            this.btnYukle.Size = new Size(98, 27);
            this.btnYukle.Click += new EventHandler(this.btnYukle_Click);

            this.pnlUst.Controls.AddRange(new Control[]
            {
                this.lblModel, this.cmbModel,
                this.lblRol, this.cmbRol,
                this.btnTemizle, this.btnKaydet, this.btnYukle
            });

            // rtbSohbet
            this.rtbSohbet.Dock = DockStyle.Fill;
            this.rtbSohbet.ReadOnly = true;
            this.rtbSohbet.Font = new Font("Segoe UI", 10F);
            this.rtbSohbet.BackColor = Color.White;
            this.rtbSohbet.BorderStyle = BorderStyle.FixedSingle;

            // pnlAlt
            this.pnlAlt.Dock = DockStyle.Bottom;
            this.pnlAlt.Height = 86;
            this.pnlAlt.Padding = new Padding(8);
            this.pnlAlt.BackColor = Color.FromArgb(245, 247, 250);

            this.lblDurum.Text = "Durum: Hazır";
            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            this.lblDurum.Location = new Point(12, 6);

            this.txtMesaj.Location = new Point(12, 26);
            this.txtMesaj.Size = new Size(492, 48);
            this.txtMesaj.Multiline = true;
            this.txtMesaj.Font = new Font("Segoe UI", 10F);
            this.txtMesaj.KeyDown += new KeyEventHandler(this.txtMesaj_KeyDown);

            this.btnDosyaYukle.Text = "Dosya Yükle";
            this.btnDosyaYukle.Location = new Point(512, 26);
            this.btnDosyaYukle.Size = new Size(92, 48);
            this.btnDosyaYukle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.btnDosyaYukle.Click += new EventHandler(this.btnDosyaYukle_Click);

            this.btnGonder.Text = "Gönder";
            this.btnGonder.Location = new Point(610, 26);
            this.btnGonder.Size = new Size(88, 48);
            this.btnGonder.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnGonder.Click += new EventHandler(this.btnGonder_Click);

            this.pnlAlt.Controls.AddRange(new Control[]
            {
                this.lblDurum, this.txtMesaj, this.btnDosyaYukle, this.btnGonder
            });

            // Form1
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(712, 520);
            this.Controls.Add(this.rtbSohbet);
            this.Controls.Add(this.pnlAlt);
            this.Controls.Add(this.pnlUst);
            this.MinimumSize = new Size(720, 420);
            this.Name = "Form1";
            this.Text = "YMH 219 - LLM Sohbet Botu";
            this.Load += new EventHandler(this.Form1_Load);

            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlAlt.ResumeLayout(false);
            this.pnlAlt.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}