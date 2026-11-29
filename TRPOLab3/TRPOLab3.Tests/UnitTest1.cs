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
            Assert.AreEqual(expected, actual, 1e-10);
        }
    }
}