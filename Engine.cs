using System.Text.RegularExpressions;
namespace AlteradorLetras;

public record Options(int Level, bool Syllables, bool Rhymes, bool Repeats);

public static class Engine
{
    // Cada grupo comparte sentido, género y número. Amplíe aquí el vocabulario.
    static readonly string[] Groups = {
        "bonita hermosa preciosa","bonito hermoso precioso","bonitas hermosas preciosas","bonitos hermosos preciosos",
        "lindo bello","linda bella","lindos bellos","lindas bellas","deseo anhelo","deseas anhelas","desear anhelar",
        "camino sendero","caminos senderos","alegre contento","amor querer","dolor pesar","regalo obsequio",
        "enojo coraje","comenzar empezar","comienzo empiezo","hablar charlar","bailar danzar","andar marchar" };

    const string Vowels = "aeiouáéíóúü";

    // Devuelve cantidad de sílabas, posición del acento desde el final y terminación de rima.
    public static (int Count, int Stress, string Rhyme) Analyze(string word)
    {
        var w = Regex.Replace(word.ToLower(), "([qg])u(?=[eéií])", "$1");
        var nuclei = new List<int>();
        for (int i = 0; i < w.Length; i++)
        {
            if (!Vowels.Contains(w[i])) continue;
            bool joined = i > 0 && Vowels.Contains(w[i - 1]) &&
                ("iuü".Contains(w[i]) || "iuü".Contains(w[i - 1]));
            if (!joined) nuclei.Add(i);
            else if ("aeoáéó".Contains(w[i])) nuclei[^1] = i;
        }
        if (nuclei.Count == 0) return (0, 0, w);
        int n = nuclei.Count;
        int stressed = nuclei.FindIndex(i => "áéíóú".Contains(w[i]));
        if (stressed < 0) stressed = n > 1 && (Vowels.Contains(w[^1]) || w[^1] is 'n' or 's') ? n - 2 : n - 1;
        return (n, n - 1 - stressed, w[nuclei[stressed]..]);
    }

    public static string Transform(string text, Options o)
    {
        var chosen = new Dictionary<string, string>();
        int seen = 0;
        int step = o.Level >= 3 ? 1 : o.Level == 2 ? 2 : 4;
        return Regex.Replace(text, @"\p{L}+", m =>
        {
            var key = m.Value.ToLower();
            var group = Groups.Select(g => g.Split(' ')).FirstOrDefault(g => g.Contains(key));
            if (group == null) return m.Value;
            if (!o.Repeats || !chosen.TryGetValue(key, out var pick))
            {
                pick = seen++ % step == 0 ? group.First(x => x != key) : key;
                chosen[key] = pick;
            }
            var a = Analyze(key); var b = Analyze(pick);
            bool endsLine = Regex.IsMatch(text[(m.Index + m.Length)..], @"^[^\p{L}\r\n]*(\r|\n|$)");
            if (o.Syllables && (a.Count != b.Count || a.Stress != b.Stress)) return m.Value;
            if (o.Rhymes && endsLine && a.Rhyme != b.Rhyme) return m.Value;
            if (m.Value.Length > 1 && m.Value.All(char.IsUpper)) return pick.ToUpper();
            return char.IsUpper(m.Value[0]) ? char.ToUpper(pick[0]) + pick[1..] : pick;
        });
    }
}
