public static class Loadout
{
    public static readonly string[] Names = { "Mirror", "Garlic Perfume", "Silver Cutlery", "Incense Candle" };
    public static readonly int[] Max = { 1, 3, 3, 3 };
    public static readonly int[] Counts = { 1, 3, 3, 3 };

    public static int Total => Counts[0] + Counts[1] + Counts[2] + Counts[3];
}
