namespace Student_Grade_Manager
{
    enum Grade
    {
        A,
        B, 
        C, 
        D, 
        F
    }
    internal class Program
    {
        static Grade GetGrade(int score)
        {
            if (score >= 90)
            {
                return Grade.A;
            }
            if (score >= 80)
            {
                return Grade.B;
            }
            if (score >= 70)
            {
                return Grade.C;
            }
            if (score >= 60)
            {
                return Grade.D;
            }
            return Grade.F;
        }

        static double CalculateAverage(int[] scores)
        {
            int sum = 0;
            foreach (int score in scores)
            {
                sum += score;
            }
            return (double)sum / scores.Length;
        }

        static  void GetMinMax(int[] scores, out int min, out int max)
        {
            min = scores[0];
            max = scores[0];
            foreach (int score in scores)
            {
                if (score < min) min = score;
                if (score > max) max = score;
            }

        }

        static void Main(string[] args)
        {
            int[] scores = new int[5];

            for (int i = 0; i < scores.Length; i++)
            {
                Console.Write("Enter score for student " + (i + 1) + ": ");
                scores[i] = int.Parse(Console.ReadLine()!);
            }
            for (int i = 0; i < scores.Length; i++)
            {
                Grade grade = GetGrade(scores[i]);
                Console.WriteLine("Student " + (i + 1) + ": Score = " + scores[i] + ", Grade = " + grade);
            }

            double average = CalculateAverage(scores);
            GetMinMax(scores, out int min, out int max);

            Console.WriteLine("\nClass Average: " + average.ToString("F2"));
            Console.WriteLine("Minimum Score: " + min);
            Console.WriteLine("Maximum Score: " + max);
        }
    }
}
