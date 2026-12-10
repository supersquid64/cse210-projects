
class Word
{
    private string _text;
    private bool _isHidden;

    public Word(string word)
    {
        _text = word;
    }
    public void Hide()
    {
        _text = new string('_', _text.Length);
    }
    public string GetDisplayString()
    {
        return _text;
    }
    public void SetHidden()
    {
        Hide();
        _isHidden = true;
    }
    public bool IsHidden()
    {
        return _isHidden;
    }
}