using AppsMobiles2._ViewModels;


namespace AppsMobiles2._Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            BindingContext = new ProfileViewModel();
        }
    }
}
