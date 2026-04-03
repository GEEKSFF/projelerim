using System;
using System.Data;
using System.Drawing; // Renklendirme için şart
using System.Linq;
using System.Windows.Forms;
using EczaneOtomasyonu.Business.Concrete;
using EczaneOtomasyonu.DataAccess.EntityFramework;
using EczaneOtomasyonu.DataAccess.Repositories;
using EczaneOtomasyonu.Entities.Concrete;

namespace EczaneOtomasyonu.DesktopUI
{
    public partial class FrmIlaclar : Form
    {
        // --- YÖNETİCİLER (MANAGERS) ---
        IlacManager _ilacManager = new IlacManager(new EfIlaclarDal());
        GenericManager<Kategoriler> _kategoriManager = new GenericManager<Kategoriler>(new GenericRepository<Kategoriler>());
        GenericManager<StokPartileri> _stokManager = new GenericManager<StokPartileri>(new GenericRepository<StokPartileri>());

        public FrmIlaclar()
        {
            InitializeComponent();
        }

        public int IlacId = 0;

        // 1. SAYFA YÜKLENİNCE
        private void FrmIlaclar_Load(object sender, EventArgs e)
        {
            KategorileriDoldur();
            Listele();
        }

        // --- KATEGORİLERİ COMBOBOX'A DOLDUR ---
        private void KategorileriDoldur()
        {
            try
            {
                var liste = _kategoriManager.TGetList();
                if (liste == null || liste.Count == 0) return;

                // DİKKAT: Önce bu ayarları yap, DataSource'u EN SON ver!
                // Böylece veri geldiğinde ayarlar hazır olur.
                cmbKategori.DisplayMember = "KategoriAdi";
                cmbKategori.ValueMember = "KategoriId";

                cmbKategori.DataSource = liste; // Veriyi şimdi bas

                cmbKategori.SelectedIndex = -1; // Seçimi kaldır (Tümü gelsin)
            }
            catch (Exception ex)
            {
                // Hata varsa sessizce logla veya geç
            }
        }


        // --- ANA LİSTELEME VE FİLTRELEME MOTORU ---
        private void Listele()
        {
            // 1. Tüm verileri çek (Belleğe al)
            var ilaclar = _ilacManager.TGetList();
            var stoklar = _stokManager.TGetList();
            var kategoriler = _kategoriManager.TGetList();

            // 2. LINQ İle Tabloları Birleştir (Join) ve Stok Hesapla
            var liste = from i in ilaclar
                        join k in kategoriler on i.KategoriId equals k.KategoriId
                        // Stok tablosundan bu ilaca ait olanları bul ve topla
                        let toplamStok = stoklar.Where(s => s.IlacId == i.IlacId).Sum(s => s.KalanAdet)
                        select new
                        {
                            Id = i.IlacId,
                            Barkod = i.Barkod,
                            IlacAdi = i.IlacAdi,
                            Kategori = k.KategoriAdi,
                            KategoriId = k.KategoriId,
                            Fiyat = i.SatisFiyati,
                            Stok = toplamStok,
                            Durum = toplamStok < 20 ? "KRİTİK" : "Normal" // 20'den azsa Kritik yaz
                        };

            // 3. FİLTRELEME (Arama Kutusu)
            string aranan = txtAra.Text.ToLower();
            if (!string.IsNullOrEmpty(aranan))
            {
                liste = liste.Where(x => x.IlacAdi.ToLower().Contains(aranan) || x.Barkod.Contains(aranan));
            }

            // 4. FİLTRELEME (Kategori Seçimi)
            if (cmbKategori.SelectedIndex != -1 && cmbKategori.SelectedValue != null)
            {
                // TryParse: "Çevirmeyi dene, başarırsa out ile ver, başaramazsa hata verme" demektir.
                if (int.TryParse(cmbKategori.SelectedValue.ToString(), out int secilenKatId))
                {
                    // Eğer sayıysa filtrele
                    liste = liste.Where(x => x.KategoriId == secilenKatId);
                }
            }

            // 5. FİLTRELEME (Sadece Kritik Stoklar)
            if (chkKritik.Checked)
            {
                liste = liste.Where(x => x.Stok < 20); // 20'nin altındakiler
            }

            // 6. TABLOYA BAS
            gridIlaclar.DataSource = liste.ToList();
            GridMakyaj();
            OzetBilgiGuncelle(liste.Count(), liste.Sum(x => x.Stok * x.Fiyat));
        }

