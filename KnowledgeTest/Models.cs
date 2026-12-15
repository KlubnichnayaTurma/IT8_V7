using System;
using System.Collections.Generic;
using System.Linq;

namespace KnowledgeTest
{
    [Serializable]
    public class NodeModel
    {
        public string Name { get; set; }
        public List<string> States { get; set; } = new List<string> { "Да", "Нет" };
        public List<string> ParentNames { get; set; } = new List<string>();

        // Таблица частот: Ключ (комбинация состояний родителей через ";") -> Словарь (Состояние узла -> Частота)
        public Dictionary<string, Dictionary<string, double>> Distribution { get; set; }
            = new Dictionary<string, Dictionary<string, double>>();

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