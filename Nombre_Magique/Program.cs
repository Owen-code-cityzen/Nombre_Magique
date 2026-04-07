Console.WriteLine("Bienvenue dans le jeu du nombre magique!");
 int tentative = 0; 
 Random generateur = new Random();
 int leSecret = generateur.Next(1, 11);
 bool gagne = false;
 
while (gagne == false)
{
    tentative++;

    gagne = ComparerNombre(leSecret);
}
Console.WriteLine($"Félicitation,vous avez gagné en {tentative} essais");

Console.WriteLine($"Votre score est de {tentative}");



static int DemanderNombre()
{
    int Nombre = 0;

    const int Max = 10;
    const int Min = 0;

    while( Nombre <= Min || Nombre > Max)
    {
        
        try
        {
            Console.WriteLine("Veuillez entrer un nombre entre 1 et 10");
            Nombre = int.Parse(Console.ReadLine());

            if (Nombre < 1)
            {
                Console.WriteLine("Pas de valeur en dessous de 1");
            }
            else if (Nombre > 10)
            {
                Console.WriteLine("Pas de valeur au dessus de 10");

            }
        }
        catch
        {
            Console.WriteLine("Erreur: s'il vous plait entrer une valeur entre 1 et 10");
        }

    }

    return Nombre;
}
 bool ComparerNombre(int NombreMystere)
{
    int NombreUtilisateur = DemanderNombre();
            if (NombreUtilisateur > NombreMystere)
            {
                Console.WriteLine($"Le nombre magique est inférieur a {NombreUtilisateur}");
                return false;
            }
            else if (NombreUtilisateur < NombreMystere)
            {
                Console.WriteLine($"Le nombre magique est supérieur a {NombreUtilisateur}");
                return false;
            }
    else
    {
        return true;
    }

}



