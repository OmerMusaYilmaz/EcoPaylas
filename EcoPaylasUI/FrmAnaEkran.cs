using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using EcoPaylasSinif;

namespace EcoPaylasUI
{
    public partial class FrmAnaEkran : Form
    {
        private readonly Kullanici aktifKullanici;

        // Üst Bilgi ve SKA Kartları
        private Label lblKullaniciBilgi;
        private Label lblKpiIlan;
        private Label lblKpiKg;
        private Label lblKpiCo2;

        // Liste & Filtre
        private ComboBox cmbFiltre;
        private DataGridView dgvUrunler;
        private Button btnSil;

        // Sağ Panel Sekmeleri (Yetkiye göre açılır/kapanır)
        private TabControl tabIslemler;

        // Rezervasyon Kontrolleri (Vatandaş)
        private TextBox txtRezerveKg;

        // Ürün Ekleme Kontrolleri (İşletme & Admin)
        private ComboBox cmbUrunTuru;
        private TextBox txtUrunAdi;
        private TextBox txtMiktarKg;
        private TextBox txtFiyat;
        private DateTimePicker dtpSonTuketim;
        private Label lblDinamik1;
        private TextBox txtDinamik1;
        private CheckBox chkDinamik2;

        // Yönetici Kontrolleri (Admin)
        private ListBox lstRapor;
        private TextBox txtYeniAdSoyad;
        private TextBox txtYeniKAdi;
        private TextBox txtYeniSifre;
        private ComboBox cmbYeniYetki;
        private Label lblYeniEkBilgi;
        private TextBox txtYeniEkBilgi;

        public FrmAnaEkran(Kullanici kullanici)
        {
            aktifKullanici = kullanici;
            InitializeComponent();
            ArayuzuOlustur();
            YetkiyeGoreDuzenle();
            this.Load += (s, e) => VerileriYenile();
        }

        private void ArayuzuOlustur()
        {
            this.Text = $"EcoPaylaş — {aktifKullanici.YetkiKodu} Paneli";
            this.Size = new Size(1120, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 249, 246);

            // 1. Üst Çubuk
            Panel pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = Color.FromArgb(27, 94, 32)
            };

            Label lblLogo = new Label
            {
                Text = "EcoPaylaş",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 16),
                AutoSize = true
            };

            lblKullaniciBilgi = new Label
            {
                Text = $"{aktifKullanici.AdSoyad}  •  {aktifKullanici.YetkiBilgisiGetir()}",
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(220, 240, 220),
                Location = new Point(165, 22),
                AutoSize = true
            };

            Button btnCikis = new Button
            {
                Text = "Çıkış Yap",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(198, 40, 40),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(105, 34),
                Location = new Point(980, 15),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            btnCikis.FlatAppearance.BorderSize = 0;
            btnCikis.Click += BtnCikis_Click;

            pnlUst.Controls.AddRange(new Control[] { lblLogo, lblKullaniciBilgi, btnCikis });
            this.Controls.Add(pnlUst);

            // 2. SKA Etki Kartları (KPI)
            lblKpiIlan = KartOlustur("Aktif Gıda İlanı", Color.FromArgb(21, 101, 192), 20, 80);
            lblKpiKg = KartOlustur("Kurtarılan Gıda (SKA 2 & 12)", Color.FromArgb(46, 125, 50), 380, 80);
            lblKpiCo2 = KartOlustur("Engellenen CO2 (SKA 13)", Color.FromArgb(0, 121, 107), 740, 80);

            // 3. Sol Taraf: Aktif Gıda İlanları Tablosu
            Label lblFiltre = new Label
            {
                Text = "Kategori Filtresi:",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Location = new Point(20, 173),
                AutoSize = true
            };

            cmbFiltre = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(140, 170),
                Width = 180,
                Font = new Font("Segoe UI", 9.5f)
            };
            cmbFiltre.Items.AddRange(new object[] { "Tümü", "Pişmiş Yemek", "Paketli / Fırın" });
            cmbFiltre.SelectedIndex = 0;
            cmbFiltre.SelectedIndexChanged += (s, e) => TabloyuDoldur();

            btnSil = new Button
            {
                Text = "Seçili İlanı Sil",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(211, 47, 47),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(545, 167),
                Size = new Size(135, 30),
                Cursor = Cursors.Hand
            };
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Click += BtnSil_Click;

