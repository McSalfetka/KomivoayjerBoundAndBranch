using Microsoft.VisualBasic;
using SiAODKurs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

public partial class MainForm : Form
{
    double inf = double.PositiveInfinity;
    public double[][] smej;
    public Komivoyajer komivoyajer;
    public class Vertex
    {
        public int number { get; set; }
        public Point Position { get; set; }
        public bool IsSelected { get; set; } = false;
        public int Radius { get; set; } = 20;
        public bool Contains(Point p)
        {
            return Math.Pow(p.X - Position.X, 2) + Math.Pow(p.Y - Position.Y, 2) <= Radius * Radius;
        }
    }

    public class Edges
    {
        public Vertex from { get; set; }
        public Vertex to { get; set; }
        public double length { get; set; }

    }
    public List<Vertex> vertices = new List<Vertex>();
    private List<Edges> edges = new List<Edges>();
    List<Edges> alongTheWay = new List<Edges>();
    private Vertex selectedVertex1 = null;
    private Vertex selectedVertex2 = null;

    private bool isDragging = false;
    private Vertex draggedVertex = null;
    private PointF dragOffset;

    private Panel panelGraph;
    private Button btnAddVertex;
    private Button btnConnectVertices;
    private Button btnDelete;
    private Button btnMatrix;
    private Button btnConclude;
    private TextBox showCase;
    private TextBox timeBox;
    private Button btnTree;
    private Point offset;
    public MainForm()
    {
        InitializeComponent();
        typeof(Panel).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
        .SetValue(panelGraph, true, null);
        // Обработчики кнопок
        btnAddVertex.Click += BtnAddVertex_Click;
        btnConnectVertices.Click += BtnConnectVertices_Click;
        btnDelete.Click += BtnDelete_Click;

        panelGraph.Paint += PanelGraph_Paint;
        panelGraph.MouseDown += PanelGraph_MouseDown;
        panelGraph.MouseMove += PanelGraph_MouseMove;
        panelGraph.MouseUp += PanelGraph_MouseUp;
    }

    private void BtnAddVertex_Click(object sender, EventArgs e)
    {
        btnTree.Enabled = false;
        // Добавляем вершину по центру панели
        var v = new Vertex { Position = new Point(panelGraph.ClientSize.Width / 2, panelGraph.ClientSize.Height / 2), number = vertices.Count+1 };
        vertices.Add(v);
        alongTheWay.Clear();
        panelGraph.Invalidate();
    }

    private void BtnConnectVertices_Click(object sender, EventArgs e)
    {
        btnTree.Enabled = false;
        if (selectedVertex1 != null && selectedVertex2 != null && selectedVertex1 != selectedVertex2 && !edges.Contains(edges.Find(x => x.from == selectedVertex1 && x.to == selectedVertex2)))
        {
            // Создаём ориентированное ребро
            string dN;
            do
            {
                dN = Interaction.InputBox("Введите длину пути:", "Длина пути");
                if (string.IsNullOrWhiteSpace(dN))
                {
                    break;
                }

            } while (!Regex.IsMatch(dN, @"^\d+$"));
            if (Regex.IsMatch(dN, @"^\d+$"))
            {
                edges.Add(new Edges { from = selectedVertex1, to = selectedVertex2, length = Convert.ToDouble(dN) });
            }
            else
            {
                MessageBox.Show("Ввод отменен или был некорректен.");
            }
            
            // Снимаем выделение
            selectedVertex1.IsSelected = false;
            selectedVertex2.IsSelected = false;
            selectedVertex1 = null;
            selectedVertex2 = null;
            panelGraph.Invalidate();
            showCase.Text = "Вершины связаны";
            alongTheWay.Clear();

        }
        else if(edges.Contains(edges.Find(x => x.from == selectedVertex1 && x.to == selectedVertex2)))
        {
            edges.Remove(edges.Find(x => x.from == selectedVertex1 && x.to == selectedVertex2));
            selectedVertex1.IsSelected = false;
            selectedVertex2.IsSelected = false;
            selectedVertex1 = null;
            selectedVertex2 = null;
            panelGraph.Invalidate();
            showCase.Text = "Вершины развязаны";
            alongTheWay.Clear();
        }
        else
        {
            MessageBox.Show("Выберите два различных вершины для соединения");
        }
    }

    private void BtnDelete_Click(object sender, EventArgs e)
    {
        btnTree.Enabled = false;
        if (selectedVertex1 != null)
        {
            // Удаляем все рёбра, связанные с выбранной вершиной
            edges.RemoveAll(edge => edge.from == selectedVertex1 || edge.to == selectedVertex1);
            // Удаляем вершину

            for(int i = selectedVertex1.number; i < vertices.Count; i++)
            {
                vertices[i].number = i;
            }

            vertices.Remove(selectedVertex1);
            selectedVertex1 = null;
            selectedVertex2 = null;
            alongTheWay.Clear();
            panelGraph.Invalidate();
        }
        

    }

