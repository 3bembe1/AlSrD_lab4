using System;
using System.Collections.Generic;

namespace Lab_4
{
    class Program
    {
        // Перелічуваний тип для кольорів вершин згідно з теоретичним матеріалом:
        // White - невідвідана, Grey - відкрита/в процесі, Black - закрита/повністю оброблена
        enum VertexColor { White, Grey, Black }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("================================================================");
            Console.WriteLine(" РЕЗУЛЬТАТИ ОБХОДІВ ГРАФІВ ДЛЯ ЛАБОРАТОРНОЇ РОБОТИ (Мал. 1-4) ");
            Console.WriteLine("================================================================\n");

            // =========================================================================
            // ЗАВДАННЯ 1: Малюнок 1 (Вершини: 1, 2, 3, 4, 5)
            // Зв'язки: a(1-2), b(2-3), c(3-5), d(4-5), e(1-5), f(3-4), g(1-4)
            // =========================================================================
            int v1 = 5;
            GraphAdjacencyList listGraph1 = new GraphAdjacencyList(v1);
            GraphAdjacencyMatrix matrixGraph1 = new GraphAdjacencyMatrix(v1);
            
            int[][] edges1 = new int[][] {
                new int[] {1, 2}, new int[] {2, 3}, new int[] {3, 5},
                new int[] {4, 5}, new int[] {1, 5}, new int[] {3, 4}, new int[] {1, 4}
            };
            foreach (var edge in edges1) 
            { 
                listGraph1.AddEdge(edge[0], edge[1]); 
                matrixGraph1.AddEdge(edge[0], edge[1]); 
            }

            Console.WriteLine(">>> ЗАВДАННЯ ДЛЯ МАЛЮНКА 1 <<<");
            Console.Write("  Обхід углиб (DFS) [Список суміжності]:  "); listGraph1.DFS(1);
            Console.Write("  Обхід углиб (DFS) [Матриця суміжності]: "); matrixGraph1.DFS(1);
            Console.Write("  Обхід ушир (BFS)  [Список суміжності]:  "); listGraph1.BFS(1);
            Console.Write("  Обхід ушир (BFS)  [Матриця суміжності]: "); matrixGraph1.BFS(1);
            Console.WriteLine();


            // =========================================================================
            // ЗАВДАННЯ 2: Рисунок 2 (Вершини: 1, 2, 3, 4, 5, 6)
            // Зв'язки: a(1-6), b(1-2), c(1-3), d(6-4), e(2-3), f(3-4), g(6-5), h(5-4)
            // =========================================================================
            int v2 = 6;
            GraphAdjacencyList listGraph2 = new GraphAdjacencyList(v2);
            GraphAdjacencyMatrix matrixGraph2 = new GraphAdjacencyMatrix(v2);

            int[][] edges2 = new int[][] {
                new int[] {1, 6}, new int[] {1, 2}, new int[] {1, 3},
                new int[] {6, 4}, new int[] {2, 3}, new int[] {3, 4},
                new int[] {6, 5}, new int[] {5, 4}
            };
            foreach (var edge in edges2) 
            { 
                listGraph2.AddEdge(edge[0], edge[1]); 
                matrixGraph2.AddEdge(edge[0], edge[1]); 
            }

            Console.WriteLine(">>> ЗАВДАННЯ ДЛЯ МАЛЮНКА 2 <<<");
            Console.Write("  Обхід углиб (DFS) [Список суміжності]:  "); listGraph2.DFS(1);
            Console.Write("  Обхід углиб (DFS) [Матриця суміжності]: "); matrixGraph2.DFS(1);
            Console.Write("  Обхід ушир (BFS)  [Список суміжності]:  "); listGraph2.BFS(1);
            Console.Write("  Обхід ушир (BFS)  [Матриця суміжності]: "); matrixGraph2.BFS(1);
            Console.WriteLine();


