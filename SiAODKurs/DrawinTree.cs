using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SiAODKurs
{
    public partial class DrawinTree : Form
    {
        Komivoyajer.Tree tree;
        public DrawinTree(Komivoyajer.Tree tree)
        {
            this.tree = tree;
            InitializeComponent();
            panelTree.Paint += panelTree_Paint;
        }
        private void panelTree_Paint(object sender, PaintEventArgs e)
        {
            if (tree == null || tree.nodes.Count == 0) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Определим уровни узлов
            var levels = GetNodeLevels(tree);
            // Расчет позиций
            var positions = GetNodePositions(levels, panelTree.ClientSize);

            // Храним точки узлов по номеру
            Dictionary<int, PointF> nodePoints = new Dictionary<int, PointF>();

            // Рисуем узлы
            foreach (var node in tree.nodes)
            {
                var pos = positions[node.num];
                nodePoints[node.num] = pos;

                // Нарисовать кружок
                float radius = 20;
                g.FillEllipse(Brushes.LightBlue, pos.X - radius, pos.Y - radius, radius * 2, radius * 2);
                g.DrawEllipse(Pens.Black, pos.X - radius, pos.Y - radius, radius * 2, radius * 2);

                // Текст внутри
                string text = node.num.ToString();
                var stringSize = g.MeasureString(text, Font);
                g.DrawString(text, Font, Brushes.Black, pos.X - stringSize.Width / 2, pos.Y - stringSize.Height / 2);
                g.DrawString(node.length.ToString(), Font, Brushes.Black, pos.X - stringSize.Width / 2, pos.Y + radius);

            }

            // Отрисовать дуги
            foreach (var node in tree.nodes)
            {
                Console.WriteLine(node.num + " " + node.left + " " + node.right + " " + node.length + " " + node.edge);
                var parentPos = nodePoints[node.num];
                if (node.left != 0)
                {
                    var childPos = nodePoints[node.left];
                    // провести линию
                    g.DrawLine(Pens.Black, parentPos, childPos);
                    // подпись дуги (например, edge) чуть ближе к родителю
                    DrawEdgeLabel(g, parentPos, childPos, tree.nodes[node.left-1].edge);
                }
                if (node.right != 0)
                {
                    var childPos = nodePoints[node.right];
                    g.DrawLine(Pens.Black, parentPos, childPos);
                    DrawEdgeLabel(g, parentPos, childPos, tree.nodes[node.right-1].edge);
                }
            }
        }

        // Расчет уровней узлов (глубина) и их насыщенности
        private Dictionary<int, int> GetNodeLevels(Komivoyajer.Tree tree)
        {
            var levels = new Dictionary<int, int>();
            var queue = new Queue<(int nodeNum, int level)>();
            // Предположим, что корень — это узел с номером 1
            queue.Enqueue((1, 0));

            while (queue.Count > 0)
            {
                var (num, level) = queue.Dequeue();
                levels[num] = level;

                var node = tree.nodes.FirstOrDefault(n => n.num == num);
                if (node != null)
                {
                    if (node.left != 0)
                        queue.Enqueue((node.left, level + 1));
                    if (node.right != 0)
                        queue.Enqueue((node.right, level + 1));
                }
            }
            return levels;
        }


        // Расчет позиций узлов по уровням
        private Dictionary<int, PointF> GetNodePositions(Dictionary<int, int> levels, Size size)
        {
            var positions = new Dictionary<int, PointF>();
            // группируем узлы по уровню
            var levelGroups = new Dictionary<int, List<int>>();
            foreach (var kvp in levels)
            {
                if (!levelGroups.ContainsKey(kvp.Value))
                    levelGroups[kvp.Value] = new List<int>();
                levelGroups[kvp.Value].Add(kvp.Key);
            }

            int maxLevel = levelGroups.Keys.Max();

            float verticalSpacing = size.Height / (maxLevel + 1);
            foreach (var level in levelGroups.Keys)
            {
                int count = levelGroups[level].Count;
                float horizontalSpacing = size.Width / (count + 1);
                for (int i = 0; i < count; i++)
                {
                    int nodeNum = levelGroups[level][i];
                    float x = (i + 1) * horizontalSpacing;
                    float y = (level + 0.5f) * verticalSpacing; // чуть ниже верхней границы
                    positions[nodeNum] = new PointF(x, y);
                }
            }
            return positions;
        }

        // Функция для отрисовки подписи дуги
        private void DrawEdgeLabel(Graphics g, PointF from, PointF to, string label)
        {
            // позиция для подписи (средина линии)
            float midX = (from.X + to.X) / 2;
            float midY = (from.Y + to.Y) / 2;
            g.DrawString(label, Font, Brushes.Red, midX, midY);
        }
    }
}
