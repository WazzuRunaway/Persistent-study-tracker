namespace Persistent_Study_Tracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter working path. Leave empty to use standart one: ");

            string path = Console.ReadLine();


            if (string.IsNullOrWhiteSpace(path))
            {
                path = Path.Combine(AppContext.BaseDirectory, "Data", "study_sessions.json");
            }

            path = Path.GetFullPath(path);
            
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);

            MenuHandler menuHandler = new MenuHandler(path);
            menuHandler.MainMenu();
        }
    }
}
