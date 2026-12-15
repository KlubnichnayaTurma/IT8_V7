using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KnowledgeTest
{
    public partial class DistributionForm : Form
    {
        private NodeModel _node;
        private List<NodeModel> _allNodes;
        private DataGridView dgv;
        private Button btnSave;

        public DistributionForm(NodeModel node, List<NodeModel> allNodes)
        {
            _node = node;
            _allNodes = allNodes;

            Text = $"Таблица частот: {_node.Name}";
            Size = new Size(650, 350);
            StartPosition = FormStartPosition.CenterParent;

            dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                RowHeadersVisible = false
            };

            btnSave = new Button
            {
                Text = "Сохранить распределение",
                Dock = DockStyle.Bottom,
                Height = 35
            };
            btnSave.Click += BtnSave_Click;

            Controls.Add(dgv);
            Controls.Add(btnSave);

            BuildGrid();
        }

        private void BuildGrid()
        {
            var parents = _allNodes.Where(n => _node.ParentNames.Contains(n.Name)).ToList();
            DataTable dt = new DataTable();

            foreach (var p in parents)
                dt.Columns.Add(p.Name, typeof(string));

            foreach (var s in _node.States)
                dt.Columns.Add($"{_node.Name} = [{s}]", typeof(double));

            // Генерация всех комбинаций состояний родителей
            var combinations = GetCombinations(parents);
            foreach (var comb in combinations)
            {
                DataRow row = dt.NewRow();
                string key = string.Join(";", comb.Values);

                int colIdx = 0;
                foreach (var val in comb.Values)
                    row[colIdx++] = val;

                foreach (var state in _node.States)
                {
                    if (_node.Distribution.ContainsKey(key) && _node.Distribution[key].ContainsKey(state))
                        row[colIdx++] = _node.Distribution[key][state];
                    else
                        row[colIdx++] = 0.0;
                }
                dt.Rows.Add(row);
            }

            dgv.DataSource = dt;
            dgv.Columns[0].ReadOnly = true;
        }

        private List<Dictionary<string, string>> GetCombinations(List<NodeModel> parents)
        {
            var result = new List<Dictionary<string, string>>();
            if (parents.Count == 0)
            {
                result.Add(new Dictionary<string, string>());
                return result;
            }

            result.Add(new Dictionary<string, string>());
            foreach (var parent in parents)
            {
                var newResult = new List<Dictionary<string, string>>();
                foreach (var dict in result)
                {
                    foreach (var state in parent.States)
                    {
                        var copy = new Dictionary<string, string>(dict);
                        copy[parent.Name] = state;
                        newResult.Add(copy);
                    }
                }
                result = newResult;
            }
            return result;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            var parents = _allNodes.Where(n => _node.ParentNames.Contains(n.Name)).ToList();
            _node.Distribution.Clear();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                List<string> parentVals = new List<string>();
                for (int i = 0; i < parents.Count; i++)
                    parentVals.Add(row.Cells[i].Value?.ToString() ?? "");

                string key = string.Join(";", parentVals);
                var stateDict = new Dictionary<string, double>();

                for (int i = 0; i < _node.States.Count; i++)
                {
                    string colName = $"{_node.Name} = [{_node.States[i]}]";
                    double val = 0;
                    double.TryParse(row.Cells[colName].Value?.ToString(), out val);
                    stateDict[_node.States[i]] = val;
                }

                _node.Distribution[key] = stateDict;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}