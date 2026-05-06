using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HTMLcounterIGVro
{
    public class C_
    {
        public string TagType { get; set; }
        public string Extra { get; set; }
        public bool LongestExtra { get; set; }
        public C_(string tagType, string extra)
        {
            TagType = tagType;
            Extra = extra;
            LongestExtra = false;
        }
        public override string ToString()
        {
            if(Extra == String.Empty)
            {
                Extra = "NONE";
            }
            string longest = LongestExtra ? "YES" : "NO";
            return $"TagType: {TagType}\nExtra: {Extra}\nLongest Subtags?: {longest}";
        }
    }
}
