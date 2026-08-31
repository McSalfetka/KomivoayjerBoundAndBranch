using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;


public class Komivoyajer
{
    static double inf = double.PositiveInfinity;
    double[][] march;
    double[][] changed;
    public Stopwatch sw = new Stopwatch();
    public Komivoyajer(double[][] w)
    {
        march = new double[w.Length][];
        changed = new double[w.Length][];
        for (int i = 0; i < w.Length; i++)
        {
            march[i] = (double[])w[i].Clone();
            changed[i] = (double[])w[i].Clone();
        }
    }

    public List<(int, int)> theWay = new List<(int, int)>();
    List<(int, int)> savedWay = new List<(int, int)>();
    double savedH = inf;

    public double H = 0;
    double Halt = 0;
    public class Tree
    {
        public class Node
        {
            public int num { set; get; }
            public int left { set; get; }
            public int right { set; get; }
            public double length { set; get; }
            public string edge { set; get; }
        }
        public int currentNode { set; get; }
        public List<Node> nodes = new List<Node>();
        public List<Node> wayToCurrent = new List<Node>();
        public void CreateDescendant(double lengH, double lengH_alt, string n)
        {
            // нужно ли создавать потомков для дуги n
            if (wayToCurrent.Count == 0 || (wayToCurrent.Find(x => x.edge == n) is null && wayToCurrent.Find(x => x.edge == "!" + n) is null))
            {
                // создание правого потомка
                nodes[currentNode - 1].right = nodes.Count + 1;
                nodes.Add(new Node { num = nodes.Count + 1, length = lengH, edge = n });
                // создание левого потомка
                nodes[currentNode - 1].left = nodes.Count + 1;
                nodes.Add(new Node { num = nodes.Count + 1, length = lengH_alt, edge = "!" + n });
                ChangeCurrentNode();
            }
        }

        public void ChangeCurrentNode()
        {
            if (nodes[nodes.Count - 1].length >= nodes[nodes.Count - 2].length) currentNode = nodes[nodes.Count - 2].num;
            else currentNode = nodes[nodes.Count - 1].num;
        }
        public void CurrentNodeOnAnotherWay()
        {
            double minVal = inf;
            // nodes.Where(x => x.right == 0 && x.left == 0) && x.edge.First().ToString() == "!"
            foreach (Node node in nodes.Where(x => x.right == 0 && x.left == 0))
            {
                if (minVal > node.length)
                {
                    minVal = node.length;
                    currentNode = node.num;
                }
            }
        }

        public bool LesserWay(double l)
        {
            return nodes.Where(x => x.right == 0 && x.left == 0 && x.length < nodes[currentNode - 1].length && x.length < l).ToList().Count > 0;
        }

        public void CreateWayList()
        {
            wayToCurrent = new List<Node>();
            int nodeWhereStop = currentNode;
            wayToCurrent.Add(nodes[nodeWhereStop - 1]);
            while (nodeWhereStop != 1)
            {
                if (nodes.Find(x => x.right == nodeWhereStop || x.left == nodeWhereStop).edge != null) wayToCurrent.Add(nodes.Find(x => x.right == nodeWhereStop || x.left == nodeWhereStop));
                nodeWhereStop = nodes.Find(x => x.right == nodeWhereStop || x.left == nodeWhereStop).num;
            }
        }
    }

    public Tree tree = new Tree();
    void MatrixReduction(double[][] m)
    {
        double minValue;
        for (int i = 0; i < m.Length; i++)
        {
            minValue = inf;
            for (int j = 0; j < m[i].Length; j++)
            {
                if (m[i][j] < minValue && m[i][j] != inf) minValue = m[i][j];
            }
            if (minValue != inf) H += minValue;
            for (int j = 0; j < m[i].Length; j++)
            {
                if (m[i][j] != inf) m[i][j] -= minValue;
            }
        }
        for (int i = 0; i < m.Length; i++)
        {
            minValue = inf;
            for (int j = 0; j < m[i].Length; j++)
            {
                if (m[j][i] < minValue && m[j][i] != inf) minValue = m[j][i];
            }
            if (minValue != inf) H += minValue;
            for (int j = 0; j < m[i].Length; j++)
            {
                if (m[j][i] != inf) m[j][i] -= minValue;
            }
        }
    }


