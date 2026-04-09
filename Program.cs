
Console.WriteLine("Vítej v generátoru názvů fantasy planet!");
Thread.Sleep(1000);
Console.WriteLine("Napiš název nějakého zvířete: ");
string zvire = Console.ReadLine()!;
Console.WriteLine("Napiš svou oblíbenou barvu: ");
string barva = Console.ReadLine()!;
Console.WriteLine("Napiš libovolné číslo: ");
string cislo = Console.ReadLine()!;
while (cislo == "67")
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Tohle číslo ne.");
    Console.ResetColor();

    Console.Write("Napiš jiné číslo: ");
    cislo = Console.ReadLine()!;
}
zvire = zvire.ToUpper();
barva = barva.ToLower();
int delka = zvire.Length + barva.Length;

Thread.Sleep(1000);
Console.Clear();

Console.WriteLine("Vytvářím název planety...");
Thread.Sleep(1500);

string planeta = zvire + "-" + barva + "-" + cislo;

Console.WriteLine("Název planety: " + planeta);
Console.WriteLine("Délka názvu (bez čísel): " + delka + " znaků");