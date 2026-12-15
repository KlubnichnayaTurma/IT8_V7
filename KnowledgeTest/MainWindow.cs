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
            Size = new Size(500, 420);
            StartPosition = FormStartPosition.CenterScreen;

            menu = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("Файл");
            var saveItem = new ToolStripMenuItem("Сохранить сценарий");
            var loadItem = new ToolStripMenuItem("Загрузить сценарий");
            saveItem.Click += (s, e) => SaveScenario();
            loadItem.Click += (s, e) => LoadScenario();
            fileMenu.DropDownItems.Add(saveItem);
            fileMenu.DropDownItems.Add(loadItem);

            var queryMenu = new ToolStripMenuItem("Запрос");
            var startTest = new ToolStripMenuItem("Пройти тест (3 сценария)");
            startTest.Click += (s, e) => StartTesting();
            queryMenu.DropDownItems.Add(startTest);

            menu.Items.Add(fileMenu);
            menu.Items.Add(queryMenu);
            MainMenuStrip = menu;
            Controls.Add(menu);

            GroupBox grp = new GroupBox { Text = "Распределения", Location = new Point(15, 30), Size = new Size(350, 320) };
            Controls.Add(grp);

            lblScenario = new Label { Location = new Point(375, 30), Size = new Size(100, 60), Text = "Сценарий 1" };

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

            LoadDemoScenario1();
        }

        private void RefreshList()
        {
            lbNodes.Items.Clear();
            foreach (var n in _currentNodes)
                lbNodes.Items.Add(n.Name);
        }

        private void LoadDemoScenario1()
        {
            // Сценарий 1 из скриншота (Вариант 7)
            _currentNodes = new List<NodeModel>
            {
                new NodeModel("Дождь идет") { States = new List<string> { "Идет", "Не идет" } },
                new NodeModel("Поливатель работает") { States = new List<string> { "Да", "Нет" } },
                new NodeModel("Трава мокрая")
                {
                    States = new List<string> { "Мокрая", "Сухая" },
                    ParentNames = new List<string> { "Дождь идет", "Поливатель работает" }
                }
            };

            // Заполнение таблицы частот для "Трава мокрая"
            var grass = _currentNodes[2];
            grass.Distribution["Идет;Да"] = new Dictionary<string, double> { { "Мокрая", 0.99 }, { "Сухая", 0.01 } };
            grass.Distribution["Идет;Нет"] = new Dictionary<string, double> { { "Мокрая", 0.8 }, { "Сухая", 0.2 } };
            grass.Distribution["Не идет;Да"] = new Dictionary<string, double> { { "Мокрая", 0.9 }, { "Сухая", 0.1 } };
            grass.Distribution["Не идет;Нет"] = new Dictionary<string, double> { { "Мокрая", 0 }, { "Сухая", 1 } };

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

        // Режим тестирования: 3 сценария с проверкой расстановки связей
        private void StartTesting()
        {
            var scenarios = GetTestScenarios();
            int score = 0;

            foreach (var sc in scenarios)
            {
                // Простейшая проверка: пользователь должен выбрать главный узел (следствие)
                // и для него указать родительские узлы (причины) в окне ChangeNode
                MessageBox.Show($"Сценарий: {sc.Title}\nВ следующем окне настройте узел '{sc.Nodes.Last().Name}', " +
                                $"добавив ему правильные родительские узлы (причины).", "Тест");

                var target = sc.Nodes.Last();
                var form = new ChangeNode(target, sc.Nodes);

                // Сбрасываем родителей для проверки
                target.ParentNames.Clear();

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
                        MessageBox.Show($"Ошибка! Правильные родительские узлы: {string.Join(", ", correctParents)}", "Результат");
                    }
                }
            }

            MessageBox.Show($"Тест завершен! Ваш результат: {score} из {scenarios.Count}", "Итог");
        }

        private List<ScenarioModel> GetTestScenarios()
        {
            // Сценарий 1: Байесовская сеть "Мокрая трава"
            var sc1 = new ScenarioModel
            {
                Title = "Мокрая трава (Дождь и Поливатель)",
                Nodes = new List<NodeModel>
                {
                    new NodeModel("Дождь идет") { States = new List<string> { "Идет", "Не идет" } },
                    new NodeModel("Поливатель работает") { States = new List<string> { "Да", "Нет" } },
                    new NodeModel("Трава мокрая") { States = new List<string> { "Мокрая", "Сухая" } }
                }
            };

            // Сценарий 2: Диагностика заболевания
            var sc2 = new ScenarioModel
            {
                Title = "Грипп и симптомы",
                Nodes = new List<NodeModel>
                {
                    new NodeModel("Грипп") { States = new List<string> { "Есть", "Нет" } },
                    new NodeModel("Температура") { States = new List<string> { "Высокая", "Нормальная" } },
                    new NodeModel("Кашель") { States = new List<string> { "Сильный", "Отсутствует" } },
                    new NodeModel("Осложнение") { States = new List<string> { "Есть", "Нет" } }
                }
            };

            // Сценарий 3: Сигнализация / Ограбление
            var sc3 = new ScenarioModel
            {
                Title = "Сигнализация",
                Nodes = new List<NodeModel>
                {
                    new NodeModel("Ограбление") { States = new List<string> { "Да", "Нет" } },
                    new NodeModel("Землетрясение") { States = new List<string> { "Да", "Нет" } },
                    new NodeModel("Сирена включена") { States = new List<string> { "Да", "Нет" } }
                }
            };

            return new List<ScenarioModel> { sc1, sc2, sc3 };
        }
    }
}