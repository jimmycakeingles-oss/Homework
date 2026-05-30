using S02_Homework;

Console.WriteLine("--- Email ---");
var emails = new[]
{
    "usuario@empresa.com",
    "",
    "sin-arroba.com",
    new string('a', 255) + "@b.com"
};
foreach (var input in emails)
{
    var r = Email.Create(input);
    Console.WriteLine(r.IsSuccess? $"{r.Value}" : $"{r.Error}");
}
Console.WriteLine("--- Username ---");
var usernames = new[] {"jaime_dev","","ab","jaime!"};
foreach (var input in usernames)
{
    var r = Username.Create(input);
    Console.WriteLine(r.IsSuccess? $"{r.Value}" : $"{r.Error}");
}

public sealed class Result<T>
{
    public bool IsSuccess { get; }
    public T? Value { get; }
    public string Error { get; }

    private Result(bool ok, T? value, string error) =>
        (IsSuccess, Value, Error) = (ok, value, error);

    public static Result<T> OK(T value) => new(true, value, string.Empty);
    public static Result<T> Fail(string msg) => new(false, default, msg);
}
