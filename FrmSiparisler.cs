using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using EczaneOtomasyonu.Business.Concrete;
using EczaneOtomasyonu.DataAccess.EntityFramework;
using EczaneOtomasyonu.DataAccess.Repositories;
using EczaneOtomasyonu.Entities.Concrete;

namespace EczaneOtomasyonu.DesktopUI
{
    public partial class FrmSiparisler : Form
    {
        // Yöneticiler
        GenericManager<Tedarikciler> _tedarikciManager = new GenericManager<Tedarikciler>(new GenericRepository<Tedarikciler>());
        IlacManager _ilacManager = new IlacManager(new EfIlaclarDal());
        SiparisManager _siparisManager = new SiparisManager(new GenericRepository<Siparisler>());
        SiparisDetayManager _detayManager = new SiparisDetayManager(new GenericRepository<SiparisDetaylari>());

        public FrmSiparisler()
        {
            InitializeComponent();
        }

        private void FrmSiparisler_Load(object sender, EventArgs e)
        {
            GridAyarlari();
            TedarikcileriDoldur();
            OtomatikTamamlamayiAcar(); // <--- YENİ ÖZELLİK
        }

        // --- 1. OTOMATİK TAMAMLAMA (Google Gibi) ---
        void OtomatikTamamlamayiAcar()
        {
            // Tüm ilaç isimlerini çekiyoruz
            var ilaclar = _ilacManager.TGetList();

            AutoCompleteStringCollection collection = new AutoCompleteStringCollection();
            foreach (var ilac in ilaclar)
            {
                collection.Add(ilac.IlacAdi); // İsimleri hafızaya at
                collection.Add(ilac.Barkod);  // Barkodları da at
            }

            // TextBox Ayarları
            txtIlacAra.AutoCompleteMode = AutoCompleteMode.SuggestAppend; // Hem öner hem tamamla
            txtIlacAra.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtIlacAra.AutoCompleteCustomSource = collection;
        }

        void TedarikcileriDoldur()
        {
            var depolar = _tedarikciManager.TGetList();
            cmbTedarikci.DataSource = depolar;
            cmbTedarikci.DisplayMember = "FirmaAdi";
            cmbTedarikci.ValueMember = "TedarikciId";
        }

        // --- 2. TABLO SÜTUNLARINI GARANTİLE (Hata Buradaydı) ---
        void GridAyarlari()
        {
            gridSiparisListesi.Columns.Clear();

            // Sıraya Dikkat: 0-ID, 1-Barkod, 2-Ad, 3-Adet, 4-Durum
            gridSiparisListesi.Columns.Add("Id", "ID");
            gridSiparisListesi.Columns.Add("Barkod", "Barkod");
            gridSiparisListesi.Columns.Add("IlacAdi", "İlaç Adı");
            gridSiparisListesi.Columns.Add("Adet", "İstenen Adet");
            gridSiparisListesi.Columns.Add("Durum", "Durum");

            gridSiparisListesi.Columns["Id"].Visible = false; // ID gizli
            gridSiparisListesi.Columns["IlacAdi"].Width = 200;
            gridSiparisListesi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // --- 3. EKLEME İŞLEMİ (Düzeltildi) ---
        private void btnEkle_Click(object sender, EventArgs e)
        {
            string aranan = txtIlacAra.Text.Trim();
            if (string.IsNullOrEmpty(aranan)) return;

            // İlacı İsme veya Barkoda göre tam eşleşmeyle bul (Autocomplete kullandığımız için)
            var ilac = _ilacManager.TGetList()
                        .FirstOrDefault(x => x.IlacAdi.Equals(aranan, StringComparison.OrdinalIgnoreCase) || x.Barkod == aranan);

            if (ilac != null)
            {
                // Listeye Ekle (Sütun sırasına göre!)
                gridSiparisListesi.Rows.Add(
                    ilac.IlacId,      // 0. ID
                    ilac.Barkod,      // 1. Barkod (Burası eksikti, o yüzden kayıyordu)
                    ilac.IlacAdi,     // 2. İsim
                    numAdet.Value,    // 3. Adet
                    "Listeye Eklendi" // 4. Durum
                );

                txtIlacAra.Clear();
                txtIlacAra.Focus();
            }
            else
            {
                MessageBox.Show("İlaç bulunamadı! Listeden seçtiğinize emin olun.");
            }
        }

        // --- 4. KAYDETME ---
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (gridSiparisListesi.Rows.Count == 0) return;
            if (cmbTedarikci.SelectedValue == null) return;

            try
            {
                Siparisler yeniSiparis = new Siparisler();
                yeniSiparis.TedarikciId = Convert.ToInt32(cmbTedarikci.SelectedValue);
                yeniSiparis.SiparisTarihi = DateTime.Now;
                yeniSiparis.Durum = "Bekliyor";
                yeniSiparis.ToplamTutar = 0;

                _siparisManager.TAdd(yeniSiparis);

                foreach (DataGridViewRow row in gridSiparisListesi.Rows)
                {
                    if (row.Cells["Id"].Value != null)
                    {
                        SiparisDetaylari detay = new SiparisDetaylari();
                        detay.SiparisId = yeniSiparis.SiparisId;
                        detay.IlacId = Convert.ToInt32(row.Cells["Id"].Value);
                        detay.IstenenAdet = Convert.ToInt32(row.Cells["Adet"].Value);

                        _detayManager.TAdd(detay);
                    }
                }

                MessageBox.Show("Sipariş depoya iletildi! 🚛");
                gridSiparisListesi.Rows.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
        // --- BEKLEYEN SİPARİŞLERİ LİSTELE ---
        void BekleyenleriListele()
        {
            // Sadece "Bekliyor" durumundaki siparişleri getir
            var bekleyenler = _siparisManager.TGetList()
                                .Where(x => x.Durum == "Bekliyor")
                                .Select(x => new
                                {
                                    Id = x.SiparisId,
                                    Tarih = x.SiparisTarihi,
                                    Durum = x.Durum,
                                    Tedarikci = x.TedarikciId // İleride ismini getirebiliriz
                                }).ToList();

            gridBekleyenler.DataSource = bekleyenler;
            gridBekleyenler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // --- TESLİM AL BUTONU ---
        private void btnTeslimAl_Click(object sender, EventArgs e)
        {
            if (gridBekleyenler.CurrentRow == null) return;

            int siparisId = Convert.ToInt32(gridBekleyenler.CurrentRow.Cells["Id"].Value);

            DialogResult cevap = MessageBox.Show("Bu malların geldiğini onaylıyor musunuz?\nStoklara eklenecek.", "Mal Kabul", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                // Manager'daki o yazdığımız kodu çağır
                _siparisManager.SiparisiTeslimAl(siparisId);

                MessageBox.Show("Mallar stoklara işlendi! Satışa hazır. ✅");
                BekleyenleriListele(); // Listeyi yenile
            }
        }

        // --- TAB DEĞİŞİNCE LİSTEYİ YENİLE ---
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Eğer 2. sekmeye (index 1) geçildiyse listeyi getir
            if (tabControl1.SelectedIndex == 1)
            {
                BekleyenleriListele();
            }
        }
    }
}