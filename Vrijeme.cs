using System.Xml;

namespace VrijemeApp {
  public class Vrijeme {
    public Vrijeme() {
            Thread osvjezavanje = new Thread(OsvjeziPodatke);
            osvjezavanje.IsBackground = true;
            osvjezavanje.Start();
      // TODO: rukovanje s iznimkama
      
    }
        public void OsvjeziPodatke()
        {
            while (true)
            {
                Thread.Sleep(5000);
                podaci = DohvatiPodatke();
                PodaciOsvjezeni?.Invoke(this, new VrijemeArgs());
                Thread.Sleep(30000);
            }
        }

    public List<VrijemePodatak> DohvatiPodatke() {
      List<VrijemePodatak> podaci = new List<VrijemePodatak>();

      try {
        XmlDocument vrijeme = new XmlDocument();
        vrijeme.Load("http://vrijeme.hr/hrvatska_n.xml");

        XmlNodeList gradovi = vrijeme.GetElementsByTagName("Grad");
        foreach (XmlNode grad in gradovi) {
                    var ime = grad["GradIme"]?.InnerText ?? string.Empty;
                    var podaciNode = grad["Podaci"];
                    var temp = podaciNode?["Temp"]?.InnerText ?? "0";
                    var vlaga = podaciNode?["Vlaga"]?.InnerText ?? "0";
                    var tlak = podaciNode?["Tlak"]?.InnerText ?? "0";
                    podaci.Add(new VrijemePodatak(
                    ime, temp, vlaga, tlak
                    ));
                }
      } catch (Exception) {
        throw new Exception("Došlo je do greške prilikom učitavanja podataka.");
      }

      return podaci;
    }

    public IEnumerable<string> DohvatiGradove() {
      return
        from podatak in podaci
        orderby podatak.Grad
        select podatak.Grad;
    }

    public VrijemePodatak DohvatiPodatkeZaGrad(string grad) {
      return
        (from podatak in podaci
        where podatak.Grad == grad
        select podatak).First();
    }

    public IEnumerable<VrijemePodatak> DohvatiNajtoplijeGradove(int kolicina) {
      return
        (from podatak in podaci
         orderby podatak.Temperatura descending
         select podatak).Take(kolicina);
    }

    public IEnumerable<VrijemePodatak> DohvatiNajhladnijeGradove(int kolicina) {
      return
        (from podatak in podaci
         orderby podatak.Temperatura
         select podatak).Take(kolicina);
    }

    private List<VrijemePodatak>? podaci;
        public delegate void PodaciOsvjezeniDelegate(object sender, VrijemeArgs e);
        public event PodaciOsvjezeniDelegate? PodaciOsvjezeni;
    }
}
