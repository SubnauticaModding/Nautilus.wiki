using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SMLHelperWikiApp.Extensions;

namespace SMLHelperWikiApp
{
    public static class Program
    {
        public static List<WikiPage> wikiPages = new List<WikiPage>();

        public const string folderPath = @"D:\Subnautica Mods\SMLHelper.wiki";
        public const string categoriesPath = @"\categories.smlwiki";
        public const string oldPath = @"\Misc\Old pages (1.7)";

        public static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("App started");
                wikiPages.Clear();
                List<string> files = Directory.GetFiles(folderPath).ToList();
                files = files.Where(file => file.EndsWith(".md")).ToList();
                List<string> oldFiles = Directory.GetFiles(folderPath + oldPath).ToList();
                oldFiles = oldFiles.Where(file => file.EndsWith(".md")).ToList();
                files.AddRange(oldFiles);
                foreach (string file in files)
                {
                    WikiPage wikiPage = new WikiPage(file);
                    Console.WriteLine($"Adding wiki page: {wikiPage.FileName} at ID: {wikiPage.ID}");
                    wikiPages.Add(wikiPage);
                };
                foreach (WikiPage page in wikiPages)
                {
                    string[] lines = File.ReadAllLines(page.FilePath);
                    foreach (string line in lines)
                    {
                        if (line.Contains("<!--LINK:"))
                        {
                            string subLine = line;
                            for (int i = 1; subLine.Contains("<!--LINK:"); i++)
                            {
                                string requiredID = subLine.Between($"<!--LINK:{i}:", $"::{i}-->");
                                string link = subLine.Between($"::{i}-->", $"<!--ENDLINK:{i}-->");
                                string replaceID = link.Between("(./", ")");
                                string replaceName = link.Between("[", "]");
                                if (requiredID != null)
                                {
                                    foreach (WikiPage _page in wikiPages)
                                    {
                                        if (_page.ID == requiredID)
                                        {
                                            line.Replace(replaceID, _page.LinkPath);
                                            Console.WriteLine($"File: {page.FileName} requested link to ID: {requiredID} and found page: {_page.FileName}");
                                            break;
                                        }
                                        line.Replace(replaceID, "#");
                                        if (!replaceName.Contains($"{{LINK MISSING TO ID: {requiredID.ToUpper()}}}"))
                                            line.Replace(replaceName, replaceName + $"{{LINK MISSING TO ID: {requiredID.ToUpper()}}}");
                                        Console.WriteLine($"File: {page.FileName} requested link to ID: {requiredID} and did not find a page");
                                    }
                                }
                                i++;
                            }
                        }
                    }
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

    public class WikiPage : IWikiPage, IFile
    {
        public static Dictionary<string, string> ids = new Dictionary<string, string>();

        public string FileName { get; private set; }
        public string FileNameWithExtenion { get; private set; }
        public string FilePath { get; private set; }
        public string FileExtension { get; } = ".md";

        public string LinkPath { get; private set; }
        public string ID { get; private set; }


        public WikiPage(string path)
        {
            try
            {
                FilePath = path;
                FileNameWithExtenion = path.Substring(Program.folderPath.Length + 1);
                int index = FileNameWithExtenion.LastIndexOf(".");
                FileName = FileNameWithExtenion.Substring(0, index);
                LinkPath = FileName.Replace(' ', '-');

                string[] rawLines = File.ReadAllLines(path);
                string[] parsedLines = rawLines.Where(line => line.Trim().StartsWith("@")).ToArray();
                Dictionary<string, string> dataLines = new Dictionary<string, string>();
                foreach (string parsedLine in parsedLines)
                {
                    string line = parsedLine.Trim().Trim('@').Trim();
                    string[] splits = line.Split(new char[] { ':' }, 2);
                    dataLines.Add(splits[0].Trim(), splits[1].Trim());
                }
                dataLines.TryGetValue("ID", out string id);
                ID = id;
                if (ids.TryGetValue(ID, out string y))
                {
                    Console.WriteLine($"[ERROR] ID IS USED MULTIPLE TIMES: \"{ID}\"");
                }
                else
                {
                    ids.Add(ID, LinkPath);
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

    public interface IFile
    {
        string FileName { get; }
        string FileNameWithExtenion { get; }
        string FilePath { get; }
        string FileExtension { get; }
    }

    public interface IWikiPage
    {
        string ID { get; }
        string LinkPath { get; }
    }
}

namespace SMLHelperWikiApp.Extensions
{
    // Code from https://www.dotnetperls.com/between-before-after
    static class SubstringExtensions
    {
        /// <summary>
        /// Get string value between [first] a and [last] b.
        /// </summary>
        public static string Between(this string value, string a, string b)
        {
            try
            {
                int posA = value.IndexOf(a);
                int posB = value.LastIndexOf(b);
                if (posA == -1)
                {
                    return null;
                }
                if (posB == -1)
                {
                    return null;
                }
                int adjustedPosA = posA + a.Length;
                if (adjustedPosA >= posB)
                {
                    return null;
                }
                return value.Substring(adjustedPosA, posB - adjustedPosA);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
                return null;
            }
        }

        /// <summary>
        /// Get string value before [first] a.
        /// </summary>
        public static string Before(this string value, string a)
        {
            int posA = value.IndexOf(a);
            if (posA == -1)
            {
                return null;
            }
            return value.Substring(0, posA);
        }

        /// <summary>
        /// Get string value after [last] a.
        /// </summary>
        public static string After(this string value, string a)
        {
            int posA = value.LastIndexOf(a);
            if (posA == -1)
            {
                return null;
            }
            int adjustedPosA = posA + a.Length;
            if (adjustedPosA >= value.Length)
            {
                return null;
            }
            return value.Substring(adjustedPosA);
        }
    }
}