            // =========================================================================
            // ЗАВДАННЯ 3: Малюнок 3 (Вершини: 1, 2, 3, 4, 5, 6)
            // Зв'язки: c(1-2), b(2-3), a(1-3), e(3-4), d(1-4), f(4-5), g(5-6), h(1-6)
            // =========================================================================
            int v3 = 6;
            GraphAdjacencyList listGraph3 = new GraphAdjacencyList(v3);
            GraphAdjacencyMatrix matrixGraph3 = new GraphAdjacencyMatrix(v3);

            int[][] edges3 = new int[][] {
                new int[] {1, 2}, new int[] {2, 3}, new int[] {1, 3},
                new int[] {3, 4}, new int[] {1, 4}, new int[] {4, 5},
                new int[] {5, 6}, new int[] {1, 6}
            };
            foreach (var edge in edges3) 
            { 
                listGraph3.AddEdge(edge[0], edge[1]); 
                matrixGraph3.AddEdge(edge[0], edge[1]); 
            }

            Console.WriteLine(">>> ЗАВДАННЯ ДЛЯ МАЛЮНКА 3 <<<");
            Console.Write("  Обхід углиб (DFS) [Список суміжності]:  "); listGraph3.DFS(1);
            Console.Write("  Обхід углиб (DFS) [Матриця суміжності]: "); matrixGraph3.DFS(1);
            Console.Write("  Обхід ушир (BFS)  [Список суміжності]:  "); listGraph3.BFS(1);
            Console.Write("  Обхід ушир (BFS)  [Матриця суміжності]: "); matrixGraph3.BFS(1);
            Console.WriteLine();


            // =========================================================================
            // ЗАВДАННЯ 4: Малюнок 4 (Вершини: 1, 2, 3, 4, 5, 6)
            // Зв'язки: a(1-6), b(6-5), c(1-5), g(1-4), f(4-3), e(3-2), d(1-2)
            // =========================================================================
            int v4 = 6;
            GraphAdjacencyList listGraph4 = new GraphAdjacencyList(v4);
            GraphAdjacencyMatrix matrixGraph4 = new GraphAdjacencyMatrix(v4);

            int[][] edges4 = new int[][] {
                new int[] {1, 6}, new int[] {6, 5}, new int[] {1, 5},
                new int[] {1, 4}, new int[] {4, 3}, new int[] {3, 2}, new int[] {1, 2}
            };
            foreach (var edge in edges4) 
            { 
                listGraph4.AddEdge(edge[0], edge[1]); 
                matrixGraph4.AddEdge(edge[0], edge[1]); 
            }

            Console.WriteLine(">>> ЗАВДАННЯ ДЛЯ МАЛЮНКА 4 <<<");
            Console.Write("  Обхід углиб (DFS) [Список суміжності]:  "); listGraph4.DFS(1);
            Console.Write("  Обхід углиб (DFS) [Матриця суміжності]: "); matrixGraph4.DFS(1);
            Console.Write("  Обхід ушир (BFS)  [Список суміжності]:  "); listGraph4.BFS(1);
            Console.Write("  Обхід ушир (BFS)  [Матриця суміжності]: "); matrixGraph4.BFS(1);

            Console.ReadLine();
        }

        // РЕАЛІЗАЦІЯ ГРАФА ЧЕРЕЗ СПИСОК СУМІЖНИХ ВЕРШИН
        class GraphAdjacencyList
        {
            private int _vCount;
            private List<int>[] _adjList;

            public GraphAdjacencyList(int vertices)
            {
                _vCount = vertices;
                _adjList = new List<int>[vertices + 1];
                for (int i = 1; i <= vertices; i++) _adjList[i] = new List<int>();
            }

            public void AddEdge(int u, int v)
            {
                _adjList[u].Add(v);
                _adjList[v].Add(u);
            }

            // Обхід углиб (DFS)
            public void DFS(int start)
            {
                VertexColor[] colors = new VertexColor[_vCount + 1];
                for (int i = 1; i <= _vCount; i++) 
                {
                    colors[i] = VertexColor.White; // Спочатку всі білі
                }

                List<int> res = new List<int>();
                DFSUti(start, colors, res);
                Console.WriteLine(string.Join(", ", res));
            }

