using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Laba_9_Sorting
{
    public class RadixSort : IStrategy
    {
        public void Algorithm(int[] array, bool flag = true)
        {
            Stopwatch timer = new Stopwatch();
            timer.Start();

            SortingData.comparison = 0;
            SortingData.permutation = 0;

            AppendLine($"исходный массив: {string.Join(" ", array)}");

            int max = array[0];
            for (int i = 1; i < array.Length; i++)
                if (array[i] > max) max = array[i];

            int maxDigits = max.ToString().Length;
            int range = 10;
            List<int>[] buckets = new List<int>[range];
            for (int i = 0; i < range; i++)
                buckets[i] = new List<int>();

            for (int digit = 0; digit < maxDigits; digit++)
            {
                AppendLine($"\nобработка разряда {digit + 1} (позиция {digit})");

                for (int i = 0; i < array.Length; i++)
                {
                    int d = (array[i] / (int)Math.Pow(range, digit)) % range;
                    buckets[d].Add(array[i]);
                    SortingData.comparison++;
                }

                int k = 0;
                for (int i = 0; i < range; i++)
                {
                    foreach (var val in buckets[i])
                    {
                        if (val != array[k])
                            SortingData.permutation++;
                        array[k++] = val;
                    }
                    buckets[i].Clear();
                }

                AppendLine($"после распределения: {string.Join(" ", array)}");
            }

            timer.Stop();
            var elapsed = timer.Elapsed;
            SortingData.time = $"{elapsed.Hours:D2}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}.{elapsed.Milliseconds:D3}";

            AppendLine($"\nотсортированный массив: {string.Join(" ", array)}");
        }

        private void AppendLine(string text)
        {
            if (MainWindow.staticRichTextBoxSteps != null)
            {
                MainWindow.staticRichTextBoxSteps.Dispatcher.Invoke(() =>
                {
                    MainWindow.staticRichTextBoxSteps.AppendText(text + "\n");
                });
            }
        }
    }
}