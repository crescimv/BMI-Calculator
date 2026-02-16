using System;

namespace Module4
{
    public partial class HealthRecommendationsPage : ContentPage
    {
        private string category;
        private string gender;
        private string recommendation;

        public HealthRecommendationsPage(string category, string gender, string recommendation)
        {
            InitializeComponent();

            categoryLabel.Text = category;
            genderLabel.Text = gender;
            recommendationLabel.Text = recommendation;
        }

        private async void GoToResults(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void GoToMain(object sender, EventArgs e)
        {
            await Navigation.PopToRootAsync();
        }
    }
}