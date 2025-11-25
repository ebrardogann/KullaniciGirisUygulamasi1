using System;
using System.Drawing;
using System.Windows.Forms;
using KullaniciGirisUygulamasi;

namespace KullaniciGirisUygulamasi
{
    public partial class MainMenu : Form
    {
        private Button btnOrnek1;
        private Button btnOrnek2;
        private Label lblBaslik;

        public MainMenu()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.btnOrnek1 = new Button();
            this.btnOrnek2 = new Button();
            this.lblBaslik = new Label();

            // Form özellikleri
            this.Text = "Ana Menü - Örnekler";
            this.Size = new Size(450, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // lblBaslik
            this.lblBaslik.Text = "HANGİ ÖRNEĞİ GÖRMEK İSTERSİNİZ?";
            this.lblBaslik.Font = new Font("Arial", 12, FontStyle.Bold);
            this.lblBaslik.Location = new Point(30, 30);
            this.lblBaslik.Size = new Size(380, 30);
            this.lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

            // btnOrnek1
            this.btnOrnek1.Text = "Örnek 1: Kullanıcı Girişi";
            this.btnOrnek1.Location = new Point(80, 90);
            this.btnOrnek1.Size = new Size(270, 60);
            this.btnOrnek1.Font = new Font("Arial", 10);
            this.btnOrnek1.BackColor = Color.LightBlue;
            this.btnOrnek1.Click += BtnOrnek1_Click;

            // btnOrnek2
            this.btnOrnek2.Text = "Örnek 2: Form İletişimi";
            this.btnOrnek2.Location = new Point(80, 170);
            this.btnOrnek2.Size = new Size(270, 60);
            this.btnOrnek2.Font = new Font("Arial", 10);
            this.btnOrnek2.BackColor = Color.LightGreen;
            this.btnOrnek2.Click += BtnOrnek2_Click;

            // Form'a kontrolleri ekle
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.btnOrnek1);
            this.Controls.Add(this.btnOrnek2);
        }

        private void BtnOrnek1_Click(object sender, EventArgs e)
        {
            FrmKullanıcı frm = new FrmKullanıcı();
            frm.ShowDialog();
        }

        private void BtnOrnek2_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.ShowDialog();
        }
    }
}
