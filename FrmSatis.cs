using EczaneOtomasyonu.Business.Concrete;
using EczaneOtomasyonu.DataAccess.EntityFramework;
using EczaneOtomasyonu.DataAccess.Repositories;
using EczaneOtomasyonu.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace EczaneOtomasyonu.DesktopUI
{
    public partial class FrmSatis : Form
    {
        public FrmSatis()
        {
            InitializeComponent();
        }

        IlacManager _ilacManager = new IlacManager(new EfIlaclarDal());
        decimal _genelToplam = 0;
        int _seciliHastaId = 0;
        private void FrmSatis_Load(object sender, EventArgs e)
        {
            UrunleriListele();

            // Sol tarafın (Sepet) sütun ayarlarını yap
            SepetGridAyarlari();

            // Varsayılan olarak "Nakit" seçili olsun
            rbNakit.Checked = true;

            // İmleç barkodda başlasın
            txtBarkod.Focus();
        }
        private void btnHastaSec_Click(object sender, EventArgs e)
        {
            FrmHastalar frm = new FrmHastalar();

            // Formu "Diyalog" olarak aç (Cevap bekliyoruz)
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Hasta formundan gelen verileri al
                _seciliHastaId = frm.SecilenHastaId;
                lblMusteriAd.Text = frm.SecilenHastaAdi; // Ekrana yaz
            }
        }
        private void btnMusteriSifirla_Click(object sender, EventArgs e)
        {
            _seciliHastaId = 0;
            lblMusteriAd.Text = "Misafir Müşteri";
        }
        private void UrunleriListele()
        {
            // 1. Veriyi Bağla
            gridUrunler.DataSource = _ilacManager.TGetList();

            // 2. ÖNCE HER ŞEYİ GİZLE (Temizlik)
            // Döngüyle tüm sütunları gezip kapatıyoruz. Adı ne olursa olsun affetmez.
            foreach (DataGridViewColumn kol in gridUrunler.Columns)
            {
                kol.Visible = false;
            }

            // 3. SADECE GÖRMEK İSTEDİKLERİMİZİ AÇ (Beyaz Liste)

            // Barkod
            if (gridUrunler.Columns["Barkod"] != null)
            {
                gridUrunler.Columns["Barkod"].Visible = true;
                gridUrunler.Columns["Barkod"].DisplayIndex = 0; // En başa al
                gridUrunler.Columns["Barkod"].Width = 100;
            }

            // İlaç Adı
            if (gridUrunler.Columns["IlacAdi"] != null)
            {
                gridUrunler.Columns["IlacAdi"].Visible = true;
                gridUrunler.Columns["IlacAdi"].HeaderText = "İlaç Adı";
                gridUrunler.Columns["IlacAdi"].DisplayIndex = 1;
                gridUrunler.Columns["IlacAdi"].Width = 200;
            }

            // Satış Fiyatı
            if (gridUrunler.Columns["SatisFiyati"] != null)
            {
                gridUrunler.Columns["SatisFiyati"].Visible = true;
                gridUrunler.Columns["SatisFiyati"].HeaderText = "Fiyat";
                gridUrunler.Columns["SatisFiyati"].DefaultCellStyle.Format = "C2"; // TL Simgesi
                gridUrunler.Columns["SatisFiyati"].DisplayIndex = 2;
                gridUrunler.Columns["SatisFiyati"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            // Stok Durumu (Opsiyonel: Varsa gösterelim, eczacı görsün)
            // Eğer stok tablosu joinli değilse burası boş gelebilir, şimdilik kapalı kalsın.

            gridUrunler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void SepetGridAyarlari()
        {
            gridSepet.Columns.Clear();
            gridSepet.Columns.Add("Id", "ID");
            gridSepet.Columns.Add("Barkod", "Barkod");
            gridSepet.Columns.Add("IlacAdi", "İlaç Adı");
            gridSepet.Columns.Add("Adet", "Adet");
            gridSepet.Columns.Add("Fiyat", "Fiyat");
            gridSepet.Columns.Add("Toplam", "Tutar");

            gridSepet.Columns["Id"].Visible = false;
            gridSepet.Columns["IlacAdi"].Width = 200;
            gridSepet.Columns["Fiyat"].DefaultCellStyle.Format = "C2";
            gridSepet.Columns["Toplam"].DefaultCellStyle.Format = "C2";

            gridSepet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void Sifirla()
        {
            gridSepet.Rows.Clear();
            _genelToplam = 0;
            lblGenelToplam.Text = "0,00 ₺";
            txtBarkod.Focus();
            rbNakit.Checked = true;
        }
        private void btnIptal_Click(object sender, EventArgs e)
        {
            DialogResult cevap = MessageBox.Show("Sepet boşaltılacak. Emin misiniz?", "İptal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap == DialogResult.Yes)
            {
                Sifirla();
            }
        }
        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            string aranan = txtArama.Text.ToLower();
            var tumIlaclar = _ilacManager.TGetList();

            // İlaç adında aranan kelime geçiyor mu?
            var filtrelenmis = tumIlaclar.Where(x => x.IlacAdi.ToLower().Contains(aranan)).ToList();

            gridUrunler.DataSource = filtrelenmis;
        }
        private void txtBarkod_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BarkodlaEkle();
            }
        }
        private void BarkodlaEkle()
        {
            string barkod = txtBarkod.Text.Trim();
            if (string.IsNullOrEmpty(barkod)) return;

            // Veritabanında barkodu ara
            var ilac = _ilacManager.BarkodaGoreGetir(barkod);

            if (ilac != null)
            {
                SepeteEkle(ilac);
                txtBarkod.Clear(); // Kutuyu temizle
                txtBarkod.Focus(); // Seri okuma için odaklan
            }
            else
            {
                MessageBox.Show("İlaç Bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBarkod.SelectAll();
            }
        }
        private void gridUrunler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (gridUrunler.CurrentRow == null) return;

            // Seçili satırdaki ilacın ID'sini al
            int id = Convert.ToInt32(gridUrunler.CurrentRow.Cells["IlacId"].Value);
            var ilac = _ilacManager.TGetById(id);

            SepeteEkle(ilac);
        }
        private void SepeteEkle(Ilaclar ilac)
        {
            try
            {
                // 1. Güvenlik Kontrolü: İlaç boş gelirse dur
                if (ilac == null)
                {
                    MessageBox.Show("Hata: Eklenecek ilaç verisi boş (Null) geldi.");
                    return;
                }

                bool varMi = false;

                // 2. Sepette Var mı Kontrolü (Hata çıkabilecek yer burası)
                foreach (DataGridViewRow row in gridSepet.Rows)
                {
                    // Eğer satır yeniyse ve boşsa atla
                    if (row.Cells["Id"].Value == null) continue;

                    // ID Kontrolü (ToString hatasını önlemek için null check yapıyoruz)
                    string rowId = row.Cells["Id"].Value.ToString();

                    if (rowId == ilac.IlacId.ToString())
                    {
                        // Varsa Adeti Artır
                        int adet = Convert.ToInt32(row.Cells["Adet"].Value);
                        adet++;

                        row.Cells["Adet"].Value = adet;

                        // Fiyat Hesapla
                        decimal birimFiyat = Convert.ToDecimal(row.Cells["Fiyat"].Value);
                        row.Cells["Toplam"].Value = adet * birimFiyat;

                        varMi = true;
                        break;
                    }
                }

                // 3. Yoksa Yeni Ekle
                if (!varMi)
                {
                    // Buradaki sıra SepetGridAyarlari'ndaki sırayla AYNI OLMALI!
                    gridSepet.Rows.Add(
                        ilac.IlacId,      // Id
                        ilac.Barkod,      // Barkod
                        ilac.IlacAdi,     // IlacAdi
                        1,                // Adet
                        ilac.SatisFiyati, // Fiyat
                        ilac.SatisFiyati  // Toplam
                    );
                }

                // 4. Toplamı Güncelle
                Hesapla();
            }
            catch (Exception ex)
            {
                // İŞTE HATAYI SÖYLEYECEK OLAN KISIM
                MessageBox.Show("Hata Oluştu!\nSebep: " + ex.Message + "\nNerede: SepeteEkle");
            }
        }
        private void Hesapla()
        {
            _genelToplam = 0;
            foreach (DataGridViewRow row in gridSepet.Rows)
            {
                _genelToplam += Convert.ToDecimal(row.Cells["Toplam"].Value);
            }
            lblGenelToplam.Text = _genelToplam.ToString("C2"); // TL simgesiyle yaz
        }
        private void btnSatisYap_Click(object sender, EventArgs e)
        {
            if (gridSepet.Rows.Count == 0)
            {
                MessageBox.Show("Sepet boş!");
                return;
            }

            // A. Ödeme Yöntemini Belirle
            string odemeTuru = "Nakit";
            if (rbKrediKarti.Checked) odemeTuru = "Kredi Kartı";

            // B. Yöneticileri Hazırla
            var satisManager = new SatisManager(new EczaneOtomasyonu.DataAccess.Repositories.GenericRepository<Satislar>());
            var detayManager = new SatisDetayManager(new EczaneOtomasyonu.DataAccess.Repositories.GenericRepository<SatisDetaylari>());

            // C. Satış Fişini (Header) Oluştur
            Satislar yeniSatis = new Satislar();

            // --- DÜZELTME BURADA ---
            // Veritabanında kolon adı 'satis_tarihi' olduğu için C#'ta 'SatisTarihi' olur.
            yeniSatis.SatisTarihi = DateTime.Now.ToUniversalTime(); // PostgreSQL bazen saat dilimi hatası verir, UniversalTime en garantisidir.

            yeniSatis.ToplamTutar = _genelToplam;
            yeniSatis.OdemeYontemi = odemeTuru;

            satisManager.TAdd(yeniSatis); // DB'ye git, ID al gel

            // D. Sepetteki Ürünleri (Details) Kaydet
            foreach (DataGridViewRow row in gridSepet.Rows)
            {
                // Satırın dolu olduğundan emin olalım
                if (row.Cells["Id"].Value != null)
                {
                    SatisDetaylari detay = new SatisDetaylari();
                    detay.SatisId = yeniSatis.SatisId;

                    // --- DÜZELTME KONTROLÜ ---
                    // Grid'deki "Id" kolonundan alıp veritabanındaki 'ilac_id' (C#: IlacId) alanına atıyoruz.
                    detay.IlacId = Convert.ToInt32(row.Cells["Id"].Value);

                    detay.Adet = Convert.ToInt32(row.Cells["Adet"].Value);
                    detay.BirimFiyat = Convert.ToDecimal(row.Cells["Fiyat"].Value);
                    detay.ToplamFiyat = Convert.ToDecimal(row.Cells["Toplam"].Value);

                    detayManager.TAdd(detay);

                    satisManager.StoktanDus(detay.IlacId, detay.Adet);
                }
            }
            FisiYazdir();
            
            satisManager.PuanEkle(_seciliHastaId, _genelToplam);
            yeniSatis.HastaId = _seciliHastaId > 0 ? _seciliHastaId : (int?)null;
            satisManager.TUpdate(yeniSatis); // Güncelle

            MessageBox.Show($"Satış Başarılı!\n{(_seciliHastaId > 0 ? "Puan Yüklendi." : "")}");

            // ... (Temizlik kodlarında _seciliHastaId = 0 yapmayı unutma) ...
            _seciliHastaId = 0;
            lblMusteriAd.Text = "Misafir Müşteri";
            MessageBox.Show($"Satış Başarılı Fiş yazdırılıyor...!\nTutar: {_genelToplam:C2}\nÖdeme: {odemeTuru}");
          

            // 👇 İŞTE BURAYA EKLİYORUZ 👇
            
            // Temizlik
            Sifirla();
        }

        private void lblGenelToplam_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
        // --- FİŞ YAZDIRMA MOTORU ---
        private void FisiYazdir()
        {
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += new PrintPageEventHandler(FisTasarimi); // Çizim koduna bağla

            PrintPreviewDialog onizleme = new PrintPreviewDialog();
            onizleme.Document = pd;

            // Pencere Ayarları
            ((Form)onizleme).WindowState = FormWindowState.Normal;
            ((Form)onizleme).StartPosition = FormStartPosition.CenterScreen;
            onizleme.Width = 400;
            onizleme.Height = 600;

            // Kağıt Boyutu (Fiş Rulosu)
            pd.DefaultPageSettings.PaperSize = new PaperSize("Fis", 280, 500);

            onizleme.ShowDialog();
        }

        // --- 6. FİŞ TASARIMI (Çizim) ---
        private void FisTasarimi(object sender, PrintPageEventArgs e)
        {
            // Firma Bilgilerini Çek
            AyarManager ayarManager = new AyarManager(new GenericRepository<SistemAyarlari>());
            var ayar = ayarManager.Getir();
            string firma = ayar != null ? ayar.FirmaAdi : "ECZANE";
            string tel = ayar != null ? ayar.Telefon : "Tel: -";

            Font baslikFont = new Font("Arial", 11, FontStyle.Bold);
            Font normalFont = new Font("Arial", 8);
            int y = 10;
            int x = 10;

            StringFormat orta = new StringFormat() { Alignment = StringAlignment.Center };

            // Başlık
            e.Graphics.DrawString(firma, baslikFont, Brushes.Black, 140, y, orta); y += 20;
            e.Graphics.DrawString(tel, normalFont, Brushes.Black, 140, y, orta); y += 20;
            e.Graphics.DrawString("-----------------------------------------", normalFont, Brushes.Black, x, y); y += 15;

            // Ürünler
            e.Graphics.DrawString("ÜRÜN ADI             ADT   TUTAR", new Font("Arial", 8, FontStyle.Bold), Brushes.Black, x, y); y += 15;

            foreach (DataGridViewRow row in gridSepet.Rows)
            {
                if (row.Cells["IlacAdi"].Value != null)
                {
                    string ad = row.Cells["IlacAdi"].Value.ToString();
                    if (ad.Length > 15) ad = ad.Substring(0, 15) + ".";

                    string adet = row.Cells["Adet"].Value.ToString();
                    string tutar = Convert.ToDecimal(row.Cells["Toplam"].Value).ToString("N2");

                    e.Graphics.DrawString(ad, normalFont, Brushes.Black, x, y);
                    e.Graphics.DrawString(adet, normalFont, Brushes.Black, x + 130, y);
                    e.Graphics.DrawString(tutar, normalFont, Brushes.Black, x + 180, y);
                    y += 15;
                }
            }

            e.Graphics.DrawString("-----------------------------------------", normalFont, Brushes.Black, x, y); y += 15;

            // Toplam
            e.Graphics.DrawString($"TOPLAM: {_genelToplam:C2}", baslikFont, Brushes.Black, x + 50, y); y += 30;
            e.Graphics.DrawString("SAĞLIKLI GÜNLER DİLERİZ", new Font("Arial", 7, FontStyle.Italic), Brushes.Black, 140, y, orta);
        }
    }
}
