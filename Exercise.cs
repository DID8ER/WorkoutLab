namespace WorkoutLab
{
    public class Exercise
    {
        public string Name { get; }
        public int Repetitions { get; }
        public double WeightKg { get; private set; }

        public Exercise(string name, int repetitions, double weightKg)
        {
            Name = name;
            Repetitions = repetitions;
            WeightKg = weightKg;
        }

        public void IncreaseWeight(double extraKg)
        {
            if (extraKg > 0)
            {
                WeightKg += extraKg;
            }
        }

        public double CalculateSetVolume()
        {
            return WeightKg * Repetitions;
        }
    }
}
