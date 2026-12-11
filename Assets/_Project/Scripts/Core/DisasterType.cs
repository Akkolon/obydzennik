namespace Obydzennik
{
    public enum DisasterType
    {
        Sickness,
        CattlePlague,
        Drought
    }

    public static class DisasterNames
    {
        public static string Get(DisasterType type) => type switch
        {
            DisasterType.Sickness => "Хворь",
            DisasterType.CattlePlague => "Мор скота",
            DisasterType.Drought => "Засуха",
            _ => type.ToString()
        };
    }
}
