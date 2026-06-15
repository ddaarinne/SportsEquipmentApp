using System;

namespace SportsEquipmentApp
{
    public class SportsEquipment
    {
        private SportType _sportType;
        private double _weight;
        private bool _isProfessional;

        // Public properties providing organized access with validation
        public SportType SportType
        {
            get => _sportType;
            set => _sportType = value;
        }

        public double Weight
        {
            get => _weight;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Weight must be greater than zero.");
                }
                _weight = value;
            }
        }

        public bool IsProfessional
        {
            get => _isProfessional;
            set => _isProfessional = value;
        }

        // Default constructor for serialization
        public SportsEquipment()
        {
        }

        // Parameterized constructor
        public SportsEquipment(SportType sportType, double weight, bool isProfessional)
        {
            SportType = sportType;
            Weight = weight;
            IsProfessional = isProfessional;
        }

        public override string ToString()
        {
            return $"{SportType,-12} | {Weight,8:F2} kg | {(IsProfessional ? "Professional" : "Amateur"),-12}";
        }
    }
}
