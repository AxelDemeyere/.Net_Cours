using Sujet3.Classes;

Pendu jeu = new Pendu("Programmation", 15);

while (!jeu.EstGagne() && !jeu.EstPerdu())
{
    jeu.AfficherEtat();
    Console.Write("Devinez une lettre: ");
    char lettre = Console.ReadLine()[0];
    jeu.DevinerLettre(lettre);
}