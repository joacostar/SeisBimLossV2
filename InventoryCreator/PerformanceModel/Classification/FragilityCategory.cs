using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryCreator.PerformanceModel.Classification
{
    public class FragilityCategory(string url, List<FragilityCategory> subcategories, string? description = null)
    {
        public string Url { get; set; } = url;
        public string QualifiedName { get; set; } = GetQualifiedName(url);
        public List<FragilityCategory> Subcategories { get; set; } = subcategories;
        public string? Description { get; set; } = description;
        public override string ToString()
        {
            return QualifiedName;
        }
        public static string GetQualifiedName(string url)
        {
            List<char> name = [];
            foreach (char c in url.Reverse().ToList())
            {
                if (c == '/' || c == '#')
                {
                    name.Reverse();
                    return new string(name.ToArray());
                }
                name.Add(c);
            }
            return new string(name.ToArray());
        }
    }
}
