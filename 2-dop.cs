public class BankAccount {
  private double balance;

  public BankAccount(double amount) {
    balance = amount;
  }

  public void Deposit(double amount) {
    if (amount < 0) {
      throw new ArgumentOutOfRangeException(nameof(amount), "Сумма пополнения не может быть отрицательной.");
    }
    balance += amount;
  }

  public void Withdraw(double amount) {
    if (amount < 0) {
      throw new ArgumentOutOfRangeException(nameof(amount), "Сумма для снятия не может быть отрицательной.");
    }

    if (amount > balance) {
      throw new ArgumentOutOfRangeException(nameof(amount), "Баланс после снятия не может быть отрицательным.");
    }
    balance -= amount;
  }

  public double GetBalance() {
    return balance;
  }
}

