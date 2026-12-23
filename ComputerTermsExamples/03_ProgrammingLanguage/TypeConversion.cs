using System.Globalization;

namespace ComputerTermsExamples._03_ProgrammingLanguage;

// 03 프로그래밍 언어 > 형 변환
public class TypeConversion
{
    // 1. 정의 - 변수가 아니라 값이 바뀐다.
    [Test]
    public void Section1_CastDoesNotChangeOriginalVariable()
    {
        double price = 3.7;
        int whole = (int)price;

        Assert.That(whole, Is.EqualTo(3)); // price에서 꺼낸 값을 int로 바꾼 새 값이다.
        Assert.That(price, Is.EqualTo(3.7)); // price에 담긴 값은 캐스트한 뒤에도 그대로이다.
    }

    // 3. 암시적 형 변환 - 자동으로 바뀌는 경우
    [Test]
    public void Section3_WideningConversionNeedsNoCast()
    {
        int score = 100;
        long total = score;
        double rate = score;

        char letter = 'A';
        int code = letter;

        Assert.That(total, Is.EqualTo(100));
        Assert.That(rate, Is.EqualTo(100.0));
        Assert.That(code, Is.EqualTo(65)); // char는 글자의 번호로 바뀐다.
    }

    // 3. 암시적 형 변환 - 정밀도를 잃는 암시적 변환
    [Test]
    public void Section3_ImplicitConversionCanLosePrecision()
    {
        int big = 16777217;
        float f = big;
        int back = (int)f;

        Assert.That(back, Is.EqualTo(16777216)); // 오류 없이 뒷자리가 바뀌고, 다시 int로 되돌려도 원래 값이 돌아오지 않는다.
    }

    // 3. 암시적 형 변환 - 정수 상수의 예외
    [Test]
    public void Section3_ConstantInRangeFitsSmallerType()
    {
        byte level = 10;

        // CS0031 : 상수 300은 byte의 범위를 넘는다.
        // byte maxLevel = 300;

        // CS0266 : int를 char로 암시적으로 바꿀 수 없다.
        // char grade = 65;

        Assert.That(level, Is.EqualTo(10)); // 상수는 컴파일러가 미리 값을 알아서, 범위 안이면 캐스트 없이 담을 수 있다.
    }

    // 4. 명시적 형 변환 - 값이 바뀌는 방식
    [Test]
    public void Section4_RealToIntCutsTowardZero()
    {
        int positive = (int)3.7;
        int negative = (int)-3.7;

        // CS0266 : double을 int로 암시적으로 바꿀 수 없다.
        // int damage = 3.7;

        Assert.That(positive, Is.EqualTo(3)); // 반올림하지 않고 소수점 아래를 버린다.
        Assert.That(negative, Is.EqualTo(-3)); // 음수도 0 쪽으로 버리므로 내림한 값과 다르다.
    }

    [Test]
    public void Section4_BigIntegerLosesHighBits()
    {
        long big = 3_000_000_000L;
        int small = (int)big;

        // CS0221 : 상수 30억은 int로 바꿀 수 없다. (상수는 컴파일러가 미리 검사한다.)
        // int constant = (int)3_000_000_000L;

        Assert.That(small, Is.EqualTo(-1294967296)); // 앞쪽 비트를 버리고 남은 비트를 int로 읽어서 전혀 다른 값이 된다.
    }

    // 4. 명시적 형 변환 - 음수에서의 버림 - 타일 좌표 버그
    [Test]
    public void Section4_FloorDiffersFromCastForNegative()
    {
        float x = -0.5f;

        int tileX = (int)x;
        int floorX = (int)Math.Floor(x); // Math.Floor : 더 작은 쪽의 정수로 내림해 double로 돌려주는 메서드 (System.Math 클래스)

        Assert.That(tileX, Is.EqualTo(0)); // 원점 왼쪽인데도 원점 오른쪽과 같은 칸이 된다.
        Assert.That(floorX, Is.EqualTo(-1)); // 내림해야 원점 왼쪽 칸의 번호가 나온다.
    }

