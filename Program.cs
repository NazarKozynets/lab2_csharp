namespace lab2_csharp;

class Program
{
    private static readonly Mutex mutex = new Mutex();
    private static int globalMin;
    private static int globalMinIndex;

    static void Main(string[] args)
    {
        Console.Write("Input threads amount: ");
        int threadsAmount = Convert.ToInt32(Console.ReadLine());

        Console.Write("Input array size for each thread: ");
        int sizeForThread = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($"Threads amount: {threadsAmount}");
        Console.WriteLine($"Array size for each thread: {sizeForThread}");
        Console.WriteLine($"Total array length: {threadsAmount * sizeForThread}");

        ArrayUtil arrayUtil = new ArrayUtil();

        int[] array = arrayUtil.GenerateArray(threadsAmount, sizeForThread);

        int negativeThreadIndex = Random.Shared.Next(0, threadsAmount);
        int[] boundsForNegative = arrayUtil.GetThreadBounds(
            negativeThreadIndex,
            threadsAmount,
            array.Length
        );

        int negativeIndex = Random.Shared.Next(
            boundsForNegative[0],
            boundsForNegative[1] + 1
        );

        array[negativeIndex] = -Math.Abs(array[negativeIndex]);

        Console.WriteLine($"\nNegative number was inserted at index: {negativeIndex}");
        Console.WriteLine($"Negative value: {array[negativeIndex]}\n");

        globalMin = int.MaxValue;
        globalMinIndex = -1;

        CountdownEvent countdownEvent = new CountdownEvent(threadsAmount);

        for (int i = 0; i < threadsAmount; i++)
        {
            int threadIndex = i;

            Thread thread = new Thread(() =>
            {
                int[] bounds = arrayUtil.GetThreadBounds(
                    threadIndex,
                    threadsAmount,
                    array.Length
                );

                int startIndex = bounds[0];
                int endIndex = bounds[1];

                int localMin = array[startIndex];
                int localMinIndex = startIndex;

                for (int j = startIndex + 1; j <= endIndex; j++)
                {
                    if (array[j] < localMin)
                    {
                        localMin = array[j];
                        localMinIndex = j;
                    }
                }

                mutex.WaitOne();

                try
                {
                    if (localMin < globalMin)
                    {
                        globalMin = localMin;
                        globalMinIndex = localMinIndex;
                    }
                }
                finally
                {
                    mutex.ReleaseMutex();
                }

                Console.WriteLine(
                    $"Thread #{threadIndex + 1}: indexes [{startIndex}..{endIndex}], " +
                    $"local min = {localMin}, index = {localMinIndex}"
                );

                countdownEvent.Signal();
            });

            thread.Start();
        }

        countdownEvent.Wait();

        Console.WriteLine($"\nLowest value is: {globalMin}");
        Console.WriteLine($"Index of lowest value is: {globalMinIndex}");
    }
}

interface IArrayUtil
{
    int[] GenerateArray(int threadsAmount, int sizeForThread);

    int[] GetThreadBounds(int threadIndex, int threadsAmount, int totalLength);
}

class ArrayUtil : IArrayUtil
{
    public int[] GenerateArray(int threadsAmount, int sizeForThread)
    {
        int[] array = new int[threadsAmount * sizeForThread];

        for (int i = 0; i < array.Length; i++)
        {
            array[i] = Random.Shared.Next(0, 9999999);
        }

        return array;
    }

    public int[] GetThreadBounds(int threadIndex, int threadsAmount, int totalLength)
    {
        int baseSize = totalLength / threadsAmount;
        int remainder = totalLength % threadsAmount;

        int startIndex = threadIndex * baseSize + Math.Min(threadIndex, remainder);
        int partSize = baseSize + (threadIndex < remainder ? 1 : 0);
        int endIndex = startIndex + partSize - 1;

        return new int[] { startIndex, endIndex };
    }
}