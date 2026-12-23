namespace Persistent_Study_Tracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter working path. Leave empty to use standart one: ");

            string path = Console.ReadLine();

            if (!Directory.Exists("Data"))
                Directory.CreateDirectory("Data");

            if (string.IsNullOrWhiteSpace(path))
                path = Path.Combine(AppContext.BaseDirectory, "Data", "study_sessions.json");


            MenuHandler menuHandler = new MenuHandler(path);
            menuHandler.MainMenu();
        }
    }
}
