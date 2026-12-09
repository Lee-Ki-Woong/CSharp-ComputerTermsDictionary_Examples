using System.Diagnostics;

namespace ComputerTermsExamples._01_Hardware;

// 01 하드웨어 > 분기 예측
public class BranchPrediction
{
    // 7. 예측이 잘 되는 분기와 안 되는 분기 - 정렬된 배열이 더 빠른 이유
    [Test]
    public void Section7_SortedArrayIsFaster()
    {
        int[] unsortedData = CreateRandomData(32768);
        int[] sortedData = (int[])unsortedData.Clone();

        Array.Sort(sortedData);

        Stopwatch stopwatch = Stopwatch.StartNew();
        long unsortedSum = 0;

        for (int repeat = 0; repeat < 2000; repeat++)
        {
            unsortedSum = SumOver128(unsortedData);
        }

        long unsortedTime = stopwatch.ElapsedMilliseconds;

        stopwatch.Restart();
        long sortedSum = 0;

        for (int repeat = 0; repeat < 2000; repeat++)
        {
            sortedSum = SumOver128(sortedData);
        }

        long sortedTime = stopwatch.ElapsedMilliseconds;

        TestContext.Out.WriteLine($"정렬되지 않은 배열 : {unsortedTime}ms");
        TestContext.Out.WriteLine($"정렬된 배열 : {sortedTime}ms");

        Assert.That(sortedSum, Is.EqualTo(unsortedSum));
    }

    // 128 이상인 값만 더한다.
    private static long SumOver128(int[] data)
    {
        long sum = 0;

        for (int i = 0; i < data.Length; i++)
        {
            if (data[i] >= 128)
            {
                sum += data[i];
            }
        }

        return sum;
    }

    // 0 ~ 255 사이의 무작위 숫자 배열을 만든다.
    private static int[] CreateRandomData(int length)
    {
        Random random = new Random(0);
        int[] data = new int[length];

        for (int i = 0; i < length; i++)
        {
            data[i] = random.Next(256);
        }

        return data;
    }
}