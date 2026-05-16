using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using Microsoft.Win32;

namespace Laba_9_Sorting
{
    public partial class MainWindow : Window
    {
        private Context _context;
        private int[]? _currentArray; 
        private Random _random = new Random();

        public static RichTextBox? staticRichTextBoxSteps;

        public MainWindow()
        {
            InitializeComponent();
            staticRichTextBoxSteps = richTextBoxSteps;
            _context = new Context(new InsertionSort());
            Context.Array = new int[0];
        }

        private void SliderSize_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (sliderSize != null && txtSizeValue != null)
                txtSizeValue.Text = ((int)sliderSize.Value).ToString();
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            int size = (int)sliderSize.Value;
            if (size <= 0)
            {
                MessageBox.Show("количество элементов должно быть положительным числом!", "ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            _currentArray = new int[size];
            for (int i = 0; i < size; i++)
                _currentArray[i] = _random.Next(0, 1000);

            Context.Array = (int[])_currentArray.Clone();
            UpdateOriginalArrayDisplay();
            ClearResults();
            if (staticRichTextBoxSteps != null)
                staticRichTextBoxSteps.Document.Blocks.Clear();
        }

        private void BtnLoad_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "текстовые файлы (*.txt)|*.txt|все файлы (*.*)|*.*"
            };
            if (ofd.ShowDialog() == true)
            {
                try
                {
                    string content = File.ReadAllText(ofd.FileName);
                    string[] parts = content.Split(new char[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                    _currentArray = parts.Select(int.Parse).ToArray();
                    Context.Array = (int[])_currentArray.Clone();
                    UpdateOriginalArrayDisplay();
                    ClearResults();
                    if (staticRichTextBoxSteps != null)
                    {
                        staticRichTextBoxSteps.Document.Blocks.Clear();
                        staticRichTextBoxSteps.AppendText("массив загружен из файла.\n");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ошибка чтения файла: " + ex.Message, "ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnStartSort_Click(object sender, RoutedEventArgs e)
        {
            if (Context.Array == null || Context.Array.Length == 0)
            {
                MessageBox.Show("сначала сгенерируйте или загрузите массив!", "ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Context.Array = (int[])_currentArray!.Clone();
            ClearResults();
            if (staticRichTextBoxSteps != null)
                staticRichTextBoxSteps.Document.Blocks.Clear();

            if (radioInsertion.IsChecked == true)
                _context.ContextStrategy = new InsertionSort();
            else if (radioRadix.IsChecked == true)
                _context.ContextStrategy = new RadixSort();

            _context.ExecuteAlgorithm();

            txtComparisons.Text = SortingData.comparison.ToString();
            txtPermutations.Text = SortingData.permutation.ToString();
            txtTime.Text = SortingData.time;

            UpdateOriginalArrayDisplay();
            if (staticRichTextBoxSteps != null)
            {
                staticRichTextBoxSteps.AppendText("\nотсортированный массив\n");
                staticRichTextBoxSteps.AppendText(string.Join(" ", Context.Array) + "\n");
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            if (staticRichTextBoxSteps != null)
                staticRichTextBoxSteps.Document.Blocks.Clear();
            txtComparisons.Text = "0";
            txtPermutations.Text = "0";
            txtTime.Text = "0";
            txtOriginalArray.Text = "";
            _currentArray = null;
            Context.Array = null;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*"
            };
            if (sfd.ShowDialog() == true)
            {
                if (staticRichTextBoxSteps != null)
                {
                    TextRange range = new TextRange(staticRichTextBoxSteps.Document.ContentStart, staticRichTextBoxSteps.Document.ContentEnd);
                    File.WriteAllText(sfd.FileName, range.Text);
                    MessageBox.Show("результат сохранён!", "успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void BtnAnalyze_Click(object sender, RoutedEventArgs e)
        {
            AnalyzeWindow analyzeWindow = new AnalyzeWindow();
            analyzeWindow.Owner = this;
            analyzeWindow.ShowDialog();
        }

        private void UpdateOriginalArrayDisplay()
        {
            if (_currentArray != null)
                txtOriginalArray.Text = string.Join(", ", _currentArray);
        }

        private void ClearResults()
        {
            txtComparisons.Text = "0";
            txtPermutations.Text = "0";
            txtTime.Text = "0";
            SortingData.comparison = 0;
            SortingData.permutation = 0;
            SortingData.time = "";
        }
    }
}