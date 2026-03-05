namespace Strings_Myers_Joseph
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Input a character... Pwetty Pwease >.<"); //Asks for a character very politely and stores
            Char myChar = Console.ReadKey().KeyChar;

            bool isLetter = Char.IsLetter(myChar); // Checks if chraceter entered is apart of the alphabet

            Console.WriteLine($"\n {myChar} {isLetter}."); //Tells if charater is a part of the alphabet

            Console.WriteLine("Now input a few words this instant!!!!!!!!"); // Asks for words and stores as sentence
            string sentence = Console.ReadLine();

            Console.WriteLine("Now search for a word in that sentence palio."); // asks to search for word and stores word as word
            string word = Console.ReadLine();

            bool isIn = sentence.Contains(word); // Checks if word is present

            Console.WriteLine($"{word} exists in {sentence}, {isIn}!"); // Tells user if word is present


        }
    }
}
