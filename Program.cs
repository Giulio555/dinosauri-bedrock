using System;

enum TipoDinosauro { Brontosauro, Triceratopo, Pterodattilo, TRex, Stegosauro }
enum Taglia { Piccolo, Medio, Grande }

struct Dinosauro
{
    public int codice;
    public TipoDinosauro tipo;
    public Taglia taglia;
    public int eta;
    public int forza;
    public string proprietario;
}

class Program
{
    static void Main()
    {
        const int MAX = 10;
        Dinosauro[] recinto = new Dinosauro[MAX];
        int totale = 0;
        int scelta = 0;

        while (scelta != 5)
        {
            Console.WriteLine("\n===== MERCATO DINOSAURI DI BEDROCK =====");
            Console.WriteLine("1. Riempi il recinto");
            Console.WriteLine("2. Sostituisci dinosauro (per codice)");
            Console.WriteLine("3. Scambia proprietari tra due dinosauri");
            Console.WriteLine("4. Visualizza tutti");
            Console.WriteLine("5. Esci");
            Console.WriteLine("6. Filtra per tipo");
            Console.WriteLine("7. Filtra per taglia");
            Console.Write("Scelta: ");
            scelta = int.Parse(Console.ReadLine());

            if (scelta == 1)
            {
                Console.Write("Quanti dinosauri vuoi inserire (max " + MAX + ")? ");
                int n = int.Parse(Console.ReadLine());
                if (n > MAX) n = MAX;

                totale = 0;
                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine("\n-- Dinosauro " + (i + 1) + " --");

                    Console.Write("Codice: ");
                    recinto[i].codice = int.Parse(Console.ReadLine());

                    Console.WriteLine("Tipo (0=Brontosauro, 1=Triceratopo, 2=Pterodattilo, 3=TRex, 4=Stegosauro):");
                    recinto[i].tipo = (TipoDinosauro)int.Parse(Console.ReadLine());

                    Console.WriteLine("Taglia (0=Piccolo, 1=Medio, 2=Grande):");
                    recinto[i].taglia = (Taglia)int.Parse(Console.ReadLine());

                    recinto[i].eta = -1;
                    while (recinto[i].eta < 0)
                    {
                        Console.Write("Eta (>= 0): ");
                        recinto[i].eta = int.Parse(Console.ReadLine());
                        if (recinto[i].eta < 0) Console.WriteLine("Eta non valida, riprova.");
                    }

                    recinto[i].forza = 0;
                    while (recinto[i].forza < 1 || recinto[i].forza > 100)
                    {
                        Console.Write("Forza (1-100): ");
                        recinto[i].forza = int.Parse(Console.ReadLine());
                        if (recinto[i].forza < 1 || recinto[i].forza > 100) Console.WriteLine("Forza non valida, riprova.");
                    }

                    Console.Write("Proprietario: ");
                    recinto[i].proprietario = Console.ReadLine();

                    totale++;
                }
                Console.WriteLine("Recinto riempito con " + totale + " dinosauri.");
            }
            else if (scelta == 2)
            {
                Console.Write("Codice del dinosauro da sostituire: ");
                int cod = int.Parse(Console.ReadLine());

                int pos = -1;
                for (int i = 0; i < totale; i++)
                    if (recinto[i].codice == cod) pos = i;

                if (pos == -1)
                {
                    Console.WriteLine("Codice non trovato.");
                }
                else
                {
                    Console.WriteLine("Inserisci il nuovo dinosauro:");

                    Console.Write("Codice: ");
                    recinto[pos].codice = int.Parse(Console.ReadLine());

                    Console.WriteLine("Tipo (0=Brontosauro, 1=Triceratopo, 2=Pterodattilo, 3=TRex, 4=Stegosauro):");
                    recinto[pos].tipo = (TipoDinosauro)int.Parse(Console.ReadLine());

                    Console.WriteLine("Taglia (0=Piccolo, 1=Medio, 2=Grande):");
                    recinto[pos].taglia = (Taglia)int.Parse(Console.ReadLine());

                    recinto[pos].eta = -1;
                    while (recinto[pos].eta < 0)
                    {
                        Console.Write("Eta (>= 0): ");
                        recinto[pos].eta = int.Parse(Console.ReadLine());
                        if (recinto[pos].eta < 0) Console.WriteLine("Eta non valida, riprova.");
                    }

                    recinto[pos].forza = 0;
                    while (recinto[pos].forza < 1 || recinto[pos].forza > 100)
                    {
                        Console.Write("Forza (1-100): ");
                        recinto[pos].forza = int.Parse(Console.ReadLine());
                        if (recinto[pos].forza < 1 || recinto[pos].forza > 100) Console.WriteLine("Forza non valida, riprova.");
                    }

                    Console.Write("Proprietario: ");
                    recinto[pos].proprietario = Console.ReadLine();

                    Console.WriteLine("Sostituzione effettuata.");
                }
            }
            else if (scelta == 3)
            {
                Console.Write("Codice primo dinosauro: ");
                int cod1 = int.Parse(Console.ReadLine());
                Console.Write("Codice secondo dinosauro: ");
                int cod2 = int.Parse(Console.ReadLine());

                int pos1 = -1;
                int pos2 = -1;
                for (int i = 0; i < totale; i++)
                {
                    if (recinto[i].codice == cod1) pos1 = i;
                    if (recinto[i].codice == cod2) pos2 = i;
                }

                if (pos1 == -1 || pos2 == -1)
                {
                    Console.WriteLine("Uno o entrambi i codici non trovati.");
                }
                else
                {
                    string temp = recinto[pos1].proprietario;
                    recinto[pos1].proprietario = recinto[pos2].proprietario;
                    recinto[pos2].proprietario = temp;
                    Console.WriteLine("Proprietari scambiati!");
                }
            }
            else if (scelta == 4)
            {
                if (totale == 0)
                {
                    Console.WriteLine("Recinto vuoto.");
                }
                else
                {
                    Console.WriteLine("\n-- TUTTI I DINOSAURI --");
                    for (int i = 0; i < totale; i++)
                    {
                        Console.WriteLine("-------------------------------");
                        Console.WriteLine("Codice:       " + recinto[i].codice);
                        Console.WriteLine("Tipo:         " + recinto[i].tipo);
                        Console.WriteLine("Taglia:       " + recinto[i].taglia);
                        Console.WriteLine("Eta:          " + recinto[i].eta);
                        Console.WriteLine("Forza:        " + recinto[i].forza);
                        Console.WriteLine("Proprietario: " + recinto[i].proprietario);
                    }
                }
            }
            else if (scelta == 5)
            {
                Console.WriteLine("Yabadabadu! Arrivederci!");
            }
            else if (scelta == 6)
            {
                Console.WriteLine("Tipi disponibili:");
                for (int i = 0; i < 5; i++)
                    Console.WriteLine(i + ". " + (TipoDinosauro)i);
                Console.Write("Scegli numero tipo: ");
                TipoDinosauro tipo = (TipoDinosauro)int.Parse(Console.ReadLine());

                bool trovato = false;
                for (int i = 0; i < totale; i++)
                {
                    if (recinto[i].tipo == tipo)
                    {
                        Console.WriteLine("-------------------------------");
                        Console.WriteLine("Codice:       " + recinto[i].codice);
                        Console.WriteLine("Tipo:         " + recinto[i].tipo);
                        Console.WriteLine("Taglia:       " + recinto[i].taglia);
                        Console.WriteLine("Eta:          " + recinto[i].eta);
                        Console.WriteLine("Forza:        " + recinto[i].forza);
                        Console.WriteLine("Proprietario: " + recinto[i].proprietario);
                        trovato = true;
                    }
                }
                if (!trovato) Console.WriteLine("Nessun dinosauro di quel tipo.");
            }
            else if (scelta == 7)
            {
                Console.WriteLine("Taglie disponibili:");
                for (int i = 0; i < 3; i++)
                    Console.WriteLine(i + ". " + (Taglia)i);
                Console.Write("Scegli numero taglia: ");
                Taglia taglia = (Taglia)int.Parse(Console.ReadLine());

                bool trovato = false;
                for (int i = 0; i < totale; i++)
                {
                    if (recinto[i].taglia == taglia)
                    {
                        Console.WriteLine("-------------------------------");
                        Console.WriteLine("Codice:       " + recinto[i].codice);
                        Console.WriteLine("Tipo:         " + recinto[i].tipo);
                        Console.WriteLine("Taglia:       " + recinto[i].taglia);
                        Console.WriteLine("Eta:          " + recinto[i].eta);
                        Console.WriteLine("Forza:        " + recinto[i].forza);
                        Console.WriteLine("Proprietario: " + recinto[i].proprietario);
                        trovato = true;
                    }
                }
                if (!trovato) Console.WriteLine("Nessun dinosauro di quella taglia.");
            }
            else
            {
                Console.WriteLine("Scelta non valida.");
            }
        }
    }
}