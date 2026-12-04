using System;

namespace WorkoutLab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Exercise exercise = new Exercise("Bench press", 10, 80);
            Console.WriteLine(exercise.Name);
            Console.WriteLine($"Set 1: {exercise.Repetitions} reps x {exercise.WeightKg} kg = {exercise.CalculateSetVolume()} kg");

            exercise.IncreaseWeight(5);
            Console.WriteLine($"Set 2: {exercise.Repetitions} reps x {exercise.WeightKg} kg = {exercise.CalculateSetVolume()} kg");
        }
    }
}
