using WorldInventory.Model;

namespace WorldInventory.Storage;

/// <summary>
/// Журнал заданий: односвязный список. Предметы здесь — награды,
/// привязанные к заданию.
///
/// Узел публичный: иначе клиент не смог бы его обойти. На этапе 1
/// проверьте, можно ли его спрятать, когда появится итератор.
/// </summary>
public sealed class QuestLog
{
    public sealed class Node
    {
        public Node(string quest, Item reward)
        {
            Quest = quest;
            Reward = reward;
        }

        public string Quest { get; }
        public Item Reward { get; }
        public Node? Next { get; internal set; }
    }

    public Node? Head { get; private set; }
    private Node? _tail;

    public int Version { get; private set; }

    public void Append(string quest, Item reward)
    {
        var node = new Node(quest, reward);
        if (Head is null) Head = _tail = node;
        else
        {
            _tail!.Next = node;
            _tail = node;
        }
        Version++;
    }

    public void RemoveFirst()
    {
        if (Head is null) return;
        Head = Head.Next;
        if (Head is null) _tail = null;
        Version++;
    }
}
