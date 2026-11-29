using System;
using NUnit.Framework;
using TRPOLab3.Lib;

namespace TRPOLab3.Tests
{
    [TestFixture]
    public class SegmentAreaTests
    {
        [Test]
        public void SegmentArea_ValidRadiusAndAngle_ReturnsCorrectValue()
        {
            // Arrange
            var calc = new Calc();
            double radius = 2.0;
            double angle = Math.PI / 2; // 90 градусов в радианах
            // Ожидаемое значение: 0.5 * 4 * (PI/2 - sin(PI/2)) = 2 * (PI/2 - 1) ≈ 1.14159
            double expected = 0.5 * radius * radius * (angle - Math.Sin(angle));

            // Act
            double actual = calc.SegmentArea(radius, angle);

            // Assert
            Assert.That(actual, Is.EqualTo(expected).Within(1e-10));
        }

        [Test]
        public void SegmentArea_NegativeRadius_ThrowsArgumentException()
        {
            var calc = new Calc();
            Assert.Throws<ArgumentException>(() => calc.SegmentArea(-1, Math.PI / 2));
        }

        [Test]
        public void SegmentArea_ZeroOrNegativeAngle_ThrowsArgumentException()
        {
            var calc = new Calc();
            Assert.Throws<ArgumentException>(() => calc.SegmentArea(2, 0));
            Assert.Throws<ArgumentException>(() => calc.SegmentArea(2, -0.5));
        }

        [Test]
        public void SegmentArea_AngleGreaterThanTwoPi_ThrowsArgumentException()
        {
            var calc = new Calc();
            Assert.Throws<ArgumentException>(() => calc.SegmentArea(2, 2 * Math.PI + 0.1));
        }
    }
}