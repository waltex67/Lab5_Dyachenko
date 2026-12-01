using System;
using System.Text;

namespace Lab5_Dyachenko
{
    public class Ship
    {
        private string _name = string.Empty;
        private int _yearBuilt;
        private double _displacementTons;
        private double _currentSpeedKnots;
        private bool _isAnchored;

        public const double MaxAllowedSpeedKnots = 45.0;
        public readonly string ImoNumber;

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Назва корабля не може бути порожньою.", nameof(Name));
                _name = value.Trim();
            }
        }

        public int YearBuilt
        {
            get => _yearBuilt;
            set
            {
                int maxYear = DateTime.Now.Year + 1;
                if (value < 1800 || value > maxYear)
                    throw new ArgumentOutOfRangeException(nameof(YearBuilt), $"Рік спуску на воду має бути в межах 1800..{maxYear}.");
                _yearBuilt = value;
            }
        }

        public double DisplacementTons
        {
            get => _displacementTons;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(DisplacementTons), "Водотоннажність має бути більшою за 0.");
                _displacementTons = value;
            }
        }

        public double CurrentSpeedKnots
        {
            get => _currentSpeedKnots;
            private set
            {
                if (value < 0 || value > MaxAllowedSpeedKnots)
                    throw new ArgumentOutOfRangeException(nameof(CurrentSpeedKnots), $"Швидкість має бути в межах 0..{MaxAllowedSpeedKnots} вузлів.");
                _currentSpeedKnots = value;
            }
        }

        public bool IsAnchored => _isAnchored;

        public Ship() : this("Безіменний", "IMO0000000", DateTime.Now.Year, 1000.0)
        {
        }

        public Ship(string name, string imoNumber, int yearBuilt, double displacementTons)
        {
            if (string.IsNullOrWhiteSpace(imoNumber))
                throw new ArgumentException("IMO-номер не може бути порожнім.", nameof(imoNumber));

            Name = name;
            ImoNumber = imoNumber.Trim().ToUpperInvariant();
            YearBuilt = yearBuilt;
            DisplacementTons = displacementTons;
            _currentSpeedKnots = 0;
            _isAnchored = true;
        }

        public void RaiseAnchor()
        {
            _isAnchored = false;
        }

        public void DropAnchor()
        {
            _currentSpeedKnots = 0;
            _isAnchored = true;
        }

        public void SetSpeed(double knots)
        {
            if (double.IsNaN(knots) || double.IsInfinity(knots))
                throw new ArgumentException("Некоректне значення швидкості.", nameof(knots));

            if (knots < 0 || knots > MaxAllowedSpeedKnots)
                throw new ArgumentOutOfRangeException(nameof(knots), $"Швидкість має бути в межах 0..{MaxAllowedSpeedKnots} вузлів.");

            if (knots > 0 && _isAnchored)
                throw new InvalidOperationException("Неможливо набрати швидкість, поки корабель стоїть на якорі. Спочатку підніміть якір.");

            _currentSpeedKnots = knots;
        }

        public double EstimateTravelHours(double distanceNauticalMiles)
        {
            if (distanceNauticalMiles <= 0)
                throw new ArgumentOutOfRangeException(nameof(distanceNauticalMiles), "Відстань має бути більшою за 0.");

            if (_currentSpeedKnots <= 0)
                throw new InvalidOperationException("Поточна швидкість дорівнює 0. Неможливо розрахувати час переходу.");

            return distanceNauticalMiles / _currentSpeedKnots;
        }

        public override string ToString()
        {
            string status = _isAnchored ? "на якорі" : "у русі";
            return $"Корабель '{Name}' ({ImoNumber}), рік: {YearBuilt}, водотоннажність: {DisplacementTons} т, швидкість: {CurrentSpeedKnots} вуз., статус: {status}";
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Ship other)
                return false;

            return string.Equals(ImoNumber, other.ImoNumber, StringComparison.OrdinalIgnoreCase)
                && string.Equals(Name, other.Name, StringComparison.Ordinal)
                && YearBuilt == other.YearBuilt
                && DisplacementTons.Equals(other.DisplacementTons);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ImoNumber.ToUpperInvariant(), Name, YearBuilt, DisplacementTons);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Ship ship1 = new Ship("Посейдон", "IMO9123456", 2018, 24500);
            Ship ship2 = new Ship("Посейдон", "imo9123456", 2018, 24500);
            Ship ship3 = new Ship("Аврора", "IMO8765432", 2015, 12000);

            ship1.RaiseAnchor();
            ship1.SetSpeed(20);

            Console.WriteLine(ship1);
            Console.WriteLine($"Орієнтовний час переходу 120 миль: {ship1.EstimateTravelHours(120):F2} год.");
            Console.WriteLine($"ship1.Equals(ship2): {ship1.Equals(ship2)}");
            Console.WriteLine($"ship1.Equals(ship3): {ship1.Equals(ship3)}");
        }
    }
}