    private void PanelGraph_Paint(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        // Рисуем рёбра
        Pen arrowPen = new Pen(Color.Black, 2);
        foreach (var edge in edges)
        {
            DrawArrow(g, arrowPen, edge.from.Position, edge.to.Position, edge.length);
        }
        arrowPen = new Pen(Color.Red, 2);
        if(alongTheWay.Count > 0)
        {
            foreach (var aTW in alongTheWay)
            {
                DrawArrow(g, arrowPen, aTW.from.Position, aTW.to.Position, aTW.length);
            }
        }

        // Рисуем вершины
        foreach (var v in vertices)
        {
            Brush brush = v.IsSelected ? Brushes.Red : Brushes.Blue;
            Pen pen = v.IsSelected ? Pens.Red : Pens.Blue;
            g.DrawEllipse(pen, v.Position.X - v.Radius, v.Position.Y - v.Radius, v.Radius * 2, v.Radius * 2);
            var size = g.MeasureString(v.number.ToString(), Font);
            g.DrawString(v.number.ToString(), Font, Brushes.Black, v.Position.X - size.Width / 2, v.Position.Y - size.Height / 2);
        }
        //panelGraph.Invalidate();
    }

    private void DrawArrow(Graphics g, Pen pen, Point from, Point to, double length)
    {
        const int arrowSize = 15;

        // Вычисляем угол стрелки
        double angle = Math.Atan2(to.Y - from.Y, to.X - from.X);

        PointF toP = CircleSurface(from, to);
        PointF fromP = CircleSurface(to, from);
        g.DrawLine(pen, fromP, toP);
        PointF arrowPoint1 = new PointF(
            (float)(toP.X - arrowSize * Math.Cos(angle - Math.PI / 6)),
            (float)(toP.Y - arrowSize * Math.Sin(angle - Math.PI / 6))
        );
        PointF arrowPoint2 = new PointF(
            (float)(toP.X - arrowSize * Math.Cos(angle + Math.PI / 6)),
            (float)(toP.Y - arrowSize * Math.Sin(angle + Math.PI / 6))
        );
        if (pen.Color == Color.Red) g.FillPolygon(Brushes.Red, new PointF[] { toP, arrowPoint1, arrowPoint2 });
        else g.FillPolygon(Brushes.Black, new PointF[] { toP, arrowPoint1, arrowPoint2 });
        //g.FillPolygon(Brushes.Black, new PointF[] { toP, arrowPoint1, arrowPoint2 });


        // Рассчитываем позицию текста (посередине стрелки)
        float midX = (fromP.X + toP.X) / 2;
        float midY = (fromP.Y + toP.Y) / 2;

        // Создаем новую графическую трансформацию для поворота текста
        System.Drawing.Drawing2D.GraphicsState gS = g.Save(); // Сохраняем состояние графики

        // Перемещаем системные координаты к центру текста
        g.TranslateTransform(midX, midY);

        // Поворот на угол стрелки (в градусах)
        g.RotateTransform((float)(angle * 180 / Math.PI));

        // Вычисляем размер текста
        SizeF textSize = g.MeasureString(length.ToString(), SystemFonts.DefaultFont);

        // Рисуем текст так, чтобы он был по центру
        if (pen.Color == Color.Red) g.DrawString(length.ToString(), SystemFonts.DefaultFont, Brushes.Red, -textSize.Width / 2, -textSize.Height / 2 + 10);
        else g.DrawString(length.ToString(), SystemFonts.DefaultFont, Brushes.Black, -textSize.Width / 2, -textSize.Height / 2 + 10);

        g.Restore(gS); // Восстанавливаем состояние графики
    }

    private PointF CircleSurface(Point from, Point to)
    {
        double A = Math.Pow(to.X - from.X, 2) + Math.Pow(to.Y - from.Y, 2);
        double B = 2 * (to.X - from.X) * (from.X - to.X) + 2 * (to.Y - from.Y) * (from.Y - to.Y);
        double C = Math.Pow(from.Y - to.Y, 2) + Math.Pow(from.X - to.X, 2) - 400;

        double discr = Math.Pow(B, 2) - 4 * A * C;
        double t = (-B - Math.Sqrt(discr)) / (2 * A);
        return new PointF(
            (float)(from.X + t * (to.X - from.X)),
            (float)(from.Y + t * (to.Y - from.Y))
        );
    }

