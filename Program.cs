using System.Text.Json;
// DTO classes
public class MyData
{


    public int status { get; set; }
    public string request_time { get; set; } = string.Empty;
    public int body_bytes_sent { get; set; }

}

// APplication Layer
internal class Program
{
    private const string Path = "Data/requests.log";
    private const string sortByParam = "\"request_time\"";

    private static void Main(string[] args)
    {

        var lines = File.ReadLines(Path);

        foreach (var line in lines)
        {
            var singleObj = JsonSerializer.Deserialize<MyData>(line);
            if (singleObj != null)
                Console.WriteLine($"request_time = {singleObj.request_time}");
        }
    }

}
