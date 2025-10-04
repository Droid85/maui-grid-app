using lab4.Models;
using lab4.PageModels;

namespace lab4.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
        private void OnBurgerClicked(object sender, EventArgs e)
        {
            OverlayMenu.IsVisible = true;
        }

        private void OnCloseMenuClicked(object sender, EventArgs e)
        {
            OverlayMenu.IsVisible = false;
        }

        private void OnNavButtonClicked(object sender, EventArgs e)
        {
            DisplayAlert("Navigation", $"You clicked: {(sender as Button)?.Text}", "OK");
            OverlayMenu.IsVisible = false;
        }
    }
}