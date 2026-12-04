namespace ThronesOfMyth
{
    /// <summary>
    /// Presentation labels that keep march slots distinct from troop counts.
    /// Values must come from server fields (activeMarches / marchSlots / formation or army troops).
    /// </summary>
    public static class MarchCopy
    {
        public static string Deployed(int activeMarches, int marchSlots)
            => activeMarches + "/" + marchSlots + " marches deployed";

        public static string Selected(int troops)
            => troops.ToString("N0") + " troops selected";

        public static string RailHeader(int activeMarches, int marchSlots)
            => "Marches\n" + activeMarches + "/" + marchSlots + " deployed";

        public static string HudHeader(int activeMarches, int marchSlots)
            => "MARCHES  " + activeMarches + " / " + marchSlots + " deployed";

        public static string MarchesPage(string ageName, int activeMarches, int marchSlots)
            => (ageName ?? "") + " · " + Deployed(activeMarches, marchSlots);

        public static string FormationSubtitle(int activeMarches, int marchSlots, int selectedTroops)
            => Deployed(activeMarches, marchSlots) + " · " + Selected(selectedTroops);

        public static string FieldTroops(int troops)
            => troops.ToString("N0") + " troops";
    }
}
