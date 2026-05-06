namespace verifica
{
    internal class Program
    {
        static void es1()
        {
            using (StreamWriter ss = new StreamWriter("estratti.txt"))
            {
                string[] citta = { "Cagliari", "Bari", "Milano", "Torino", "Firenze", "Napoli", "Palermo", "Roma", "Genova", "Venezia", "Nazionale" };
                for (int i = 0; i < citta.Length; i++)
                {
                    ss.Write(citta[i] + " ");
                    int ruota = 0, ruota1 = 0, ruota2 = 0, ruota3 = 0, ruota4 = 0;
                    while ((ruota != ruota1 && ruota != ruota2 && ruota != ruota3 && ruota != ruota4 && ruota1 != ruota2 && ruota1 != ruota3 && ruota1 != ruota4 && ruota2 != ruota3 && ruota2 != ruota4 && ruota3 != ruota4) == false)
                    {
                        Random rnd = new Random();
                        ruota = rnd.Next(0, 90);
                        ruota1 = rnd.Next(0, 90);
                        ruota2 = rnd.Next(0, 90);
                        ruota3 = rnd.Next(0, 90);
                        ruota4 = rnd.Next(0, 90);
                    }
                    ss.WriteLine(ruota + " " + ruota1 + " " + ruota2 + " " + ruota3 + " " + ruota4);

                }

            }
        }
        static void cont(List<string> mess)//es3
        {
            List<string> mess1 = new List<string>(mess);
            
            using(StreamWriter sw=new StreamWriter("messaggi_sospetti.csv"))
            {
                for(int i=mess1.Count-1; i>=0; i--)
                {
                    if(mess1[i].Contains("Vinci") || mess1[i].Contains("Offerta") || mess1[i].Contains("Compra"))
                    {
                        foreach(string s in mess1[i].Split())
                        {
                            mess1.Add(s);
                            Console.Write(s+" ");
                        }
                    }
                }
            }
        }
        static void Main(string[] args)
        {
            //es3
            List<string> mess= new List<string>();
            string[] linesplit;
            using (StreamReader sw = new StreamReader("messaggi.csv"))
            {
                sw.ReadLine();
                string line = sw.ReadLine();
                while (line != null)
                {
                    mess.Add(line);
                    linesplit = line.Split("|");
                    line = sw.ReadLine();
                }
                
            }
            foreach (string line in mess)
            {
                Console.WriteLine(line);
            }
            cont(mess);
            //fine es3
            //inizio es1
            es1();
            //fine es1
         
        }
    }
}
