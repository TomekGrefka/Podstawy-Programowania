Console.Write("Podaj liczbę: ");
int n = int.Parse(Console.ReadLine());

int cyfry = 0;
int suma = 0;
while (n > 0)
{
    suma += n % 10;
    cyfry++;
    n /= 10;
}

Console.WriteLine("Liczba cyfr: " + cyfry);
Console.WriteLine("Suma cyfr: " + suma);