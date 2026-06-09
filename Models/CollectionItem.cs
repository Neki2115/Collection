namespace Collection.Models;

public class CollectionItem
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public string Serialize()
    {
        return $"{Name}|{Description}";
    }

    public static CollectionItem Deserialize(string data)
    {
        var parts = data.Split('|');
        return new CollectionItem
        {
            Name = parts.Length > 0 ? parts[0] : string.Empty,
            Description = parts.Length > 1 ? parts[1] : string.Empty
        };
    }
}
