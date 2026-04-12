using System.Xml;

namespace VrijemeApp {
  public class Vrijeme {
    public Vrijeme() {
      // TODO: rukovanje s iznimkama
      podaci = DohvatiPodatke();
    }

    public List<VrijemePodatak> DohvatiPodatke() {
      List<VrijemePodatak> podaci = new List<VrijemePodatak>();

      try {
        XmlDocument vrijeme = new XmlDocument();
        vrijeme.Load("http://vrijeme.hr/hrvatska_n.xml");

        XmlNodeList gradovi = vrijeme.GetElementsByTagName("Grad");
        foreach (XmlNode grad in gradovi) {
          podaci.Add(new VrijemePodatak(
              grad["GradIme"].InnerText,
              grad["Podatcci"]["Temp"].InnerText,
              grad["Podatci"]["Vlaga"].InnerText,
              grad["Podatci"]["Tlak"].InnerText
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
  }
}
