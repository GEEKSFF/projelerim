using EczaneOtomasyonu.Business.Concrete;
using EczaneOtomasyonu.DataAccess.EntityFramework;
using EczaneOtomasyonu.DataAccess.Repositories;
using EczaneOtomasyonu.Entities.Concrete;
using System;
using System.Windows.Forms;

namespace EczaneOtomasyonu.DesktopUI
{
    public partial class FrmHastalar : Form
    {
        // Manager'ı çağır
        HastaManager _manager = new HastaManager(new GenericRepository<Hastalar>()); // EfHastalarDal yoksa GenericRepository<Hastalar> kullan

        int _secilenId = 0; // Güncelleme mi Ekleme mi olduğunu anlamak için
        public int SecilenHastaId = 0; // Seçilen hastanın kimliğini burada tutacağız
        public string SecilenHastaAdi = ""; // Adını da tutalım ki ekranda gösterelim
        public FrmHastalar()
        {
            InitializeComponent();
        }

        // 1. SAYFA YÜKLENİNCE
        private void FrmHastalar_Load(object sender, EventArgs e)
        {
            Listele();
        }

        // --- LİSTELEME METODU ---
        void Listele()
        {
            // 1. Verileri Çek
            var liste = _manager.TGetList();
            gridHastalar.DataSource = liste;

            // 2. GİZLENECEK KOLONLAR (Bunlar tabloyu bozuyor)
            // DataGridView'de kolon adı veritabanındaki gibi değil, Class'taki gibi olur (Büyük Harf)
            if (gridHastalar.Columns["HastaId"] != null) gridHastalar.Columns["HastaId"].Visible = false;
            if (gridHastalar.Columns["Satislar"] != null) gridHastalar.Columns["Satislar"].Visible = false;
            if (gridHastalar.Columns["PuanHareketleris"] != null) gridHastalar.Columns["PuanHareketleris"].Visible = false;
            if (gridHastalar.Columns["SmsLoglaris"] != null) gridHastalar.Columns["SmsLoglaris"].Visible = false;
            if (gridHastalar.Columns["OlusturulmaTarihi"] != null) gridHastalar.Columns["OlusturulmaTarihi"].Visible = false;

            // 3. GÜZELLİK AYARLARI
            if (gridHastalar.Columns["TcKimlikNo"] != null) gridHastalar.Columns["TcKimlikNo"].HeaderText = "TC Kimlik";
            if (gridHastalar.Columns["Ad"] != null) gridHastalar.Columns["Ad"].HeaderText = "Ad";
            if (gridHastalar.Columns["Soyad"] != null) gridHastalar.Columns["Soyad"].HeaderText = "Soyad";
            if (gridHastalar.Columns["Telefon"] != null) gridHastalar.Columns["Telefon"].HeaderText = "Telefon";
            if (gridHastalar.Columns["PuanBakiyesi"] != null) gridHastalar.Columns["PuanBakiyesi"].HeaderText = "Puan";

            // Sığmayan uzun metinleri (Adres gibi) sona atalım
            if (gridHastalar.Columns["Adres"] != null)
            {
                gridHastalar.Columns["Adres"].Visible = false; // Adresi listede gösterme, sağda detayda görsün.
            }

            // Tabloyu Sıkıştır
            gridHastalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void gridHastalar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (gridHastalar.CurrentRow == null) return;

            // Seçilen satırdaki bilgileri al
            SecilenHastaId = Convert.ToInt32(gridHastalar.CurrentRow.Cells["HastaId"].Value);
            SecilenHastaAdi = gridHastalar.CurrentRow.Cells["Ad"].Value.ToString() + " " +
                              gridHastalar.CurrentRow.Cells["Soyad"].Value.ToString();

            // Formu kapat (Böylece FrmSatis kaldığı yerden devam eder)
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // 2. KAYDET BUTONU (Hem Ekleme Hem Güncelleme)
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTC.Text) || string.IsNullOrEmpty(txtAd.Text))
            {
                MessageBox.Show("TC ve Ad boş geçilemez!");
                return;
            }

            Hastalar hasta = new Hastalar();

            // Eğer güncelleme ise ID'yi verelim
            if (_secilenId > 0) hasta.HastaId = _secilenId;

            hasta.TcKimlikNo = txtTC.Text;
            hasta.Ad = txtAd.Text;
            hasta.Soyad = txtSoyad.Text;
            hasta.Telefon = txtTelefon.Text;
            hasta.SgkTuru = cmbSGK.Text;
            hasta.Adres = txtAdres.Text;
            hasta.PuanBakiyesi = 0; // Yeni hasta

            if (_secilenId == 0)
            {
                _manager.TAdd(hasta); // Yeni Ekle
                MessageBox.Show("Hasta Kaydedildi!");
            }
            else
            {
                _manager.TUpdate(hasta); // Güncelle
                MessageBox.Show("Hasta Bilgileri Güncellendi!");
            }

            Temizle();
            Listele();
        }

        // 3. LİSTEDEN SEÇİNCE KUTULARA DOLDUR
        private void gridHastalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (gridHastalar.CurrentRow == null) return;

            _secilenId = Convert.ToInt32(gridHastalar.CurrentRow.Cells["HastaId"].Value);

            txtTC.Text = gridHastalar.CurrentRow.Cells["TcKimlikNo"].Value.ToString();
            txtAd.Text = gridHastalar.CurrentRow.Cells["Ad"].Value.ToString();
            txtSoyad.Text = gridHastalar.CurrentRow.Cells["Soyad"].Value.ToString();
            txtTelefon.Text = gridHastalar.CurrentRow.Cells["Telefon"].Value != null ? gridHastalar.CurrentRow.Cells["Telefon"].Value.ToString() : "";
            cmbSGK.Text = gridHastalar.CurrentRow.Cells["SgkTuru"].Value != null ? gridHastalar.CurrentRow.Cells["SgkTuru"].Value.ToString() : "";
            txtAdres.Text = gridHastalar.CurrentRow.Cells["Adres"].Value != null ? gridHastalar.CurrentRow.Cells["Adres"].Value.ToString() : "";

            btnKaydet.Text = "GÜNCELLE"; // Butonun yazısını değiştir
        }

        // 4. SİLME BUTONU
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_secilenId == 0) { MessageBox.Show("Lütfen listeden bir hasta seçin."); return; }

            if (MessageBox.Show("Bu hastayı silmek istediğinize emin misiniz?", "Sil", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var silinecek = _manager.TGetById(_secilenId);
                _manager.TDelete(silinecek);
                Listele();
                Temizle();
            }
        }

        // 5. TEMİZLE BUTONU (Yeni Kayıt Moduna Geç)
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            Temizle();
        }

        void Temizle()
        {
            _secilenId = 0;
            txtTC.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtAdres.Clear();
            cmbSGK.SelectedIndex = -1;
            btnKaydet.Text = "KAYDET";
            txtTC.Focus();
        }

        // 6. ARAMA KUTUSU
        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            // Hem TC hem İsimde ara
            string aranan = txtAra.Text.ToLower();
            var liste = _manager.TGetList().Where(x =>
                x.TcKimlikNo.Contains(aranan) ||
                x.Ad.ToLower().Contains(aranan) ||
                x.Soyad.ToLower().Contains(aranan)
            ).ToList();

            gridHastalar.DataSource = liste;
        }

    
    }
}