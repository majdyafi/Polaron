using System.Text.Json;
// DTO classes
public class MyData
{


    public int status { get; set; }
    public double request_time { get; set; }
    public int body_bytes_sent { get; set; }

}

// APplication Layer
internal class Program
{
    private const string Path = "Data/requests.log";
    private const string sortByParam = "\"request_time\"";
    private static SortedList<string, double> sortedRquests = new();

    private static void Main(string[] args)
    {

        var lines = File.ReadLines(Path);

        foreach (var line in lines)
        {
            var singleObj = JsonSerializer.Deserialize<MyData>(line);
            if (singleObj != null)
                sortedRquests.Add(Guid.NewGuid().ToString(), singleObj.request_time);
        }

        var n = 10;
        var count = Math.Min(n, sortedRquests.Count);
        for (var i = sortedRquests.Count - 1; i >= sortedRquests.Count - count; i--)
        {
            Console.WriteLine(sortedRquests.Values[i]);
        }
    }

}
