namespace ComputerTermsExamples._03_ProgrammingLanguage;

// 03 프로그래밍 언어 > 프로그래밍 패러다임
public class ProgrammingParadigm
{
    // 3. 명령형과 선언형 - 같은 일을 두 방식으로 - 60점 이상인 점수의 합 - 1) 명령형
    [Test]
    public void Section3_ImperativeLoopSumsPassedScores()
    {
        int[] scores = { 72, 45, 90, 58, 83 };
        int total = 0;

        for (int i = 0; i < scores.Length; i++)
        {
            if (scores[i] >= 60)
            {
                total += scores[i];
            }
        }

        Assert.That(total, Is.EqualTo(245));
    }

    // 3. 명령형과 선언형 - 같은 일을 두 방식으로 - 60점 이상인 점수의 합 - 2) 선언형
    [Test]
    public void Section3_DeclarativeLinqSumsPassedScores()
    {
        int[] scores = { 72, 45, 90, 58, 83 };

        int total = scores
            .Where(score => score >= 60) // Where : 조건에 맞는 요소만 필터링해주는 LINQ 메서드
            .Sum(); // Sum : 컬렉션의 합계를 계산해주는 LINQ 메서드

        Assert.That(total, Is.EqualTo(245));
    }

    // 4. 절차적 프로그래밍 - 데이터와 함수가 떨어져 있는 모습
    [Test]
    public void Section4_FunctionsTakeDataAsArgument()
    {
        int[] scores = { 72, 45, 90, 58, 83 };

        int total = SumPassedScores(scores);
        float average = GetAverage(scores);

        Assert.That(total, Is.EqualTo(245));
        Assert.That(average, Is.EqualTo(69.6f));
    }

    // 60점 이상인 점수만 더한다.
    private static int SumPassedScores(int[] scores)
    {
        int total = 0;
        foreach (int score in scores)
        {
            if (score >= 60)
            {
                total += score;
            }
        }

        return total;
    }

    // 모든 점수의 평균을 구한다.
    private static float GetAverage(int[] scores)
    {
        int sum = 0;

        foreach (int score in scores)
        {
            sum += score;
        }

        // int끼리 나누면 소수점 아래가 버려지므로 float로 바꿔서 나눈다.
        float average = (float)sum / scores.Length;

        return average;
    }

    // 4. 절차적 프로그래밍 - 데이터와 함수가 떨어져 있는 모습 - 함수가 데이터를 바꿔도 막을 수 없다.
    [Test]
    public void Section4_FunctionCanChangePassedData()
    {
        int[] scores = { 72, 45, 90, 58, 83 };

        ResetFirstScore(scores);

        Assert.That(scores[0], Is.EqualTo(0)); // 함수 안에서 바꾼 값이 함수 밖의 scores에도 그대로 반영된다.
    }

    // 넘겨받은 배열의 첫 번째 점수를 0으로 바꾼다.
    private static void ResetFirstScore(int[] scores)
    {
        scores[0] = 0;
    }

    // 5. 객체지향 프로그래밍 - 같은 점수 처리를 객체로 묶은 모습
    public class ScoreBoard
    {
        private readonly List<int> _scores = new List<int>();

        public void Add(int score)
        {
            _scores.Add(score);
        }

        public int GetPassedTotal()
        {
            int total = 0;

            foreach (int score in _scores)
            {
                if (score >= 60)
                {
                    total += score;
                }
            }

            return total;
        }
    }

    // ScoreBoard를 이용해 합계를 구한다.
    [Test]
    public void Section5_ScoreBoardSumsPassedScores()
    {
        ScoreBoard scoreBoard = new ScoreBoard();

        scoreBoard.Add(72);
        scoreBoard.Add(45);
        scoreBoard.Add(90);
        scoreBoard.Add(58);
        scoreBoard.Add(83);

        int total = scoreBoard.GetPassedTotal();

        Assert.That(total, Is.EqualTo(245));
    }

    // 6. 함수형 프로그래밍 - 순수 함수와 순수하지 않은 함수 - 1) 순수 함수
    private int Add(int a, int b)
    {
        int result = a + b;

        return result;
    }

    // 순수 함수의 계산
    [Test]
    public void Section6_PureFunctionAlwaysReturnSameResult()
    {
        int first = Add(2, 3);
        int second = Add(2, 3);
        int third = Add(2, 3);

        // 같은 입력에는 항상 같은 결과를 돌려준다.
        Assert.That(first, Is.EqualTo(5));
        Assert.That(second, Is.EqualTo(5));
        Assert.That(third, Is.EqualTo(5));
    }

    // 6. 함수형 프로그래밍 - 순수 함수와 순수하지 않은 함수 - 2) 순수하지 않은 함수
    private int _total = 0;

    int AddToTotal(int value)
    {
        _total += value;

        return _total;
    }

    // 순수하지 않은 함수의 계산
    [Test]
    public void Section6_ImpureFunctionChangesResult()
    {
        int first = AddToTotal(5);
        int second = AddToTotal(5);
        int third = AddToTotal(5);

        // 호출할 때마다 결과 값이 달라지므로, 같은 입력에도 다른 결과를 돌려준다. (부수 효과)
        Assert.That(first, Is.EqualTo(5));
        Assert.That(second, Is.EqualTo(10));
        Assert.That(third, Is.EqualTo(15));
    }

    // 6. 함수형 프로그래밍 - 함수를 값처럼 다루기
    [Test]
    public void Section6_FunctionCanBeStoredAsValue()
    {
        int[] scores = { 72, 45, 90, 58, 83 };
        Func<int, bool> isPassed = score => score >= 60; // 람다식으로 함수를 정의하고 변수에 저장한다.


        bool result = isPassed(72);
        int count = scores.Count(isPassed); // 함수를 인수로 받는 고차 함수 Count

        Assert.That(result, Is.True);
        Assert.That(count, Is.EqualTo(3));
    }
}