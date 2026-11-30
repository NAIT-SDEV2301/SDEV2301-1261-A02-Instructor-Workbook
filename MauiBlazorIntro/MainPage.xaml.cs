namespace MauiBlazorIntro
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnNativeActionClicked(
            object sender,
            EventArgs e)
        {
            bool answer = await DisplayAlertAsync(
                "Native Confirmation",
                //"This dialog is coming from the MAUI layer.",
                "Send this result to the Blazor UI?",
                "Yes",
                "No");

            //System.Diagnostics.Debug.WriteLine(
            //    $"Native result: {answer}");
            ConfirmationBridge.Publish(answer);
        }
    }
}
