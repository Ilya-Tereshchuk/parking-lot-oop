using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    public class WorkoutSession
    {
        public string? Title;
        public List<ExerciseEntry> Exercises = new();

        public void PrintSummary()
        {
            Console.WriteLine($"{Title} ({GymConfig.Unit}):");
            foreach (ExerciseEntry item in Exercises)
            {
                double adjusted = item.Weight * GymConfig.RestMultiplier;
                Console.WriteLine($"- {item.Name}: {adjusted:F1} {GymConfig.Unit}");
            }
        }
    }
}
