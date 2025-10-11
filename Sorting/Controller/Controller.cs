using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Sorting.Model;
using Sorting.View;

namespace Sorting.Controller
{
    public class TransactionController
    {
        private List<Transaction> transactions = new List<Transaction>();
        private TransactionView view = new TransactionView();

        public void LoadData(string filePath)
        {
            var lines = File.ReadAllLines(filePath);
            for (int i = 1; i < lines.Length; i++)
            {
                var values = lines[i].Split(',');
                if (values.Length < 17) continue;

                transactions.Add(new Transaction
                {
                    OrderId = values[0],
                    CustomerId = values[1],
                    ProductId = values[2],
                    Category = values[3],
                    Price = double.Parse(values[4]),
                    Discount = double.Parse(values[5]),
                    Quantity = int.Parse(values[6]),
                    PaymentMethod = values[7],
                    OrderDate = DateTime.Parse(values[8], CultureInfo.InvariantCulture),
                    DeliveryTimeDays = int.Parse(values[9]),
                    Region = values[10],
                    Returned = values[11],
                    TotalAmount = double.Parse(values[12]),
                    ShippingCost = double.Parse(values[13]),
                    ProfitMargin = double.Parse(values[14]),
                    CustomerAge = int.Parse(values[15]),
                    CustomerGender = values[16]
                });
            }
        }
        public List<Transaction> BubbleSortByDate()
        {
            var list = new List<Transaction>(transactions);
            var stopwatch = Stopwatch.StartNew();

            for (int i = 0; i < list.Count - 1; i++)
            {
                for (int j = 0; j < list.Count - i - 1; j++)
                {
                    if (list[j].OrderDate > list[j + 1].OrderDate)
                    {
                        var temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }

            stopwatch.Stop();
            view.ShowSortedResults("Bubble Sort (Date)", list, stopwatch.ElapsedMilliseconds);
            return list;
        }

        public List<Transaction> QuickSortByAmount()
        {
            var list = new List<Transaction>(transactions);
            var stopwatch = Stopwatch.StartNew();

            QuickSort(list, 0, list.Count - 1);

            stopwatch.Stop();
            view.ShowSortedResults("Quick Sort (TotalAmount)", list, stopwatch.ElapsedMilliseconds);
            return list;
        }

        private void QuickSort(List<Transaction> list, int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(list, low, high);
                QuickSort(list, low, pi - 1);
                QuickSort(list, pi + 1, high);
            }
        }

        private int Partition(List<Transaction> list, int low, int high)
        {
            double pivot = list[high].TotalAmount;
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (list[j].TotalAmount <= pivot)
                {
                    i++;
                    (list[i], list[j]) = (list[j], list[i]);
                }
            }

            (list[i + 1], list[high]) = (list[high], list[i + 1]);
            return i + 1;
        }

        public List<Transaction> MergeSortByCustomerId()
        {
            var list = new List<Transaction>(transactions);
            var stopwatch = Stopwatch.StartNew();

            list = MergeSort(list);

            stopwatch.Stop();
            view.ShowSortedResults("Merge Sort (CustomerId)", list, stopwatch.ElapsedMilliseconds);
            return list;
        }

        private List<Transaction> MergeSort(List<Transaction> list)
        {
            if (list.Count <= 1)
                return list;

            int mid = list.Count / 2;
            var left = MergeSort(list.GetRange(0, mid));
            var right = MergeSort(list.GetRange(mid, list.Count - mid));

            return Merge(left, right);
        }

        private List<Transaction> Merge(List<Transaction> left, List<Transaction> right)
        {
            var result = new List<Transaction>();
            int i = 0, j = 0;

            while (i < left.Count && j < right.Count)
            {
                if (string.Compare(left[i].CustomerId, right[j].CustomerId) <= 0)
                    result.Add(left[i++]);
                else
                    result.Add(right[j++]);
            }

            while (i < left.Count)
                result.Add(left[i++]);
            while (j < right.Count)
                result.Add(right[j++]);

            return result;
        }

        public List<Transaction> HeapSortByCustomerId()
        {
            var list = new List<Transaction>(transactions);
            var stopwatch = Stopwatch.StartNew();

            int n = list.Count;
            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(list, n, i);

            for (int i = n - 1; i >= 0; i--)
            {
                (list[0], list[i]) = (list[i], list[0]);
                Heapify(list, i, 0);
            }

            stopwatch.Stop();
            view.ShowSortedResults("Heap Sort (CustomerId)", list, stopwatch.ElapsedMilliseconds);
            return list;
        }

        private void Heapify(List<Transaction> list, int n, int i)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < n && string.Compare(list[left].CustomerId, list[largest].CustomerId) > 0)
                largest = left;

            if (right < n && string.Compare(list[right].CustomerId, list[largest].CustomerId) > 0)
                largest = right;

            if (largest != i)
            {
                (list[i], list[largest]) = (list[largest], list[i]);
                Heapify(list, n, largest);
            }
        }
    }
}
