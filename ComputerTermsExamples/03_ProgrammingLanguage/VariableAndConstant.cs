namespace ComputerTermsExamples._03_ProgrammingLanguage;

// 03 프로그래밍 언어 > 변수와 상수
public class VariableAndConstant
{
    // 3. 변수의 선언과 대입 - =는 같다가 아니다.
    [Test]
    public void Section3_RightSideIsCalculatedBeforeAssignment()
    {
        int score = 0;

        score = score + 10;

        Assert.That(score, Is.EqualTo(10)); // 오른쪽을 먼저 계산한 뒤, 그 결과를 score에 대입한다.
    }

    // 4. 변수의 종류 - 한 클래스 안의 세 가지 변수
    public class Player
    {
        // 필드(_hp) : 객체가 살아 있는 동안 유지된다.
        private int _hp = 100;

        // 매개변수(damage) : 호출할 때 값을 받는다.
        public void TakeDamage(int damage)
        {
            // 지역 변수(remainingHp) : 메서드가 끝나면 사라진다.
            int remainingHp = _hp - damage;

            _hp = remainingHp;
        }

        // 테스트에서 Player의 체력을 확인하기 위해 추가한 메서드
        public int GetHp()
        {
            return _hp;
        }
    }

    // 플레이어에게 30과 20의 데미지를 주고, Hp를 확인한다.
    [Test]
    public void Section4_FieldKeepsValueBetweenCalls()
    {
        Player player = new Player();

        player.TakeDamage(30);
        player.TakeDamage(20);

        int hp = player.GetHp();

        Assert.That(hp, Is.EqualTo(50)); // 필드는 호출 사이에도 남아 있어서 두 번의 피해가 모두 기록된다.
    }

    // 5. C#의 변수 사용 규칙 - 2) 값을 넣기 전에는 읽을 수 없다.
    public class Stats
    {
        public int Level;
        public bool IsDead;
    }

    // 클래스를 생성하고 필드에 값을 대입하지 않은 채 기본값을 확인한다.
    [Test]
    public void Section5_FieldsStartWithDefaultValues()
    {
        // 지역 변수는 int count; 다음에 바로 count를 읽으면 컴파일 오류(CS0165)가 난다.
        Stats stats = new Stats();

        int level = stats.Level;
        bool isDead = stats.IsDead;

        Assert.That(level, Is.EqualTo(0)); // 필드는 값을 넣지 않아도 기본값이 들어 있다.
        Assert.That(isDead, Is.False);
    }

    // 6. 상수와 const - 매직 넘버를 상수로 바꾸기
    [Test]
    public void Section6_ConstantReplacesMagicNumber()
    {
        const int MaxHp = 100;
        int hp = 130;

        if (hp > MaxHp)
        {
            hp = MaxHp;
        }

        // 여기서 MaxHp = 200; 을 쓰면 컴파일 오류(CS0131)가 난다.
        Assert.That(hp, Is.EqualTo(MaxHp));
    }

    // 6. 상수와 const - .NET에 들어 있는 상수
    [Test]
    public void Section6_DotNetProvidesConstants()
    {
        double pi = Math.PI; // Math.PI : 원주율을 담은 상수 (System.Math 클래스)
        int maxValue = int.MaxValue; // int.MaxValue : int에 담을 수 있는 가장 큰 값을 담은 상수

        Assert.That(pi, Is.EqualTo(3.14159).Within(0.00001)); // Within : 허용 오차 안이면 같다고 보는 NUnit 메서드
        Assert.That(maxValue, Is.EqualTo(2147483647)); // 2의 31제곱 - 1
    }

    // 7. readonly - const와 readonly를 함께 쓴 클래스
    // 시트의 Player와 같다. 4번 예제의 Player와 이름이 겹치지 않도록 NamedPlayer로 클래스 명을 바꾸었다.
    public class NamedPlayer
    {
        // 모든 NamedPlayer가 같은 값이고, 컴파일할 때 정해진다.
        public const int MaxHp = 100;

        // NamedPlayer마다 다를 수 있고, 만들 때 한 번 정해진다.
        private readonly string _name;

        public NamedPlayer(string name)
        {
            _name = name; // 생성자 안에서는 필드가 readonly라도 값을 대입할 수 있다.
        }

        // 여기에 _name = "새 이름"; 을 쓰는 메서드를 만들면 컴파일 오류(CS0191)가 난다.
        public string GetName()
        {
            return _name;
        }
    }

    // readonly 필드는 객체마다 다른 값을 가질 수 있고, const는 클래스에 하나뿐임을 확인한다.
    [Test]
    public void Section7_ReadonlyCanDifferPerObject()
    {
        NamedPlayer warrior = new NamedPlayer("전사");
        NamedPlayer mage = new NamedPlayer("마법사");

        string warriorName = warrior.GetName();
        string mageName = mage.GetName();
        int maxHp = NamedPlayer.MaxHp;

        Assert.That(warriorName, Is.EqualTo("전사"));
        Assert.That(mageName, Is.EqualTo("마법사"));
        Assert.That(maxHp, Is.EqualTo(100));
    }

    // 7. readonly - readonly인데 내용이 바뀌는 경우
    // NUnit은 한 클래스의 테스트들이 같은 인스턴스를 함께 쓰므로, _scores를 쓰는 테스트는 하나만 둔다.
    private readonly List<int> _scores = new List<int>();

    [Test]
    public void Section7_ReadonlyListContentsCanChange()
    {
        _scores.Add(90);

        // 여기서 _scores = new List<int>(); 를 쓰면 컴파일 오류(CS0191)가 난다.
        int count = _scores.Count; // Count : List에 들어 있는 요소의 개수 (List의 프로퍼티라 파라미터가 없고, LINQ의 Count()와 다르다.)

        Assert.That(count, Is.EqualTo(1));
    }
}
