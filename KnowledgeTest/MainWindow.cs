using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace KnowledgeTest
{
    public partial class MainWindow : Form
    {
        private List<NodeModel> _currentNodes = new List<NodeModel>();
        private ListBox lbNodes;
        private MenuStrip menu;
        private Button btnAdd, btnEdit, btnDel;
        private Label lblScenario;

        public MainWindow()
        {
            Text = "MainWindow";
            Size = new Size(560, 450);
            StartPosition = FormStartPosition.CenterScreen;

            menu = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("Файл");
            var saveItem = new ToolStripMenuItem("Сохранить сценарий");
            var loadItem = new ToolStripMenuItem("Загрузить сценарий");
            saveItem.Click += (s, e) => SaveScenario();
            loadItem.Click += (s, e) => LoadScenario();
            fileMenu.DropDownItems.Add(saveItem);
            fileMenu.DropDownItems.Add(loadItem);

            // Меню выбора сценария
            var scenarioMenu = new ToolStripMenuItem("Сценарий");
            var sc1Item = new ToolStripMenuItem("1. Мокрая трава");
            var sc2Item = new ToolStripMenuItem("2. Грипп и симптомы");
            var sc3Item = new ToolStripMenuItem("3. Сигнализация");
            sc1Item.Click += (s, e) => LoadScenarioByIndex(0);
            sc2Item.Click += (s, e) => LoadScenarioByIndex(1);
            sc3Item.Click += (s, e) => LoadScenarioByIndex(2);
            scenarioMenu.DropDownItems.Add(sc1Item);
            scenarioMenu.DropDownItems.Add(sc2Item);
            scenarioMenu.DropDownItems.Add(sc3Item);

            var queryMenu = new ToolStripMenuItem("Запрос");
            var startTest = new ToolStripMenuItem("Пройти тест (3 сценария)");
            startTest.Click += (s, e) => StartTesting();
            queryMenu.DropDownItems.Add(startTest);

            menu.Items.Add(fileMenu);
            menu.Items.Add(scenarioMenu);
            menu.Items.Add(queryMenu);
            MainMenuStrip = menu;
            Controls.Add(menu);

            GroupBox grp = new GroupBox { Text = "Распределения", Location = new Point(15, 30), Size = new Size(350, 320) };
            Controls.Add(grp);

            lbNodes = new ListBox { Location = new Point(10, 25), Size = new Size(330, 230) };
            grp.Controls.Add(lbNodes);

            btnAdd = new Button { Text = "Добавить узел", Location = new Point(10, 270), Size = new Size(105, 30) };
            btnEdit = new Button { Text = "Изменить узел", Location = new Point(120, 270), Size = new Size(105, 30) };
            btnDel = new Button { Text = "Удалить узел", Location = new Point(230, 270), Size = new Size(105, 30) };

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDel.Click += BtnDel_Click;

            grp.Controls.Add(btnAdd);
            grp.Controls.Add(btnEdit);
            grp.Controls.Add(btnDel);

            lblScenario = new Label { Location = new Point(380, 40), Size = new Size(160, 40), Text = "Сценарий: 1" };
            Controls.Add(lblScenario);

            LoadScenarioByIndex(0);
        }

        private void RefreshList()
        {
            lbNodes.Items.Clear();
            foreach (var n in _currentNodes)
                lbNodes.Items.Add(n.Name);
        }

        private void LoadScenarioByIndex(int index)
        {
            var scenarios = GetTestScenarios();
            _currentNodes = scenarios[index].Nodes;
            lblScenario.Text = $"Сценарий: {index + 1}\n{scenarios[index].Title}";
            RefreshList();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var newNode = new NodeModel("Новый узел");
            var form = new ChangeNode(newNode, _currentNodes);
            if (form.ShowDialog() == DialogResult.OK)
            {
                _currentNodes.Add(newNode);
                RefreshList();
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (lbNodes.SelectedIndex < 0) return;
            var node = _currentNodes[lbNodes.SelectedIndex];
            var form = new ChangeNode(node, _currentNodes);
            if (form.ShowDialog() == DialogResult.OK)
                RefreshList();
        }

        private void BtnDel_Click(object sender, EventArgs e)
        {
            if (lbNodes.SelectedIndex >= 0)
            {
                _currentNodes.RemoveAt(lbNodes.SelectedIndex);
                RefreshList();
            }
        }

        private void SaveScenario()
        {
            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "XML|*.xml" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    XmlSerializer xs = new XmlSerializer(typeof(List<NodeModel>));
                    using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create))
                        xs.Serialize(fs, _currentNodes);
                }
            }
        }

        private void LoadScenario()
        {
            using (OpenFileDialog ofd = new OpenFileDialog { Filter = "XML|*.xml" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    XmlSerializer xs = new XmlSerializer(typeof(List<NodeModel>));
                    using (FileStream fs = new FileStream(ofd.FileName, FileMode.Open))
                        _currentNodes = (List<NodeModel>)xs.Deserialize(fs);
                    RefreshList();
                }
            }
        }

        private void StartTesting()
        {
            var scenarios = GetTestScenarios();
            int score = 0;

            foreach (var sc in scenarios)
            {
                MessageBox.Show(
                    $"Сценарий: {sc.Title}\nВ следующем окне настройте узел '{sc.Nodes.Last().Name}', " +
                    $"добавив ему правильные родительские узлы (причины).",
                    "Тест");

                var target = sc.Nodes.Last();
                target.ParentNames.Clear();

                var form = new ChangeNode(target, sc.Nodes);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var correctParents = sc.Nodes.Take(sc.Nodes.Count - 1).Select(n => n.Name).ToList();
                    bool isCorrect = correctParents.Count == target.ParentNames.Count &&
                                     !correctParents.Except(target.ParentNames).Any();

                    if (isCorrect)
                    {
                        score++;
                        MessageBox.Show("Верно! Связи расставлены правильно.", "Результат");
                    }
                    else
                    {
                        MessageBox.Show(
                            $"Ошибка! Правильные родительские узлы: {string.Join(", ", correctParents)}",
                            "Результат");
                    }
                }
            }

            MessageBox.Show($"Тест завершен! Ваш результат: {score} из {scenarios.Count}", "Итог");
        }

        private List<ScenarioModel> GetTestScenarios()
        {
            // Сценарий 1
            var sc1 = new ScenarioModel
            {
                Title = "Мокрая трава (Дождь и Поливатель)",
                Nodes = new List<NodeModel>
                {
                    new NodeModel("Дождь идет") { States = new List<string> { "Идет", "Не идет" } },
                    new NodeModel("Поливатель работает") { States = new List<string> { "Да", "Нет" } },
                    new NodeModel("Трава мокрая")
                    {
                        States = new List<string> { "Мокрая", "Сухая" },
                        ParentNames = new List<string> { "Дождь идет", "Поливатель работает" }
                    }
                }
            };
            var grass = sc1.Nodes[2];
            grass.Distribution["Идет;Да"] = new Dictionary<string, double> { { "Мокрая", 0.99 }, { "Сухая", 0.01 } };
            grass.Distribution["Идет;Нет"] = new Dictionary<string, double> { { "Мокрая", 0.8 }, { "Сухая", 0.2 } };
            grass.Distribution["Не идет;Да"] = new Dictionary<string, double> { { "Мокрая", 0.9 }, { "Сухая", 0.1 } };
            grass.Distribution["Не идет;Нет"] = new Dictionary<string, double> { { "Мокрая", 0 }, { "Сухая", 1 } };

            // Сценарий 2
            var sc2 = new ScenarioModel
            {
                Title = "Грипп и симптомы",
                Nodes = new List<NodeModel>
                {
                    new NodeModel("Грипп") { States = new List<string> { "Есть", "Нет" } },
                    new NodeModel("Температура") { States = new List<string> { "Высокая", "Нормальная" } },
                    new NodeModel("Кашель") { States = new List<string> { "Сильный", "Отсутствует" } },
                    new NodeModel("Осложнение")
                    {
                        States = new List<string> { "Есть", "Нет" },
                        ParentNames = new List<string> { "Грипп", "Температура", "Кашель" }
                    }
                }
            };
            var comp = sc2.Nodes[3];
            comp.Distribution["Есть;Высокая;Сильный"] = new Dictionary<string, double> { { "Есть", 0.8 }, { "Нет", 0.2 } };
            comp.Distribution["Есть;Высокая;Отсутствует"] = new Dictionary<string, double> { { "Есть", 0.6 }, { "Нет", 0.4 } };
            comp.Distribution["Есть;Нормальная;Сильный"] = new Dictionary<string, double> { { "Есть", 0.5 }, { "Нет", 0.5 } };
            comp.Distribution["Есть;Нормальная;Отсутствует"] = new Dictionary<string, double> { { "Есть", 0.3 }, { "Нет", 0.7 } };
            comp.Distribution["Нет;Высокая;Сильный"] = new Dictionary<string, double> { { "Есть", 0.2 }, { "Нет", 0.8 } };
            comp.Distribution["Нет;Высокая;Отсутствует"] = new Dictionary<string, double> { { "Есть", 0.1 }, { "Нет", 0.9 } };
            comp.Distribution["Нет;Нормальная;Сильный"] = new Dictionary<string, double> { { "Есть", 0.05 }, { "Нет", 0.95 } };
            comp.Distribution["Нет;Нормальная;Отсутствует"] = new Dictionary<string, double> { { "Есть", 0 }, { "Нет", 1 } };

            // Сценарий 3
            var sc3 = new ScenarioModel
            {
                Title = "Сигнализация",
                Nodes = new List<NodeModel>
                {
                    new NodeModel("Ограбление") { States = new List<string> { "Да", "Нет" } },
                    new NodeModel("Землетрясение") { States = new List<string> { "Да", "Нет" } },
                    new NodeModel("Сирена включена")
                    {
                        States = new List<string> { "Да", "Нет" },
                        ParentNames = new List<string> { "Ограбление", "Землетрясение" }
                    }
                }
            };
            var siren = sc3.Nodes[2];
            siren.Distribution["Да;Да"] = new Dictionary<string, double> { { "Да", 0.99 }, { "Нет", 0.01 } };
            siren.Distribution["Да;Нет"] = new Dictionary<string, double> { { "Да", 0.9 }, { "Нет", 0.1 } };
            siren.Distribution["Нет;Да"] = new Dictionary<string, double> { { "Да", 0.8 }, { "Нет", 0.2 } };
            siren.Distribution["Нет;Нет"] = new Dictionary<string, double> { { "Да", 0.01 }, { "Нет", 0.99 } };

            return new List<ScenarioModel> { sc1, sc2, sc3 };
        }
    }
}