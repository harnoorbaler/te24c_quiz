int points = 0;
Console.WriteLine("Tjena, välkommen till Harnoors fotbolls frågesport");

Console.WriteLine(" 1) Hur många ballon d'or har Lionel Messi vunnit?");
Console.WriteLine("a) 10st b) 4st c) 8st ");
string answer1 = Console.ReadLine();
if (answer1 == "c")
{
    points++;
    Console.WriteLine("Rätt svar :)");
}
else
{
    Console.WriteLine("Fel svar :(");
}

Console.WriteLine("vi går vidare till nästa fråga");
Console.WriteLine("2: Hur många ballon d'or har Cristiano Ronaldo vunnit?");
Console.WriteLine("a) 8st b) 4st c) 5st");
String svar2 = Console.ReadLine();
if (svar2 == "c")
{
    points++;
    Console.WriteLine("Rätt Svar :)");
}
else
{
    Console.WriteLine("Fel svar :(");
}

Console.WriteLine("3: Vem vann VM 2018?");
Console.WriteLine("a) Tyskland b) Frankrike c)Brasilien");
string svar3 = Console.ReadLine();
if (svar3 == "b")
{
    points++;
    Console.WriteLine("Rätt svar :)");
}
else
{
    Console.WriteLine("Fel svar :(");
}

Console.WriteLine("Nu går vi till den sista , största och viktigaste frågan av alla frågor");
Console.WriteLine("4: Vem är den största spelaren genom tiderna?");
Console.WriteLine("a) Neymar jr b) Ronaldo  c) Messi ");
string svar4 = Console.ReadLine();
if (svar4 == "a")
{
    points++;
    Console.WriteLine("Rätt svar :)");
}
else
{
    Console.WriteLine("Fel svar :(");
}

Console.WriteLine($"Grattis, du fick {points} poäng");
if (points == 0)
{
    Console.WriteLine("Bra jobbat men du har ingen koll alls");
}
else if (points < 4)
{
    Console.WriteLine("Imponerande, du har ju lite koll på fotbollen");

}
else
{
    Console.WriteLine("WOW! Du har full koll, grattis du fick alla rätt!");
}
Console.ReadLine();