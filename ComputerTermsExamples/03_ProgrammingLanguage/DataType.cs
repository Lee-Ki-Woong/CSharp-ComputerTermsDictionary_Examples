namespace ComputerTermsExamples._03_ProgrammingLanguage;

// 03 프로그래밍 언어 > 자료형
public class DataType
{
    // 1. 정의 - 같은 비트, 다른 값
    [Test]
    public void Section1_SameBitsReadDifferentlyByType()
    {
        float one = 1.0f;

        // BitConverter.SingleToInt32Bits : float의 비트를 바꾸지 않고 그대로 int로 읽는 메서드 (System.BitConverter 클래스)
        int bits = BitConverter.SingleToInt32Bits(one);

        Assert.That(bits, Is.EqualTo(1065353216)); // 비트는 그대로인데 int로 읽으니 전혀 다른 값이 된다.
    }

    // 3. 자료형이 정하는 것 - 같은 +, 다른 연산
    [Test]
    public void Section3_SameOperatorWorksDifferentlyByType()
    {
        int sum = 1 + 1;
        string text = "1" + "1";

        Assert.That(sum, Is.EqualTo(2)); // int끼리의 +는 덧셈이다.
        Assert.That(text, Is.EqualTo("11")); // string끼리의 +는 이어 붙이기이다.
    }

    // 4. C#의 기본 자료형 - 크기와 범위
    [Test]
    public void Section4_EachTypeHasFixedSize()
    {
        // sizeof : 자료형이 차지하는 메모리 크기를 바이트 단위로 알려주는 연산자
        int byteSize = sizeof(byte);
        int shortSize = sizeof(short);
        int intSize = sizeof(int);
        int longSize = sizeof(long);
        int floatSize = sizeof(float);
        int doubleSize = sizeof(double);
        int decimalSize = sizeof(decimal);
        int charSize = sizeof(char);
        int boolSize = sizeof(bool);

        Assert.That(byteSize, Is.EqualTo(1));
        Assert.That(shortSize, Is.EqualTo(2));
        Assert.That(intSize, Is.EqualTo(4));
        Assert.That(longSize, Is.EqualTo(8));
        Assert.That(floatSize, Is.EqualTo(4));
        Assert.That(doubleSize, Is.EqualTo(8));
        Assert.That(decimalSize, Is.EqualTo(16));
        Assert.That(charSize, Is.EqualTo(2));
        Assert.That(boolSize, Is.EqualTo(1)); // 참과 거짓만 담지만 메모리는 바이트 단위로 쓰기에 1비트가 아니다.
    }

    // 4. C#의 기본 자료형 - 키워드와 .NET 형식 이름
    [Test]
    public void Section4_KeywordIsAliasOfDotNetType()
    {
        // typeof : 자료형 자체의 정보를 값으로 꺼내는 연산자 (결과는 System.Type 클래스)
        Type keywordType = typeof(int);
        Type dotNetType = typeof(System.Int32);

        Assert.That(keywordType, Is.EqualTo(dotNetType)); // int는 System.Int32의 다른 이름일 뿐, 같은 자료형이다.
    }

    // 5. 정수 자료형 - 오버플로우 확인
    [Test]
    public void Section5_OverflowWrapsToOppositeEnd()
    {
        int max = int.MaxValue;
        int min = int.MinValue; // int.MinValue : int에 담을 수 있는 가장 작은 값을 담은 상수

        int overflow = max + 1;

        // 여기서 int constant = int.MaxValue + 1; 을 쓰면 컴파일 오류(CS0220)가 난다.
        Assert.That(overflow, Is.EqualTo(min)); // 최댓값을 넘으면 오류 없이 반대쪽 끝인 최솟값으로 넘어간다.
    }

    // 5. 정수 자료형 - 정수 리터럴의 자료형
    [Test]
    public void Section5_LargeLiteralNeedsLong()
    {
        long population = 8_000_000_000L;

        // 여기서 int count = 3_000_000_000; 을 쓰면 컴파일 오류(CS0266)가 난다.
        Assert.That(population, Is.EqualTo(8000000000)); // _는 자릿수를 나눠 보기 위한 것이라 값에는 영향이 없다.
    }

    // 6. 실수 자료형 - float의 비트 구성
    [Test]
    public void Section6_FloatSplitsBitsIntoSignExponentFraction()
    {
        int oneBits = BitConverter.SingleToInt32Bits(1.0f);
        int tenthBits = BitConverter.SingleToInt32Bits(0.1f);

        // 0b : 뒤의 숫자를 2진수로 읽게 하는 접두사이다. _로 부호, 지수, 가수를 나눴다.
        Assert.That(oneBits, Is.EqualTo(0b0_01111111_00000000000000000000000));
        Assert.That(tenthBits, Is.EqualTo(0b0_01111011_10011001100110011001101)); // 가수가 23칸에서 잘리며 반올림된 값이다.
    }

