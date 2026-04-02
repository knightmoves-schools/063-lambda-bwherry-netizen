namespace knightmoves;

public class Label{
    Func<string, string> Formatter = (prefix, value) => $"{prefix} - {value}";

    public Formatter LabelFormatter = new Formatter();

    public string FormatAddress(string address){
        return LabelFormatter.Format("US", address);
    }
}
