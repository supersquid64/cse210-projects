
class Reference
{
    private string _book;
    private int _chapter;
    private int _startVerse;
    private int _endVerse;
    private bool _multipleVerses;

    public Reference(string book, int chapter, int start)
    {
        _book = book;
        _chapter = chapter;
        _startVerse = start;
        _multipleVerses = false;
    }
    public Reference(string book, int chapter, int start, int end)
    {
        _book = book;
        _chapter = chapter;
        _startVerse = start;
        _endVerse = end;
        _multipleVerses = true;
    }
    public string GetReferenceString()
    {
        if (_multipleVerses == true)
        {
            return($"{_book} {_chapter}:{_startVerse}-{_endVerse}");
        }
        else
        {
            return($"{_book} {_chapter}:{_startVerse}");
        }
    }
}