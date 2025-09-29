using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labirintus
{
    internal class Mouse
    {
        public int Magassag { get; set; } //Megadja, hogy az egér X koordinátáját
        public int Szelesseg { get; set; } //Megadja, hogy az egér Y koordinátáját
        public int MagassagHatar { get; set; } //Megadja, hogy az egér X koordinátájának a határát
        public int SzelessegHatar { get; set; } //Megadja, hogy az egér Y koordinátájának a határát
        public List<string> Memória { get; set; } //Megadja, hogy az egér merre járt már
        public string UtolsoLepes { get; set; } //Megadja, hogy az egér merre lépett utoljára
        public bool Vege { get; set; }

        public Mouse(int magassag, int szelesseg, int magassagHatar, int szelessegHatar)
        {
            Magassag = magassag;
            Szelesseg = szelesseg;
            MagassagHatar = magassagHatar;
            SzelessegHatar = szelessegHatar;
            Memória = new List<string>();
            Vege = false;
            EmléketHozzáad();
        }

        public string EmlékkéAlakítás()
        {
            return $"{Magassag}-{Szelesseg}";
        }

        public void EmléketHozzáad()
        {
            Memória.Add(EmlékkéAlakítás());
        }

        public void Mozgas(int[,] Matrix)
        {
            if (Magassag == MagassagHatar && Szelesseg == SzelessegHatar) //Jelzi a felhasználónak, hogy az egér kijutott a labirintusból
            {
                Kijarat();
            }
            if (TudMenni(Matrix)) //Megvizsgálja, hogy tud-e menni az egér
            {
                if (Szelesseg < SzelessegHatar && UtolsoLepes != "Balra" && MehetJobra(Matrix)) //Ha az egér tud jobbra menni, akkor jobbra mozgatjuk
                {
                    MozgasJobbra();
                }
                else if (Magassag < MagassagHatar && UtolsoLepes != "Fel" && MehetLe(Matrix)) //Ha az egér tud lefelé menni, akkor lefelé mozgatjuk
                {
                    MozgasLe();
                }
                else if (Magassag > 0 && UtolsoLepes != "Le" && MehetFel(Matrix)) //Ha az egér tud felfelé menni, akkor felfelé mozgatjuk
                {
                    MozgasFel();
                }
                else if (Szelesseg > 0 && UtolsoLepes != "Jobbra" && MehetBalra(Matrix)) //Ha az egér tud balra menni, akkor balra mozgatjuk
                {
                    MozgasBalra();
                }
                
                else if (Magassag == 0 && Szelesseg == 0)
                {
                    Hiba();
                }
            }
            else //Ha nem tud menni az egér, visszalép az előző elágazáshoz, ahonnan tovább tud haladni
            {
                int index = 1;
                UtolsoLepes = "Vissza ugrás";
                while (!TudMenni(Matrix) && (Magassag!=0 && Szelesseg != 0))
                {
                    Magassag = int.Parse(Memória[Memória.Count() - index].Split('-')[0]);
                    Szelesseg = int.Parse(Memória[Memória.Count() - index].Split('-')[1]);
                    Útvonal();
                    index++;
                }
            }
        }
        
        private bool TudMenni(int[,] Matrix) //Leellenőrzi, hogy tud-e menni az egér
        {
            return MehetJobra(Matrix) || MehetLe(Matrix) || MehetBalra(Matrix) || MehetFel(Matrix);
        }
        private bool MehetJobra(int[,] Matrix) //Megadja a jobbra lépés feltételeit
        {
            return Szelesseg < SzelessegHatar &&  Matrix[Magassag, Szelesseg + 1] == 1 && !Memória.Contains($"{Magassag}-{Szelesseg+1}");
        }
        private bool MehetLe(int[,] Matrix) //Megadja a lefele lépés feltételeit
        {
            return Magassag < MagassagHatar && Matrix[Magassag+1, Szelesseg ] == 1 && !Memória.Contains($"{Magassag + 1}-{Szelesseg}");
        }
        private bool MehetBalra(int[,] Matrix) //Megadja a balra lépés feltételeit
        {
            return Szelesseg > 0 && Matrix[Magassag, Szelesseg - 1] == 1 && !Memória.Contains($"{Magassag}-{Szelesseg - 1}");
        }
        private bool MehetFel(int[,] Matrix) //Megadja a felfele lépés feltételeit
        {
            return Magassag > 0 && Matrix[Magassag-1, Szelesseg] == 1 && !Memória.Contains($"{Magassag - 1}-{Szelesseg}");
        }

        public void MozgasJobbra() //Elmozgatja az egeret jobbra
        {
            Útvonal();
            Szelesseg++;
            UtolsoLepes = "Jobbra";
            EmléketHozzáad();
        }
        public void MozgasLe() //Elmozgatja az egeret lefelé
        {
            Útvonal();
            Magassag++;
            UtolsoLepes = "Le";
            EmléketHozzáad();
        }
        public void MozgasBalra() //Elmozgatja az egeret balra
        {
            Útvonal();
            Szelesseg--;
            UtolsoLepes = "Balra";
            EmléketHozzáad();
        }
        public void MozgasFel() //Elmozgatja az egeret felfelé
        {
            Útvonal();
            Magassag--;
            UtolsoLepes = "Fel";
            EmléketHozzáad();
        }

        public void Útvonal() //Jelöli merre járt az egér, az egyszerűbb szemléltetés érdekében
        {
            Console.SetCursorPosition(Szelesseg, Magassag);
            Console.Write("1");
            Console.SetCursorPosition(Szelesseg, Magassag);
        }

        public void Kijarat() //Akkor hívjuk meg, ha az egér kijut a labirintusból
        {
            Vege = true;
            Console.SetCursorPosition(0, MagassagHatar + 2);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("A labirintus véget ért!\nSikerült kijutni");
        }

        public void Hiba()  //Akkor hívjuk meg, ha az egér nem tud kijutni a labirintusból
        {
            Vege = true;
            Console.SetCursorPosition(0, MagassagHatar + 2);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("A labirintus véget ért!\nNem sikerült kijutni");
        }
    }
}
