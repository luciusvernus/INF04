
Console.WriteLine("Ile wygenerować losowań?");
Random rnd = new Random();

if (!int.TryParse(Console.ReadLine(), out int liczbaZestawow) || liczbaZestawow <= 0)
{
    Console.WriteLine("Podaj prawidłową dodatnią liczbę.");
    return;
}

Console.WriteLine("Zestawy wygenerowanych liczb: ");
int[,] Losowania = new int[liczbaZestawow, 6];
int[] liczby = new int[49];

for (int i = 0; i < liczbaZestawow; i++)
{
    Console.Write("Losowanie " + (i + 1) + ": ");
    for (int j = 0; j < 6; j++)
    {
        Losowania[i, j] = rnd.Next(1, 50); 
        Console.Write(Losowania[i, j] + " ");
        liczby[Losowania[i, j] - 1]++;

    }
    Console.WriteLine();
}

WyswietlStatystyki(liczby);

/*
**********************************************
nazwa funkcji: WyswietlStatystyki
opis funkcji: Wyświetla, ile razy każda liczba została wylosowana.
parametry: liczby - tablica zawierająca liczbę wystąpień poszczególnych liczb

zwracany typ i opis: void - funkcja nie zwraca żadnej wartości
autor: Lucjan Reiter
***********************************************
*/
void WyswietlStatystyki(int[] liczby)
{
    for (int i = 0; i < liczby.Length; i++)
    {
        Console.WriteLine("Liczba " + (i + 1) + " wylosowana " + liczby[i] + " razy.");
    }
}

