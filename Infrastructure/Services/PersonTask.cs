public class PersonTask : IPersonTask, IWeekendTask
{
    public PersonTask()
    {
    }

    public void Sleep()
    {
        Console.WriteLine("Zzzzzzzzzzzzzzz");
    }

    public void Speak()
    {
        throw new NotImplementedException();
    }

    public void Walk()
    {
        throw new NotImplementedException();
    }
}