    private void PanelGraph_MouseDown(object sender, MouseEventArgs e)
    {
        Point clickPoint = e.Location;

        // Проверяем, есть ли вершина под курсором
        foreach (var v in vertices)
        {
            if (v.Contains(clickPoint))
            {
                // Если вершина найдена
                if (Control.ModifierKeys == Keys.Shift)
                {
                    // Выделение вершины
                    v.IsSelected = !v.IsSelected;

                    // Ограничение: максимум 2 выделенные вершины
                    int selectedCount = 0;
                    foreach (var vv in vertices)
                        if (vv.IsSelected)
                            selectedCount++;
                    if (selectedCount > 2)
                    {
                        // Снимаем выделение последней добавленной
                        v.IsSelected = false;
                        MessageBox.Show("Можно выбрать только две вершины одновременно.");
                    }

                    // Запоминаем выбранную вершину для соединения
                    if (v.IsSelected)
                    {
                        if (selectedVertex1 == null)
                        {
                            selectedVertex1 = v;
                        }
                        else if (selectedVertex2 == null)
                        {
                            selectedVertex2 = v;
                        }
                        else
                        {
                            // Уже две выбранные, ничего не делаем
                        }
                    }
                    else
                    {
                        if (selectedVertex1 == v) selectedVertex1 = null;
                        if (selectedVertex2 == v) selectedVertex2 = null;
                    }
                    panelGraph.Invalidate();
                }
                else
                {
                    // Перетаскивание вершины
                    isDragging = true;
                    draggedVertex = v;
                    dragOffset = new PointF(e.X - v.Position.X, e.Y - v.Position.Y);
                    panelGraph.Invalidate();
                }
                break;
            }
        }
    }

    private void PanelGraph_MouseMove(object sender, MouseEventArgs e)
    {
        if (isDragging && draggedVertex != null)
        {
            draggedVertex.Position = new Point(e.X - offset.X, e.Y - offset.Y);
            panelGraph.Invalidate();
        }
    }

    private void PanelGraph_MouseUp(object sender, MouseEventArgs e)
    {
        isDragging = false;
        draggedVertex = null;
    }

