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
    public partial class FrmReceteler : Form
    {
        // Yöneticiler
        ReceteManager _receteManager = new ReceteManager(new GenericRepository<Receteler>());
        ReceteDetayManager _detayManager = new ReceteDetayManager(new GenericRepository<ReceteDetaylari>());
        HastaManager _hastaManager = new HastaManager(new GenericRepository<Hastalar>()); // EfHastalarDal yoksa Generic
        DoktorManager _doktorManager = new DoktorManager(new GenericRepository<Doktorlar>());
        IlacManager _ilacManager = new IlacManager(new EfIlaclarDal());

        public FrmReceteler()
        {
            InitializeComponent();
        }

        private void FrmReceteler_Load(object sender, EventArgs e)
        {
            ReceteleriListele();
        }

        // --- 1. ÜST LİSTE (REÇETELER) ---
        void ReceteleriListele()
        {
            var receteler = _receteManager.TGetList();
            var hastalar = _hastaManager.TGetList();
            var doktorlar = _doktorManager.TGetList();

            // LINQ ile tabloları birleştirip anlamlı liste yapıyoruz
            var liste = from r in receteler
                        join h in hastalar on r.HastaId equals h.HastaId
                        join d in doktorlar on r.DoktorId equals d.DoktorId
                        select new
                        {
                            ID = r.ReceteId,
                            Tarih = r.ReceteTarihi,
                            No = r.ReceteNo,
                            Tür = r.ReceteTuru,
                            Hasta = h.Ad + " " + h.Soyad,
                            TC = h.TcKimlikNo,
                            Doktor = d.Ad + " " + d.Soyad
                        };

            gridReceteler.DataSource = liste.OrderByDescending(x => x.Tarih).ToList(); // En yeni en üstte
            gridReceteler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridReceteler.Columns["ID"].Visible = false;
        }

        // --- 2. TIKLAYINCA ALT LİSTEYİ DOLDUR (DETAYLAR) ---
        private void gridReceteler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (gridReceteler.CurrentRow == null) return;

            int secilenReceteId = Convert.ToInt32(gridReceteler.CurrentRow.Cells["ID"].Value);

            var detaylar = _detayManager.TGetList().Where(x => x.ReceteId == secilenReceteId).ToList();
            var ilaclar = _ilacManager.TGetList();

            var ilacListesi = from d in detaylar
                              join i in ilaclar on d.IlacId equals i.IlacId
                              select new
                              {
                                  Barkod = i.Barkod,
                                  İlaç = i.IlacAdi,
                                  Kullanım = d.DozAciklama,
                                  Adet = d.IstenenAdet
                              };

            gridReceteDetay.DataSource = ilacListesi.ToList();
            gridReceteDetay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // --- 3. YENİ EKLE BUTONU ---
        private void btnYeniRecete_Click(object sender, EventArgs e)
        {
            // Reçete Giriş Formunu Aç
            FrmReceteKayit frm = new FrmReceteKayit();
            frm.ShowDialog();

            // Kapanınca listeyi yenile
            ReceteleriListele();
        }
    }
}