
using _4var.Models;

namespace _4var.ViewModels
{
    public class FuelCalculatorViewModel : ViewModelBase
    {
        private readonly FuelCalculator _calculator = new();

        private string _distance = "500";
        private string _consumption = "8";
        private string _price = "55";

        private string _errorText = "";
        private string _litersText = "Нужно литров: 40,00";
        private string _costText = "Стоимость: 2 200,00 ";

        public string Distance
        {
            get => _distance;
            set
            {
                if (SetProperty(ref _distance, value))
                    Calculate();
            }
        }

        public string Consumption
        {
            get => _consumption;
            set
            {
                if (SetProperty(ref _consumption, value))
                    Calculate();
            }
        }

        public string Price
        {
            get => _price;
            set
            {
                if (SetProperty(ref _price, value))
                    Calculate();
            }
        }

        public string ErrorText
        {
            get => _errorText;
            private set => SetProperty(ref _errorText, value);
        }

        public string LitersText
        {
            get => _litersText;
            private set => SetProperty(ref _litersText, value);
        }

        public string CostText
        {
            get => _costText;
            private set => SetProperty(ref _costText, value);
        }

        private void Calculate()
        {
            if (!_calculator.TryCalculate(
                Distance,
                Consumption,
                Price,
                out decimal liters,
                out decimal cost,
                out string error))
            {
                ErrorText = error;
                return;
            }

            ErrorText = "";
            LitersText = $"Нужно литров: {liters:N2}";
            CostText = $"Стоимость: {cost:N2} ";
        }
    }
}
