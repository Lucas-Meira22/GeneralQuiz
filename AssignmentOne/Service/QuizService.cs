using AssignmentOne.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AssignmentOne.Service
{
    internal class QuizService
    {
        public async Task<List<QuizQuestion>> LoadQuizAsync()
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync("quiz.json");
            using var reader = new StreamReader(stream);
            var json = await reader.ReadToEndAsync();

            var questions = JsonSerializer.Deserialize<List<QuizQuestion>>(json);

            return questions ?? new List<QuizQuestion>();
        }
    }
}
