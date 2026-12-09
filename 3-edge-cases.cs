using System;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Xunit;

public sealed class NonEmptyGrades {
    private readonly int[] _numbers;
    private static readonly int[] allowedGrades = [1, 2, 3, 4, 5];

    private NonEmptyGrades(int[] numbers) {
        _numbers = numbers;
    }

    private static bool CheckConditions([NotNullWhen(true)] List<int>? numbers) {
        return numbers is not null
            && numbers.Count > 0
            && numbers.All(number => allowedGrades.Contains(number));
    }

    public int Length => _numbers.Length;

    public int this[int index] => _numbers[index];

    public static bool TryCreate(List<int>? numbers, [NotNullWhen(true)] out NonEmptyGrades? result) {
        if (CheckConditions(numbers)) {
            result = new NonEmptyGrades(numbers.ToArray());
            return true;
        }

        result = null;
        return false;
    }
}

public class GradeCalculator {
    public double CalculateAverage(NonEmptyGrades grades) {
       double sum = 0;

        for (int i = 0; i < grades.Length; i++) {
            sum += grades[i];
        }

        return sum / grades.Length; 
    }
}

public class NonEmptyGradesTests {
    [Fact]
    public void EmptyListTest() {
        Assert.False(NonEmptyGrades.TryCreate([], out _));
    }

    [Fact]
    public void NullTest() {
        Assert.False(NonEmptyGrades.TryCreate(null, out _));
    }

    [Fact]
    public void NegativeGradeTest() {
        Assert.False(NonEmptyGrades.TryCreate([1, 2, -1], out _));
    }

    [Fact]
    public void ZeroGradeTest() {
        Assert.False(NonEmptyGrades.TryCreate([1, 2, 0], out _));
    }

    [Fact]
    public void OutOfRangeGradeTest() {
        Assert.False(NonEmptyGrades.TryCreate([1, 2, 6], out _));
    }

    [Fact]
    public void GradesTest() {
        Assert.True(NonEmptyGrades.TryCreate([1, 2, 3, 4, 5], out _));
    }

    [Fact]
    public void OneElementTest() {
        Assert.True(NonEmptyGrades.TryCreate([1], out _));
    }

    [Fact]
    public void DefensiveCopyTest() {
        List<int> numbers = [1, 2, 3];

        Assert.True(NonEmptyGrades.TryCreate(numbers, out var grades));
        Assert.NotNull(grades);

        numbers[0] = -1;
        numbers.Clear();

        Assert.Equal(3, grades.Length);
        Assert.Equal(1, grades[0]);
        Assert.Equal(2, grades[1]);
        Assert.Equal(3, grades[2]);
    }
}

public class GradeCalculatorTests {
  [Fact]
  public void MultipleGradesTest() {
    GradeCalculator gradeCalculator = new GradeCalculator();
    List<int> numbers = [1, 2, 3];
    NonEmptyGrades.TryCreate(numbers, out var grades);

    Assert.Equal(2.0, gradeCalculator.CalculateAverage(grades));
  }

    [Fact]
    public void OneGradeTest() {
      GradeCalculator gradeCalculator = new GradeCalculator();
      List<int> numbers = [1];
      NonEmptyGrades.TryCreate(numbers, out var grades);

      Assert.Equal(1.0, gradeCalculator.CalculateAverage(grades));
    }

    [Fact]
    public void DoubleAverageTest() {
      GradeCalculator gradeCalculator = new GradeCalculator();
      List<int> numbers = [1, 2];
      NonEmptyGrades.TryCreate(numbers, out var grades);

      Assert.Equal(1.5, gradeCalculator.CalculateAverage(grades));
    }
}
