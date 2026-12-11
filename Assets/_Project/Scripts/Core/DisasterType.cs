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
        public static string Key(DisasterType type) => type switch
        {
            DisasterType.Sickness => "disaster.sickness",
            DisasterType.CattlePlague => "disaster.cattle",
            DisasterType.Drought => "disaster.drought",
            _ => type.ToString()
        };

        public static string Get(DisasterType type) => Loc.Get(Key(type));
    }
}