    void ExcludedMatrix(double[][] x)
    {

        List<double> incrEstimate = new List<double>();
        List<(int, int)> opt = new List<(int, int)>();
        for (int i = 0; i < x.Length; i++)
        {
            for (int j = 0; j < x[i].Length; j++)
            {
                if (x[i][j] != 0) continue;
                double minValueI = inf;
                for (int k = 0; k < x[i].Length; k++)
                {
                    if ((minValueI > x[i][k]) && k != j) minValueI = x[i][k];
                }
                double minValueJ = inf;
                for (int k = 0; k < x[i].Length; k++)
                {
                    if (minValueJ > x[k][j] && k != i) minValueJ = x[k][j];
                }
                opt.Add((i, j));
                incrEstimate.Add(minValueI + minValueJ);
            }
        }

        int ind = incrEstimate.IndexOf(incrEstimate.Max());
        Halt = incrEstimate[ind];
        theWay.Add(opt[ind]);
    }

    void GoThatWay(double[][] m)
    {
        Halt += H;
        double savedH = H;
        double[][] savedMat = new double[m.Length][];
        for (int i = 0; i < m.Length; i++)
        {
            savedMat[i] = (double[])m[i].Clone();
        }
        (int, int) choosenOpt = theWay[theWay.Count - 1];
        for (int i = 0; m.Length > i; i++)
        {
            m[i][choosenOpt.Item2] = inf;
            m[choosenOpt.Item1][i] = inf;
        }
        CloseWay(m);
        // какую дугу запретить?
        MatrixReduction(m);
        // перенести туда, где не используется инверсированный вариант
        if (tree.nodes.Count < 1)
        {
            tree.nodes.Add(new Tree.Node { num = 1, length = inf });
            tree.currentNode = 1;
        }
        if (tree.wayToCurrent.Count == 0 || (tree.wayToCurrent[0].length == Math.Min(H, Halt) && Halt != H) || (Halt == H && tree.wayToCurrent[0].edge.First().ToString() != "!"))
        {
            tree.CreateDescendant(H, Halt, choosenOpt.ToString());

            //if (H <= Halt)
            //{
            //    CloseWay(m);
            //}
            if (H > Halt)
            {
                H = savedH;
                for (int i = 0; i < m.Length; i++)
                {
                    m[i] = (double[])savedMat[i].Clone();
                }
                m[choosenOpt.Item1][choosenOpt.Item2] = inf;
                theWay.RemoveAt(theWay.Count - 1);
                MatrixReduction(m);
            }
            if (tree.wayToCurrent.Count > 0) tree.wayToCurrent.RemoveAt(0);
        }
        else
        {
            if (H <= Halt)
            {
                H = savedH;
                for (int i = 0; i < m.Length; i++)
                {
                    m[i] = (double[])savedMat[i].Clone();
                }
                m[choosenOpt.Item1][choosenOpt.Item2] = inf;
                theWay.RemoveAt(theWay.Count - 1);
                MatrixReduction(m);
            }
            //else
            //{
            //    CloseWay(m);
            //}
            if (tree.wayToCurrent.Count > 0) tree.wayToCurrent.RemoveAt(0);
        }
    }

