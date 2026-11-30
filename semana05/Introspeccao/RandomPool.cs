using System;
using System.Collections.Generic;

// Sorteia itens sem repetir até que todos tenham sido usados; depois reinicia.
public class RandomPool
{
    private readonly List<string> _all;
    private readonly List<string> _remaining = new List<string>();
    private readonly Random _random = new Random();

    public RandomPool(IEnumerable<string> items)
    {
        _all = new List<string>(items);
    }

    public string Next()
    {
        if (_remaining.Count == 0)
            _remaining.AddRange(_all);

        int index = _random.Next(_remaining.Count);
        string item = _remaining[index];
        _remaining.RemoveAt(index);
        return item;
    }
}