    // 4. 명시적 형 변환 - 반올림은 짝수 쪽으로
    [Test]
    public void Section4_RoundGoesToEvenAtHalf()
    {
        // Math.Round : 가장 가까운 정수로 반올림하는 메서드 (System.Math 클래스)
        double lower = Math.Round(2.5);
        double upper = Math.Round(3.5);

        // MidpointRounding.AwayFromZero : 딱 절반일 때 0에서 먼 쪽으로 반올림하라는 값 (System.MidpointRounding 열거형)
        double away = Math.Round(2.5, MidpointRounding.AwayFromZero);

        // Convert.ToInt32 : 여러 자료형의 값을 int로 바꾸는 메서드 (System.Convert 클래스)
        int converted = Convert.ToInt32(3.7);

        Assert.That(lower, Is.EqualTo(2.0));
        Assert.That(upper, Is.EqualTo(4.0));
        Assert.That(away, Is.EqualTo(3.0));
        Assert.That(converted, Is.EqualTo(4)); // (int)와 달리 버리지 않고 반올림한다.
    }

    // 5. 계산할 때 일어나는 형 변환 - 계산 한 단계마다 정해지는 자료형
    [Test]
    public void Section5_TypeIsDecidedAtEachStep()
    {
        float intFirst = 5 / 2 * 2.0f;
        float floatFirst = 2.0f * 5 / 2;
        float castBefore = (float)5 / 2;
        float castAfter = (float)(5 / 2);

        // CS0266 : float와 double을 계산한 결과는 double이라 float에 넣을 수 없다.
        // float half = 5f / 2.0;

        Assert.That(intFirst, Is.EqualTo(4.0f)); // 정수 나눗셈이 먼저 끝나서 소수점 아래가 이미 버려졌다.
        Assert.That(floatFirst, Is.EqualTo(5.0f)); // 처음부터 float로 계산해서 버려진 값이 없다.
        Assert.That(castBefore, Is.EqualTo(2.5f));
        Assert.That(castAfter, Is.EqualTo(2.0f)); // 나눈 뒤에 바꾸면 버려진 소수점 아래가 돌아오지 않는다.
    }

    // 5. 계산할 때 일어나는 형 변환 - byte끼리 더해도 int
    [Test]
    public void Section5_ByteAdditionBecomesInt()
    {
        // 시트의 1과 2 대신 200과 100을 써서, byte의 범위를 넘을 때 어떻게 되는지 보이게 했다.
        byte a = 200;
        byte b = 100;

        int total = a + b;
        byte sum = (byte)(a + b); // 캐스트를 빼면 a + b의 결과가 int라서 컴파일 오류(CS0266)가 난다.
        a += b;

        Assert.That(total, Is.EqualTo(300)); // byte끼리 더해도 결과는 int라서, byte의 범위를 넘는 값도 그대로 담긴다.
        Assert.That(sum, Is.EqualTo(44)); // byte로 캐스트하면 앞쪽 비트가 버려진다.
        Assert.That(a, Is.EqualTo(44));
        Assert.That(a, Is.EqualTo(sum)); // 복합 대입은 컴파일러가 캐스트를 넣어 준 것과 같다.
    }

    // 5. 계산할 때 일어나는 형 변환 - 게임에서 자주 나는 버그 - 체력 바가 비어 보인다.
    [Test]
    public void Section5_HealthRatioNeedsCastBeforeDivision()
    {
        int hp = 30;
        int maxHp = 100;

        float wrongRatio = hp / maxHp;
        float ratio = (float)hp / maxHp;

        Assert.That(wrongRatio, Is.EqualTo(0.0f)); // 정수 나눗셈이 먼저 끝나서 비율이 사라진다.

        // Within : 기대값과의 차이가 허용 오차 안이면 통과시키는 메서드 (NUnit)
        Assert.That(ratio, Is.EqualTo(0.3f).Within(0.0001f)); // 나누기 전에 한쪽을 float로 바꾸면 비율이 남는다.
    }

    // 6. 문자열과 숫자 사이의 변환 - Parse와 TryParse
    [Test]
    public void Section6_ParseReadsNumberFromString()
    {
        // int.Parse : 문자열을 int로 읽어서 돌려주는 메서드, 읽을 수 없으면 예외를 던진다. (System.Int32 구조체)
        int a = int.Parse("123");
        int b = int.Parse(" 42 ");

        Assert.That(a, Is.EqualTo(123));
        Assert.That(b, Is.EqualTo(42)); // 앞뒤 공백은 무시한다.
    }