    private void InitializeComponent()
    {
            this.panelGraph = new System.Windows.Forms.Panel();
            this.btnAddVertex = new System.Windows.Forms.Button();
            this.btnConnectVertices = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnMatrix = new System.Windows.Forms.Button();
            this.btnConclude = new System.Windows.Forms.Button();
            this.showCase = new System.Windows.Forms.TextBox();
            this.timeBox = new System.Windows.Forms.TextBox();
            this.btnTree = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // panelGraph
            // 
            this.panelGraph.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelGraph.Location = new System.Drawing.Point(12, 60);
            this.panelGraph.Name = "panelGraph";
            this.panelGraph.Size = new System.Drawing.Size(1154, 677);
            this.panelGraph.TabIndex = 0;
            // 
            // btnAddVertex
            // 
            this.btnAddVertex.Location = new System.Drawing.Point(12, 12);
            this.btnAddVertex.Name = "btnAddVertex";
            this.btnAddVertex.Size = new System.Drawing.Size(90, 40);
            this.btnAddVertex.TabIndex = 1;
            this.btnAddVertex.Text = "Создать вершину";
            this.btnAddVertex.UseVisualStyleBackColor = true;
            // 
            // btnConnectVertices
            // 
            this.btnConnectVertices.Location = new System.Drawing.Point(109, 12);
            this.btnConnectVertices.Name = "btnConnectVertices";
            this.btnConnectVertices.Size = new System.Drawing.Size(90, 40);
            this.btnConnectVertices.TabIndex = 2;
            this.btnConnectVertices.Text = "Связать/Развязать";
            this.btnConnectVertices.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(206, 12);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 40);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Удалить вершину";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnMatrix
            // 
            this.btnMatrix.Location = new System.Drawing.Point(679, 12);
            this.btnMatrix.Name = "btnMatrix";
            this.btnMatrix.Size = new System.Drawing.Size(90, 40);
            this.btnMatrix.TabIndex = 4;
            this.btnMatrix.Text = "Марица смежности";
            this.btnMatrix.UseVisualStyleBackColor = true;
            this.btnMatrix.Click += new System.EventHandler(this.btnMatrix_Click);
            // 
            // btnConclude
            // 
            this.btnConclude.Location = new System.Drawing.Point(582, 12);
            this.btnConclude.Name = "btnConclude";
            this.btnConclude.Size = new System.Drawing.Size(90, 40);
            this.btnConclude.TabIndex = 5;
            this.btnConclude.Text = "Решить задачу";
            this.btnConclude.UseVisualStyleBackColor = true;
            this.btnConclude.Click += new System.EventHandler(this.btnConclude_Click);
            // 
            // showCase
            // 
            this.showCase.Enabled = false;
            this.showCase.Location = new System.Drawing.Point(302, 4);
            this.showCase.Name = "showCase";
            this.showCase.ReadOnly = true;
            this.showCase.Size = new System.Drawing.Size(220, 22);
            this.showCase.TabIndex = 6;
            // 
            // timeBox
            // 
            this.timeBox.Enabled = false;
            this.timeBox.Location = new System.Drawing.Point(302, 32);
            this.timeBox.Name = "timeBox";
            this.timeBox.ReadOnly = true;
            this.timeBox.Size = new System.Drawing.Size(220, 22);
            this.timeBox.TabIndex = 7;
            // 
            // btnTree
            // 
            this.btnTree.Enabled = false;
            this.btnTree.Location = new System.Drawing.Point(775, 14);
            this.btnTree.Name = "btnTree";
            this.btnTree.Size = new System.Drawing.Size(90, 40);
            this.btnTree.TabIndex = 8;
            this.btnTree.Text = "Дерево";
            this.btnTree.UseVisualStyleBackColor = true;
            this.btnTree.Click += new System.EventHandler(this.btnTree_Click);
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(1178, 749);
            this.Controls.Add(this.btnTree);
            this.Controls.Add(this.timeBox);
            this.Controls.Add(this.showCase);
            this.Controls.Add(this.btnConclude);
            this.Controls.Add(this.btnMatrix);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnConnectVertices);
            this.Controls.Add(this.btnAddVertex);
            this.Controls.Add(this.panelGraph);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "MainForm";
            this.Text = "Комивояжер";
            this.ResumeLayout(false);
            this.PerformLayout();

    }

    private void btnMatrix_Click(object sender, EventArgs e)
    {
        btnTree.Enabled = false;
        if (vertices.Count >= 3)
        {
            FormSmej();

            MatrixOfWays mat = new MatrixOfWays(this, vertices.Count);
            mat.Show();
            showCase.Text = "Матрица смежности обновлена";
        }
        else MessageBox.Show("Создайте хотя бы 3 вершины", "Недостаточно вершин", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
    private void FormSmej()
    {
        alongTheWay.Clear();
        panelGraph.Invalidate();
        smej = new double[vertices.Count][];
        for (int i = 0; i < vertices.Count; i++)
        {
            smej[i] = new double[vertices.Count];
        }
        for (int i = 0; i < vertices.Count; i++)
        {
            for (int j = 0; j < vertices.Count; j++)
            {
                smej[i][j] = inf;
            }
        }
        foreach (var edge in edges)
        {
            smej[edge.from.number - 1][edge.to.number - 1] = edge.length;
        }
    }

    private void btnConclude_Click(object sender, EventArgs e)
    {
        if(vertices.Count < 3)
        {
            MessageBox.Show("Недостаточно вершин в графе", "Неверное условие", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        else if(edges.Count < 3)
        {
            MessageBox.Show("Недостаточно путей в графе", "Неверное условие", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        else
        {
            FormSmej();
            int countI;
            int countJ;
            bool canConclude = true;
            for(int i = 0; i < vertices.Count;i++)
            {
                countI = 0;
                countJ = 0;
                for (int j = 0;j < vertices.Count;j++)
                {
                    if (smej[i][j]==inf) countI++;
                    if (smej[j][i]==inf) countJ++;
                }
                if (countI >= vertices.Count || countJ >= vertices.Count)
                {
                    canConclude = false;
                    break;
                }
            }
            if (canConclude)
            {
                komivoyajer = new Komivoyajer(smej);
                komivoyajer.KomivoyajerConclude();
                if (komivoyajer.theWay.Count == vertices.Count)
                {
                    foreach(var w in komivoyajer.theWay)
                    {
                        alongTheWay.Add(edges.Find(x => x.from.number == w.Item1+1 && x.to.number == w.Item2+1));
                    }
                    panelGraph.Invalidate();


                    showCase.Text = "Длина кратчайшего пути " + komivoyajer.H.ToString();
                    timeBox.Text = "Время выполнения " + komivoyajer.sw.Elapsed;
                    btnTree.Enabled = true;
                }
                else MessageBox.Show("Все вершины не могут быть посещены", "Ошибка решения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else MessageBox.Show("Некоторые вершины не связанны с другими.", "Ошибка решения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public void ChangeEdges()
    {
        edges = new List<Edges>();
        for (int i = 0;i < smej.Length;i++)
        {
            for (int j = 0;j < smej.Length; j++)
            {
                if (smej[i][j] != inf)
                {
                    edges.Add(new Edges { from = vertices.Find(x=>x.number==i+1), to= vertices.Find(x => x.number == j+1), length = smej[i][j] });
                }
            }
        }
        panelGraph.Invalidate();
    }

    private void btnTree_Click(object sender, EventArgs e)
    {

        DrawinTree drawinTree = new DrawinTree(komivoyajer.tree);
        drawinTree.Show();
        //MatrixOfWays mat = new MatrixOfWays(this, vertices.Count);
        //mat.Show();
    }
}
