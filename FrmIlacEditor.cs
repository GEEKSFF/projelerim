using System;
using System.Windows.Forms;
using EczaneOtomasyonu.Business.Concrete;
using EczaneOtomasyonu.DataAccess.EntityFramework;
using EczaneOtomasyonu.DataAccess.Repositories;
using EczaneOtomasyonu.Entities.Concrete;

namespace EczaneOtomasyonu.DesktopUI
{
    public partial class FrmIlacEditor : Form
    {
        // Yöneticiler
        IlacManager _ilacManager = new IlacManager(new EfIlaclarDal());
        GenericManager<Kategoriler> _katManager = new GenericManager<Kategoriler>(new GenericRepository<Kategoriler>());

        // Bu ID 0 ise "Yeni Kayıt", Doluysa "Düzenleme" demektir.
        public int IlacId = 0;

        public FrmIlacEditor()
        {
            InitializeComponent();
        }

        // 1. FORM AÇILINCA (Verileri Doldur)
        private void FrmIlacEditor_Load(object sender, EventArgs e)
        {
            KategorileriDoldur();

            if (IlacId > 0)
            {
                // DÜZENLEME MODU: Bilgileri kutulara doldur
                this.Text = "İlaç Düzenle";
                var ilac = _ilacManager.TGetById(IlacId);

                txtBarkod.Text = ilac.Barkod;
                txtAd.Text = ilac.IlacAdi;
                txtAlis.Text = ilac.AlisFiyati.ToString();
                txtSatis.Text = ilac.SatisFiyati.ToString();
                txtKdv.Text = ilac.KdvOrani.ToString();
                chkAktif.Checked = ilac.AktifMi ?? true;
                cmbKategori.SelectedValue = ilac.KategoriId;
            }
            else
            {
                // YENİ KAYIT MODU
                this.Text = "Yeni İlaç Kartı";
            }
        }

        // 2. KATEGORİLERİ GETİR
        void KategorileriDoldur()
        {
            cmbKategori.DataSource = _katManager.TGetList();
            cmbKategori.DisplayMember = "KategoriAdi";
            cmbKategori.ValueMember = "KategoriId";
        }

        // 3. KAYDET BUTONU
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                // Nesneyi Hazırla
                Ilaclar ilac = new Ilaclar();

                // Eğer düzenleme ise ID'yi ver ki üzerine yazsın
                if (IlacId > 0) ilac.IlacId = IlacId;

                ilac.Barkod = txtBarkod.Text;
                ilac.IlacAdi = txtAd.Text;
                ilac.AlisFiyati = Convert.ToDecimal(txtAlis.Text);
                ilac.SatisFiyati = Convert.ToDecimal(txtSatis.Text);
                ilac.KdvOrani = Convert.ToInt32(txtKdv.Text);
                ilac.KategoriId = (int)cmbKategori.SelectedValue;
                ilac.AktifMi = chkAktif.Checked;

                if (IlacId == 0)
                {
                    _ilacManager.TAdd(ilac); // Yeni Ekle
                    MessageBox.Show("İlaç başarıyla eklendi.");
                }
                else
                {
                    _ilacManager.TUpdate(ilac); // Güncelle
                    MessageBox.Show("İlaç güncellendi.");
                }

                this.Close(); // İş bitince formu kapat
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // 4. İPTAL BUTONU
        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}