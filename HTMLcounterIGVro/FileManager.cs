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
                        if (!tag[1].Contains("/") && !tag[1].Contains("!--"))
                        {
                            var tagtype = String.Empty;
                            var extra = String.Empty;
                            string[] intag = tag[1].Split(" ");
                            for (int i = 0; i < intag.Length; i++)
                            {
                                if (i == 0)
                                {
                                    tagtype = intag[i];
                                }
                                else
                                {
                                    extra += intag[i] + " ";
                                }
                            }
                            list.Add(new C_(tagtype,extra));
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
