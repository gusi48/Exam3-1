using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

namespace MathAndStringTests
{
    // Класс для реализации тестов с функциями
    public class MathOperations
    {
        public int Multiply(int a, int b) => a * b;
    }

    // ЗАДАНИЕ 3: Умножение
    public class MathOperationsTests
    {
        private readonly MathOperations _mathOps = new MathOperations();

        [Fact]
        public void Test03_Multiply()
        {
            int a = 5;
            int b = 4;
            int expected = 20;

            int result = _mathOps.Multiply(a, b);

            Assert.Equal(expected, result);
            Assert.True(result > 0);
        }
    }
}