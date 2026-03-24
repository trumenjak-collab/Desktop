using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Oglasnik
{
    public partial class Form1 : Form
    {
        List<Oglas> oglasi = new List<Oglas>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnDodaj_Click(object sender, EventArgs e)
        {
            if (cbSlika.Checked && cbVideo.Checked)
            {
                MessageBox.Show("Ne možete odabrati i sliku i video!");
                return;
            }

            Oglas novi;

            if (cbSlika.Checked)
            {
                if (!txtSlikaUrl.Text.EndsWith(".png"))
                {
                    MessageBox.Show("Slika mora biti .png!");
                    return;
                }

                novi = new SlikovniOglas()
                {
                    UrlSlike = txtSlikaUrl.Text
                };
            }
            else if (cbVideo.Checked)
            {
                if (!txtVideoUrl.Text.EndsWith(".mp4"))
                {
                    MessageBox.Show("Video mora biti .mp4!");
                    return;
                }

                novi = new VideoOglas()
                {
                    UrlVidea = txtVideoUrl.Text
                };
            }
            else
            {
                novi = new Oglas();
            }

            novi.Naslov = txtNaslov.Text;
            novi.Opis = txtOpis.Text;
            novi.DatumObjave = dtpDatum.Value;

            oglasi.Add(novi);

            PrikaziOglase();
        }

        private void PrikaziOglase()
        {
            lstOglasi.Items.Clear();

            foreach (var o in oglasi)
            {
                if (!(o is SlikovniOglas) && !(o is VideoOglas))
                    lstOglasi.Items.Add(o.Prikaz());
            }

            foreach (var o in oglasi)
            {
                if (o is SlikovniOglas)
                    lstOglasi.Items.Add(o.Prikaz());
            }

            foreach (var o in oglasi)
            {
                if (o is VideoOglas)
                    lstOglasi.Items.Add(o.Prikaz());
            }
        }

        private void txtOpis_TextChanged(object sender, EventArgs e) { }
        private void cbSlika_CheckedChanged(object sender, EventArgs e) { }
        private void txtVideoUrl_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}