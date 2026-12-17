namespace Lab6;

/// <summary>Обёртка, считающая мяуканья без изменения исходного объекта.</summary>
public class MeowCounter : IMeowable
{
    private readonly IMeowable _target;

    /// <summary>Создаёт счётчик.</summary>
    /// <param name="target">Объект, мяуканья которого считаются.</param>
    public MeowCounter(IMeowable target)
    {
        ArgumentNullException.ThrowIfNull(target);
        _target = target;
    }

    /// <summary>Количество вызовов мяуканья.</summary>
    public int Count { get; private set; }

    /// <summary>Передаёт вызов объекту и увеличивает счётчик.</summary>
    public void meow()
    {
        _target.meow();
        Count++;
    }
}
