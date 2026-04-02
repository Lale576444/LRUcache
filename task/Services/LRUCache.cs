using System.Collections.Generic;

public class LRUCache
{
    private readonly int _capacity;
    private Dictionary<int, LinkedListNode<(int key, int value)>> _cache;
    private LinkedList<(int key, int value)> _list;

    public LRUCache(int capacity)
    {
        _capacity = capacity;
        _cache = new Dictionary<int, LinkedListNode<(int key, int value)>>();
        _list = new LinkedList<(int key, int value)>();
    }

    public int Get(int key)
    {
        if (!_cache.ContainsKey(key))
            return -1;

        var node = _cache[key];
        _list.Remove(node);
        _list.AddFirst(node); // most recently used
        return node.Value.value;
    }

    public void Put(int key, int value)
    {
        if (_cache.ContainsKey(key))
        {
            var node = _cache[key];
            node.Value = (key: key, value: value);
            _list.Remove(node);
            _list.AddFirst(node);
        }
        else
        {
            if (_cache.Count == _capacity)
            {
                var last = _list.Last;
                _cache.Remove(last.Value.key);
                _list.RemoveLast();
            }

            var newNode = new LinkedListNode<(int key, int value)>((key: key, value: value));
            _list.AddFirst(newNode);
            _cache[key] = newNode;
        }
    }
}