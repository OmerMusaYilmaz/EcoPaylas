using System;
using System.Drawing;
using System.Windows.Forms;
using EcoPaylasSinif;

namespace EcoPaylasUI
{
    public partial class FrmGiris : Form
    {
        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private Button btnGiris;

        public FrmGiris()
        {
            InitializeComponent();
            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "EcoPaylaş — Giriş Paneli";
            this.Size = new Size(460, 445);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 249, 246);

            // Üst Yeşil Başlık Paneli
            Panel pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 110,
                BackColor = Color.FromArgb(27, 94, 32)
            };

            Label lblBaslik = new Label
            {
                Text = "EcoPaylaş",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(25, 18)
            };

            Label lblAltBaslik = new Label
            {
                Text = "Gıda İsrafını Önleme Sistemi  •  SKA 2 • SKA 12 • SKA 13",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = Color.FromArgb(200, 230, 201),
                AutoSize = true,
                Location = new Point(28, 66)
            };

            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Controls.Add(lblAltBaslik);
            this.Controls.Add(pnlUst);

            // Giriş Alanları
            Label lblKullanici = new Label
            {
                Text = "Kullanıcı Adı:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(45, 135),
                AutoSize = true
            };

            txtKullaniciAdi = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(45, 160),
                Width = 350
            };

            Label lblSifre = new Label
            {
                Text = "Şifre:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(45, 200),
                AutoSize = true
            };

            txtSifre = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(45, 225),
                Width = 350,
                UseSystemPasswordChar = true
            };

            btnGiris = new Button
            {
                Text = "Sisteme Giriş Yap",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(45, 270),
                Size = new Size(350, 42),
                Cursor = Cursors.Hand
            };
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.Click += BtnGiris_Click;

            // Test Hesapları Bilgi Kutusu (Sunumda hızlı geçiş için)
            GroupBox grpBilgi = new GroupBox
            {
                Text = "Hazır Test Hesapları (Yetki Seviyeleri)",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 71, 79),
                Location = new Point(45, 322),
                Size = new Size(350, 74)
            };

            Label lblTest = new Label
            {
                Text = "Yönetici: admin / 1234   |   İşletme: firin / 1234\nVatandaş / Öğrenci: ogrenci / 1234",
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular),
                Location = new Point(12, 24),
                AutoSize = true
            };
            grpBilgi.Controls.Add(lblTest);

            this.Controls.AddRange(new Control[] { lblKullanici, txtKullaniciAdi, lblSifre, txtSifre, btnGiris, grpBilgi });
            this.AcceptButton = btnGiris;
        }

        private void BtnGiris_Click(object sender, EventArgs e)
        {
            string kAdi = txtKullaniciAdi.Text.Trim();
            string sifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(kAdi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Kullanici aktifKullanici = VeriDeposu.GirisYap(kAdi, sifre);

            if (aktifKullanici == null)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.Hide();
            using (FrmAnaEkran anaEkran = new FrmAnaEkran(aktifKullanici))
            {
                anaEkran.ShowDialog();
            }

            // Çıkış yapıldıktan sonra giriş ekranına temiz dönüş
            txtSifre.Clear();
            this.Show();
            txtKullaniciAdi.Focus();
        }
    }
}
