string pilihan = "y";

while (pilihan.ToLower() == "y")
{
    int n = int.Parse(Console.ReadLine());
    
    if (n % 2 == 0)
        Console.WriteLine("Genap");
    else
        Console.WriteLine("Ganjil");
    
    Console.WriteLine("\nIngin lagi? (y/n): ");
    pilihan = Console.ReadLine();
}

Console.WriteLine("Program selesai!");

