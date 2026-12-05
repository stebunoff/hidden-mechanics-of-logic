using Xunit;

public class BankAccount {
  private double balance;

  public BankAccount(double amount) {
    balance = amount;
  }

  public void Deposit(double amount) {
    balance += amount;
  }

  public void Withdraw(double amount) {
    balance -= amount;
  }

  public double GetBalance() {
    return balance;
  }
}

public class BankAccountTests {

    [Fact]
    public void ConstructorTest() {
        BankAccount account = new BankAccount(1000);

        Assert.Equal(1000.0, account.getBalance());
    }

    [Fact]
    public void DepositTest() {
        BankAccount account = new BankAccount(1000);

        account.deposit(500);

        Assert.Equal(1500.0, account.getBalance());
    }

    [Fact]
    public void WithdrawTest() {
        BankAccount account = new BankAccount(1000);

        account.withdraw(300);

        Assert.Equal(700.0, account.getBalance());
    }

    [Fact]
    public void GetBalanceTest() {
        BankAccount account = new BankAccount(0);

        Assert.Equal(0.0, account.getBalance());
    }
}
