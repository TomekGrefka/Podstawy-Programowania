Console.Write("Podaj imie: "); //pytanie o imie
    string imie = Console.ReadLine()!; //wykrzyknik omije podkreslenie wynikajace z mozliwosci podania pustej wartosci null

Console.Write("Podaj liczbę A:"); //liczba pierwsza
    double liczbaA = double.Parse(Console.ReadLine()!); //double typ zmiennoprzecinkowy
       

Console.Write("Podaj liczbę B:"); //liczba druga
    double liczbaB = double.Parse(Console.ReadLine()!);
        

Console.Write("Podaj liczbę C:"); //liczba trzecia
    double liczbaC = double.Parse(Console.ReadLine()!);


double srednia = (liczbaA + liczbaB + liczbaC) / 3; //srednia

Console.WriteLine(imie+ ", Twoja średnia to: " +srednia.ToString("F2")); //wyswietlanie tekstu ToString zmienia liczbe na tekst a F2 powoduje zaokgralenie liczby do drugiego miejsca po przecniku

        if(srednia >= 3.00)
            {
                Console.WriteLine("Zaliczone!");
            }
        else
            {
                Console.WriteLine("Niezaliczone");
            }