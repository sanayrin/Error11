public class ErrorHandler
{
    private static ErrorHandler _instance;
    private List<string> _errorLog = new List<string>();
    private ErrorHandler() { }
    public static ErrorHandler Instance
    {
        get
        {
            if (_instance == null)
                _instance = new ErrorHandler();
            return _instance;
        }
    }
    public void HandleException(Exception ex)
    {
        string log = $"[{DateTime.Now}] Ошибка: {ex.Message}";
        _errorLog.Add(log);
        Notify(log);
    }

    public void RegisterError(string errorMessage)
    {
        string log = $"[{DateTime.Now}] Ошибка: {errorMessage}";
        _errorLog.Add(log);
        Notify(log);
    }

    private void Notify(string message)
    {
        Console.WriteLine($"Уведомление: {message}");
    }
}

class Program
{
   
    static void Main()
    {
        ErrorHandler.Instance.RegisterError("тест");
        Console.ReadKey();
    }
}
