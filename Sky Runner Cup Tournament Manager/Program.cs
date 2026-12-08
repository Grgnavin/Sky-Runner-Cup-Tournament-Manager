/// <summary>
/// Starts the app. All menus live in TournamentApp.
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        TournamentManager manager = new TournamentManager(new EntrantRepository("entrants.json"));
        TournamentApp app = new TournamentApp(manager);
        app.Run();
    }
}
