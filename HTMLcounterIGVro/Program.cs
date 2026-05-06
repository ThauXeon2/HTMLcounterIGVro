namespace HTMLcounterIGVro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<C_> list = FileManager.FileLoader("test.html");
            var longest = list.MaxBy(x => x.Extra.Length);
            longest.LongestExtra = true;
            foreach (var x in list)
            {
                Console.WriteLine(x);
            }
            Dictionary<string, int> dict = new();
            foreach (var x in list)
            {
                if (dict.ContainsKey(x.TagType))
                {
                    dict[x.TagType]++;
                }
                else
                {
                    dict.Add(x.TagType, 1);
                }
            }
            var write = dict.Select(x => new { TagType = x.Key, Count = x.Value }).Distinct().ToList();
            Console.WriteLine("\n-----------------------------");
            foreach (var x in write)
            {
                Console.WriteLine($"\nTagType: {x.TagType}\nCount: {x.Count}");
            }
        }
    }
}
