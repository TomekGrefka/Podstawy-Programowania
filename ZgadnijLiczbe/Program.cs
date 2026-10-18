Random rng = new Random();

int los = rng.Next(1, 101); //metoda generujaca kolejna liczbe calkowita

int strzal = 0;
while (strzal != los) //petla while konczy sie dopiero po odgadnieciu liczby
{
    Console.Write("Podaj liczbę: ");
    strzal = int.Parse(Console.ReadLine()!);
    if (strzal < los)
    {
        Console.WriteLine("Za mało");
    }
    else if (strzal > los)
    {
        Console.WriteLine("Za dużo");
    }
}

Console.WriteLine("Zgadłeś!");