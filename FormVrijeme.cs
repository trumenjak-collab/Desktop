using Windows.ApplicationModel.VoiceCommands;

namespace VrijemeApp {
  public partial class FormVrijeme : Form {
    Vrijeme? vrijeme;
    public FormVrijeme() {
      InitializeComponent();
      vrijeme = new Vrijeme();
      vrijeme.PodaciOsvjezeni += AzurirajPrikaz;
   
    }
   private void updatePodaci(object sender, VrijemeArgs e)
        {
            OsvjeziListuGradova();
            PrikaziNajhladnijeGradove();
            PrikaziNajtoplijeGradove();
            //ssInformacijeZadnjeOsvjezenje.Text = e.ZadnjeOsvjezenjePrikaz;
        }

    private void AzurirajPrikaz(object sender, VrijemeArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke((MethodInvoker)(() => updatePodaci(sender, e)));
                return; 
            }
            updatePodaci(sender, e);    
        }

      
    private void cbGrad_SelectedIndexChanged(object sender, EventArgs e) {
      var podatak = vrijeme?.DohvatiPodatkeZaGrad(cbGrad.Text);
      PrikaziPodatkeZaGrad(podatak);

      // jedna linija
      // PrikaziPodatkeZaGrad(vrijeme.DohvatiPodatkeZaGrad(cbGrad.Text));
    }

    private void OsvjeziListuGradova() {
      if (cbGrad.Items.Count > 0) {
        cbGrad.Items.Clear();
      }
      cbGrad.Items.AddRange(vrijeme?.DohvatiGradove().ToArray());
    }

    private void PrikaziPodatkeZaGrad(VrijemePodatak podatak) {
      lblGrad.Text = podatak.Grad;
      lblTemperatura.Text = podatak.TemperaturaZaPrikaz;
      lblVlaga.Text = podatak.VlagaZaPrikaz;
      lblTlak.Text = podatak.TlakZaPrikaz;
    }

    private void PrikaziNajtoplijeGradove() {
      if (lbNajtopliji.Items.Count > 0) {
        lbNajtopliji.Items.Clear();
      }
      lbNajtopliji.Items.AddRange(vrijeme.DohvatiNajtoplijeGradove(5).ToArray());
    }

    private void PrikaziNajhladnijeGradove() {
      if (lbNajhladniji.Items.Count > 0) {
        lbNajhladniji.Items.Clear();
      }
      lbNajhladniji.Items.AddRange(vrijeme.DohvatiNajhladnijeGradove(5).ToArray());
    }
  }
}