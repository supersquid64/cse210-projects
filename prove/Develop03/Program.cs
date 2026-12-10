using System;

class Program
{
    static void Main(string[] args)
    {
        Reference reference;
        bool oneVerse = false;
        Console.WriteLine("What is the book of the scripture?");
        string book = Console.ReadLine();
        Console.WriteLine("What is the chapter of the scripture? (use a number not a words)");
        string chapterString = Console.ReadLine();
        int chapter = Convert.ToInt32(chapterString);
        Console.WriteLine("What is the starting verse of the scripture? (use a number not a words)");
        string startVerseString = Console.ReadLine();
        int startVerse = Convert.ToInt32(startVerseString);
        Console.WriteLine("What is the starting verse of the scripture? (use a number not a words, if there is only one verse just hit enter.)");
        string endVerseString = Console.ReadLine();
        int endVerse = 0;
        if(endVerseString != ""){
            endVerse = Convert.ToInt32(endVerseString);
        }
        else
        {
            oneVerse = true;
        }
        if(oneVerse == true)
        {
            reference = new Reference(book, chapter, startVerse);
        }
        else
        {
            reference = new Reference(book, chapter, startVerse, endVerse);
        }
        Console.WriteLine("How many words would you like to hide at a time");
        string strignToHide = Console.ReadLine();
        int amountToHide = Convert.ToInt32(strignToHide);

        Console.WriteLine("What is the text of the scripture? (press tab twice in place of a new line.)");
        string _scripture = Console.ReadLine();
        Scripture scripture = new Scripture(_scripture);

        Console.Clear();
        Console.WriteLine(reference.GetReferenceString());
        scripture.DisplayScripture();

        while (true)
        {
            Console.WriteLine("");
            Console.WriteLine($"(Press enter to hide {amountToHide} words. Type quit to close the program.)");
            string choise = Console.ReadLine();
            if(choise == ""){
                Console.Clear();
                scripture.Memorize(amountToHide);
                Console.WriteLine(reference.GetReferenceString());
                scripture.DisplayScripture();
            }else if(choise == "quit")
            {
                Environment.Exit(0);
            }
            else
            {
                Console.WriteLine("Invalid selection");
            }
        }
    }
}