        // --- GÖRSELLİK AYARLARI ---
        void GridMakyaj()
        {
            gridIlaclar.Columns["Id"].Visible = false;
            gridIlaclar.Columns["KategoriId"].Visible = false;

            gridIlaclar.Columns["IlacAdi"].Width = 200;
            gridIlaclar.Columns["Fiyat"].DefaultCellStyle.Format = "C2"; // Para birimi

            gridIlaclar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // --- ALT BİLGİ PANELİ ---
        void OzetBilgiGuncelle(int kayitSayisi, decimal toplamDeger)
        {
            lblToplamKayit.Text = $"Toplam Kayıt: {kayitSayisi} İlaç";
            lblStokDegeri.Text = $"Toplam Stok Değeri: {toplamDeger:C2}";
        }

        // --- RENKLENDİRME (Kritik Stok Kırmızı Olsun) ---
        private void gridIlaclar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Stok kolonunu kontrol et (Kolon sırası değişebilir, isme göre bulalım)
            if (gridIlaclar.Columns[e.ColumnIndex].Name == "Durum" && e.Value != null)
            {
                if (e.Value.ToString() == "KRİTİK")
                {
                    gridIlaclar.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.MistyRose; // Açık Kırmızı
                    gridIlaclar.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Red;
                }
            }
        }

        // --- FİLTRELER TETİKLENDİĞİNDE ---
        private void txtAra_TextChanged(object sender, EventArgs e) { Listele(); }
        private void cmbKategori_SelectedIndexChanged(object sender, EventArgs e) { Listele(); }
        private void chkKritik_CheckedChanged(object sender, EventArgs e) { Listele(); }

        // --- BUTON İŞLEMLERİ ---

        // 1. YENİ İLAÇ KARTI
        private void btnYeni_Click(object sender, EventArgs e)
        {
            FrmIlacEditor editor = new FrmIlacEditor();
            editor.ShowDialog(); // Ekleme formunu aç
            Listele(); // Kapanınca listeyi yenile
        }

        // 2. DÜZENLE
        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (gridIlaclar.CurrentRow == null) return;
            int id = Convert.ToInt32(gridIlaclar.CurrentRow.Cells["Id"].Value);

            FrmIlacEditor editor = new FrmIlacEditor();
            int secilenKatId = 0;

            if (cmbKategori.SelectedValue != null)
            {
                // Varsa güvenle sayıya çevir
                secilenKatId = Convert.ToInt32(cmbKategori.SelectedValue);
            } // ID'yi gönder
            editor.ShowDialog();
            Listele();
        }

        // 3. SİL
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (gridIlaclar.CurrentRow == null) return;

            if (MessageBox.Show("Bu ilacı ve tüm stok geçmişini silmek istiyor musunuz?", "Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(gridIlaclar.CurrentRow.Cells["Id"].Value);
                var silinecek = _ilacManager.TGetById(id);
                _ilacManager.TDelete(silinecek);
                Listele();
            }
        }

        // 4. HIZLI STOK EKLEME (Pratik Yöntem)
        private void btnStokEkle_Click(object sender, EventArgs e)
        {
            if (gridIlaclar.CurrentRow == null)
            {
                MessageBox.Show("Lütfen stok eklemek istediğiniz ilacı seçin.");
                return;
            }

            int ilacId = Convert.ToInt32(gridIlaclar.CurrentRow.Cells["Id"].Value);
            string ilacAdi = gridIlaclar.CurrentRow.Cells["IlacAdi"].Value.ToString();

            // Basit bir InputBox yapısı (C#'ta hazır yok, Microsoft.VisualBasic referansı eklemek yerine form yapabiliriz ama şimdilik manuel input alalım)
            // Veya Hızlıca yeni bir stok partisi oluşturalım:

            DialogResult cevap = MessageBox.Show($"{ilacAdi} için depodan 50 adet yeni giriş yapılsın mı?", "Hızlı Stok Girişi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                StokPartileri yeniParti = new StokPartileri();
                yeniParti.IlacId = ilacId;
                yeniParti.TedarikciId = 1; // Varsayılan tedarikçi
                yeniParti.RafId = 1;       // Varsayılan raf
                yeniParti.BaslangicAdedi = 50;
                yeniParti.KalanAdet = 50;
                yeniParti.PartiNo = "HIZLI-" + DateTime.Now.ToString("HHmm");
                yeniParti.SonKullanmaTarihi = DateOnly.FromDateTime(DateTime.Now.AddYears(2)); // 2 yıl SKT
                // Not: DateOnly hatası alırsan DateTime.Now.AddYears(2) kullan.

                _stokManager.TAdd(yeniParti);

                MessageBox.Show("Stok Eklendi! +50");
                Listele();
            }
        }
    }
}