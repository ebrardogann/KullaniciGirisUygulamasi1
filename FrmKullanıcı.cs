using System;
using System.Drawing;
using System.Windows.Forms;
using KullaniciGirisUygulamasi;

namespace KullaniciGirisUygulamasi
{
    public partial class FrmKullanıcı : Form
    {
        private TextBox txtAd;
        private TextBox txtSoyad;
        private Button btnGiris;
        private Label lblAd;
        private Label lblSoyad;
        private Label lblBaslik;

        public FrmKullanıcı()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.txtAd = new TextBox();
            this.txtSoyad = new TextBox();
            this.btnGiris = new Button();
            this.lblAd = new Label();
            this.lblSoyad = new Label();
            this.lblBaslik = new Label();

            this.Text = "Kullanıcı Giriş Formu";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            this.lblBaslik.Text = "KULLANICI GİRİŞ PANELİ";
            this.lblBaslik.Font = new Font("Arial", 14, FontStyle.Bold);
            this.lblBaslik.Location = new Point(80, 20);
            this.lblBaslik.Size = new Size(240, 30);
            this.lblBaslik.TextAlign = ContentAlignment.MiddleCenter;

            this.lblAd.Text = "Ad:";
            this.lblAd.Location = new Point(50, 80);
            this.lblAd.Size = new Size(80, 20);

            this.txtAd.Location = new Point(140, 78);
            this.txtAd.Size = new Size(200, 25);
            this.txtAd.Name = "txtAd";

            this.lblSoyad.Text = "Soyad:";
            this.lblSoyad.Location = new Point(50, 120);
            this.lblSoyad.Size = new Size(80, 20);

            this.txtSoyad.Location = new Point(140, 118);
            this.txtSoyad.Size = new Size(200, 25);
            this.txtSoyad.Name = "txtSoyad";

            this.btnGiris.Text = "Giriş";
            this.btnGiris.Location = new Point(140, 170);
            this.btnGiris.Size = new Size(120, 35);
            this.btnGiris.BackColor = Color.LightGreen;
            this.btnGiris.Click += BtnGiris_Click;

            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.lblSoyad);
            this.Controls.Add(this.txtSoyad);
            this.Controls.Add(this.btnGiris);
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            TextBox[] textBoxlar = { txtAd, txtSoyad };
            bool bosAlanVar = false;
            string bosAlanMesaj = "Lütfen aşağıdaki alanları doldurunuz:\n\n";

            foreach (TextBox textBox in textBoxlar)
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    bosAlanVar = true;

                    if (textBox.Name == "txtAd")
                        bosAlanMesaj += "• Ad\n";
                    else if (textBox.Name == "txtSoyad")
                        bosAlanMesaj += "• Soyad\n";

                    textBox.BackColor = Color.LightCoral;
                }
                else
                {
                    textBox.BackColor = Color.White;
                }
            }

            if (bosAlanVar)
            {
                MessageBox.Show(bosAlanMesaj, "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                FrmOyun oyunFormu = new FrmOyun(txtAd.Text.Trim(), txtSoyad.Text.Trim());
                oyunFormu.ShowDialog();
            }
        }
    }
}
