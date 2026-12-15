using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace KnowledgeTest
{
    [Serializable]
    public class DistributionEntry
    {
        public string ParentKey { get; set; }
        public string StateName { get; set; }
        public double Value { get; set; }
    }

    [Serializable]
    public class NodeModel
    {
        public string Name { get; set; }
        public List<string> States { get; set; } = new List<string> { "Да", "Нет" };
        public List<string> ParentNames { get; set; } = new List<string>();

        [XmlIgnore]
        public Dictionary<string, Dictionary<string, double>> Distribution { get; set; }
            = new Dictionary<string, Dictionary<string, double>>();

        [XmlArray("DistributionEntries")]
        [XmlArrayItem("Entry")]
        public List<DistributionEntry> DistributionEntries
        {
            get
            {
                var list = new List<DistributionEntry>();
                foreach (var kv in Distribution)
                    foreach (var st in kv.Value)
                        list.Add(new DistributionEntry
                        {
                            ParentKey = kv.Key,
                            StateName = st.Key,
                            Value = st.Value
                        });
                return list;
            }
            set
            {
                Distribution = new Dictionary<string, Dictionary<string, double>>();
                if (value == null) return;
                foreach (var e in value)
                {
                    if (!Distribution.ContainsKey(e.ParentKey))
                        Distribution[e.ParentKey] = new Dictionary<string, double>();
                    Distribution[e.ParentKey][e.StateName] = e.Value;
                }
            }
        }

        public NodeModel() { }

        public NodeModel(string name)
        {
            Name = name;
            Distribution[string.Empty] = States.ToDictionary(s => s, s => 0.5);
        }
    }

    [Serializable]
    public class ScenarioModel
    {
        public string Title { get; set; }
        public List<NodeModel> Nodes { get; set; } = new List<NodeModel>();
    }
}