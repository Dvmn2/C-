namespace Lab6;

/// <summary>Робот, умеющий мяукать.</summary>
public class Robot : IMeowable
{
    /// <summary>Издаёт электронное мяуканье.</summary>
    public void meow() => Console.WriteLine("Робот: бип-мяу!");
}
