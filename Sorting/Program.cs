using Sorting.Controller;

namespace Sorting
{
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = "sample.csv";
            TransactionController controller = new TransactionController();

            controller.LoadData(filePath);
            controller.BubbleSortByDate();
            controller.QuickSortByAmount();
            controller.MergeSortByCustomerId();
            controller.HeapSortByCustomerId();
        }
    }
}
