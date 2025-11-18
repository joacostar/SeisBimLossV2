using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeisBimClass.Model
{
    public class ReferencedMaterial
    {
        public string ModelName { get; set; }
        public string ModelPath { get; set; }
        public string MaterialEntity { get; set; }
        public int MaterialEntityLabel { get; set; }
        public Uri MaterialReference { get; set; }
    }
}
