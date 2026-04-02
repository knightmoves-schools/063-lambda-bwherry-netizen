namespace knightmoves;

public class Label
{
    public Func<string, string, string> LabelFormatter = (prefix, value) => $"{prefix} - {value}";

    public string FormatAddress(string address)
    {
        return LabelFormatter("US", address);
    }
}
