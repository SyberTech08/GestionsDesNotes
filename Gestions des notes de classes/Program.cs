using System.ComponentModel.Design;

namespace Gestions_des_notes_de_classes
{
    internal class Program
    {
      
            //Saisir le nombre total d'eleves
            static int SaisirNombreEleves()
            {

                int nombreEleves;

                while (true)
                {
                    Console.Write("Donner le nombre d'eleve: ");

                    // Verifier que l utilisateur est un nbr postif 
                    if (int.TryParse(Console.ReadLine(), out nombreEleves) && nombreEleves > 0)
                    {
                        return nombreEleves;
                    }
                    Console.WriteLine("Entrer invalide. Veuiller entrer un " +
                        "nombre positif.");

                }

            }

        // Entrer les notes des eleves
        static List<double> NotesEleve(int nombreEleves,List<string>noms)
        {
            List<double> notes = new List<double>();

            Console.WriteLine($"\nSaisie des notes pour{nombreEleves} eleve");

            for (int i = 0; i < nombreEleves; i++)
            {
                Console.Write($"Nom de l'eleve{i + 1} : ");
                string nom = Console.ReadLine();
                noms.Add(nom);

                while (true)
                {
                    Console.Write($"Note de l'eleve{i + 1}: ");
                    if (double.TryParse(Console.ReadLine(), out double note))
                    {
                        //verification de la note entre 0 et 20
                        if (note >= 0 && note <= 20)
                        {
                            notes.Add(note);
                            break;
                        }
                        else
                        {
                          
                            Console.WriteLine("La note doit etre entre 0 et 20.");
                        }
                        
                    
                    }
                    else
                    {
                        Console.WriteLine("Entrée invalide. Veuillez entrer un nombre.");
                    }
                }  

                
            }
            return notes;
        }
        //MOYENNE DES NOTES;
        static double CalculeMoyenne(List<double> notes)
        {
            double total = 0;

            for(int i = 0; i < notes.Count; i++)
            {
                total += notes[i];
            }
            return total / notes.Count;

        }

        // NOTE MAX
        static double CalculeMax(List<double> note)
        {
            double max = note[0];

            for (int i = 1; i < note.Count; i++)
            {
                if(note[i] > max)
                {
                    max = note[i];
                }

            }
            return max;
        }

        //NOTES MIN 
        static Double CalculeMin(List<double> notes)
        {
            double min = notes[0];
            for(int i = 1; i < notes.Count; i++)
            {
                if (notes[i] < min)
                {
                    min = notes[i];
                }

            }
            return min;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Gestion des notes\n");
            int nbEleves = SaisirNombreEleves();

            List<string> noms = new List<string>();
            List<double> notes = NotesEleve(nbEleves, noms);

            double moyenne = CalculeMoyenne(notes);
            double max = CalculeMax(notes);
            double min = CalculeMin(notes);

            Console.WriteLine("\nResultats");
            Console.WriteLine($"Nombre de notes: {notes.Count}");

            Console.WriteLine("Note saisis: ");
            for (int i = 0; i < notes.Count; i++) 
            {
                Console.WriteLine($"{noms[i]}: {notes[i]}"); // {notes[i]
            }
            Console.WriteLine($"\nMoyenne general: {moyenne}");
            Console.WriteLine($"Meilleur note: {max}");
            Console.WriteLine($"Faible note: {min}");
        }
    }
}
