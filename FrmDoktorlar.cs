using System;
using System.Windows.Forms;
using EczaneOtomasyonu.Business.Concrete;
using EczaneOtomasyonu.DataAccess.Repositories;
using EczaneOtomasyonu.Entities.Concrete;

namespace EczaneOtomasyonu.DesktopUI
{
    public partial class FrmDoktorlar : Form
    {
        DoktorManager _doktorManager = new DoktorManager(new GenericRepository<Doktorlar>());

        public FrmDoktorlar()
        {
            InitializeComponent();
        }

        private void FrmDoktorlar_Load(object sender, EventArgs e)
        {
            Listele();
        }

        void Listele()
        {
            gridDoktorlar.DataSource = _doktorManager.TGetList();
            // Gereksiz kolonları gizle (Id vb.)
            if (gridDoktorlar.Columns["DoktorId"] != null) gridDoktorlar.Columns["DoktorId"].Visible = false;
            gridDoktorlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            Doktorlar dr = new Doktorlar();
            dr.Ad = txtAd.Text;
            dr.Soyad = txtSoyad.Text;
            dr.DiplomaNo = txtDiplomaNo.Text;
            dr.Brans = txtBrans.Text;

            _doktorManager.TAdd(dr);
            MessageBox.Show("Doktor Eklendi!");
            Listele();
        }
    }
}