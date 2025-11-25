using System;
using System.Drawing;
using System.Windows.Forms;

namespace KullaniciGirisUygulamasi
{
    public partial class FrmOyun : Form
    {
        private Panel pnlKarsilama;
        private Label lblKarsilama;
        private Button btnKapat;

        public FrmOyun(string ad, string soyad)
        {
            InitializeComponent();
            lblKarsilama.Text = $"Hoş Geldiniz,\n{ad} {soyad}!";
        }

        private void InitializeComponent()
        {
            this.pnlKarsilama = new Panel();
            this.lblKarsilama = new Label();
            this.btnKapat = new Button();

            this.Text = "Oyun Ekranı";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.AliceBlue;

            this.pnlKarsilama.Location = new Point(50, 50);
            this.pnlKarsilama.Size = new Size(380, 200);
            this.pnlKarsilama.BackColor = Color.White;
            this.pnlKarsilama.BorderStyle = BorderStyle.FixedSingle;

            this.lblKarsilama.Dock = DockStyle.Fill;
            this.lblKarsilama.Font = new Font("Arial", 16, FontStyle.Bold);
            this.lblKarsilama.TextAlign = ContentAlignment.MiddleCenter;
            this.lblKarsilama.ForeColor = Color.DarkBlue;

            this.btnKapat.Text = "Kapat";
            this.btnKapat.Location = new Point(180, 280);
            this.btnKapat.Size = new Size(120, 40);
            this.btnKapat.BackColor = Color.LightSalmon;
            this.btnKapat.Click += (s, e) => this.Close();

            this.pnlKarsilama.Controls.Add(this.lblKarsilama);
            this.Controls.Add(this.pnlKarsilama);
            this.Controls.Add(this.btnKapat);
        }
    }
}
