using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;

namespace Laba_9_Sorting
{
    public partial class AnalyzeWindow : Window
    {
        public ObservableCollection<AnalyzeResult> Results { get; set; }

        public AnalyzeWindow()
        {
            InitializeComponent();
            Results = new ObservableCollection<AnalyzeResult>();
            dataGrid.ItemsSource = Results;

            try
            {
                FillResults();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ошибка при выполнении анализа:\n{ex.Message}", "ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FillResults()
        {
            int[] sizes = { 10, 100, 150 };
            Random rand = new Random();

            foreach (int size in sizes)
            {
                int[] original = new int[size];
                for (int i = 0; i < size; i++)
                    original[i] = rand.Next(0, 1000);

                int[] arrInsert = (int[])original.Clone();
                var insertSort = new InsertionSort();
                RunAndRecord(arrInsert, insertSort, "вставки", size, true);

                int[] arrRadix = (int[])original.Clone();
                var radixSort = new RadixSort();
                RunAndRecord(arrRadix, radixSort, "поразрядная", size, true);
            }
        }

        private void RunAndRecord(int[] array, IStrategy strategy, string methodName, int size, bool ascending)
        {
            SortingData.comparison = 0;
            SortingData.permutation = 0;
            SortingData.time = "";
            Stopwatch sw = new Stopwatch();
            sw.Start();
            strategy.Algorithm(array, ascending);
            sw.Stop();

            Results.Add(new AnalyzeResult
            {
                Size = size,
                Method = methodName,
                Comparisons = SortingData.comparison,
                Permutations = SortingData.permutation,
                TimeMs = sw.ElapsedMilliseconds
            });
        }
    }

    public class AnalyzeResult
    {
        public int Size {get; set;}
        public string? Method {get; set;}
        public int Comparisons {get; set;}
        public int Permutations {get; set;}
        public long TimeMs {get; set;}
    }
}