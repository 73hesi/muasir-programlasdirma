using System.Collections.Generic;

namespace aptek
{
    public class Istifadeci
    {
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Email { get; set; }
        public string Sifre { get; set; }
    }

    public static class IstifadeciMelumatlari
    {
        public static List<Istifadeci> Istifadeciler =
            new List<Istifadeci>();
    }
}