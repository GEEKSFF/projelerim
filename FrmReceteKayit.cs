using System;
using System.Collections.Generic;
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
    public partial class FrmReceteKayit : Form
    {
        // --- YÖNETİCİLER ---
        DoktorManager _doktorManager = new DoktorManager(new GenericRepository<Doktorlar>());
        IlacManager _ilacManager = new IlacManager(new EfIlaclarDal());

        ReceteManager _receteManager = new ReceteManager(new GenericRepository<Receteler>());
        ReceteDetayManager _detayManager = new ReceteDetayManager(new GenericRepository<ReceteDetaylari>());

        // Seçilen Hasta Bilgisi
        int _secilenHastaId = 0;

        public FrmReceteKayit()
        {
            InitializeComponent();
        }

        private void FrmReceteKayit_Load(object sender, EventArgs e)
        {
            DoktorlariDoldur();
            GridAyarlari();
            OtomatikTamamlamayiAc();

            // Reçete Türlerini Doldur (Elle)
            cmbTur.Items.AddRange(new object[] { "Normal", "Kırmızı", "Yeşil", "Mor", "Turuncu" });
            cmbTur.SelectedIndex = 0;
        }

        // 1. DOKTORLARI GETİR
        void DoktorlariDoldur()
        {
            var doktorlar = _doktorManager.TGetList()
                .Select(x => new {
                    Id = x.DoktorId,
                    AdSoyad = x.Ad + " " + x.Soyad + " (" + x.Brans + ")"
                }).ToList();

            cmbDoktor.DataSource = doktorlar;
            cmbDoktor.DisplayMember = "AdSoyad";
            cmbDoktor.ValueMember = "Id";
        }

        // 2. İLAÇ ARAMA (Google Gibi)
        void OtomatikTamamlamayiAc()
        {
            var ilaclar = _ilacManager.TGetList();
            AutoCompleteStringCollection collection = new AutoCompleteStringCollection();
            foreach (var ilac in ilaclar)
            {
                collection.Add(ilac.IlacAdi);
            }
            txtIlacAra.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtIlacAra.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtIlacAra.AutoCompleteCustomSource = collection;
        }

        // 3. TABLO AYARLARI
        void GridAyarlari()
        {
            gridRecete.Columns.Clear();
            gridRecete.Columns.Add("Id", "İlaç ID");
            gridRecete.Columns.Add("Ad", "İlaç Adı");
            gridRecete.Columns.Add("Doz", "Kullanım Şekli");
            gridRecete.Columns.Add("Adet", "Adet");

            gridRecete.Columns["Id"].Visible = false;
            gridRecete.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // --- HASTA SEÇME BUTONU ---
        private void btnHastaSec_Click(object sender, EventArgs e)
        {
            FrmHastalar frm = new FrmHastalar();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                _secilenHastaId = frm.SecilenHastaId;
                lblSecilenHasta.Text = frm.SecilenHastaAdi;
                lblSecilenHasta.ForeColor = System.Drawing.Color.Green;
            }
        }

        // --- İLAÇ EKLEME BUTONU ---
        private void btnIlacEkle_Click(object sender, EventArgs e)
        {
            string aranan = txtIlacAra.Text.Trim();
            if (string.IsNullOrEmpty(aranan)) return;

            var ilac = _ilacManager.TGetList()
                        .FirstOrDefault(x => x.IlacAdi.Equals(aranan, StringComparison.OrdinalIgnoreCase));

            if (ilac != null)
            {
                gridRecete.Rows.Add(
                    ilac.IlacId,
                    ilac.IlacAdi,
                    txtDoz.Text,   // Örn: 2x1
                    numAdet.Value
                );

                // Temizlik
                txtIlacAra.Clear();
                txtDoz.Clear();
                txtIlacAra.Focus();
            }
            else
            {
                MessageBox.Show("İlaç bulunamadı!");
            }
        }

        // --- KAYDET BUTONU ---
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // Kontroller
            if (_secilenHastaId == 0) { MessageBox.Show("Lütfen hasta seçiniz!"); return; }
            if (cmbDoktor.SelectedValue == null) { MessageBox.Show("Doktor seçiniz!"); return; }
            if (gridRecete.Rows.Count == 0) { MessageBox.Show("Reçeteye ilaç ekleyiniz!"); return; }
            if (string.IsNullOrEmpty(txtReceteNo.Text)) { MessageBox.Show("Reçete No giriniz!"); return; }

            try
            {
                // A. Reçete Başlığını Kaydet
                Receteler yeniRecete = new Receteler();
                yeniRecete.ReceteNo = txtReceteNo.Text;
                yeniRecete.HastaId = _secilenHastaId;
                yeniRecete.DoktorId = (int)cmbDoktor.SelectedValue;
                yeniRecete.ReceteTarihi = DateOnly.FromDateTime(dtpTarih.Value); // .NET 8 DateOnly
                yeniRecete.ReceteTuru = cmbTur.Text;

                _receteManager.TAdd(yeniRecete);

                // B. İlaçları (Detayları) Kaydet
                foreach (DataGridViewRow row in gridRecete.Rows)
                {
                    if (row.Cells["Id"].Value != null)
                    {
                        ReceteDetaylari detay = new ReceteDetaylari();
                        detay.ReceteId = yeniRecete.ReceteId;
                        detay.IlacId = Convert.ToInt32(row.Cells["Id"].Value);
                        detay.DozAciklama = row.Cells["Doz"].Value.ToString();
                        detay.IstenenAdet = Convert.ToInt32(row.Cells["Adet"].Value);

                        _detayManager.TAdd(detay);
                    }
                }

                MessageBox.Show("Reçete sisteme işlendi! ✅");

                // Temizlik
                gridRecete.Rows.Clear();
                txtReceteNo.Clear();
                lblSecilenHasta.Text = "Hasta Seçilmedi";
                _secilenHastaId = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}