using System;
using Xunit;

public class NonEmptyIntegers {
  private readonly int[] _numbers;

  private NonEmptyIntegers(int[] numbers) {
    _numbers = numbers;
  }

  public int Length => _numbers.Length;

  public int this[int index] => _numbers[index];

  // В этот метод заложил ошибку: не хватает проверки на null
  public static NonEmptyIntegers? TryCreate(int[]? numbers) {
    if (numbers.Length == 0) {
      return null;
    }

    return new NonEmptyIntegers((int[])numbers.Clone());
  }

}

public class AverageCalculator {
  public double CalculateAverage(NonEmptyIntegers numbers) {
    long sum = 0;

    for (int i = 0; i < numbers.Length; i++) {
      sum += numbers[i];
    }

    return (double)sum / numbers.Length;
  }
}

public class AverageCalculatorTests {
  [Fact]
  public void PositiveNumbersTest() {
    AverageCalculator averageCalculator = new AverageCalculator();
    NonEmptyIntegers? numbers = NonEmptyIntegers.TryCreate(new int[] {1, 2, 3});

    Assert.NotNull(numbers);
    Assert.Equal(2.0, averageCalculator.CalculateAverage(numbers));
  }

  [Fact]
  public void PositiveAndNegativeNumbersTest() {
    AverageCalculator averageCalculator = new AverageCalculator();
    NonEmptyIntegers? numbers = NonEmptyIntegers.TryCreate(new int[] {10, -2});

    Assert.NotNull(numbers);
    Assert.Equal(4.0, averageCalculator.CalculateAverage(numbers));
  }

  [Fact]
  public void NegativeNumbersTest() {
    AverageCalculator averageCalculator = new AverageCalculator();
    NonEmptyIntegers? numbers = NonEmptyIntegers.TryCreate(new int[] {-10, -2});

    Assert.NotNull(numbers);
    Assert.Equal(-6.0, averageCalculator.CalculateAverage(numbers));
  }

  [Fact]
  public void DoubleAvgNumbersTest() {
    AverageCalculator averageCalculator = new AverageCalculator();
    NonEmptyIntegers? numbers = NonEmptyIntegers.TryCreate(new int[] {1, 2});

    Assert.NotNull(numbers);
    Assert.Equal(1.5, averageCalculator.CalculateAverage(numbers));
  }

  [Fact]
  public void OneNumberTest() {
    AverageCalculator averageCalculator = new AverageCalculator();
    NonEmptyIntegers? numbers = NonEmptyIntegers.TryCreate(new int[] {5});

    Assert.NotNull(numbers);
    Assert.Equal(5.0, averageCalculator.CalculateAverage(numbers));
  }

  [Fact]
  public void ZeroTest() {
    AverageCalculator averageCalculator = new AverageCalculator();
    NonEmptyIntegers? numbers = NonEmptyIntegers.TryCreate(new int[] {0});

    Assert.NotNull(numbers);
    Assert.Equal(0.0, averageCalculator.CalculateAverage(numbers));
  }

  [Fact]
  public void EmptyListTest() {
    Assert.Null(NonEmptyIntegers.TryCreate(new int[] {}));
  }

  [Fact]
  public void MaxValueTest() {
    AverageCalculator averageCalculator = new AverageCalculator();
    NonEmptyIntegers? numbers = NonEmptyIntegers.TryCreate(new int[] {int.MaxValue, int.MaxValue});

    Assert.NotNull(numbers);
    Assert.Equal(2147483647.0, averageCalculator.CalculateAverage(numbers));
  }

  // Не хватает теста на null
}
