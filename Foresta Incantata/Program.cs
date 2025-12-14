using System.Runtime.CompilerServices;

namespace Foresta_Incantata
{
    internal class Program
    {
        static (string nome, int cella) giocatore1;
        static (string nome, int cella) giocatore2;
        static bool turno; // true == turno giocatore 1 false == turno giocatore 2
        static bool saltaTurno;
        static event Action<string> cellaSpeciale;
        static Random rnd = new();
        static void Main(string[] args)
        {
            int numeroDado;
            cellaSpeciale += messaggio =>
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(messaggio);
                Console.ForegroundColor = ConsoleColor.White;
            };
            Console.WriteLine("Benvenuto!");
            giocatore1 = impostaNome();
            giocatore2 = impostaNome();
            Console.WriteLine($"Il giocatore 1 è {giocatore1.nome}, il giocatore 2 è {giocatore2.nome}");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Iniziamo!");
            Console.ForegroundColor = ConsoleColor.White;
            while (giocatore1.cella < 50 && giocatore2.cella < 50) {
                if (saltaTurno)
                {
                    Console.WriteLine("Turno saltato!");
                    saltaTurno = false;
                    turno = !turno;
                    continue;
                }

                if (turno) // giocatore 1
                {
                    numeroDado = lanciaDado(giocatore1);
                    giocatore1.cella += numeroDado;
                    Thread.Sleep(500);
                    giocatore1 = isCellaSpeciale(giocatore1);
                    Thread.Sleep(500);
                    Console.WriteLine($"{giocatore1.nome} è alla cella {giocatore1.cella}");
                    turno = false;
                    Thread.Sleep(500);
                }
                else // giocatore 2
                {
                    numeroDado = lanciaDado(giocatore2);
                    giocatore2.cella += numeroDado;
                    Thread.Sleep(500);
                    giocatore2 = isCellaSpeciale(giocatore2);
                    Thread.Sleep(500);
                    Console.WriteLine($"{giocatore2.nome} è alla cella {giocatore2.cella}");
                    turno = true;
                    Thread.Sleep(500);
                }
            }
        }

        static (string nome, int cella) impostaNome()
        {
            string nome;
            do
            {
                Console.Write("Inserisci il nome del giocatore >> ");
                nome = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(nome));

            return (nome, 0);
        }

        static int lanciaDado((string nome, int cella) giocatore)
        {
            int n = rnd.Next(1, 7);
            Console.WriteLine($"{giocatore.nome} sta tirando il dado..");
            Console.WriteLine($"E' uscito {n}");
            return n;
        }
        
        static (string nome, int cella) isCellaSpeciale((string nome, int cella) giocatore)
        {
            if (giocatore.cella % 7 == 0) {
                //cella multipla di 7
                cellaSpeciale?.Invoke($"{giocatore.nome} è finito sulla cella \"Sorgente Magica\" avanza di 3");
                giocatore.cella += 3;
            }
            if (giocatore.cella == 12)
            {
                saltaTurno = !saltaTurno;
                cellaSpeciale?.Invoke($"{giocatore.nome} è finito sulla cella \"Trappola\" perde il turno");
            }
            if (giocatore.cella == 26) {
                giocatore.cella -= 7;
                cellaSpeciale?.Invoke($"{giocatore.nome} è finito sulla cella \"Trappola\" retrocede di 7");
            }
            if (giocatore.cella == 15 || giocatore.cella == 34) {
                giocatore.cella += 5;
                cellaSpeciale?.Invoke($"{giocatore.nome} è finito sulla cella \"Amico della Foresta\" avanza di 5");
            }
            if (giocatore.cella == 18) {
                cellaSpeciale?.Invoke($"{giocatore.nome} è finito sulla cella “Albero del Destino” rilancia il dado");
                giocatore.cella += lanciaDado(giocatore);
            }
            if (giocatore.cella >= 50)
            {
                cellaSpeciale?.Invoke($"“HA VINTO IL GIOCATORE {giocatore.nome}");
            }

            return giocatore;
        }
    }
}
