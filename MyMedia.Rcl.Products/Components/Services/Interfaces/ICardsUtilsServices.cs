namespace MyMedia.Rcl.Products.Services.Interfaces
{
    public interface ICardsUtilsServices
    {
        int Index { get; set; }
        int CountSlide { get; set; }
        float WidthSlide { get; set; }
        List<string> MarginLeftSlide { get; set; }

        event Action OnChange;
    }
}
