namespace ThronesOfMyth
{
    // Kingdom-map entities no longer use lastKnown stamps. Copy helpers remain for
    // defensive UI paths and private scout/report wording only.
    public static class LandmarkCopy
    {
        // Always false: the kingdom map never draws lastKnown memory markers.
        public static bool ShowRemembered(bool terrainExplored) => false;
        public static string MapLabel(bool terrainExplored, string name) => string.IsNullOrEmpty(name) ? "" : name;
        public static string Compact(bool terrainExplored, string name) => MapLabel(terrainExplored, name);
        public static string Inspection(bool terrainExplored) => terrainExplored
            ? "Explored kingdom ground · public map state"
            : "Concealed ground. Scout before treating any old note as current.";
    }
}