    void CloseWay(double[][] m)
    {
        // Сначала было наоборот?
        if (theWay.Count == 1 || m[theWay[theWay.Count - 1].Item2][theWay[theWay.Count - 1].Item1] != inf)
        {
            m[theWay[theWay.Count - 1].Item2][theWay[theWay.Count - 1].Item1] = inf;
        }
        else
        {
            // noConnection - Дуга не имеет связи с другими
            // partyalConnection - Дуга связана с 1 другой дугой
            // fullConnection - Дуга связана с 2 другими дугами
            (int, int) currentNode;
            List<int> leftR = new List<int>();
            List<int> rightR = new List<int>();
            List<string> nodeConnectivity = new List<string>();
            for (int i = 0; i < theWay.Count; i++)
            {
                nodeConnectivity.Add("noConnection");
            }
            for (int i = 0; i < theWay.Count; i++)
            {
                currentNode = theWay[i];
                for (int j = 0; j < theWay.Count; j++)
                {
                    if (i == j) continue;
                    if (currentNode.Item1 == theWay[j].Item2)
                    {
                        switch (nodeConnectivity[i])
                        {
                            case "noConnection":
                                nodeConnectivity[i] = "partyalConnection";
                                if (!rightR.Contains(currentNode.Item2)) rightR.Add(currentNode.Item2);
                                if (!leftR.Contains(theWay[j].Item1)) leftR.Add(theWay[j].Item1);
                                continue;
                            case "partyalConnection":
                                nodeConnectivity[i] = "fullConnection";
                                break;
                        }
                    }
                    if (currentNode.Item2 == theWay[j].Item1)
                    {
                        switch (nodeConnectivity[i])
                        {
                            case "noConnection":
                                nodeConnectivity[i] = "partyalConnection";
                                if (!rightR.Contains(theWay[j].Item2)) rightR.Add(theWay[j].Item2);
                                if (!leftR.Contains(currentNode.Item1)) leftR.Add(currentNode.Item1);
                                continue;
                            case "partyalConnection":
                                nodeConnectivity[i] = "fullConnection";
                                break;
                        }
                    }
                }
            }

            for (int i = 0; i < nodeConnectivity.Count; i++)
            {
                if (nodeConnectivity[i] == "fullConnection")
                {
                    leftR.RemoveAll(x => x == theWay[i].Item1);
                    rightR.RemoveAll(x => x == theWay[i].Item2);
                }
            }

            if (rightR.Count > 0)
            {
                for (int i = 0; i < rightR.Count; i++)
                {
                    m[rightR[i]][leftR[i]] = inf;
                }
            }
        }
    }

    public void KomivoyajerConclude()
    {
        Console.Write("[");
        for (int i = 0; i < march.Length; i++)
        {
            Console.Write("[");
            for (int j = 0; j < march.Length; j++)
            {
                if (march[i][j] == inf) Console.Write("inf,");
                else Console.Write(march[i][j] + ", ");
            }
            Console.Write("], ");
        }
        Console.Write("]" + '\n');
        sw.Start();
        while (true)
        {
            H = 0;
            while (savedH > H)
            {
                if (theWay.Count == 0) MatrixReduction(changed);
                ExcludedMatrix(changed);
                GoThatWay(changed);
                //if (savedH <= H) break;
                int count = 0;
                for (int i = 0; i < changed.Length; i++)
                {
                    for (int j = 0; j < changed.Length; j++)
                    {
                        if (changed[i][j] != inf) count++;
                    }
                }
                if (count <= 2)
                {
                    for (int i = 0; i < changed.Length; i++)
                    {
                        for (int j = 0; j < changed.Length; j++)
                        {
                            if (changed[i][j] != inf) theWay.Add((i, j));
                        }
                    }
                    break;
                }
            }
            if (tree.LesserWay(savedH))
            {
                changed = new double[march.Length][];
                for (int i = 0; i < march.Length; i++)
                {
                    changed[i] = (double[])march[i].Clone();
                }
                if (savedH > H && theWay.Count == march.Length)
                {
                    savedH = H;
                    savedWay = new List<(int, int)>(theWay);
                }

                theWay.Clear();
                tree.CurrentNodeOnAnotherWay();
                tree.CreateWayList();
            }
            else
            {
                if (savedH < H)
                {
                    H = savedH;
                    theWay = new List<(int, int)>(savedWay);
                }
                break;
            }
        }
        sw.Stop();
    }
}
