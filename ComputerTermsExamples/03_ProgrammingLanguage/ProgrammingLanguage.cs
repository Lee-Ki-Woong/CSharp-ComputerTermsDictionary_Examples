namespace ComputerTermsExamples._03_ProgrammingLanguage;

// 03 프로그래밍 언어 > 프로그래밍 언어
public class ProgrammingLanguage
{
    // 3. 언어의 수준 - 1부터 10까지 더하기
    [Test]
    public void Section3_SumOneToTen()
    {
        int sum = 0;

        for (int i = 1; i <= 10; i++)
        {
            sum += i;
        }

        Assert.That(sum, Is.EqualTo(55));
    }

    // 4. 언어를 이루는 규칙 - 오류의 세 가지 종류 - 논리 오류
    [Test]
    public void Section4_LogicErrorSkipsLoop()
    {
        int intendedCount = 0;
        int actualCount = 0;

        // 의도한 코드 : 1부터 10까지 반복한다.
        for (int i = 1; i <= 10; i++)
        {
            intendedCount++;
        }

        // 실수한 코드 : 조건을 i <= 10이 아니라 i > 10으로 잘못 썼다.
        for (int i = 1; i > 10; i++)
        {
            actualCount++;
        }

        Assert.That(intendedCount, Is.EqualTo(10)); // 의도한 반복 횟수는 10이다.
        Assert.That(actualCount, Is.EqualTo(0)); // 잘못된 조건으로 인해 반복이 한 번도 실행되지 않았다.
    }

    // 4. 언어를 이루는 규칙 - 같은 식, 언어마다 다른 의미 - 나눗셈
    [Test]
    public void Section4_IntegerDivisionDropsFraction()
    {
        int intResult = 5 / 2;
        float floatDivisionResult = 5 / 2.0f;
        float intDivisionToFloat = 5 / 2;

        Assert.That(intResult, Is.EqualTo(2)); // int끼리 나누면 소수점 아래가 버려진다.
        Assert.That(floatDivisionResult, Is.EqualTo(2.5f)); // 한쪽이 float이면 소수점 아래가 유지된다.
        Assert.That(intDivisionToFloat, Is.EqualTo(2)); // 결과값을 float로 받더라도, 나눗셈은 int끼리 하므로 소수점 아래가 버려진다.
    }

    // 5. 언어를 구분하는 기준 - var는 동적 타입이 아니다.
    [Test]
    public void Section5_VarIsNotDynamic()
    {
        var count = 10;

        // 여기서 count = "열"; 을 쓰면 int로 선언했을 때와 똑같이 컴파일 오류(CS0029)가 발생한다.
        Type countType = count.GetType();

        Assert.That(countType, Is.EqualTo(typeof(int)));
    }

    // 5. 언어를 구분하는 기준 - var는 동적 타입이 아니다. - dynamic
    [Test]
    public void Section5_DynamicTypeChangesAtRuntime()
    {
        dynamic value = 10;
        Type typeBefore = value.GetType();

        value = "열"; // 담긴 값이 string으로 바뀐다. dynamic은 담긴 값의 타입을 실행 중에 확인하므로, GetType()은 string을 돌려준다.
        Type typeAfter = value.GetType();

        Assert.That(typeBefore, Is.EqualTo(typeof(int)));
        Assert.That(typeAfter, Is.EqualTo(typeof(string)));
    }
}