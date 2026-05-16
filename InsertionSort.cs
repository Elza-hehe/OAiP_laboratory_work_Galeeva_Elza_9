using System;
using System.Diagnostics;

namespace Laba_9_Sorting
{
    public class InsertionSort : IStrategy
    {
        public void Algorithm(int[] array, bool flag = true)
        {
            Stopwatch timer = new Stopwatch();
            timer.Start();

            SortingData.comparison = 0;
            SortingData.permutation = 0;

            int n = array.Length;
            int iteration = 0;

            if (MainWindow.staticRichTextBoxSteps != null)
            {
                MainWindow.staticRichTextBoxSteps.AppendText("исходный массив: " + string.Join(" ", array) + "\n\n");
            }

            for (int i = 1; i < n; i++)
            {
                iteration++;
                if (MainWindow.staticRichTextBoxSteps != null)
                {
                    MainWindow.staticRichTextBoxSteps.AppendText($" {iteration} итерация:\n");
                }

                int newElement = array[i];
                int location = i - 1;

                if (MainWindow.staticRichTextBoxSteps != null)
                {
                    MainWindow.staticRichTextBoxSteps.AppendText($"сравниваем {array[location]} и {newElement}\n");
                }
                SortingData.comparison++;

                while (location >= 0 && array[location] > newElement)
                {
                    if (MainWindow.staticRichTextBoxSteps != null)
                    {
                        MainWindow.staticRichTextBoxSteps.AppendText($"перестановка {array[location]} и {newElement}\n");
                    }
                    SortingData.permutation++;

                    array[location + 1] = array[location];
                    location--;

                    if (MainWindow.staticRichTextBoxSteps != null)
                    {
                        MainWindow.staticRichTextBoxSteps.AppendText(string.Join(" ", array) + "\n");
                    }

                    if (location >= 0)
                    {
                        if (MainWindow.staticRichTextBoxSteps != null)
                        {
                            MainWindow.staticRichTextBoxSteps.AppendText($"сравниваем {array[location]} и {newElement}\n");
                        }
                        SortingData.comparison++;
                    }
                }

                array[location + 1] = newElement;

                if (location + 1 != i && MainWindow.staticRichTextBoxSteps != null)
                {
                    MainWindow.staticRichTextBoxSteps.AppendText(string.Join(" ", array) + "\n");
                }
            }

            timer.Stop();
            var elapsed = timer.Elapsed;
            SortingData.time = $"{elapsed.Hours:D2}:{elapsed.Minutes:D2}:{elapsed.Seconds:D2}.{elapsed.Milliseconds:D3}";
        }
    }
}