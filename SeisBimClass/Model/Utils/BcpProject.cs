using System;
using System.Collections.Generic;
using System.Formats.Tar;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace SeisBimClass.Model.Utils
{
    public static class BcpProject
    {
        public static List<string> GetModelsFromBcpProjectXml(string bcpProjectPath)
        {
            List<string> modelsPaths = [];
            string modelPath;            

            var settings = new XmlReaderSettings
            {
                ConformanceLevel = ConformanceLevel.Fragment,
                IgnoreWhitespace = true
            };
            using (XmlReader reader = XmlReader.Create(bcpProjectPath, settings))
            {
                while (reader.ReadToFollowing("model"))
                {
                    reader.ReadToDescendant("filepath");
                    modelPath = reader.ReadElementContentAsString();
                    modelsPaths.Add(modelPath);
                }
            }
            return modelsPaths;
        }
    }
}
