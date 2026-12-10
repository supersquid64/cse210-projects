
class Scripture
{
    private string _scripture;
    private List<Word> _word = new List<Word>();
    private Random _random = new Random();

    public Scripture(string scripture)
    {
        _scripture = scripture;
        string[] splitWords = _scripture.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string word in splitWords)
        {
            _word.Add(new Word(word));
        }
    }
    public void DisplayScripture()
    {
        foreach (Word word in _word)
        {
            Console.Write(word.GetDisplayString() + " ");
        }
    }
    public void Memorize(int amountToHide)
    {
        int visibleWords = 0;

        foreach (Word word in _word)
        {
            if (!word.IsHidden())
            {
                visibleWords++;
            }
        }
        if (visibleWords == 0)
        {
            Environment.Exit(0);
        }
        amountToHide = Math.Min(amountToHide, visibleWords);
        int Hidden = 0;
        while (Hidden < amountToHide)
        {
            int index = _random.Next(_word.Count);
            for(int i = 0; i < _word.Count; i++)
            {
                int currentIndex = (index + i) % _word.Count;
                if (!_word[currentIndex].IsHidden())
                {
                    _word[currentIndex].SetHidden();
                    Hidden++;
                    break;
                }
            }
        }
    }
}