            dgvUrunler = new DataGridView
            {
                Location = new Point(20, 205),
                Size = new Size(660, 415),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };

            this.Controls.AddRange(new Control[] { lblFiltre, cmbFiltre, btnSil, dgvUrunler });

            // 4. Sağ Taraf: Yetkiye Özel İşlem Sekmeleri
            tabIslemler = new TabControl
            {
                Location = new Point(700, 170),
                Size = new Size(385, 450),
                Font = new Font("Segoe UI", 9.5f)
            };

            TabPage tpRezerve = SekmeRezervasyonOlustur();
            TabPage tpUrunEkle = SekmeUrunEkleOlustur();
            TabPage tpYonetim = SekmeYoneticiOlustur();

            tabIslemler.TabPages.Add(tpRezerve);
            tabIslemler.TabPages.Add(tpUrunEkle);
            tabIslemler.TabPages.Add(tpYonetim);

            this.Controls.Add(tabIslemler);
        }

        private Label KartOlustur(string baslik, Color renk, int x, int y)
        {
            Panel pnl = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(340, 72),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel solSerit = new Panel
            {
                Dock = DockStyle.Left,
                Width = 8,
                BackColor = renk
            };

            Label lblBaslik = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.Gray,
                Location = new Point(18, 10),
                AutoSize = true
            };

            Label lblDeger = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = renk,
                Location = new Point(18, 32),
                AutoSize = true
            };

            pnl.Controls.AddRange(new Control[] { solSerit, lblBaslik, lblDeger });
            this.Controls.Add(pnl);
            return lblDeger;
        }

        private TabPage SekmeRezervasyonOlustur()
        {
            TabPage tp = new TabPage("Gıda Kurtar (Alıcı)") { BackColor = Color.White, Name = "tpRezerve" };

            Label lblAciklama = new Label
            {
                Text = "Sol listeden bir gıda ilanı seçin ve almak istediğiniz\nmiktarı (kg) girerek gıdayı israftan kurtarın.",
                Location = new Point(20, 25),
                AutoSize = true,
                ForeColor = Color.FromArgb(60, 60, 60)
            };

            Label lblMiktar = new Label
            {
                Text = "Alınacak Miktar (kg):",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Location = new Point(20, 85),
                AutoSize = true
            };

            txtRezerveKg = new TextBox
            {
                Text = "1",
                Location = new Point(20, 110),
                Width = 325
            };

            Button btnRezerve = new Button
            {
                Text = "Gıdayı Rezerve Et ve Teslim Al",
                BackColor = Color.FromArgb(46, 125, 50),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(20, 155),
                Size = new Size(325, 42),
                Cursor = Cursors.Hand
            };
            btnRezerve.FlatAppearance.BorderSize = 0;
            btnRezerve.Click += BtnRezerve_Click;

            tp.Controls.AddRange(new Control[] { lblAciklama, lblMiktar, txtRezerveKg, btnRezerve });
            return tp;
        }

        private TabPage SekmeUrunEkleOlustur()
        {
            TabPage tp = new TabPage("İlan Ekle") { BackColor = Color.White, Name = "tpUrunEkle" };

            int y = 15;
            tp.Controls.Add(new Label { Text = "Gıda Sınıf Türü:", Location = new Point(20, y), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            cmbUrunTuru = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(20, y + 20), Width = 325 };
            cmbUrunTuru.Items.AddRange(new object[] { "Pişmiş Yemek", "Paketli / Fırın Gıda" });
            cmbUrunTuru.SelectedIndex = 0;
            cmbUrunTuru.SelectedIndexChanged += CmbUrunTuru_SelectedIndexChanged;
            tp.Controls.Add(cmbUrunTuru);

            y += 55;
            tp.Controls.Add(new Label { Text = "Ürün Adı:", Location = new Point(20, y), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            txtUrunAdi = new TextBox { Location = new Point(20, y + 20), Width = 325 };
            tp.Controls.Add(txtUrunAdi);

            y += 55;
            tp.Controls.Add(new Label { Text = "Miktar (kg):", Location = new Point(20, y), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            txtMiktarKg = new TextBox { Location = new Point(20, y + 20), Width = 150, Text = "3" };
            tp.Controls.Add(txtMiktarKg);

            tp.Controls.Add(new Label { Text = "Fiyat (TL - 0=Ücretsiz):", Location = new Point(190, y), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            txtFiyat = new TextBox { Location = new Point(190, y + 20), Width = 155, Text = "20" };
            tp.Controls.Add(txtFiyat);

            y += 55;
            tp.Controls.Add(new Label { Text = "Son Tüketim Tarihi/Saati:", Location = new Point(20, y), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            dtpSonTuketim = new DateTimePicker
            {
                Location = new Point(20, y + 20),
                Width = 325,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm",
                Value = DateTime.Now.AddHours(6)
            };
            tp.Controls.Add(dtpSonTuketim);

            y += 55;
            lblDinamik1 = new Label { Text = "Porsiyon Sayısı:", Location = new Point(20, y), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            txtDinamik1 = new TextBox { Location = new Point(20, y + 20), Width = 325, Text = "8" };
            tp.Controls.Add(lblDinamik1);
            tp.Controls.Add(txtDinamik1);

            y += 55;
            chkDinamik2 = new CheckBox { Text = "Sıcak Servis Mi?", Location = new Point(20, y), AutoSize = true, Checked = true };
            tp.Controls.Add(chkDinamik2);

            Button btnEkle = new Button
            {
                Text = "Gıda İlanını Yayınla",
                BackColor = Color.FromArgb(21, 101, 192),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(20, y + 32),
                Size = new Size(325, 38),
                Cursor = Cursors.Hand
            };
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.Click += BtnEkle_Click;
            tp.Controls.Add(btnEkle);

            return tp;
        }

        private TabPage SekmeYoneticiOlustur()
        {
            TabPage tp = new TabPage("Yönetim & Rapor") { BackColor = Color.White, Name = "tpYonetim" };

            tp.Controls.Add(new Label { Text = "Sürdürülebilirlik & İşlem Logları:", Location = new Point(15, 10), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) });
            lstRapor = new ListBox { Location = new Point(15, 32), Size = new Size(345, 130), HorizontalScrollbar = true };
            tp.Controls.Add(lstRapor);

            GroupBox grpKullanici = new GroupBox
            {
                Text = "Yeni Kullanıcı Tanımla",
                Location = new Point(15, 170),
                Size = new Size(345, 235),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            grpKullanici.Controls.Add(new Label { Text = "Ad Soyad:", Location = new Point(12, 24), AutoSize = true, Font = new Font("Segoe UI", 8.5f) });
            txtYeniAdSoyad = new TextBox { Location = new Point(105, 22), Width = 220, Font = new Font("Segoe UI", 8.5f) };

            grpKullanici.Controls.Add(new Label { Text = "Kullanıcı Adı:", Location = new Point(12, 54), AutoSize = true, Font = new Font("Segoe UI", 8.5f) });
            txtYeniKAdi = new TextBox { Location = new Point(105, 52), Width = 220, Font = new Font("Segoe UI", 8.5f) };

            grpKullanici.Controls.Add(new Label { Text = "Şifre (min 4):", Location = new Point(12, 84), AutoSize = true, Font = new Font("Segoe UI", 8.5f) });
            txtYeniSifre = new TextBox { Location = new Point(105, 82), Width = 220, Font = new Font("Segoe UI", 8.5f) };

            grpKullanici.Controls.Add(new Label { Text = "Yetki Rolü:", Location = new Point(12, 114), AutoSize = true, Font = new Font("Segoe UI", 8.5f) });
            cmbYeniYetki = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(105, 112), Width = 220, Font = new Font("Segoe UI", 8.5f) };
            cmbYeniYetki.Items.AddRange(new object[] { "İşletme / Bağışçı", "Vatandaş / Öğrenci" });
            cmbYeniYetki.SelectedIndex = 0;
            cmbYeniYetki.SelectedIndexChanged += (s, e) =>
            {
                bool isletmeMi = cmbYeniYetki.SelectedIndex == 0;
                lblYeniEkBilgi.Visible = isletmeMi;
                txtYeniEkBilgi.Visible = isletmeMi;
            };

            lblYeniEkBilgi = new Label { Text = "İşletme Adı:", Location = new Point(12, 144), AutoSize = true, Font = new Font("Segoe UI", 8.5f) };
            txtYeniEkBilgi = new TextBox { Location = new Point(105, 142), Width = 220, Font = new Font("Segoe UI", 8.5f), Text = "Yeni Bağışçı İşletme" };

            Button btnKullaniciKaydet = new Button
            {
                Text = "Kullanıcıyı Sisteme Ekle",
                BackColor = Color.FromArgb(0, 121, 107),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(12, 180),
                Size = new Size(315, 36),
                Cursor = Cursors.Hand
            };
            btnKullaniciKaydet.FlatAppearance.BorderSize = 0;
            btnKullaniciKaydet.Click += BtnKullaniciKaydet_Click;

            grpKullanici.Controls.AddRange(new Control[] { txtYeniAdSoyad, txtYeniKAdi, txtYeniSifre, cmbYeniYetki, lblYeniEkBilgi, txtYeniEkBilgi, btnKullaniciKaydet });
            tp.Controls.Add(grpKullanici);

            return tp;
        }

        // Yetki seviyesine göre arayüz bileşenlerini kısıtlama
        private void YetkiyeGoreDuzenle()
        {
            if (aktifKullanici.YetkiKodu == "VATANDAS")
            {
                btnSil.Visible = false;
                tabIslemler.TabPages.RemoveByKey("tpUrunEkle");
                tabIslemler.TabPages.RemoveByKey("tpYonetim");
            }
            else if (aktifKullanici.YetkiKodu == "ISLETME")
            {
                tabIslemler.TabPages.RemoveByKey("tpRezerve");
                tabIslemler.TabPages.RemoveByKey("tpYonetim");
            }
            // ADMIN tüm sekmeleri ve silme butonunu görür.
        }

        private void CmbUrunTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbUrunTuru.SelectedIndex == 0) // Pişmiş Yemek
            {
                lblDinamik1.Text = "Porsiyon Sayısı:";
                txtDinamik1.Text = "8";
                chkDinamik2.Text = "Sıcak Servis Mi?";
            }
            else // Paketli / Fırın
            {
                lblDinamik1.Text = "Marka Adı:";
                txtDinamik1.Text = "Yerel Üretici";
                chkDinamik2.Text = "Soğuk Zincir Gerekli Mi?";
            }
        }

        private void VerileriYenile()
        {
            TabloyuDoldur();
            lblKullaniciBilgi.Text = $"{aktifKullanici.AdSoyad}  •  {aktifKullanici.YetkiBilgisiGetir()}";
            lblKpiIlan.Text = $"{VeriDeposu.Urunler.Count} Adet";
            lblKpiKg.Text = $"{VeriDeposu.ToplamKurtarilanKg:F1} kg";
            lblKpiCo2.Text = $"{VeriDeposu.ToplamKarbonTasarrufuKg:F2} kg CO2";

            if (lstRapor != null)
            {
                lstRapor.Items.Clear();
                foreach (string log in VeriDeposu.IslemLoglari)
                {
                    lstRapor.Items.Add(log);
                }
            }
        }

        private void TabloyuDoldur()
        {
            string seciliFiltre = cmbFiltre.SelectedItem?.ToString() ?? "Tümü";
            IEnumerable<GidaUrunu> liste = VeriDeposu.Urunler;

            if (seciliFiltre != "Tümü")
            {
                liste = liste.Where(u => u.KategoriAdi == seciliFiltre);
            }

            dgvUrunler.DataSource = liste.Select(u => new
            {
                u.Id,
                Kategori = u.KategoriAdi,
                Urun = u.UrunAdi,
                Isletme = u.IsletmeAdi,
                StokKg = u.MiktarKg,
                FiyatTL = u.IndirimliFiyat == 0 ? "ÜCRETSİZ" : $"{u.IndirimliFiyat:N2} TL",
                SonTuketim = u.SonTuketimTarihi.ToString("dd.MM HH:mm"),
                CO2Tasarruf = $"{u.KarbonTasarrufuHesapla():F2} kg",
                Detay = u.UrunDetayGetir()
            }).ToList();

            if (dgvUrunler.Columns["Id"] != null)
            {
                dgvUrunler.Columns["Id"].FillWeight = 35;
            }
        }

        private void BtnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                double miktar = double.Parse(txtMiktarKg.Text.Trim().Replace(',', '.'), CultureInfo.InvariantCulture);
                decimal fiyat = decimal.Parse(txtFiyat.Text.Trim().Replace(',', '.'), CultureInfo.InvariantCulture);

                string isletmeAdi = aktifKullanici is IsletmeKullanicisi isl ? isl.IsletmeAdi : "Sistem Koordinatörlüğü";
                GidaUrunu yeniUrun;

                if (cmbUrunTuru.SelectedIndex == 0)
                {
                    yeniUrun = new PismisYemek
                    {
                        PorsiyonSayisi = int.Parse(txtDinamik1.Text.Trim()),
                        SicakServisMi = chkDinamik2.Checked
                    };
                }
                else
                {
                    yeniUrun = new PaketliGida
                    {
                        Marka = txtDinamik1.Text.Trim(),
                        SogukZincirGerekliMi = chkDinamik2.Checked
                    };
                }

                // Kapsüllenmiş özelliklere değer atama (Geçersizse sınıftan Exception fırlatılır)
                yeniUrun.UrunAdi = txtUrunAdi.Text.Trim();
                yeniUrun.IsletmeAdi = isletmeAdi;
                yeniUrun.EkleyenKullaniciAdi = aktifKullanici.KullaniciAdi;
                yeniUrun.MiktarKg = miktar;
                yeniUrun.IndirimliFiyat = fiyat;
                yeniUrun.SonTuketimTarihi = dtpSonTuketim.Value;

                VeriDeposu.UrunEkle(yeniUrun);
                VerileriYenile();

                txtUrunAdi.Clear();
                MessageBox.Show("Gıda ilanı başarıyla yayınlandı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Lütfen miktar, fiyat ve porsiyon alanlarına geçerli sayısal değerler giriniz!", "Format Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                // Sınıf içindeki kapsülleme (throw new Exception) hataları burada yakalanır!
                MessageBox.Show(ex.Message, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRezerve_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen listeden bir gıda ilanı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int seciliId = Convert.ToInt32(dgvUrunler.SelectedRows[0].Cells["Id"].Value);
                double istenenKg = double.Parse(txtRezerveKg.Text.Trim().Replace(',', '.'), CultureInfo.InvariantCulture);

                double kurtarilanCO2 = VeriDeposu.UrunRezerveEt(seciliId, istenenKg, aktifKullanici);
                VerileriYenile();

                MessageBox.Show(
                    $"Tebrikler! {istenenKg:F1} kg gıdayı israftan kurtardınız.\nDoğaya katkınız: {kurtarilanCO2:F2} kg CO2 salınımı engellendi!",
                    "SKA Katkısı Sağlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Lütfen geçerli bir kilogram değeri giriniz (Örn: 1.5 veya 1,5).", "Format Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "İşlem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Silmek için listeden bir ilan seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int seciliId = Convert.ToInt32(dgvUrunler.SelectedRows[0].Cells["Id"].Value);
                VeriDeposu.UrunSil(seciliId, aktifKullanici);
                VerileriYenile();
                MessageBox.Show("İlan sistemden silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Yetki / İşlem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnKullaniciKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                Kullanici yeniKullanici;
                if (cmbYeniYetki.SelectedIndex == 0)
                {
                    yeniKullanici = new IsletmeKullanicisi
                    {
                        IsletmeAdi = txtYeniEkBilgi.Text.Trim(),
                        Adres = "Muğla"
                    };
                }
                else
                {
                    yeniKullanici = new VatandasKullanicisi
                    {
                        KazandigiKarbonPuan = 0
                    };
                }

                yeniKullanici.AdSoyad = txtYeniAdSoyad.Text.Trim();
                yeniKullanici.KullaniciAdi = txtYeniKAdi.Text.Trim();
                yeniKullanici.Sifre = txtYeniSifre.Text.Trim(); // < 4 karakter ise Exception fırlatır

                VeriDeposu.KullaniciEkle(yeniKullanici);
                VerileriYenile();

                txtYeniAdSoyad.Clear();
                txtYeniKAdi.Clear();
                txtYeniSifre.Clear();
                MessageBox.Show("Yeni kullanıcı sisteme eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCikis_Click(object sender, EventArgs e)
        {
            // Polymorphism: Hangi kullanıcı türü aktifse onun CikisYap() metodu çalışır!
            string cikisMesaji = aktifKullanici.CikisYap();
            MessageBox.Show(cikisMesaji, "Güvenli Çıkış", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
