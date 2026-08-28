namespace GestionInfirmerie.ViewModels
{
    public class StatsParJourViewModel
    {
        public List<string> Labels { get; set; } = new();
        public List<int> Accidents { get; set; } = new();
        public List<int> Incidents { get; set; } = new();
        public List<int> Visites { get; set; } = new();
    }
}