            private void DFSUti(int u, VertexColor[] colors, List<int> res)
            {
                colors[u] = VertexColor.Grey; // Помічаємо сірим на вході

                res.Add(u);                   // Друк вершини до перефарбування в чорний колір

                _adjList[u].Sort();           // Сортуємо для обходу за зростанням індексів

                foreach (int v in _adjList[u])
                {
                    if (colors[v] == VertexColor.White) 
                    {
                        DFSUti(v, colors, res);
                    }
                }

                colors[u] = VertexColor.Black; // Фарбуємо в чорний, коли немає білих сусідів
            }

            // Обхід ушир (BFS)
            public void BFS(int start)
            {
                VertexColor[] colors = new VertexColor[_vCount + 1];
                for (int i = 1; i <= _vCount; i++) 
                {
                    colors[i] = VertexColor.White;
                }

                Queue<int> q = new Queue<int>();
                List<int> res = new List<int>();

                colors[start] = VertexColor.Grey;
                q.Enqueue(start);

                while (q.Count > 0)
                {
                    int u = q.Dequeue();
                    res.Add(u);

                    _adjList[u].Sort();
                    foreach (int v in _adjList[u])
                    {
                        if (colors[v] == VertexColor.White)
                        {
                            colors[v] = VertexColor.Grey; // Стає сірою при потраплянні в чергу
                            q.Enqueue(v);
                        }
                    }
                    colors[u] = VertexColor.Black;
                }
                Console.WriteLine(string.Join(", ", res));
            }
        }

        // РЕАЛІЗАЦІЯ ГРАФА ЧЕРЕЗ МАТРИЦЮ СУМІЖНОСТЕЙ
        class GraphAdjacencyMatrix
        {
            private int _vCount;
            private int[,] _matrix;

            public GraphAdjacencyMatrix(int vertices)
            {
                _vCount = vertices;
                _matrix = new int[vertices + 1, vertices + 1];
            }

            public void AddEdge(int u, int v)
            {
                _matrix[u, v] = 1;
                _matrix[v, u] = 1;
            }

            // Обхід углиб (DFS)
            public void DFS(int start)
            {
                VertexColor[] colors = new VertexColor[_vCount + 1];
                for (int i = 1; i <= _vCount; i++) 
                {
                    colors[i] = VertexColor.White;
                }

                List<int> res = new List<int>();
                DFSUti(start, colors, res);
                Console.WriteLine(string.Join(", ", res));
            }

            private void DFSUti(int u, VertexColor[] colors, List<int> res)
            {
                colors[u] = VertexColor.Grey;

                for (int v = 1; v <= _vCount; v++)
                {
                    if (_matrix[u, v] == 1 && colors[v] == VertexColor.White)
                    {
                        DFSUti(v, colors, res);
                    }
                }

                colors[u] = VertexColor.Black;
                res.Add(u); // Друк при чорнінні
            }

            public void BFS(int start)
            {
                VertexColor[] colors = new VertexColor[_vCount + 1];
                for (int i = 1; i <= _vCount; i++) 
                {
                    colors[i] = VertexColor.White;
                }

                Queue<int> q = new Queue<int>();
                List<int> res = new List<int>();

                colors[start] = VertexColor.Grey;
                q.Enqueue(start);

                while (q.Count > 0)
                {
                    int u = q.Dequeue();
                    res.Add(u);

                    // Проходимо по всьому рядку матриці для поточної вершини 'u'
                    for (int v = 1; v <= _vCount; v++)
                    {
                        // Якщо є зв'язок у матриці (1) та сусідня вершина ще біла
                        if (_matrix[u, v] == 1 && colors[v] == VertexColor.White)
                        {
                            colors[v] = VertexColor.Grey; // Міняємо колір на сірий
                            q.Enqueue(v);                 // Додаємо в чергу
                        }
                    }
                    colors[u] = VertexColor.Black;
                }
                Console.WriteLine(string.Join(", ", res));
            }
        }
    }
}