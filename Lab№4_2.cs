using System;
using System.Collections.Generic;

namespace Lab_4_Dijkstra
{
    class Program
    {
        // Константа умовної нескінченності для позначення відсутності ребра
        const int INF = 99999; 

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("==============================================");
            Console.WriteLine(" ПОШУК НАЙКОРОТШОГО ШЛЯХУ (АЛГОРИТМ ДЕЙКСТРИ) ");
            Console.WriteLine("==============================================\n");

            int verticesCount = 6; // Загальна кількість вершин у графі
            int startVertex = 1;   // Стартова вершина для розрахунку

            // Створення екземплярів графів різних типів представлення
            var listGraph = new WeightedGraphList(verticesCount);
            var matrixGraph = new WeightedGraphMatrix(verticesCount);

            int[][] customEdges = new int[][] {
                new int[] {1, 2, 4},
                new int[] {1, 3, 2},
                new int[] {2, 3, 1},
                new int[] {2, 4, 5},
                new int[] {3, 4, 8},
                new int[] {3, 5, 10},
                new int[] {4, 5, 2},
                new int[] {4, 6, 6},
                new int[] {5, 6, 3}
            };

            // Ініціалізація структур даних вагами ребер
            foreach (var edge in customEdges)
            {
                listGraph.AddEdge(edge[0], edge[1], edge[2]);
                matrixGraph.AddEdge(edge[0], edge[1], edge[2]);
            }

            Console.WriteLine($">>> РЕЗУЛЬТАТИ ОБЧИСЛЕНЬ<<<");
            Console.WriteLine($"Фіксована початкова точка відліку маршрутів — Вершина {startVertex}.\n");

            // Виклик розрахунків для обох моделей представлення графа
            listGraph.ExecuteDijkstra(startVertex);
            matrixGraph.ExecuteDijkstra(startVertex);

            Console.ReadLine();
        }

        // Клас для елемента списку суміжності
        class GraphNode
        {
            public int Vertex { get; set; }
            public int Weight { get; set; }
            public GraphNode(int v, int w) 
            { 
                Vertex = v; Weight = w; 
            }
        }

        // РЕАЛІЗАЦІЯ 1: АЛГОРИТМ ДЕЙКСТРИ НА ОСНОВІ СПИСКУ СУМІЖНОСТІ
        class WeightedGraphList
        {
            private int _vCount;
            private List<GraphNode>[] _adjList;

            public WeightedGraphList(int vertices)
            {
                _vCount = vertices;
                _adjList = new List<GraphNode>[vertices + 1];
    
                for (int i = 0; i < _adjList.Length; i++) 
                {
                    _adjList[i] = new List<GraphNode>();
                }
            }

            public void AddEdge(int u, int v, int weight)
            {
                _adjList[u].Add(new GraphNode(v, weight));
                _adjList[v].Add(new GraphNode(u, weight));
            }

            public void ExecuteDijkstra(int start)
            {
                int[] dist = new int[_vCount + 1];
                bool[] visited = new bool[_vCount + 1];

                for (int i = 1; i <= _vCount; i++) 
                { 
                    dist[i] = INF; visited[i] = false; 
                }

                dist[start] = 0;

                for (int count = 1; count <= _vCount - 1; count++)
                {
                    int u = FindMinVertex(dist, visited);
                    if (u == -1) 
                        break;

                    visited[u] = true;

                    foreach (var neighbor in _adjList[u])
                    {
                        if (!visited[neighbor.Vertex] && dist[u] != INF && dist[u] + neighbor.Weight < dist[neighbor.Vertex])
                        {
                            dist[neighbor.Vertex] = dist[u] + neighbor.Weight;
                        }
                    }
                }
                PrintResults("Реалізація через СПИСОК СУМІЖНОСТІ", dist);
            }

            private int FindMinVertex(int[] dist, bool[] visited)
            {
                int min = INF, minIndex = -1;
                for (int v = 1; v <= _vCount; v++)
                {
                    if (!visited[v] && dist[v] <= min) { min = dist[v]; minIndex = v; }
                }
                return minIndex;
            }

            private void PrintResults(string title, int[] dist)
            {
                Console.WriteLine($"[+] {title}:");
                for (int i = 1; i <= _vCount; i++)
                {
                    Console.WriteLine($"Найкоротша метрика колії (1 -> {i}) = {dist[i]}");
                }
                Console.WriteLine();
            }
        }

        // РЕАЛІЗАЦІЯ 2: АЛГОРИТМ ДЕЙКСТРИ НА ОСНОВІ МАТРИЦІ СУМІЖНОСТІ
        class WeightedGraphMatrix
        {
            private int _vCount;
            private int[,] _matrix;

            public WeightedGraphMatrix(int vertices)
            {
                _vCount = vertices;
                _matrix = new int[vertices + 1, vertices + 1];
                for (int i = 1; i <= vertices; i++)
                {
                    for (int j = 1; j <= vertices; j++)
                    {
                        _matrix[i, j] = (i == j) ? 0 : INF;
                    }
                }
            }

            public void AddEdge(int u, int v, int weight)
            {
                _matrix[u, v] = weight;
                _matrix[v, u] = weight;
            }

            public void ExecuteDijkstra(int start)
            {
                int[] dist = new int[_vCount + 1];
                bool[] visited = new bool[_vCount + 1];

                for (int i = 1; i <= _vCount; i++) 
                { 
                    dist[i] = INF; visited[i] = false; 
                }
                dist[start] = 0;

                for (int count = 1; count <= _vCount - 1; count++)
                {
                    int u = FindMinVertex(dist, visited);
                    if (u == -1) 
                        break;

                    visited[u] = true;

                    for (int v = 1; v <= _vCount; v++)
                    {
                        if (!visited[v] && _matrix[u, v] != INF && dist[u] != INF && dist[u] + _matrix[u, v] < dist[v])
                        {
                            dist[v] = dist[u] + _matrix[u, v];
                        }
                    }
                }
                PrintResults("Реалізація через МАТРИЦЮ СУМІЖНОСТІ", dist);
            }

            private int FindMinVertex(int[] dist, bool[] visited)
            {
                int min = INF, minIndex = -1;
                for (int v = 1; v <= _vCount; v++)
                {
                    if (!visited[v] && dist[v] <= min) 
                    { 
                        min = dist[v]; 
                        minIndex = v; 
                    }
                }
                return minIndex;
            }

            private void PrintResults(string title, int[] dist)
            {
                Console.WriteLine($"[+] {title}:");
                for (int i = 1; i <= _vCount; i++)
                {
                    Console.WriteLine($"Найкоротша метрика колії (1 -> {i}) = {dist[i]}");
                }
                Console.WriteLine();
            }
        }
    }
}