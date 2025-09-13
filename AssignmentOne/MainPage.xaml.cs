using System;
using AssignmentOne.Pages;
using Microsoft.Maui.Controls;

namespace AssignmentOne
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void StartButton_Clicked(object sender, EventArgs e)
        {
            Navigation.PushModalAsync(new QuizPage());
        }
    }
}
