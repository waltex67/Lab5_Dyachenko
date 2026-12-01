using System;
using Xunit;
using Lab5_Dyachenko;

namespace Lab5_Dyachenko.Tests
{
    public class ShipTests
    {
        [Fact]
        public void Constructor_ValidData_SetsPropertiesCorrectly()
        {
            var ship = new Ship("Посейдон", "IMO9123456", 2018, 24500);

            Assert.Equal("Посейдон", ship.Name);
            Assert.Equal("IMO9123456", ship.ImoNumber);
            Assert.Equal(2018, ship.YearBuilt);
            Assert.Equal(24500, ship.DisplacementTons);
            Assert.Equal(0, ship.CurrentSpeedKnots);
            Assert.True(ship.IsAnchored);
        }

        [Fact]
        public void DefaultConstructor_SetsDefaultValues()
        {
            var ship = new Ship();

            Assert.Equal("Безіменний", ship.Name);
            Assert.Equal("IMO0000000", ship.ImoNumber);
            Assert.True(ship.IsAnchored);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void Name_EmptyOrWhitespace_ThrowsArgumentException(string invalidName)
        {
            var ship = new Ship("Посейдон", "IMO9123456", 2018, 24500);

            Assert.Throws<ArgumentException>(() => ship.Name = invalidName);
        }

        [Fact]
        public void SetSpeed_WhenAnchored_ThrowsInvalidOperationException()
        {
            var ship = new Ship("Посейдон", "IMO9123456", 2018, 24500);

            Assert.Throws<InvalidOperationException>(() => ship.SetSpeed(15));
        }

        [Fact]
        public void RaiseAnchorAndSetSpeed_ValidSpeed_UpdatesState()
        {
            var ship = new Ship("Посейдон", "IMO9123456", 2018, 24500);

            ship.RaiseAnchor();
            ship.SetSpeed(20);

            Assert.False(ship.IsAnchored);
            Assert.Equal(20, ship.CurrentSpeedKnots);
        }

        [Fact]
        public void DropAnchor_ResetsSpeedAndSetsAnchoredTrue()
        {
            var ship = new Ship("Посейдон", "IMO9123456", 2018, 24500);
            ship.RaiseAnchor();
            ship.SetSpeed(25);

            ship.DropAnchor();

            Assert.True(ship.IsAnchored);
            Assert.Equal(0, ship.CurrentSpeedKnots);
        }

        [Fact]
        public void EstimateTravelHours_ValidDistanceAndSpeed_ReturnsExpectedHours()
        {
            var ship = new Ship("Посейдон", "IMO9123456", 2018, 24500);
            ship.RaiseAnchor();
            ship.SetSpeed(20);

            double hours = ship.EstimateTravelHours(120);

            Assert.Equal(6.0, hours, precision: 5);
        }

        [Fact]
        public void Equals_IdenticalShipsWithDifferentImoCase_ReturnsTrue()
        {
            var ship1 = new Ship("Посейдон", "IMO9123456", 2018, 24500);
            var ship2 = new Ship("Посейдон", "imo9123456", 2018, 24500);

            Assert.True(ship1.Equals(ship2));
            Assert.Equal(ship1.GetHashCode(), ship2.GetHashCode());
        }

        [Fact]
        public void Equals_DifferentShips_ReturnsFalse()
        {
            var ship1 = new Ship("Посейдон", "IMO9123456", 2018, 24500);
            var ship2 = new Ship("Аврора", "IMO8765432", 2015, 12000);

            Assert.False(ship1.Equals(ship2));
        }

        [Fact]
        public void ToString_ContainsShipDetails()
        {
            var ship = new Ship("Посейдон", "IMO9123456", 2018, 24500);

            string result = ship.ToString();

            Assert.Contains("Посейдон", result);
            Assert.Contains("IMO9123456", result);
            Assert.Contains("2018", result);
        }
    }
}