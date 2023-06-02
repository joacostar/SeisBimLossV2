using System.Text;
using System.Xml.Linq;
using System.Xml.Serialization;
using PactHelper.Classes;

namespace PactHelper
{
    public class ProgramXML
    {
        //public static string filePath = @"C:\Users\Joaquin\Dropbox\BuildingProjects\FEMAP58_Test_2\Pact_BIMinventory_1\";
        //public static string fileName = "ClinicBIMQuantities1CorrelatedNLTHA.xml";
        //static void Main(string[] args)
        //{
        //    string newEdpX = "Node NNN Drift X";
        //    string newEdpY = "Node NNN Drift Y";

        //    var project = XDocument.Load(filePath + fileName);

        //    var serializerPg = new XmlSerializer(typeof(PerformanceGroup));
        //    var serializerEdp = new XmlSerializer(typeof(EDP));
        //    var stringBuilder = new StringBuilder();

        //    var building = project.Descendants("Building").FirstOrDefault();
        //    var floors = building.Descendants("Floor").ToList();
            
        //    foreach (var floor in floors)
        //    {
        //        foreach (var dir in floor.Descendants("Direction"))
        //        {
        //            var pg1 = new PerformanceGroup
        //            {
        //                Quantity = 3.1416,
        //                PopulationModelName = "Healthcare",
        //                QuantityUncertainty = 0.0,
        //                Correlation = 1.0,
        //                EDPGroupName = newEdpX,
        //                FragilityType = "B1031.011c"
        //            };

        //            stringBuilder.Clear();
        //            string pGString;
        //            using (var stringWriter = new ExtendedStringWriter(stringBuilder, Encoding.UTF8))
        //            {
        //                serializerPg.Serialize(stringWriter, pg1);
        //                pGString = stringWriter.ToString();
        //            }

        //            var pgXelement = XElement.Parse(pGString);
        //            pgXelement.Attributes().Remove();
        //            dir.Add(pgXelement);
        //        }
        //    }

        //    //var analysisRuns = project.Element("AnalysisCases");
        //    var analysisRuns = project.Descendants("AnalysisCases").FirstOrDefault();

        //    int k = 1;
        //    //TODO:  THIS IS WRONG, OTHER NODAL RESPONSES MUST BE ADDED UNDER THE TWO EDP OBJECTS IN EACH ANALYSIS
        //    //foreach (var lastRun in analysisRuns.Descendants("Analysis"))
        //    //{
        //    //    var edpArray = new EDPArray
        //    //    {
        //    //        NumEQs = 11,
        //    //        NumEntries = 2,
        //    //        EDPTypeName = "Story Drift Ratio",
        //    //        DispersionValue = 0.31416,
        //    //        Array = new double[,] { { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 } },
        //    //        EDPGroupName = newEdpX
        //    //    };

        //    //    var edpArray2 = new EDPArray
        //    //    {
        //    //        NumEQs = 11,
        //    //        NumEntries = 2,
        //    //        EDPTypeName = "Story Drift Ratio",
        //    //        DispersionValue = 0.31416,
        //    //        Array = new double[,] { { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 }, { 0.31416, 0.31416 } },
        //    //        EDPGroupName = newEdpY
        //    //    };

        //    //    var edp = new EDP
        //    //    {
        //    //        Direction = 0,
        //    //        NumEQs = 11,
        //    //        BetaM = 0.0,
        //    //        BetaGM = 0.31416,
        //    //        EDPArray = new List<EDPArray> { edpArray, edpArray2 }
        //    //    };


        //    //    stringBuilder.Clear();
        //    //    string resultString;
        //    //    using (var stringWriter = new ExtendedStringWriter(stringBuilder, Encoding.UTF8))
        //    //    {
        //    //        serializerEdp.Serialize(stringWriter, edp);
        //    //        resultString = stringWriter.ToString();
        //    //        //stringBuilder.Append(stringWriter);
        //    //    }

        //    //    var newXelement1 = XElement.Parse(resultString);
        //    //    newXelement1.Attributes().Remove();
        //    //    lastRun.Add(newXelement1);
        //    //    lastRun.SetElementValue("SA", 3.1416);
        //    //    lastRun.SetElementValue("AnalysisName", $"Test Run from console {k}");
        //    //    k++;
        //    //}



        //    project.Save(filePath + "XdocumentText.xml");

        //    //var form = new frmBuildingManager();
        //    //var PactProject = new clsProject();
        //    //form.CurrentProject = PactProject;
        //    //PactProject.LoadProject(filePath, "XdocumentText.xml");
        //    //PactProject.SaveProjectToFile(filePath, "XdocumentTextSavedFromPact.xml");

        //}
    }


}
