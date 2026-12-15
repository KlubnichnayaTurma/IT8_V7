using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KnowledgeTest
{
    public partial class ChangeNode : Form
    {
        private NodeModel _node;
        private List<NodeModel> _allNodes;

        private TextBox txtName;
        private ListBox lbStates;
        private TextBox txtStateChange;
        private ListBox lbParents;
        private ListBox lbOthers;
        private Button btnAddState, btnDelState, btnAddParent, btnDelParent, btnSetDist, btnSave, btnCancel;

        public ChangeNode(NodeModel node, List<NodeModel> allNodes)
        {
            _node = node;
            _allNodes = allNodes;

            Text = "ChangeNode";
            Size = new Size(460, 620);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            GroupBox grpMain = new GroupBox { Text = "Настройка узла", Location = new Point(10, 10), Size = new Size(425, 560) };
            Controls.Add(grpMain);

            Label lblName = new Label { Text = "Наименование узла:", Location = new Point(10, 25), AutoSize = true };
            txtName = new TextBox { Location = new Point(10, 45), Width = 390, Text = _node.Name };
            grpMain.Controls.Add(lblName);
            grpMain.Controls.Add(txtName);

            // Блок состояний
            GroupBox grpStates = new GroupBox { Text = "Настройка состояний", Location = new Point(10, 80), Size = new Size(405, 220) };
            grpMain.Controls.Add(grpStates);

            grpStates.Controls.Add(new Label { Text = "Состояния:", Location = new Point(10, 20), AutoSize = true });
            lbStates = new ListBox { Location = new Point(10, 40), Size = new Size(380, 110) };
            foreach (var s in _node.States) lbStates.Items.Add(s);
            grpStates.Controls.Add(lbStates);

            btnAddState = new Button { Text = "Добавить состояние", Location = new Point(135, 160), Size = new Size(130, 25) };
            btnDelState = new Button { Text = "Удалить состояние", Location = new Point(270, 160), Size = new Size(120, 25) };
            btnAddState.Click += BtnAddState_Click;
            btnDelState.Click += BtnDelState_Click;
            grpStates.Controls.Add(btnAddState);
            grpStates.Controls.Add(btnDelState);

            grpStates.Controls.Add(new Label { Text = "Изменение состояния:", Location = new Point(10, 190), AutoSize = true });
            txtStateChange = new TextBox { Location = new Point(145, 187), Width = 245 };
            grpStates.Controls.Add(txtStateChange);

            // Блок связей
            GroupBox grpLinks = new GroupBox { Text = "Установка связей", Location = new Point(10, 310), Size = new Size(405, 200) };
            grpMain.Controls.Add(grpLinks);

            grpLinks.Controls.Add(new Label { Text = "Родительские узлы", Location = new Point(10, 20), AutoSize = true });
            lbParents = new ListBox { Location = new Point(10, 40), Size = new Size(380, 60) };
            foreach (var p in _node.ParentNames) lbParents.Items.Add(p);
            grpLinks.Controls.Add(lbParents);

            btnDelParent = new Button { Text = "Удалить родительский узел", Location = new Point(230, 105), Size = new Size(160, 25) };
            btnDelParent.Click += BtnDelParent_Click;
            grpLinks.Controls.Add(btnDelParent);

            grpLinks.Controls.Add(new Label { Text = "Остальные узлы", Location = new Point(10, 130), AutoSize = true });
            lbOthers = new ListBox { Location = new Point(10, 150), Size = new Size(380, 45) };
            grpLinks.Controls.Add(lbOthers);

            btnAddParent = new Button { Text = "Сделать родительским узлом", Location = new Point(210, 95), Size = new Size(180, 25) };
            btnAddParent.Location = new Point(210, 100);
            grpLinks.Controls.Add(btnAddParent);
            // Перенесем кнопку ниже списка остальных узлов для удобства
            lbOthers.Location = new Point(10, 45);
            lbParents.Location = new Point(10, 115);
            btnDelParent.Location = new Point(230, 80);
            btnAddParent.Location = new Point(210, 135);
            grpLinks.Controls.SetChildIndex(lbParents, 1);
            grpLinks.Controls.SetChildIndex(btnDelParent, 2);
            grpLinks.Controls.SetChildIndex(lbOthers, 3);
            grpLinks.Controls.SetChildIndex(btnAddParent, 4);

            // Перестроим порядок как на скриншоте:
            grpLinks.Controls.Clear();
            grpLinks.Controls.Add(new Label { Text = "Родительские узлы", Location = new Point(10, 20), AutoSize = true });
            grpLinks.Controls.Add(lbParents);
            grpLinks.Controls.Add(btnDelParent);
            grpLinks.Controls.Add(new Label { Text = "Остальные узлы", Location = new Point(10, 125), AutoSize = true });
            grpLinks.Controls.Add(lbOthers);
            grpLinks.Controls.Add(btnAddParent);

            btnAddParent.Click += BtnAddParent_Click;
            RefreshOthers();

            // Кнопка распределения
            btnSetDist = new Button { Text = "Задать распределение", Location = new Point(15, 520), Size = new Size(150, 28) };
            btnSetDist.Click += BtnSetDist_Click;
            grpMain.Controls.Add(btnSetDist);

            // Кнопки внизу
            btnSave = new Button { Text = "Внести изменения", Location = new Point(170, 520), Size = new Size(130, 28) };
            btnCancel = new Button { Text = "Отменить", Location = new Point(310, 520), Size = new Size(95, 28) };
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            grpMain.Controls.Add(btnSave);
            grpMain.Controls.Add(btnCancel);
        }

        private void RefreshOthers()
        {
            lbOthers.Items.Clear();
            foreach (var n in _allNodes)
            {
                if (n.Name != _node.Name && !lbParents.Items.Contains(n.Name))
                    lbOthers.Items.Add(n.Name);
            }
        }

        private void BtnAddState_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtStateChange.Text) && !lbStates.Items.Contains(txtStateChange.Text))
            {
                lbStates.Items.Add(txtStateChange.Text);
                txtStateChange.Clear();
            }
        }

        private void BtnDelState_Click(object sender, EventArgs e)
        {
            if (lbStates.SelectedIndex >= 0)
                lbStates.Items.RemoveAt(lbStates.SelectedIndex);
        }

        private void BtnAddParent_Click(object sender, EventArgs e)
        {
            if (lbOthers.SelectedItem != null)
            {
                lbParents.Items.Add(lbOthers.SelectedItem);
                lbOthers.Items.Remove(lbOthers.SelectedItem);
            }
        }

        private void BtnDelParent_Click(object sender, EventArgs e)
        {
            if (lbParents.SelectedItem != null)
            {
                lbOthers.Items.Add(lbParents.SelectedItem);
                lbParents.Items.Remove(lbParents.SelectedItem);
            }
        }

        private void BtnSetDist_Click(object sender, EventArgs e)
        {
            // Временно обновляем данные узла для передачи в форму распределения
            ApplyChangesToNode();
            var distForm = new DistributionForm(_node, _allNodes);
            distForm.ShowDialog();
        }

        private void ApplyChangesToNode()
        {
            _node.Name = txtName.Text.Trim();
            _node.States = lbStates.Items.Cast<string>().ToList();
            _node.ParentNames = lbParents.Items.Cast<string>().ToList();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || lbStates.Items.Count < 2)
            {
                MessageBox.Show("Укажите имя узла и минимум 2 состояния.");
                return;
            }
            ApplyChangesToNode();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}