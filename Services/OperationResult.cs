namespace Lab5.Services;

/// <summary>
/// Результат операции изменения базы данных.
/// </summary>
/// <param name="Success">Признак успеха.</param>
/// <param name="Message">Сообщение для пользователя.</param>
public readonly record struct OperationResult(bool Success, string Message)
{
    public static OperationResult Ok(string message) => new(true, message);

    public static OperationResult Fail(string message) => new(false, message);
}
