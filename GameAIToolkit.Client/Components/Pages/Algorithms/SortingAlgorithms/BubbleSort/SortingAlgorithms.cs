using GameAIToolkit.Client.Components.Interface;

namespace GameAIToolkit.Client.Components.Pages.Algorithms.SortingAlgorithms;
public record ArrayState(int[] Values, int[] Highlight);
public static class SortingAlgorithms {
    public static void BubbleSort(int[] arr, IRecorder<ArrayState> rec)
    {
        int n = arr.Length;
        int i, j, temp;
        bool swapped;
        for (i=0; i<n-1;i++)
        {
            swapped = false;
            for (j=0; j<n-i-1; j++)
            {
                if (arr[j] > arr[j+1])
                {
                    temp = arr[j];
                    arr[j] = arr[j+1];
                    arr[j+1] = temp;
                    swapped = true;
                }
            }
        }
    }    
}
