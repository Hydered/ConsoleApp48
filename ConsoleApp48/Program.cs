using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("URL:");
        string url = Console.ReadLine();

        Console.WriteLine("Путь сохранения:");
        string path = Console.ReadLine();

        try
        {
            await DownloadFile(url, path);
            Console.WriteLine("\nФайл скачан");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    static async Task DownloadFile(string url, string path)
    {
        HttpClient http = new HttpClient();

        var resp = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
        resp.EnsureSuccessStatusCode();

        var len = resp.Content.Headers.ContentLength;

        using (var s = await resp.Content.ReadAsStreamAsync())
        using (var f = new FileStream(path, FileMode.Create))
        {
            byte[] buf = new byte[4096];
            long total = 0;
            int r = 0;

            while ((r = await s.ReadAsync(buf, 0, buf.Length)) > 0)
            {
                await f.WriteAsync(buf, 0, r);
                total += r;

                if (len != null)
                {
                    int p = (int)(total * 100 / len.Value);
                    Console.Write("\r" + p + "%");
                }
                else
                {
                    Console.Write("\rСкачано: " + (total / 1024 / 1024.0).ToString("F2") + " MB");
                }
            }
        }
    }
}
