public class PersonService
{
    private readonly IPersonTask _personTask;
    private readonly IWeekendTask _weekendTask;

    // Constructor injection - DI will provide dependencies
    public PersonService(IPersonTask personTask, IWeekendTask weekendTask)
    {
        _personTask = personTask ?? throw new ArgumentNullException(nameof(personTask));
        _weekendTask = weekendTask ?? throw new ArgumentNullException(nameof(weekendTask));
    }

    public void SayHello()
    {
        _personTask.SayHello();
    }

    public void SayMyName(Person person)
    {
        _personTask.SayMyName(person);
    }

    public void Sleep()
    {
        _weekendTask.Sleep();
    }
}
