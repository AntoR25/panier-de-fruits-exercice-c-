string[] panier = new string[5];
int count = 0;
int choix = 0;

do
{
    Console.WriteLine("\n--- Menu ---");
    Console.WriteLine("1. Ajouter un fruit");
    Console.WriteLine("2. Retirer un fruit");
    Console.WriteLine("3. Afficher les fruits");
    Console.WriteLine("4. Rechercher un fruit");
    Console.WriteLine("5. Quitter");
    Console.Write("Votre choix : ");

    choix = int.Parse(Console.ReadLine());

    if (choix == 1)
    {
        if (count >= 5)
        {
            Console.WriteLine("Le panier est plein.");
        }
        else
        {
            Console.Write("Entrez le nom du fruit : ");
            string fruit = Console.ReadLine();

            bool existe = false;
            for (int i = 0; i < count; i++)
            {
                if (panier[i] == fruit)
                {
                    existe = true;
                }
            }

            if (existe)
            {
                Console.WriteLine("Ce fruit est déjà dans le panier.");
            }
            else
            {
                panier[count] = fruit;
                count++;
                Console.WriteLine("Fruit ajouté.");
            }
        }
    }
    else if (choix == 2)
    {
        Console.Write("Entrez le nom du fruit à retirer : ");
        string fruit = Console.ReadLine();

        bool trouve = false;
        for (int i = 0; i < count; i++)
        {
            if (panier[i] == fruit)
            {
                trouve = true;
                for (int j = i; j < count - 1; j++)
                {
                    panier[j] = panier[j + 1];
                }
                panier[count - 1] = null;
                count--;
                Console.WriteLine("Fruit retiré.");
                break;
            }
        }

        if (!trouve)
        {
            Console.WriteLine("Fruit non trouvé.");
        }
    }
    else if (choix == 3)
    {
        Console.WriteLine("Fruits dans le panier :");
        if (count == 0)
        {
            Console.WriteLine("Le panier est vide.");
        }
        else
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(panier[i]);
            }
        }
    }
    else if (choix == 4)
    {
        Console.Write("Entrez le fruit à rechercher : ");
        string fruit = Console.ReadLine();

        bool present = false;
        for (int i = 0; i < count; i++)
        {
            if (panier[i] == fruit)
            {
                present = true;
            }
        }

        if (present)
        {
            Console.WriteLine("Le fruit est dans le panier.");
        }
        else
        {
            Console.WriteLine("Le fruit n'est pas dans le panier.");
        }
    }

} while (choix != 5);
