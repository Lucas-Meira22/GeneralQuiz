using AssignmentOne.Models;
using AssignmentOne.Service;
using Microsoft.Maui.Controls;

namespace AssignmentOne.Pages;

public partial class QuizPage : ContentPage
{
    private List<QuizQuestion> _questions;
    private readonly QuizService _quizService;
    private int _currentIndex = 0;
    private int _score = 0;
    public QuizPage()
	{
        InitializeComponent();
        _quizService = new QuizService();
        LoadQuiz();
	}
    private async void LoadQuiz()
    {
        _questions = await _quizService.LoadQuizAsync();
        LoadQuestion();
    }

    private void LoadQuestion()
    {
        var q = _questions[_currentIndex];
        QuestionLabel.Text = q.QuestionText;
        OptionsList.ItemsSource = q.Options;
    }
    private void OptionClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var selectedIndex = _questions[_currentIndex].Options.IndexOf(button.Text);

        if (selectedIndex == _questions[_currentIndex].CorrectOptionIndex)
            _score++;
    }

    private void NextQuestion(object sender, EventArgs e)
    {
        int numbQuestions = _questions.Count;
        if (_currentIndex < numbQuestions - 1)
        {
            _currentIndex++;
            LoadQuestion();
        }
        else
        {
            DisplayAlert("Quiz Finished", $"Your score: {_score}/{_questions.Count}", "OK");

            //When the quiz is finished, show a button "Return to the menu"  and redirect to the MainPage

            //Redirecting to the Main
                //Navigation.PushModalAsync(new MainPage());
        }
    }
}