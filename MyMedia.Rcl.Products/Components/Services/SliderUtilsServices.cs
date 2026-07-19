using MyMedia.Rcl.Products.Services.Interfaces;

namespace MyMedia.Rcl.Products.Services
{
    public class SliderUtilsServices : ISliderUtilsServices
    {
        private int _value = 0;
        public int Index
        {
            get => _value;
            set
            {
                _value = value;
                NotificationOnChange();
            }
        }

        private int _valueCont = 0;
        public int CountSlide
        {
            get => _valueCont;
            set
            {
                _valueCont = value;
                NotificationOnChange();
            }
        }

        private float _valueWidthSlide2 = 0.00f;
        public float WidthSlide2
        {
            get => _valueWidthSlide2;
            set
            {
                _valueWidthSlide2 = value;
                NotificationOnChange();
            }
        }

        private List<string> _marginLeftSlide = new();
        public List<string> MarginLeftSlide
        {
            get => _marginLeftSlide;
            set
            {
                _marginLeftSlide = value;
                NotificationOnChange();
            }
        }

        public event Action? OnChange;
        private void NotificationOnChange() => OnChange?.Invoke();
    }
}
