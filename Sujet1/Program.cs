using Sujet1.Classes;

Chaise chaise1 = new Chaise();

chaise1.Color = "Bleu";
chaise1.NumberOfLegs = 5;
chaise1.Material = "Metal";

Chaise chaise2 = new Chaise(3, "Rouge", "Plastique");

Console.WriteLine(chaise1.ToString());
Console.WriteLine(chaise2.ToString());



