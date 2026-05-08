using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HTMLcounterIGVro
{
    public class FileManager
    {
        public static List<C_> FileLoader(string path)
        {
            try
            {
                List<C_> list = new();
                foreach(var line in File.ReadAllLines(path, Encoding.UTF8))
                {
                    if(line.Contains("<") && line.Contains(">"))
                    {
                        string[] tag = line.Split('<', '>');
                            for(int i=1; i<tag.Length; i += 2)
                            {
                                if (!tag[i].Contains("/") && !tag[i].Contains("!--"))
                                {
                                var tagtype = String.Empty;
                                var extra = String.Empty;
                                string[] intag = tag[i].Split(" ");
                                    for (int x = 0; x < intag.Length; x++)
                                    {
                                        if (x == 0)
                                        {
                                            tagtype = intag[x];
                                        }
                                        else
                                        {
                                            extra += intag[x] + " ";
                                        }
                                    }
                                    list.Add(new C_(tagtype, extra));
                                }
                                else
                                {
                                    continue;
                                }
                            }
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
    }
}
