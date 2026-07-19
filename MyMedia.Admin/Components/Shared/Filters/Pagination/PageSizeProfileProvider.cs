namespace MyMedia.Admin.Components.Shared.Pagination
{
    public static class PageSizeProfileProvider
    {
        public static IReadOnlyList<int> Get(PageSizeProfile profile)
        {
            return profile switch
            {
                PageSizeProfile.Compact => new[] { 5, 10, 15 },
                PageSizeProfile.Standard => new[] { 5, 10, 15, 20 },
                PageSizeProfile.Extended => new[] { 5, 10, 20, 50 },
                _ => new[] { 5, 10, 15 }
            };
        }
    }
}
