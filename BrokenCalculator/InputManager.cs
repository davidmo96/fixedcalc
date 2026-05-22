namespace BrokenCalculator
{
    class InputManager
    {
        public int GetNumber(string text)
        {
            Console.Write(text);

            int number;
            try
            {
                number = Convert.ToInt32(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Please enter a valid whole number.");
                return 0;
            }
            
            return number;
        }
    }
}
