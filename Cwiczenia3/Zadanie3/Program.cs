Console.Write("Podaj liczbę: ");
int n = int.Parse(Console.ReadLine());

int odwrotna = 0;
while (n > 0)
{
    odwrotna = odwrotna * 10 + n % 10;
    n /= 10;
}

Console.WriteLine("Liczba odwrotna: " + odwrotna);