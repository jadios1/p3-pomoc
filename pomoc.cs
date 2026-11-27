pomocne funkcje:







public class FileFinder(IFileSystem fs)
{
    public List<IFileInfo> FindAll(string root, params Func<IFileInfo, bool>[] predicates)
    {
        var result = new List<IFileInfo>();
        foreach (var f in fs.DirectoryInfo.New(root).EnumerateFiles("*", SearchOption.AllDirectories))
            if (predicates.All(p => p(f)))
                result.Add(f);
        return result;
    }
}




public override void Write(byte[] buffer, int offset, int count)
{
    var copy = new byte[count];
    Array.Copy(buffer, offset, copy, 0, count);

    for (int i = 0; i < count; i++)
        if (copy[i] >= 'a' && copy[i] <= 'z')
            copy[i] -= 32;

    inner.Write(copy, 0, count);
}



public override int Read(byte[] buffer, int offset, int count)
{
    int n = inner.Read(buffer, offset, count);    // 1. weź bajty z warstwy pod spodem

    for (int i = offset; i < offset + n; i++)     // 2. tylko PRAWDZIWE bajty: do offset + n
    {
        if (buffer[i] >= 'a' && buffer[i] <= 'z')
            buffer[i] -= 32;
    }

    return n;                                     // 4. oddaj w górę, ile bajtów jest
}

// istnienie / usuwanie / kopiowanie
File.Exists(path)                     // bool
File.Delete(path)
File.Copy(src, dst, overwrite: true)
File.Move(src, dst)

// czytanie całości (najprościej)
string   text  = File.ReadAllText(path);     // cały plik → jeden string
string[] lines = File.ReadAllLines(path);    // cały plik → tablica linii
byte[]   bytes = File.ReadAllBytes(path);    // cały plik → bajty
IEnumerable<string> l = File.ReadLines(path);// linie leniwie (przy foreach)

// pisanie całości
File.WriteAllText(path, "tekst");            // tworzy/nadpisuje
File.WriteAllLines(path, lines);
File.AppendAllText(path, "dopisz na koniec");

// strumienie (gdy chcesz czytać/pisać po kawałku albo opakować dekoratorem)
FileStream r = File.OpenRead(path);          // do czytania
FileStream w = File.Create(path);            // do pisania (tworzy/nadpisuje)
FileStream o = File.Open(path, FileMode.Append);

// info
File.GetLastWriteTime(path)





  
//directory
Directory.Exists(path)
Directory.CreateDirectory(path)              // nic nie robi, jeśli już jest
Directory.Delete(path, recursive: true)
Directory.GetCurrentDirectory()              // skąd liczą się ścieżki względne

// listowanie: zwraca ŚCIEŻKI jako stringi
Directory.GetFiles(path)                     // tablica, od razu
Directory.EnumerateFiles(path)               // leniwie
Directory.EnumerateFiles(path, "*.md")       // z wzorcem
Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories)  // rekurencyjnie
Directory.EnumerateDirectories(path)


var f = new FileInfo(path);
f.Name  f.FullName  f.Extension  f.Length  f.LastWriteTime  f.Exists  f.DirectoryName
f.OpenRead()   f.Delete()

var d = new DirectoryInfo(path);
d.Name  d.FullName  d.Exists  d.Parent
d.EnumerateFiles("*", SearchOption.AllDirectories)   // zwraca FileInfo, nie stringi
d.EnumerateDirectories()


File.ReadLines(path).Count().

  
  using var writer = new StreamWriter("out.txt");   // tworzy/nadpisuje plik
writer.WriteLine("pierwsza linia");
writer.Write("bez nowej linii");
// using zamknie writer na końcu, a wtedy tekst NA PEWNO trafi do pliku


public event EventHandler? Completed;
protected virtual void OnCompleted() => Completed?.Invoke(this, EventArgs.Empty);


public class ProgressEventArgs(int processed, int total) : EventArgs
{
    public int Processed { get; } = processed;
    public int Total { get; } = total;
    public double Fraction => Total == 0 ? 1.0 : (double)Processed / Total;   // liczone na bieżąco
}

// w pętli, po każdym pliku:
OnProgressChanged(new ProgressEventArgs(i + 1, files.Count));



public sealed class Reporter : IDisposable
{
    private readonly FileFinder _finder;

    public Reporter(FileFinder finder)
    {
        _finder = finder;
        _finder.FileMatched += OnFileMatched;        // zapisz się w konstruktorze
    }

    private void OnFileMatched(object? sender, FileMatchedEventArgs e)
        => Console.WriteLine($"Znaleziono: {e.File.Name}");

    public void Dispose() => _finder.FileMatched -= OnFileMatched;   // wypisz się w Dispose
}

// użycie:
using var reporter = new Reporter(finder);




//do dekoratqora
protected override void Dispose(bool disposing)
{
    if (disposing) inner.Dispose();   // zamknij strumień pod spodem
    base.Dispose(disposing);          // posprzątaj część odziedziczoną po Stream
}
