using System;
using System.Collections.Generic;
using System.Globalization;

namespace UsageCollections
{
    class Program
    {
        static void Main(string[] args)
        {
            SortedList<long, Etudiant> lstEtudiants = new SortedList<long, Etudiant>();

            Console.WriteLine("Saisie des étudiants. Vous devez entrer le nombre d'étudiants à saisir :");
            int nombre = ReadInt("Nombre d'étudiants", min: 0);

            for (int i = 0; i < nombre; i++)
            {
                Console.WriteLine($"\nÉtudiant #{i + 1}");

                long no = ReadLong("Numéro d'ordre (NO)");
                if (lstEtudiants.ContainsKey(no))
                {
                    Console.WriteLine("Un étudiant avec ce NO existe déjà. Les informations seront remplacées.");
                }

                string prenom = ReadString("Prénom");
                string nom = ReadString("Nom");
                float noteCC = ReadFloat("Note CC (0-20)");
                float noteDevoir = ReadFloat("Note Devoir (0-20)");

                lstEtudiants[no] = new Etudiant
                {
                    NO = no,
                    PréNom = prenom,
                    Nom = nom,
                    noteCC = noteCC,
                    noteDevoir = noteDevoir
                };
            }

            if (lstEtudiants.Count == 0)
            {
                Console.WriteLine("Aucun étudiant saisi. Fin du programme.");
                return;
            }

            // Calculs
            foreach (var e in lstEtudiants.Values)
            {
                // moyenne = noteDevoir * 0.67 + noteCC * 0.33
                // On ne stocke pas la moyenne dans la classe, on la calcule à l'affichage
            }

            int defaultLinesPerPage = 5;
            Console.WriteLine($"\nChoisissez le nombre de lignes par page (1 à 15). Par défaut : {defaultLinesPerPage}");
            int linesPerPage = ReadInt($"Lignes par page", min: 1, max: 15, defaultValue: defaultLinesPerPage);

            int total = lstEtudiants.Count;
            int totalPages = (int)Math.Ceiling(total / (double)linesPerPage);
            int currentPage = 1;

            float classSum = 0;
            foreach (var e in lstEtudiants.Values)
            {
                float moyenne = ComputeMoyenne(e);
                classSum += moyenne;
            }
            float classAverage = classSum / total;

            // Navigation
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Affichage page {currentPage}/{totalPages} (lignes par page : {linesPerPage})\n");
                Console.WriteLine("NO\tNom\tPrénom\tNoteCC\tNoteDevoir\tMoyenne");
                Console.WriteLine("-------------------------------------------------------------");

                int startIndex = (currentPage - 1) * linesPerPage;
                int endIndex = Math.Min(startIndex + linesPerPage, total);

                for (int idx = startIndex; idx < endIndex; idx++)
                {
                    var kvp = lstEtudiants.Values[idx];
                    float moyenne = ComputeMoyenne(kvp);
                    Console.WriteLine($"{kvp.NO}\t{kvp.Nom}\t{kvp.PréNom}\t{kvp.noteCC:0.##}\t{kvp.noteDevoir:0.##}\t{moyenne:0.##}");
                }

                Console.WriteLine("\nMoyenne de la classe : {0:0.##}", classAverage);
                Console.WriteLine("Options : (N) suivante, (P) précédente, (Q) quitter. Appuyez sur la touche correspondante.");
                var key = Console.ReadKey(intercept: true).Key;
                if (key == ConsoleKey.N)
                {
                    if (currentPage < totalPages) currentPage++;
                }
                else if (key == ConsoleKey.P)
                {
                    if (currentPage > 1) currentPage--;
                }
                else if (key == ConsoleKey.Q || key == ConsoleKey.Escape)
                {
                    break;
                }
            }

            Console.WriteLine("Fin du programme. Appuyez sur Entrée pour terminer.");
            Console.ReadLine();
        }

        static float ComputeMoyenne(Etudiant e)
        {
            return e.noteDevoir * 0.67f + e.noteCC * 0.33f;
        }

        static string ReadString(string prompt)
        {
            string s;
            do
            {
                Console.Write(prompt + ": ");
                s = Console.ReadLine()?.Trim();
            } while (string.IsNullOrEmpty(s));
            return s;
        }

        static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue, int? defaultValue = null)
        {
            while (true)
            {
                Console.Write(prompt + ": ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input) && defaultValue.HasValue) return defaultValue.Value;
                if (int.TryParse(input, out int res))
                {
                    if (res < min || res > max)
                    {
                        Console.WriteLine($"Valeur hors intervalle [{min},{max}].");
                        continue;
                    }
                    return res;
                }
                Console.WriteLine("Entrée non valide. Veuillez entrer un entier.");
            }
        }

        static long ReadLong(string prompt)
        {
            while (true)
            {
                Console.Write(prompt + ": ");
                string input = Console.ReadLine();
                if (long.TryParse(input, out long res)) return res;
                Console.WriteLine("Entrée non valide. Veuillez entrer un nombre entier (NO).");
            }
        }

        static float ReadFloat(string prompt)
        {
            while (true)
            {
                Console.Write(prompt + ": ");
                string input = Console.ReadLine();
                if (float.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out float res) ||
                    float.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out res))
                {
                    if (res < 0 || res > 20)
                    {
                        Console.WriteLine("La note doit être entre 0 et 20.");
                        continue;
                    }
                    return res;
                }
                Console.WriteLine("Entrée non valide. Veuillez entrer un nombre (ex : 12.5). Utilisez '.' ou ',' selon votre locale.");
            }
        }
    }
}
