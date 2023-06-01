using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace PactHelper.Classes
{
    public static class AdaptFragilityLibrary
    {
        private static readonly string _baseLibraryAddress = @"C:\Users\Joaquin\Dropbox\BuildingProjects\FEMAP58_Test_2\Pact_NormativeQuantities\ATCCurves_M1";

        public static string[] GetXmlFiles(string path)
            => Directory.GetFiles(path, "*.xml", SearchOption.AllDirectories);

        //private static string[] GetBaseFragilitiesXmlFilePaths() => GetXmlFiles(_baseLibraryAddress);

        public static IEnumerable<XDocument> GetBaseFragilitiesXmlContent()
            => GetXmlFiles(_baseLibraryAddress)
               .Select(xmlFilePath => XDocument.Load(xmlFilePath));

        public static void ModifyFrags(IEnumerable<XDocument> frags)
        {
            foreach (var frag in frags)
            {
                var fragId = frag.Element("ID");
                var edpType = frag.Descendants("EDPType").FirstOrDefault();
                var edpDim = edpType.Element("Dimension");
                var edpTypeName = edpType.Element("TypeName");
                var edpDefUnits = edpType.Element("DefaultUnits");
                var edpUserDef = edpType.Element("UserDefined");
                var edpFromFloorAbove = edpType.Descendants("UseEDPValueOfFloorAbove").FirstOrDefault();

                if (edpType.ToString() == "Story Drift Ratio")
                {
                    //TODO: change to Point Drift Ratio
                }

                if (edpType.ToString() == "Acceleration")
                {
                    //TODO: change to Point Acceleration
                }
            }
        }
    }
}
