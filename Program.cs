namespace lab2_csharp;

class Program
{
    private static readonly object lockObj = new object();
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

        // 2 random numbers - for thread that will contain negative number, for index that will contain negative number
        int[] randomIndexes = new int[2];
        randomIndexes[0] = Random.Shared.Next(0, threadsAmount);

        int[] boundsForNegative = arrayUtil.GetThreadBounds(randomIndexes[0], threadsAmount, array.Length);
        randomIndexes[1] = Random.Shared.Next(boundsForNegative[0], boundsForNegative[1] + 1);

        // setting up the same value but negative
        array[randomIndexes[1]] = -Math.Abs(array[randomIndexes[1]]);

        globalMin = int.MaxValue;
        globalMinIndex = -1;

        Thread[] threads = new Thread[threadsAmount];

        for (int i = 0; i < threadsAmount; i++)
        {
            int threadIndex = i;

            threads[i] = new Thread(() =>
            {
                int[] bounds = arrayUtil.GetThreadBounds(threadIndex, threadsAmount, array.Length);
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

                lock (lockObj)
                {
                    if (localMin < globalMin)
                    {
                        globalMin = localMin;
                        globalMinIndex = localMinIndex;
                    }
                }

                Console.WriteLine($"Thread #{threadIndex + 1}: indexes [{startIndex}..{endIndex}], local min = {localMin}, index = {localMinIndex}");
            });

            threads[i].Start();
        }

        for (int i = 0; i < threadsAmount; i++)
        {
            threads[i].Join();
        }

        Console.WriteLine($"\nLowest value is: {globalMin}");
        Console.WriteLine($"Index of lowest value is: {globalMinIndex}");
    }
}

interface IArrayUtil
{
    // TODO: method that will auto-generate array
    int[] GenerateArray(int threadsAmount, int sizeForThread);

    // TODO: method that will find lowest value
    int FindLowestValue(int[] array);

    int[] GetThreadBounds(int threadIndex, int threadsAmount, int totalLength);
}

class ArrayUtil : IArrayUtil
{
    public int[] GenerateArray(int threadsAmount, int sizeForThread) // Generates array for ONE thread
    {
        int[] array = new int[threadsAmount * sizeForThread]; // initializes new int[] with threadsAmount * sizeForThread length

        for (int i = 0; i < array.Length; i++)
        {
            array[i] = Random.Shared.Next(0, 9999999); // generates random digit
        }

        return array;
    }

    public int FindLowestValue(int[] array)
    {
        int min = array[0];
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i] < min) min = array[i];
        }

        return min;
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