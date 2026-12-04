using System;
using System.Collections.Generic;
using System.Text;

namespace doga
{
    internal class Videogames
    {
        public string Cim {  get; set; }
        public string Mufaj { get; set; }
        public DateTime KiadasDatum { get; set; }
        public int AktivJatekosok { get; set; }
        public double Ertekeles {  get; set; }
        
        public Videogames(string sor)
        {
            string[] db = sor.Split(',');
            Cim = db[0];
            Mufaj = db[1];
            KiadasDatum = DateTime.Parse(db[2]);
            AktivJatekosok = int.Parse(db[3]);
            Ertekeles = double.Parse(db[4].Replace(".", ","));
        }
        public override string ToString() =>
            $"Neve: {Cim}\n" +
            $"Mufaj: {Mufaj}\n" +
            $"KiadasDatum: {KiadasDatum}\n" +
            $"Aktivjatekosok: {AktivJatekosok}\n" +
            $"Ertekeles: {Ertekeles}";
            
        
            
        
    }
}
