using System.Globalization;

namespace FA_lab_1
{
    public enum DistanceMetric
    {
        Euclidean,
        Manhattan,
        Minkowski,
        Chebyshev
    }

    public class Point
    {
        public double X { get; set; }
        public double Y { get; set; }
        public int ClusterId { get; set; } = -1;

        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }

        public override string ToString()
        {
            return $"({X:F2}, {Y:F2})";
        }
    }

    public class KMeansAdvanced
    {
        private readonly int _k;
        private readonly DistanceMetric _metric;
        private readonly double _p;
        private readonly Random _random;
        private List<Point> _centroids;
        private List<Point> _points;
        private const int MaxIterations = 100;

        public KMeansAdvanced(int k, DistanceMetric metric = DistanceMetric.Euclidean, double p = 2.0, int? seed = null)
        {
            _k = k;
            _metric = metric;
            _p = p;
            _random = seed.HasValue ? new Random(seed.Value) : new Random();
        }

        // Обчислення відстані згідно обраної метрики
        private double CalculateDistance(Point p1, Point p2)
        {
            double dx = Math.Abs(p1.X - p2.X);
            double dy = Math.Abs(p1.Y - p2.Y);

            return _metric switch
            {
                DistanceMetric.Euclidean => Math.Sqrt(dx * dx + dy * dy),
                DistanceMetric.Manhattan => dx + dy,
                DistanceMetric.Minkowski => Math.Pow(Math.Pow(dx, _p) + Math.Pow(dy, _p), 1.0 / _p),
                DistanceMetric.Chebyshev => Math.Max(dx, dy),
                _ => Math.Sqrt(dx * dx + dy * dy)
            };
        }

        // Ініціалізація центроїдів
        private void InitializeCentroids(List<Point> points)
        {
            _centroids = new List<Point>();

            double minX = points.Min(p => p.X);
            double maxX = points.Max(p => p.X);
            double minY = points.Min(p => p.Y);
            double maxY = points.Max(p => p.Y);

            Console.WriteLine("Початкові центроїди (випадково обрані):");
            for (int i = 0; i < _k; i++)
            {
                double x = minX + _random.NextDouble() * (maxX - minX);
                double y = minY + _random.NextDouble() * (maxY - minY);
                Point centroid = new Point(x, y) { ClusterId = i };
                _centroids.Add(centroid);
                Console.WriteLine($"Кластер {i + 1}: {centroid}");
            }
            Console.WriteLine();
        }

        // Призначення точок до найближчих центроїдів
        private bool AssignPointsToClusters()
        {
            bool changed = false;

            foreach (var point in _points)
            {
                double minDistance = double.MaxValue;
                int nearestCluster = -1;

                for (int i = 0; i < _centroids.Count; i++)
                {
                    double distance = CalculateDistance(point, _centroids[i]);
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        nearestCluster = i;
                    }
                }

                if (point.ClusterId != nearestCluster)
                {
                    point.ClusterId = nearestCluster;
                    changed = true;
                }
            }

            return changed;
        }

        // Оновлення центроїдів
        private void UpdateCentroids()
        {
            for (int i = 0; i < _k; i++)
            {
                var clusterPoints = _points.Where(p => p.ClusterId == i).ToList();

                if (clusterPoints.Count > 0)
                {
                    double newX = clusterPoints.Average(p => p.X);
                    double newY = clusterPoints.Average(p => p.Y);
                    _centroids[i].X = newX;
                    _centroids[i].Y = newY;
                }
            }
        }

        // Основний метод кластеризації
        public void Cluster(List<Point> points)
        {
            _points = points.Select(p => new Point(p.X, p.Y)).ToList();

            Console.WriteLine($"Кількість точок: {_points.Count}");
            Console.WriteLine($"Метрика відстані: {GetMetricName()}");
            Console.WriteLine($"Кількість кластерів: {_k}");
            Console.WriteLine();

            InitializeCentroids(_points);

            int iteration = 0;
            bool changed = true;

            while (changed && iteration < MaxIterations)
            {
                iteration++;
                Console.WriteLine($"Ітерація {iteration}:");

                changed = AssignPointsToClusters();
                UpdateCentroids();

                Console.WriteLine("Нові центроїди:");
                for (int i = 0; i < _centroids.Count; i++)
                {
                    Console.WriteLine($"Кластер {i + 1}: {_centroids[i]}");
                }

                Console.WriteLine("Розподіл точок по кластерах:");
                for (int i = 0; i < _k; i++)
                {
                    var clusterPoints = _points.Where(p => p.ClusterId == i).ToList();
                    Console.WriteLine($"Кластер {i + 1} ({clusterPoints.Count} точок): {string.Join(", ", clusterPoints)}");
                }
                Console.WriteLine();
            }

            Console.WriteLine($"Кластеризація завершена за {iteration} ітерацій.");
        }

        private string GetMetricName()
        {
            return _metric switch
            {
                DistanceMetric.Euclidean => "Евклідова",
                DistanceMetric.Manhattan => "Манхеттен",
                DistanceMetric.Minkowski => $"Мінковського (p={_p})",
                DistanceMetric.Chebyshev => "Чебишева",
                _ => "Невідома"
            };
        }

        public double CalculateWCSS()
        {
            double wcss = 0;
            for (int i = 0; i < _k; i++)
            {
                var clusterPoints = _points.Where(p => p.ClusterId == i).ToList();
                foreach (var point in clusterPoints)
                {
                    double distance = CalculateDistance(point, _centroids[i]);
                    wcss += Math.Pow(distance, 2);
                }
            }
            return wcss;
        }

        public void PrintFinalResults()
        {
            Console.WriteLine("=== ФІНАЛЬНІ РЕЗУЛЬТАТИ ===");
            Console.WriteLine($"Використана метрика: {GetMetricName()}");
            Console.WriteLine($"Кількість кластерів: {_k}");
            Console.WriteLine();

            Console.WriteLine("Фінальні центроїди:");
            for (int i = 0; i < _centroids.Count; i++)
            {
                Console.WriteLine($"Центроїд кластеру {i + 1}: ({_centroids[i].X:F2}, {_centroids[i].Y:F2})");
            }
            Console.WriteLine();

            Console.WriteLine("Фінальний розподіл точок:");
            for (int i = 0; i < _k; i++)
            {
                var clusterPoints = _points.Where(p => p.ClusterId == i).ToList();
                Console.WriteLine($"Кластер {i + 1} ({clusterPoints.Count} точок):");
                foreach (var point in clusterPoints)
                {
                    Console.WriteLine($"  {point}");
                }
                Console.WriteLine();
            }

            double wcss = CalculateWCSS();
            Console.WriteLine($"Внутрішньокластерна сума квадратів (WCSS): {wcss:F2}");
        }

        // Візуалізація кластерів у вигляді ASCII-графіки
        public void VisualizeResults()
        {
            if (_points == null || _centroids == null) return;

            Console.WriteLine("=== ВІЗУАЛІЗАЦІЯ КЛАСТЕРІВ ===");

            // Символи для різних кластерів
            char[] clusterMarkers = { '●', '■', '♦', '▲', '★', '♠', '♣', '♥', '◆', '◇' };

            // Знаходимо межі для масштабування
            double minX = _points.Min(p => p.X) - 1;
            double maxX = _points.Max(p => p.X) + 1;
            double minY = _points.Min(p => p.Y) - 1;
            double maxY = _points.Max(p => p.Y) + 1;

            const int width = 60;
            const int height = 20;

            // Створюємо сітку для візуалізації
            char[,] grid = new char[height, width];
            for (int i = 0; i < height; i++)
                for (int j = 0; j < width; j++)
                    grid[i, j] = '.';

            // Розміщуємо точки на сітці
            foreach (var point in _points)
            {
                int x = (int)Math.Round((point.X - minX) / (maxX - minX) * (width - 1));
                int y = (int)Math.Round((maxY - point.Y) / (maxY - minY) * (height - 1));

                if (x >= 0 && x < width && y >= 0 && y < height)
                {
                    grid[y, x] = clusterMarkers[point.ClusterId % clusterMarkers.Length];
                }
            }

            // Розміщуємо центроїди на сітці
            for (int i = 0; i < _centroids.Count; i++)
            {
                var centroid = _centroids[i];
                int x = (int)Math.Round((centroid.X - minX) / (maxX - minX) * (width - 1));
                int y = (int)Math.Round((maxY - centroid.Y) / (maxY - minY) * (height - 1));

                if (x >= 0 && x < width && y >= 0 && y < height)
                {
                    grid[y, x] = 'C'; // C для центроїда
                }
            }

            // Виводимо легенду
            Console.WriteLine("Легенда:");
            for (int i = 0; i < Math.Min(_k, clusterMarkers.Length); i++)
            {
                Console.WriteLine($"Кластер {i + 1}: {clusterMarkers[i]}");
            }
            Console.WriteLine("Центроїди: C");
            Console.WriteLine();

            // Виводимо сітку
            Console.WriteLine($"Y ({maxY:F1})");
            for (int i = 0; i < height; i++)
            {
                Console.Write("│");
                for (int j = 0; j < width; j++)
                {
                    Console.Write(grid[i, j]);
                }
                Console.WriteLine("│");
            }
            Console.Write("└");
            for (int j = 0; j < width; j++) Console.Write("─");
            Console.WriteLine($"┘ X ({maxX:F1})");
            Console.WriteLine($"({minX:F1})");
            Console.WriteLine();
        }
    }

    // Клас для роботи з вводом даних
    public static class DataInput
    {
        public static List<Point> LoadPointsFromConsole()
        {
            var points = new List<Point>();

            Console.WriteLine("Введіть точки у форматі 'x y' (порожній рядок для завершення):");

            string line;
            int pointNumber = 1;

            while (!string.IsNullOrEmpty(line = Console.ReadLine()))
            {
                try
                {
                    var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2)
                    {
                        double x = double.Parse(parts[0], CultureInfo.InvariantCulture);
                        double y = double.Parse(parts[1], CultureInfo.InvariantCulture);
                        points.Add(new Point(x, y));
                        Console.WriteLine($"Додано точку {pointNumber}: ({x}, {y})");
                        pointNumber++;
                    }
                    else
                    {
                        Console.WriteLine("Неправильний формат. Використовуйте 'x y'");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Помилка: введіть числові координати");
                }
            }

            return points;
        }

        public static List<Point> LoadPointsFromFile(string filename)
        {
            var points = new List<Point>();

            try
            {
                var lines = File.ReadAllLines(filename);
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var parts = line.Split(new char[] { ',', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2)
                    {
                        if (double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double x) &&
                            double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double y))
                        {
                            points.Add(new Point(x, y));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка при читанні файлу: {ex.Message}");
            }

            return points;
        }

        public static List<Point> GetDefaultPoints()
        {
            return new List<Point>
            {
                new Point(3, 8), new Point(4, 4), new Point(4, 6),
                new Point(5, 6), new Point(5, 9), new Point(6, 5),
                new Point(7, 7), new Point(7, 10), new Point(9, 9),
                new Point(12, 3), new Point(13, 2), new Point(14, 2),
                new Point(14, 3), new Point(15, 4), new Point(13, 12),
                new Point(14, 10), new Point(15, 12), new Point(15, 14),
                new Point(16, 11), new Point(17, 13)
            };
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("РОЗШИРЕНА K-MEANS КЛАСТЕРИЗАЦІЯ");
            Console.WriteLine("=================================");
            Console.WriteLine();

            // Вибір джерела даних
            var points = ChooseDataSource();
            if (points == null || points.Count == 0)
            {
                Console.WriteLine("Не вдалося завантажити точки. Використовуємо стандартний набір.");
                points = DataInput.GetDefaultPoints();
            }

            // Вибір кількості кластерів
            int k = ChooseClusterCount();

            // Вибір метрики
            var (metric, p) = ChooseMetric();

            // Створення об'єкта K-means
            var kmeans = new KMeansAdvanced(k, metric, p, seed: 42);

            // Виконання кластеризації
            kmeans.Cluster(points);

            // Виведення результатів
            kmeans.PrintFinalResults();

            // Візуалізація
            Console.WriteLine("\nВізуалізувати результати? (y/n): ");
            if (Console.ReadLine()?.ToLower() == "y")
            {
                kmeans.VisualizeResults();
            }
            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }

        static List<Point> ChooseDataSource()
        {
            Console.WriteLine("Оберіть спосіб введення даних:");
            Console.WriteLine("1. Стандартний набір точок");
            Console.WriteLine("2. Ввести точки вручну");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();

            return choice switch
            {
                "2" => DataInput.LoadPointsFromConsole(),
                _ => DataInput.GetDefaultPoints()
            };
        }

        static int ChooseClusterCount()
        {
            Console.Write("Введіть кількість кластерів (за замовчуванням 3): ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int k) && k > 0)
                return k;

            return 3;
        }

        static (DistanceMetric, double) ChooseMetric()
        {
            Console.WriteLine("\nОберіть метрику відстані:");
            Console.WriteLine("1. Евклідова");
            Console.WriteLine("2. Манхеттен");
            Console.WriteLine("3. Мінковського");
            Console.WriteLine("4. Чебишева");
            Console.Write("Ваш вибір (1-4): ");

            string choice = Console.ReadLine();
            double p = 2.0;

            var metric = choice switch
            {
                "1" => DistanceMetric.Euclidean,
                "2" => DistanceMetric.Manhattan,
                "3" => DistanceMetric.Minkowski,
                "4" => DistanceMetric.Chebyshev,
                _ => DistanceMetric.Euclidean
            };

            if (metric == DistanceMetric.Minkowski)
            {
                Console.Write("Введіть параметр p для метрики Мінковського (за замовчуванням 2): ");
                string pInput = Console.ReadLine();
                if (double.TryParse(pInput, NumberStyles.Float, CultureInfo.InvariantCulture, out double pValue) && pValue > 0)
                    p = pValue;
            }

            return (metric, p);
        }
    }
}
