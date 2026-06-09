using System.Collections.ObjectModel;

namespace Collection.Models;

public class MyCollection
{
    public string Title { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public ObservableCollection<CollectionItem> Items { get; set; } = new();

    public string Serialize()
    {
        string result = $"#Title:{Title}\n#Type:{Type}\n#Items:";
        foreach (var item in Items)
            result += "\n" + item.Serialize();
        return result;
    }

    public static MyCollection Deserialize(string text)
    {
        var lines = text.Split('\n');
        var collection = new MyCollection();

        int i = 0;
        for (; i < lines.Length; i++)
        {
            if (lines[i].StartsWith("#Title:"))
                collection.Title = lines[i].Substring(7).Trim();
            else if (lines[i].StartsWith("#Type:"))
                collection.Type = lines[i].Substring(6).Trim();
            else if (lines[i].StartsWith("#Items:"))
            {
                i++;
                break;
            }
        }
        for (; i < lines.Length; i++)
        {
            if (!string.IsNullOrWhiteSpace(lines[i]))
                collection.Items.Add(CollectionItem.Deserialize(lines[i].Trim()));
        }
        return collection;
    }
}
