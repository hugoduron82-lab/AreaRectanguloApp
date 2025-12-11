using AreaRectanguloApp.ViewModels;

namespace AreaRectanguloApp.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new MainViewModel();
        }
    }
}