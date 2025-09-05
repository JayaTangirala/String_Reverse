namespace StringReverse
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Enter the input expression");
            String inputString =Console.ReadLine();
            CharacterStack s = new CharacterStack(inputString.Length);
            foreach (char c in inputString)            
                s.push(c);
            String revString="";
            while (!s.isEmpty())
                revString += s.pop();
            Console.WriteLine("The reverse of the input string is " + revString);
        }
    }
}