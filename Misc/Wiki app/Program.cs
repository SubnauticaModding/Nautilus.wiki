using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SMLHelperWikiApp.Extensions;

namespace SMLHelperWikiApp
{
    public static class Program
    {
        public const string folderPath = @"D:\Subnautica Mods\SMLHelper.wiki";
        public const string idsPath = @"\ids.smlwiki";
        public const string oldPath = @"\Misc\Old pages (1.7)";

        public static void Main(string[] args)
        {
            try
            {
                Console.Clear();
                WikiPage.wikiPages.Clear();
                WikiPage.ids.Clear();
                WikiPage.idFile.Clear();
                Console.WriteLine("App started");
                List<string> files = Directory.GetFiles(folderPath).ToList();
                files = files.Where(file => file.EndsWith(".md")).ToList();
                List<string> oldFiles = Directory.GetFiles(folderPath + oldPath).ToList();
                oldFiles = oldFiles.Where(file => file.EndsWith(".md")).ToList();
                files.AddRange(oldFiles);
                foreach (string file in files)
                {
                    WikiPage wikiPage = new WikiPage(file);
                    Console.WriteLine($"Adding wiki page: {wikiPage.FileName} at ID: {wikiPage.ID}");
                    WikiPage.wikiPages.Add(wikiPage);
                }
                WikiPage.idFile.Add("Separator", "Separator");
                foreach (WikiPage page in WikiPage.wikiPages)
                {
                    string[] lines = File.ReadAllLines(page.BaseFilePath);
                    string[] newLines = lines;
                    var anons = lines.Select((value, i) => new { i, value });
                    foreach (var anon in anons)
                    {
                        string line = anon.value;
                        int outerIndex = anon.i;
                        if (line.Contains("<!--LINK:"))
                        {
                            string subLine = line;
                            for (int i = 1; true; i++)
                            {
                                if (subLine == null)
                                    break;
                                if (subLine == "")
                                    break;
                                if (!subLine.Contains($"<!--LINK:{i}"))
                                    break;
                                string requiredID = subLine.Between($"<!--LINK:{i}:", $"::{i}-->");
                                string link = subLine.Between($"::{i}-->", $"<!--ENDLINK:{i}-->");
                                string replaceID = link.Between("(./", ")");
                                string replaceName = link.Between("[", "]");
                                if (requiredID != null)
                                {
                                    foreach (WikiPage _page in WikiPage.wikiPages)
                                    {
                                        if (_page.ID == requiredID)
                                        {
                                            //Console.WriteLine(line);
                                            line = line.Replace(replaceID, _page.LinkPath);
                                            line = line.Replace(replaceName, _page.FileName);
                                            //Console.WriteLine(line);
                                            Console.WriteLine($"[INFO] File \"{page.FileName}\" requested link to ID \"{requiredID}\" and found page: \"{_page.LinkPath}\"");
                                            //Console.WriteLine($"[DEBUG] Trying to replace {replaceID} with link {_page.LinkPath}");
                                            if (!WikiPage.idFile.ContainsKey(requiredID))
                                                WikiPage.idFile.Add(requiredID, _page.FileName);
                                            goto done;
                                        }
                                    }
                                    line.Replace(replaceID, "#");
                                    if (!replaceName.Contains($"{{LINK MISSING TO ID: {requiredID.ToUpper()}}}"))
                                        line.Replace(replaceName, $"(LINK MISSING TO ID: {requiredID.ToUpper()})");
                                    Console.WriteLine($"[WARNING] File \"{page.FileName}\" requested link to ID: \"{requiredID}\" but did not find a page");
                                    if (!WikiPage.idFile.ContainsKey(requiredID))
                                        WikiPage.idFile.Add(requiredID, "(MISSING PAGE)");
                                    done:;
                                }
                                subLine = subLine.After($"<!--ENDLINK:{i}-->");
                                newLines[outerIndex] = line;
                                //Console.WriteLine($"[DEBUG] Turned {anon.value} to {line}");
                            }
                        }
                    }
                    /*string str = "";
                    foreach (var item in newLines)
                    {
                        str = str + item + ",";
                    }
                    Console.WriteLine($"Trying to write {str} to file {page.BaseFilePath}");*/
                    File.WriteAllLines(page.BaseFilePath, newLines);
                }
                List<string> idlines = new List<string>();
                foreach (KeyValuePair<string, string> id in WikiPage.idFile.ToList())
                {
                    if (id.Key == "Separator" && id.Value == "Separator")
                        idlines.Add("");
                    else
                    idlines.Add($"{id.Key}: {id.Value}");
                }
                File.WriteAllLines(folderPath + idsPath, idlines);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
                Console.ReadKey();
            }
        }
    }

    public class WikiPage
    {
        public static List<WikiPage> wikiPages = new List<WikiPage>();

        public static Dictionary<string, string> ids = new Dictionary<string, string>();
        public static Dictionary<string, string> idFile = new Dictionary<string, string>();

        public string FileName { get; private set; }
        public string ParsedFilePath { get; private set; }
        public string ParsedFilePathWithExtension { get; private set; }
        public string BaseFilePath { get; private set; }
        public string FileExtension { get; } = ".md";

        public string LinkPath { get; private set; }
        public string ID { get; private set; }


        public WikiPage(string path)
        {
            try
            {
                BaseFilePath = path;
                ParsedFilePathWithExtension = path.Substring(Program.folderPath.Length + 1);
                int index = ParsedFilePathWithExtension.LastIndexOf(".");
                ParsedFilePath = ParsedFilePathWithExtension.Substring(0, index);
                FileName = ParsedFilePath.After(@"\") ?? ParsedFilePath;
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
                    ids.Remove(ID);
                }
                else
                {
                    ids.Add(ID, LinkPath);
                }
                if (!idFile.ContainsKey(ID))
                    idFile.Add(ID, FileName);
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
                //Console.WriteLine($"Trying to get value between {a} and {b} from {value}");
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
                Console.ReadKey();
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
            try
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
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
                return null;
            }
        }
    }
}