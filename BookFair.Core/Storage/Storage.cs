using System.Collections.Generic;
using System.IO;                   
using BookFair.Core.Serialization; 


namespace BookFair.Core.Storage;
public class Storage<T> where T : ISerializable, new()
{
    private readonly string _filePath;
    private readonly Serializer<T> _serializer = new();

    public Storage(string fileName) 
    {
        char sep = Path.DirectorySeparatorChar;

        string dataDir = ".." + sep + ".." + sep + ".." + sep + ".." + sep + "BookFair.Core" + sep + "Data";

        if (!Directory.Exists(dataDir))
            Directory.CreateDirectory(dataDir);

        _filePath = dataDir + sep + fileName;

        // ukoliko fajl ne postoji napravi novi fajl i
        // zatvori stream za pisanje u fajl
        if (!File.Exists(_filePath))
        {
            FileStream fs = File.Create(_filePath);
            fs.Close();
        }

    }

    public List<T> Load()
    {

        IEnumerable<string> lines = File.ReadLines(_filePath);
        List<T> objects = _serializer.FromCSV(lines);

        return objects;
    }

    public void Save(List <T> objects) 
    {
        string serialized = _serializer.ToCSV(objects);
        using (StreamWriter streamWriter = new StreamWriter(_filePath))
        {
            streamWriter.Write(serialized);
        }
    }

}
