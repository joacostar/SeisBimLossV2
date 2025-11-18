using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeisBimClass.Model
{
    public record IfcBuildingModel(string IfcSpfFilePath, string IfcOwlFilePath, Guid Id, string ModelName, bool Converted, int UserNumber);


}
