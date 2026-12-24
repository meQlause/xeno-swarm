namespace ALS.UI
{
    public readonly struct ConfirmText
    {
        public ConfirmText(string title, string detail, string accept)
        {
            Title = title;
            Detail = detail;
            Accept = accept;
        }

        public string Title { get; }

        public string Detail { get; }

        public string Accept { get; }
    }
}
