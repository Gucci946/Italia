namespace Itaalia_toit
{
    internal class MainPage_klassidega
    {
        static void Main(string[] args)
        {
            bool tootab = true;

            Italia_funktsioonid_klassidega.LaeAndmeFailist();
            Console.WriteLine("\nVajuta Enter, etavada menüü...");
            //Console.ReadLine

                while (tootab)
            {
                Console.Clear();
                Console.WriteLine("========== PEAMENÜÜ ==========");
                Console.WriteLine("1 - Lae andmed uuesti failist mällu");
                Console.WriteLine("2 - Kuva restorani menüü");
                Console.WriteLine("3 - Lisa uus toit mällu");
                Console.WriteLine("4 - Otsi toitu nime järgi");
                Console.WriteLine("5 - Kustuta toit mälust");
                Console.WriteLine("6 - salvesta muudarused faili");
                Console.WriteLine("0 - Välju");
                Console.WriteLine("=============================");
                Console.WriteLine("Vali tegevus (0-6): ");

                string valik = Console.ReadLine();
                Console.Clear();

                switch (valik)
                {
                    case "1":
                        Italia_funktsioonid_klassidega.LaeAndmeFailist();
                        break;
                    case "2":
                        Italia_funktsioonid_klassidega.ItaaliaRestoran();
                        break;
                    case "3":
                        Italia_funktsioonid_klassidega.LisaUusToit();
                        break;
                    case "4":
                        //Italia_funktsioonid_klassidega.OtsiToitu();
                        break;
                    case "5":
                        //Italia_funktsioonid_klassidega.OtsiToitu();
                        break;
                }
            }
        }
    }
}
