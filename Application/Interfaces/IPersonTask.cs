public interface IPersonTask
{
    void Speak();
    void Walk();
    void SayHello() => Console.WriteLine("Hello world");
    void SayMyName(Person person) => Console.WriteLine($"My name is {person.FirstName} {person.LastName}");
}

public interface IWeekendTask : IPersonTask
{
    void Sleep();
}