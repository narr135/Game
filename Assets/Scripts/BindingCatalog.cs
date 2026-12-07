public readonly struct BindingRow
{
    public readonly string Map;
    public readonly string Action;
    public readonly int Index;
    public readonly string Label;

    public BindingRow(string map, string action, int index, string label)
    {
        Map = map;
        Action = action;
        Index = index;
        Label = label;
    }
}

public static class BindingCatalog
{
    public static readonly BindingRow[] RebindRows =
    {
        new BindingRow("Player1", "Move", 1, "P1 Move Left"),
        new BindingRow("Player1", "Move", 2, "P1 Move Right"),
        new BindingRow("Player1", "Jump", 0, "P1 Jump"),
        new BindingRow("Player1", "Fire", 0, "P1 Fire"),

        new BindingRow("Player2", "Move", 1, "P2 Move Left"),
        new BindingRow("Player2", "Move", 2, "P2 Move Right"),
        new BindingRow("Player2", "Jump", 0, "P2 Jump"),
        new BindingRow("Player2", "Fire", 0, "P2 Fire"),
    };

    public static readonly BindingRow[] Player1GuideRows =
    {
        new BindingRow("Player1", "Move", 1, "Run Left"),
        new BindingRow("Player1", "Move", 2, "Run Right"),
        new BindingRow("Player1", "Jump", 0, "Jump"),
        new BindingRow("Player1", "Fire", 0, "Fire"),
    };

    public static readonly BindingRow[] Player2GuideRows =
    {
        new BindingRow("Player2", "Move", 1, "Run Left"),
        new BindingRow("Player2", "Move", 2, "Run Right"),
        new BindingRow("Player2", "Jump", 0, "Jump"),
        new BindingRow("Player2", "Fire", 0, "Fire"),
    };
}
