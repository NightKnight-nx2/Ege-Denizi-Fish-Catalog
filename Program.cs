using Project3.Services;
using Project3.UI;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var yonetici = new BalikYonetici("baliklar.txt");

try
{
    yonetici.DosyadanYukle();
}
catch (FileNotFoundException ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"HATA: {ex.Message}");
    Console.ResetColor();
    Console.WriteLine("Uygulama başlatılamadı. Lütfen 'baliklar.txt' dosyasını çalışma dizinine ekleyin.");
    Console.WriteLine($"Beklenen konum: {Path.GetFullPath("baliklar.txt")}");
    Console.WriteLine();
    Console.WriteLine("Devam etmek için ENTER'a basın...");
    Console.ReadLine();
    return;
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Beklenmedik hata: {ex.Message}");
    Console.ResetColor();
    Console.ReadLine();
    return;
}

var ui = new ConsoleUI(yonetici);
ui.Calistir();
