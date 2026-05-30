using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Xml;
using System.Xml.Serialization;
using System.Net.Http;
using System.IO;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;

namespace ColdCinema.Controllers
{
    public class XmlSettlementsParser
    {
        public static string _xmlUrl = "https://data.gov.il/dataset/citiesandsettelments/resource/72bd51be-512b-4430-b2d2-f3295c90e569/download/72bd51be-512b-4430-b2d2-f3295c90e569__2024_11_17_03_30_2_794.xml";

        /// <summary>
        /// Fetch all the chosen settlements as a list. 'type' can Receive "all" or "napa".
        /// </summary>
        /// <param name="type">Can Receive "all" or "napa"</param>
        /// <returns></returns>
        public static List<Settlement> GetSettlementsFromXml(string type = "all")
        {
            if (type != "all" && type != "napa") return new List<Settlement>();
            try
            {
                // Fetch the XML data from the URL
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(_xmlUrl);

                XmlNodeList xmlNodeList = xmlDoc.GetElementsByTagName("סמל_ישוב");


                List<Settlement> settlements = new List<Settlement>();
                bool isNapa = false;

                for (int i = 1; i < xmlNodeList.Count; i++)
                {
                    XmlNode xmlNode = xmlNodeList[i];

                    string xmlTagsReadersValues = xmlNode.InnerText.Trim() + ",";

                    string settlementName = "", NapaName = "";

                    while (xmlNode.NextSibling != null)
                    {
                        xmlNode = xmlNode.NextSibling;

                        string innerText = xmlNode.InnerText;
                        if (innerText.Contains('\''))
                        {
                            innerText = innerText.Replace('\'', '`');
                        }
                        xmlTagsReadersValues += innerText.Trim() + ",";

                        if (xmlNode.Name.Trim() == "שם_ישוב")
                            settlementName = innerText;

                        if (xmlNode.Name.Trim() == "שם_נפה")
                            NapaName = innerText;

                        isNapa = settlementName == NapaName;
                    }

                    xmlTagsReadersValues = xmlTagsReadersValues.Substring(0, xmlTagsReadersValues.Length - 1);

                    if (type == "napa")
                    {
                        if (isNapa) settlements.Add(new Settlement(xmlTagsReadersValues));
                    }
                    else settlements.Add(new Settlement(xmlTagsReadersValues));
                }

                return settlements.OrderBy(s => s.SettlementName).ToList();


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred: {ex.Message}");
                return new List<Settlement>();
            }
        }

        public class Settlement
        {
            public string SettlementCode { get; set; }
            public string SettlementName { get; set; }
            public string LatinName { get; set; }
            public string DistrictCode { get; set; }
            public string DistrictName { get; set; }
            public string BureauCode { get; set; }
            public string BureauName { get; set; }
            public string RegionalCouncilCode { get; set; }
            public string RegionalCouncilName { get; set; }


            public Settlement(string tagSeperatedCodes)
            {
                string[] tagsValue = tagSeperatedCodes.Split(',');

                SettlementCode = tagsValue[0];
                SettlementName = tagsValue[1];
                LatinName = tagsValue[2];
                DistrictCode = tagsValue[3];
                DistrictName = tagsValue[4];
                BureauCode = tagsValue[5];
                BureauName = tagsValue[6];
                RegionalCouncilCode = tagsValue[7];
                RegionalCouncilName = tagsValue[8];
            }
        }
    }
}