    [Test]
    public void Section6_TryParseReportsResultWithoutException()
    {
        // int.TryParse : 문자열을 int로 읽고 성공했는지를 bool로 돌려주는 메서드, 읽은 값은 out 뒤의 변수에 담긴다. (System.Int32 구조체)
        bool isParsed = int.TryParse("123", out int parsed);
        bool isNumber = int.TryParse("abc", out int value);

        Assert.That(isParsed, Is.True);
        Assert.That(parsed, Is.EqualTo(123));
        Assert.That(isNumber, Is.False); // 숫자로 읽을 수 없어도 예외가 나지 않는다.
        Assert.That(value, Is.EqualTo(0)); // 실패하면 int의 기본값이 담긴다.
    }

    // 6. 문자열과 숫자 사이의 변환 - 캐스트로는 안 된다.
    [Test]
    public void Section6_ToStringConvertsNumberToString()
    {
        string text = 123.ToString(); // ToString : 값을 문자열로 바꿔서 돌려주는 메서드 (모든 자료형에 있음)

        // CS0030 : string을 int로 캐스트할 수 없다.
        // int n = (int)"123";

        // CS0029 : int를 string으로 암시적으로 바꿀 수 없다.
        // string wrong = 123;

        Assert.That(text, Is.EqualTo("123"));
    }

    // 6. 문자열과 숫자 사이의 변환 - 나라마다 다르게 읽히는 숫자
    [Test]
    public void Section6_SameTextReadsDifferentlyByCulture()
    {
        // CultureInfo : 나라(문화권)마다 다른 숫자 형식을 담은 클래스 (System.Globalization 네임스페이스, 맨 위의 using이 필요하다.)
        CultureInfo german = new CultureInfo("de-DE");

        // double.Parse : 문자열을 double로 읽어서 돌려주는 메서드, 어느 문화권의 형식으로 읽을지 넘길 수 있다. (System.Double 구조체)
        double germanValue = double.Parse("3.14", german);
        double invariantValue = double.Parse("3.14", CultureInfo.InvariantCulture);

        Assert.That(germanValue, Is.EqualTo(314.0)); // 독일에서는 .이 천 단위 구분 기호라서 소수점으로 읽지 않는다.
        Assert.That(invariantValue, Is.EqualTo(3.14)); // 문화권에 상관없는 형식은 .을 소수점으로 읽는다.
    }

    // 7. object에 담긴 값의 형 변환 - 캐스트, is, as
    [Test]
    public void Section7_AsReturnsNullWhenTypeDiffers()
    {
        object o = "Hello";
        object number = 10;

        string a = (string)o;

        // as : 그 자료형으로 바꾸고, 바꿀 수 없으면 예외 대신 null을 돌려주는 연산자
        // 시트의 string 대신 string?로 써서, null이 담길 수 있는 변수라고 컴파일러에 알린다.
        string? c = o as string;
        string? d = number as string;

        // CS0077 : as는 null을 담을 수 없는 값 형식에는 쓸 수 없다.
        // int e = number as int;

        Assert.That(a, Is.EqualTo("Hello"));
        Assert.That(c, Is.EqualTo("Hello"));
        Assert.That(d, Is.Null); // 담긴 값이 string이 아니라서 null이 된다.
    }

    [Test]
    public void Section7_IsChecksTypeBeforeTakingValue()
    {
        object o = "Hello";
        int length = 0;

        // is : 값이 그 자료형인지 확인하는 연산자, 뒤에 변수 이름을 쓰면 맞을 때 그 변수로 꺼낸다.
        if (o is string text)
        {
            length = text.Length; // Length : 문자열의 글자 수를 담은 string의 프로퍼티
        }

        Assert.That(length, Is.EqualTo(5)); // string이 맞아서 if 안이 실행되었다.
    }

    // 7. object에 담긴 값의 형 변환 - 박싱된 int는 int로만 꺼낼 수 있다.
    [Test]
    public void Section7_BoxedIntComesOutOnlyAsInt()
    {
        object boxed = 10;

        int i = (int)boxed;
        long l2 = (int)boxed;
        bool isLong = boxed is long;

        Assert.That(i, Is.EqualTo(10));
        Assert.That(l2, Is.EqualTo(10)); // int로 꺼낸 뒤에 암시적으로 long이 된다.
        Assert.That(isLong, Is.False); // 담긴 값은 long이 아니라서, (long)boxed로 바로 꺼내면 실행 중 예외가 난다.
    }
}