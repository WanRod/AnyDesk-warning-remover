namespace AnyDeskCleaner;

public class AnyDeskCleaner
{
    public static void Main()
    {
        Console.WriteLine("--- Iniciando Limpeza do AnyDesk ---");

        try
        {
            string configFileName = "arquivos-protegidos.txt";
            string configFilePath = Path.Combine(AppContext.BaseDirectory, configFileName);

            if (!File.Exists(configFilePath))
            {
                Console.WriteLine($"ERRO: Arquivo de configuração '{configFileName}' não encontrado.");
                return;
            }

            string[] exceptions = File.ReadAllLines(configFilePath);

            exceptions = [.. exceptions.Where(line => !string.IsNullOrWhiteSpace(line))];

            if (exceptions.Length != 0)
            {
                Console.WriteLine($"Itens protegidos carregados: {string.Join(", ", exceptions)}");
            }

            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string anydeskPath = Path.Combine(appDataPath, "AnyDesk");

            Console.WriteLine($"\nVerificando a pasta: {anydeskPath}");

            if (!Directory.Exists(anydeskPath))
            {
                Console.WriteLine("AVISO: A pasta do AnyDesk não foi encontrada.");
                return;
            }

            Console.WriteLine("\nRemovendo arquivos...");
            foreach (string filePath in Directory.GetFiles(anydeskPath))
            {
                string fileName = Path.GetFileName(filePath);
                if (!exceptions.Contains(fileName, StringComparer.OrdinalIgnoreCase))
                {
                    try { File.Delete(filePath); Console.WriteLine($" - Deletado: {fileName}"); }
                    catch (Exception ex) { Console.WriteLine($"   ERRO ao deletar {fileName}: {ex.Message}"); }
                }
                else { Console.WriteLine($" - Ignorado: {fileName}"); }
            }

            Console.WriteLine("\nRemovendo pastas...");
            foreach (string dirPath in Directory.GetDirectories(anydeskPath))
            {
                string dirName = new DirectoryInfo(dirPath).Name;
                if (!exceptions.Contains(dirName, StringComparer.OrdinalIgnoreCase))
                {
                    try { Directory.Delete(dirPath, true); Console.WriteLine($" - Deletada: {dirName}"); }
                    catch (Exception ex) { Console.WriteLine($"   ERRO ao deletar {dirName}: {ex.Message}"); }
                }
                else { Console.WriteLine($" - Ignorada: {dirName}"); }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nERRO FATAL: {ex.Message}");
        }

        Console.WriteLine("\n--- Limpeza concluída ---");

        Thread.Sleep(2000);
    }
}