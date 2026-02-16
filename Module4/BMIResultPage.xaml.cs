using System;

namespace Module4;

public partial class BMIResultPage : ContentPage
{
	private double bmi;
	private string category;
	private string gender;
	private string recommendation;
	public BMIResultPage(double bmi, string category, string gender, string recommendation)
	{
		InitializeComponent();

		this.bmi = bmi;
		this.category = category;
		this.gender = gender;
		this.recommendation = recommendation;

		bmiLabel.Text = bmi.ToString("F1");
		categoryLabel.Text = category;
		genderLabel.Text = gender;
	}

	private async void GoToRecommendations(object sender, EventArgs e)
	{
		await Navigation.PushAsync(new HealthRecommendationsPage(category, gender, recommendation));
	}

	private async void GoToMain(object sender, EventArgs e)
	{
		await Navigation.PopToRootAsync();
	}
}