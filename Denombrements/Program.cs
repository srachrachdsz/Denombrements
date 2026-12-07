using System;

namespace Denombrements
{
    class Program
    {
        static void Main(string[] args)
        {
            int choixMenu = 1, nombreTotal = 0, nombreSousEnsemble = 0;
            while (choixMenu != 0)
            {
                // Affichage du menu
                Console.WriteLine("Permutation ...................... 1");
                Console.WriteLine("Arrangement ...................... 2");
                Console.WriteLine("Combinaison ...................... 3");
                Console.WriteLine("Quitter .......................... 0");
                Console.WriteLine();
                Console.Write("Choix :                            ");

                // Contrôle du choix du menu
                try
                {
                    choixMenu = int.Parse(Console.ReadLine());
                }
                catch (FormatException)
                {
                    Console.WriteLine();
                    Console.WriteLine("Veuillez saisir un nombre correspondant aux quatre propositions !");
                    Console.WriteLine();
                    continue;
                }

                if (choixMenu == 1 || choixMenu == 2 || choixMenu == 3)
                {
                    bool saisieTotalValide = false;

                    while (saisieTotalValide == false)
                    {
                        Console.WriteLine();

                        // Saisie du nombre d'éléments à gérer
                        Console.Write("Nombre total d'éléments à gérer = ");

                        try
                        {
                            // Contrôle du nombre d'éléments à gérer
                            nombreTotal = int.Parse(Console.ReadLine());

                            if (nombreTotal < 0)
                            {
                                // Message d'erreur si le nombre est négatif
                                Console.WriteLine();
                                Console.WriteLine("Veuillez saisir un entier positif ou nul !");
                            }
                            else
                            {
                                saisieTotalValide = true;
                            }
                        }
                        catch (FormatException)
                        {
                            // Message d'erreur en cas de format incorrect
                            Console.WriteLine();
                            Console.WriteLine("Veuillez saisir un nombre entier !");
                        }
                    }
                }

                if (choixMenu == 2 || choixMenu == 3)
                {
                    bool saisieSousEnsembleValide = false;

                    while (saisieSousEnsembleValide == false)
                    {
                        Console.WriteLine();

                        // Saisie du sous-ensemble
                        Console.Write("Nombre d'éléments dans le sous-ensemble = ");

                        try
                        {
                            // Contrôle du sous-ensemble
                            nombreSousEnsemble = int.Parse(Console.ReadLine());

                            if (nombreSousEnsemble > nombreTotal || nombreSousEnsemble < 0)
                            {
                                Console.WriteLine();
                                Console.WriteLine("Veuillez saisir un entier compris entre 0 et " + nombreTotal + " !");
                            }
                            else
                            {
                                saisieSousEnsembleValide = true;
                            }
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine();
                            Console.WriteLine("Veuillez saisir un nombre entier !");
                        }
                    }
                }

                switch (choixMenu)
                {
                    case 0:
                        break;
                    case 1:
                        {
                            // Calcul de la permutation
                            long resultatPermutation = 1;
                            for (int k = 1; k <= nombreTotal; k++)
                            {
                                resultatPermutation *= k;
                            }

                            // Affichage du résultat de la permutation
                            Console.WriteLine();
                            Console.WriteLine(nombreTotal + "! = " + resultatPermutation);
                            Console.WriteLine();
                            break;
                        }
                    case 2:
                        {
                            // Calcul de l'arrangement
                            long resultatArrangement = 1;
                            for (int k = (nombreTotal - nombreSousEnsemble + 1); k <= nombreTotal; k++)
                            {
                                resultatArrangement *= k;
                            }

                            // Affichage du résultat de l'arrangement
                            Console.WriteLine();
                            Console.WriteLine("A(" + nombreTotal + "/" + nombreSousEnsemble + ") = " + resultatArrangement);
                            Console.WriteLine();
                            break;
                        }
                    case 3:
                        {
                            // Calcul du numérateur de la combinaison
                            long numerateurCombinaison = 1;
                            for (int k = (nombreTotal - nombreSousEnsemble + 1); k <= nombreTotal; k++)
                            {
                                numerateurCombinaison *= k;
                            }

                            // Calcul du dénominateur de la combinaison
                            long denominateurCombinaison = 1;
                            for (int k = 1; k <= nombreSousEnsemble; k++)
                            {
                                denominateurCombinaison *= k;
                            }

                            // Calcul du résultat de la combinaison
                            long resultatCombinaison = numerateurCombinaison / denominateurCombinaison;

                            // Affichage du résultat de la combinaison
                            Console.WriteLine();
                            Console.WriteLine("C(" + nombreTotal + "/" + nombreSousEnsemble + ") = " + resultatCombinaison);
                            Console.WriteLine();
                            break;
                        }
                    default:
                        {
                            Console.WriteLine();
                            Console.WriteLine("Veuillez saisir un nombre correspondant aux quatre propositions !");
                            Console.WriteLine();
                            break;
                        }
                }
            }
        }
    }
}
