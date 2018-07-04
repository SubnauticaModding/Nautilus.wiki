using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Wiki_app
{
    public static class Program
    {
        public static List<WikiPage> wikiPages = new List<WikiPage>();

        public const string folderPath = @"D:\Subnautica Mods\SMLHelper.wiki";
        public const string categoriesPath = @"\categories.smlwiki";
        public const string sidebarPath = @"\_Sidebar.md";

        public static void Main(string[] args)
        {
            try
            {
                wikiPages.Clear();
                string[] files = Directory.GetFiles(folderPath);
                files = files.Where(file => file.EndsWith(".md")).ToArray();
                foreach (string file in files)
                {
                    Console.WriteLine("Adding wiki page: " + file);
                    WikiPage wikiPage = new WikiPage(file);
                    wikiPages.Add(wikiPage);
                }
                List<string> sidebarLines = new List<string>
                {
                    "<!--",
                    "@ ID: Sidebar",
                    "@ Category: Hidden",
                    "-->",
                    "",
                    "## SMLHelper Wiki"
                };
                Console.WriteLine("Sorting categories...");
                WikiPage.categories.Sort((a, b) => a.Item2.CompareTo(b.Item2));
                List<WikiPage> pages = new List<WikiPage>();
                Console.WriteLine("PASS");
                bool firstpass = true;
                foreach ((string, int) category in WikiPage.categories)
                {
                    if (!firstpass)
                        sidebarLines.Add("***");
                    firstpass = false;
                    if (category.Item2 == -1) continue;
                    sidebarLines.Add("### " + category.Item1);
                    if (WikiPage.categoryPages.TryGetValue(category.Item1, out pages))
                        foreach (WikiPage page in pages)
                            sidebarLines.Add($"* [{page.Name}](./{page.LinkPath})");
                    else
                        Console.WriteLine("Couldn't get pages");
                }
                File.WriteAllLines(folderPath + sidebarPath, sidebarLines);
                Console.ReadKey();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
                Console.ReadKey();
            }
        }

        public static int GetPriority(this string category)
        {
            try
            {
                string[] categoryLines = File.ReadAllLines(folderPath + categoriesPath);
                foreach (string line in categoryLines)
                {
                    line.Trim().Trim('@').Trim();
                    if (line.StartsWith(category))
                    {
                        string[] splits = line.Split(new char[] { ':' }, 2);
                        if (!int.TryParse(splits[1], out int priority))
                        {
                            Console.WriteLine($"[ERROR] CATEGORY PRIORITY NOT SET CORRECTLY FOR: \"{category}\"");
                        }
                        else
                        {
                            return priority;
                        }
                    }
                }
                return -1;
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
                Console.ReadKey();
                return int.MinValue;
            }
        }
    }

    public class WikiPage
    {
        public static List<(string, int)> categories = new List<(string, int)>();
        public static Dictionary<string, List<WikiPage>> categoryPages = new Dictionary<string, List<WikiPage>>();
        public static Dictionary<string, string> ids = new Dictionary<string, string>();

        public string Name;
        public string FullName;
        public string Path;
        public string LinkPath;

        public string ID;
        public string Category;

        public WikiPage(string path)
        {
            try
            {
                Path = path;
                FullName = path.Substring(Program.folderPath.Length + 1);
                int index = FullName.LastIndexOf(".");
                Name = FullName.Substring(0, index);
                LinkPath = Name.Replace(' ', '-');

                string[] rawLines = File.ReadAllLines(path);
                string[] parsedLines = rawLines.Where(line => line.Trim().StartsWith("@")).ToArray();
                Dictionary<string, string> dataLines = new Dictionary<string, string>();
                foreach (string parsedLine in parsedLines)
                {
                    string line = parsedLine.Trim().Trim('@').Trim();
                    string[] splits = line.Split(new char[] { ':' }, 2);
                    dataLines.Add(splits[0].Trim(), splits[1].Trim());
                }
                dataLines.TryGetValue("ID", out ID);
                dataLines.TryGetValue("Category", out Category);

                int priority = Category.GetPriority();
                if (!categories.Contains((Category, priority)))
                {
                    Console.WriteLine($"[WARNING] CATEGORY PRIORITY NOT DEFINED FOR: \"{Category}\"");
                    string[] lines = File.ReadAllLines(Program.folderPath + Program.categoriesPath);
                    List<string> linesList = lines.ToList();
                    linesList.Add($"{Category}: -1");
                    lines = linesList.ToArray();
                    File.WriteAllLines(Program.folderPath + Program.categoriesPath, lines);
                    categories.Add((Category, priority));
                }
                if (ids.TryGetValue(ID, out string y))
                {
                    Console.WriteLine($"[ERROR] ID IS USED MULTIPLE TIMES: \"{ID}\"");
                }
                else
                {
                    ids.Add(ID, LinkPath);
                }
                if (categoryPages.TryGetValue(Category, out List<WikiPage> pages))
                {
                    pages.Add(this);
                    categoryPages.Remove(Category);
                    categoryPages.Add(Category, pages);
                }
                else
                {
                    categoryPages.Add(Category, new List<WikiPage>() { this });
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
                Console.ReadKey();
            }
        }
    }
}