using System;

namespace Module4
{
    public partial class MainPage : ContentPage
    {
        private string selectedGender = "Male";
        public MainPage()
        {
            InitializeComponent();
        }
        private async void BMICalulation(object sender, EventArgs e)
        {
            double height = heightSlider.Value;
            double weight = weightSlider.Value;
            double bmi = (weight * 703) / (height * height);

            string category;
            string healthReccomendation;

            if (selectedGender == "Male")
            {
                if (bmi < 18.5) { category = "Underweight"; healthReccomendation = "Increase calorie intake with nutrient-rich foods (e.g., nuts, lean protein, whole grains). Incorporate strength training to build muscle mass. Consult a nutrionist if needed."; }
                else if (bmi < 25) { category = "Normal"; healthReccomendation = "Maintain a balanced diet with proteins, healthy fats, and fiber.Stay physically active with at least 150 minutes of exercise per week.Keep regular check - ups to monitor overall health."; }
                else if (bmi < 30) { category = "Overweight"; healthReccomendation = "Reduce processed foods and focus on portion control. Engage in regular aerobic exercises (e.g., jogging, swimming) and strength training. Drink plenty of water and track your progress."; }
                else { category = "Obese"; healthReccomendation = "Consult a doctor for personalized guidance. Start with low-impact exercises (e.g., walking, cycling). Follow a structured weight-loss meal plan and consider behavioral therapy for lifestyle changes. Avoid sugary drinks and maintain a consistent sleep schedule."; }
            }
            else
            {
                if (bmi < 18) { category = "Underweight"; healthReccomendation = "Increase calorie intake with nutrient-rich foods (e.g., nuts, lean protein, whole grains). Incorporate strength training to build muscle mass. Consult a nutrionist if needed."; }
                else if (bmi < 24) { category = "Normal"; healthReccomendation = "Maintain a balanced diet with proteins, healthy fats, and fiber.Stay physically active with at least 150 minutes of exercise per week.Keep regular check - ups to monitor overall health."; }
                else if (bmi < 29) { category = "Overweight"; healthReccomendation = "Reduce processed foods and focus on portion control. Engage in regular aerobic exercises (e.g., jogging, swimming) and strength training. Drink plenty of water and track your progress."; }
                else { category = "Obese"; healthReccomendation = "Consult a doctor for personalized guidance. Start with low-impact exercises (e.g., walking, cycling). Follow a structured weight-loss meal plan and consider behavioral therapy for lifestyle changes. Avoid sugary drinks and maintain a consistent sleep schedule."; }
            }
            await DisplayAlertAsync("BMI Results", $"Gender: {selectedGender}\nBMI: {bmi:F1}\nCategory: {category}\n\n{healthReccomendation}", "OK");


        }

        private void MaleTapped(object sender, EventArgs e)
        {
            selectedGender = "Male";
            maleImage.Opacity = 1.0;
            femaleImage.Opacity = 0.5;
        }
        private void FemaleTapped(object sender, EventArgs e)
        {
            selectedGender = "Female";
            maleImage.Opacity = 0.5;
            femaleImage.Opacity = 1.0;
        }
        private void HeightChanged(object sender, ValueChangedEventArgs e)
        {
            heightLabel.Text = $"{e.NewValue:F0} inches";
        }
        private void WeightChanged(object sender, ValueChangedEventArgs e)
        {
            weightLabel.Text = $"{e.NewValue:F0} lbs";
        }
    }
}
