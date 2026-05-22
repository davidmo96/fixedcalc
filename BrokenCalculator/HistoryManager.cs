namespace BrokenCalculator
{
    class HistoryManager
    {
        private List<Calculation> Calculations { get; }

        public HistoryManager()
        {
            Calculations = new List<Calculation>();
        }

        public void AddCalculation(Calculation calculation)
        {

                Calculations.Add(calculation);
            
        }

        public void ShowHistory()
        {
            Console.WriteLine();
            Console.WriteLine("=== HISTORY ===");

            foreach (Calculation calculation in Calculations)
            {
                Console.WriteLine(
                    calculation.Number1 +
                    " " +
                    calculation.Operation +
                    " " +
                    calculation.Number2 +
                    " = " +
                    calculation.Result
                );
            }
        }

        public int GetHighestResult()
        {
            int highest = 0;

            foreach (Calculation calculation in Calculations)
            {
                if (calculation.Result > highest)
                {
                    highest = calculation.Result;
                }
            }

            return highest;
        }

        public double GetAverageResult()
        {
            int total = 0;

            foreach (Calculation calculation in Calculations)
            {
                total += calculation.Result;
            }

            if (Calculations.Count == 0)
            {
                return total;
            }

            return (double)total / Calculations.Count;
        }
    }
}
