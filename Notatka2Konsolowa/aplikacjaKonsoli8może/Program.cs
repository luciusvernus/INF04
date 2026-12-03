class Program
{
    static int[] tab = new int[10];
    static void Main(string[] args)
    {
        notatka n1 = new notatka(true,"Sprawdzian","Matematyka - Prawdopodobieństwo");
        string tytul = Console.ReadLine();
        notatka n2 = new notatka(tytul);
        n1.Wyswietl();
        n2.Wyswietl();

    }

    class notatka
    {
        protected bool piorytet;
        protected string tytul;
        protected string tresc;
        protected DateTime data;
        public notatka(string tytulInput)
        {
            piorytet = false;
            tytul = tytulInput;
            tresc = "";
            data = DateTime.Now;

        }
        public notatka(bool piorytetInput, string tytulInput, string trescInput)
        {
            piorytet = piorytetInput;
            tytul = tytulInput;
            tresc = trescInput;
            data = DateTime.Now;

        }

        public void Wyswietl()
        {
            Console.WriteLine("_______________________________");
            if(piorytet)
            {
                Console.WriteLine("Notatka WAŻNA " + tytul);
            }
            else
            {
                Console.WriteLine("Notatka " + tytul);
            }
            Console.WriteLine(tresc);
            Console.WriteLine(data);
            Console.WriteLine("_______________________________");
        }
       
       

    }
}