    // 6. 실수 자료형 - 실수의 오차
    [Test]
    public void Section6_TenthIsStoredApproximately()
    {
        double sum = 0.1 + 0.2;
        bool isSame = 0.1m + 0.2m == 0.3m;

        float tenth = 0.1f;
        double stored = tenth; // float를 double에 담으면, float에 실제로 저장된 값이 더 많은 자릿수로 드러난다.

        Assert.That(sum, Is.EqualTo(0.30000000000000004)); // 0.1과 0.2가 모두 근삿값으로 저장되어, 합도 정확한 값이 아니다.
        Assert.That(isSame, Is.True); // decimal은 10진수로 저장해서 0.1을 정확히 담는다.
        Assert.That(stored, Is.EqualTo(0.10000000149011612));
    }

    [Test]
    public void Section6_ErrorGrowsWithRepetition()
    {
        float floatSum = 0f;
        double doubleSum = 0.0;

        for (int i = 0; i < 1_000_000; i++)
        {
            floatSum += 0.1f;
            doubleSum += 0.1;
        }

        Assert.That(floatSum, Is.EqualTo(100958.34f)); // 작은 오차가 반복해서 쌓여 정답에서 약 1% 벗어났다.
        Assert.That(doubleSum, Is.EqualTo(100000.00000133288)); // double도 오차가 쌓이지만 float보다 훨씬 작다.
    }

    // 6. 실수 자료형 - 큰 수에서 사라지는 정밀도
    [Test]
    public void Section6_FloatLosesPrecisionForLargeNumbers()
    {
        float big = 16777217f;
        float far = 100000.123f;

        Assert.That(big, Is.EqualTo(16777216f)); // 2의 24제곱을 넘는 정수는 담을 수 있는 가장 가까운 값으로 바뀐다.
        Assert.That(far, Is.EqualTo(100000.125f)); // 앞자리가 크면 소수점 아래를 정확히 담지 못한다.
    }

    // 7. 문자와 논리 자료형 - char는 글자의 번호를 담는다.
    [Test]
    public void Section7_CharStoresCharacterCode()
    {
        char letter = 'A';

        // 시트의 'A' + 1 대신 letter + 1로 써서, 변수에 담긴 char로도 같게 계산되는지 확인한다.
        int code = letter + 1;
        char next = (char)(letter + 1);

        // 여기서 char wrong = "A"; 를 쓰면 컴파일 오류(CS0029)가 난다.
        Assert.That(code, Is.EqualTo(66)); // char에 1을 더하면 글자가 아니라 글자의 번호에 1을 더한 숫자가 된다.
        Assert.That(next, Is.EqualTo('B')); // 그 숫자를 다시 char로 바꾸면 다음 글자가 된다.
    }

    // 7. 문자와 논리 자료형 - C, C++와 다른 점 - 조건에는 bool만
    [Test]
    public void Section7_ConditionNeedsBool()
    {
        int hp = 0;
        bool isDead = false;

        // 여기서 if (1)이나 if (hp = 0)을 쓰면 컴파일 오류(CS0029)가 난다.
        if (hp == 0)
        {
            isDead = true;
        }

        Assert.That(isDead, Is.True); // ==의 결과는 bool이라 조건 자리에 쓸 수 있다.
    }

    // 8. object와 자료형의 분류 - object와 dynamic
    [Test]
    public void Section8_ObjectNeedsCastToUseMember()
    {
        object o = "Hello";

        // 여기서 int a = o.Length; 를 쓰면 컴파일 오류(CS1061)가 난다.
        int b = ((string)o).Length; // Length : 문자열의 글자 수를 담은 string의 프로퍼티

        Assert.That(b, Is.EqualTo(5)); // string으로 형 변환하면 string의 멤버를 쓸 수 있다.
    }

    [Test]
    public void Section8_DynamicFindsMemberAtRunTime()
    {
        dynamic d = "Hello";

        int c = d.Length;

        Assert.That(c, Is.EqualTo(5)); // 컴파일할 때는 검사하지 않고, 실행할 때 string의 Length를 찾는다.
    }

    // 8. object와 자료형의 분류 - dynamic은 C#의 규칙으로 판단한다.
    [Test]
    public void Section8_DynamicAppliesCSharpRules()
    {
        dynamic s = "열";

        string joined = s + 1;

        Assert.That(joined, Is.EqualTo("열1")); // 실행 중에도 C#의 규칙대로 문자열 + 숫자는 이어 붙이기가 된다.
    }
}
