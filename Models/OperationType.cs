namespace Lab5.Models;

/// <summary>
/// Тип складской операции.
/// </summary>
public enum OperationType
{
    /// <summary>Поступление товара в магазин.</summary>
    Receipt,

    /// <summary>Продажа товара.</summary>
    Sale,
}

/// <summary>
/// Методы расширения для <see cref="OperationType"/>.
/// </summary>
public static class OperationTypeExtensions
{
    public const string ReceiptText = "Поступление";
    public const string SaleText = "Продажа";

    public static string ToDisplayString(this OperationType type)
    {
        return type switch
        {
            OperationType.Receipt => ReceiptText,
            OperationType.Sale => SaleText,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Неизвестный тип операции."),
        };
    }

    public static bool TryParse(string? text, out OperationType type)
    {
        string value = text?.Trim() ?? string.Empty;

        if (value.Equals(ReceiptText, StringComparison.OrdinalIgnoreCase))
        {
            type = OperationType.Receipt;
            return true;
        }

        if (value.Equals(SaleText, StringComparison.OrdinalIgnoreCase))
        {
            type = OperationType.Sale;
            return true;
        }

        type = default;
        return false;
    }
}
