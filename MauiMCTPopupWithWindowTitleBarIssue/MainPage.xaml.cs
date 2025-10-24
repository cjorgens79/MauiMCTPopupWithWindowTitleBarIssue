using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;

namespace MauiMCTPopupIssue
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnOpenSecondWindow_Clicked(object? sender, EventArgs e)
        {
            await PromptSaveChanges();
        }

        public async Task<bool> PromptSaveChanges()
        {
            var popup = new PopupPage(title: "Close", message: $"Do you want to save your changes?");

            var result = await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                return await App.Current!.Windows[0].Page!.ShowPopupAsync(popup, new PopupOptions
                {
                    PageOverlayColor = Colors.Black.WithAlpha(0.5f),
                    CanBeDismissedByTappingOutsideOfPopup = false,
                });
            });

            // dont really care about the result in this example
            return true;
        }
    }
}
