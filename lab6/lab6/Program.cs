using Moq;
using NUnit.Framework;


namespace lab6
{
    
    public interface Transactionlogger
    {
        void Log(string m);
    }
    public class BankAccount
    {
        private readonly Transactionlogger logg;
        private float balance;

        public string Accountnumber {get; }

        public BankAccount(string accnum, float b =0, Transactionlogger logger = null)
        {
            if (string.IsNullOrWhiteSpace(accnum))
            {
                throw new Exception("Account number is empty");
            }

            if (b < 0)
            {
                throw new Exception("Wrong balance");
            }
            Accountnumber = accnum;
            balance = b;

            logg = logger;

        }
        public void deposit(float amount)
        {
            if (amount <=0)
            {
                throw new ArgumentException("ValueError","amount");
            }

            balance += amount;

            if (logg != null)
            {
                logg.Log("Deposited " + amount+ " to " + Accountnumber);
            }
        }

        public void withdraw(float amount)
        {
            if (amount <=0)
            {
                throw new ArgumentException("ValueError","amount");
            }

            if (amount  > balance)
            {
                throw new Exception("Insufficient funds");
            }

            balance -= amount;
            if (logg != null)
            {
                logg.Log("Withdrew " + amount + " from " + Accountnumber);
            }
        }
        public float getBalance()
        {
            return balance;
        }
    }



    [TestFixture]
    public class BankAccTests
    {
        private Mock<Transactionlogger> mocklogger;
        [SetUp]
        public void Setup()
        {
            mocklogger = new Mock<Transactionlogger>();
        }

        [Test]

        public void TestCorrectbalance()
        {
            var account = new BankAccount("01", 100, mocklogger.Object);

            Assert.That(account.getBalance(), Is.EqualTo(100));
        }

        [Test]
        public void TestInvalidaccount()
        {
            var ex = Assert.Throws<Exception>(() => new BankAccount("",100, mocklogger.Object));
            Assert.That(ex.Message, Is.EqualTo("Account number is empty"));
        }

        [Test]
        public void Incorrectbalance()
        {
            Assert.Throws<Exception>(() => new BankAccount("03", -100, mocklogger.Object));
        }

        [Test]
        public void Correctdeposit()
        {
            var account = new BankAccount("04", 100, mocklogger.Object);
            account.deposit(50);
            Assert.That(account.getBalance(), Is.EqualTo(150));
            mocklogger.Verify(x => x.Log("Deposited 50 to 04"), Times.Once);
        }
        [Test]

        public void Zerodeposit()
        {
            var account = new BankAccount("05", 100);

            Assert.Throws<ArgumentException>(() =>account.deposit(0));
        }

        [Test]
        public void Incorrectdeposit()
        {
            var account = new BankAccount("06", 100);
            Assert.Throws<ArgumentException>(() => account.deposit(-50));
        }

        [Test]

        public void TestcorrectWithdraw()
        {
            var account = new BankAccount("07", 100, mocklogger.Object);
            account.withdraw(30);

            Assert.That(account.getBalance(), Is.EqualTo(70));
            mocklogger.Verify(x=> x.Log("Withdrew 30 from 07"), Times.Once);
        }

        [Test]
        public void WithdrawToomuch()
        {
            var account = new BankAccount("08", 100);
            var ex = Assert.Throws<Exception>(() => account.withdraw(150));
            Assert.That(ex.Message, Is.EqualTo("Insufficient funds"));
        }


        [Test]
        public void Zerowithdraw()
        {
            var account = new BankAccount("09",100);
            Assert.Throws<ArgumentException>(()=> account.withdraw(0));
        }

        [Test]
        public void Incorrectwithdraw()
        {
            var account = new BankAccount("10", 100);
            Assert.Throws<ArgumentException>(() => account.withdraw(-50));
        }
        [Test]
        public void Currentbalance()
        {
            var account = new BankAccount("11", 100 );
            var res = account.getBalance();

            Assert.That(res, Is.EqualTo(100));
        }
    }

}
