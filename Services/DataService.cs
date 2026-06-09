using System.Collections.ObjectModel;
using System.IO;
using System.Diagnostics;
using Microsoft.Maui.Storage;
using Collection.Models;

namespace Collection.Services;

public static class DataService
{
    static readonly string DataFolder = InitializeDataFolder();

    public static ObservableCollection<MyCollection> Collections { get; } = new();

    static DataService()
    {
        if (!Directory.Exists(DataFolder))
            Directory.CreateDirectory(DataFolder);

        Debug.WriteLine($"Data folder path: {DataFolder}");
    }

    public static void Load()
    {
        Collections.Clear();
        if (!Directory.Exists(DataFolder))
            return;

        foreach (var file in Directory.GetFiles(DataFolder, "*.txt"))
        {
            var text = File.ReadAllText(file);
            Collections.Add(MyCollection.Deserialize(text));
        }
    }

    public static void Save(MyCollection collection)
    {
        var safeName = string.Join("_", collection.Title.Split(Path.GetInvalidFileNameChars()));
        var filePath = Path.Combine(DataFolder, safeName + ".txt");
        File.WriteAllText(filePath, collection.Serialize());
    }

    static string InitializeDataFolder()
    {
        try
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                var logicExisting = Path.Combine(dir.FullName, "Logic");
                if (Directory.Exists(logicExisting))
                {
                    if (CanWriteTo(logicExisting))
                        return logicExisting;
                }

                var csproj = Path.Combine(dir.FullName, "Collection.csproj");
                var sln = Path.Combine(dir.FullName, "Collection.sln");
                if (File.Exists(csproj) || File.Exists(sln))
                {
                    var logicPath = Path.Combine(dir.FullName, "Logic");
                    try
                    {
                        Directory.CreateDirectory(logicPath);
                        if (CanWriteTo(logicPath))
                            return logicPath;
                    }
                    catch { }
                }

                dir = dir.Parent;
            }
        }
        catch
        {
        }
        try
        {
            var exeLogic = Path.Combine(AppContext.BaseDirectory, "Logic");
            Directory.CreateDirectory(exeLogic);
            if (CanWriteTo(exeLogic))
                return exeLogic;
        }
        catch
        {
        }

        try
        {
            var appDataLogic = Path.Combine(FileSystem.AppDataDirectory, "Logic");
            Directory.CreateDirectory(appDataLogic);
            return appDataLogic;
        }
        catch
        {
            return Path.Combine(AppContext.BaseDirectory, "Logic");
        }
    }

    static bool CanWriteTo(string path)
    {
        try
        {
            Directory.CreateDirectory(path);
            var testFile = Path.Combine(path, ".writeTest");
            File.WriteAllText(testFile, "test");
            File.Delete(testFile);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
