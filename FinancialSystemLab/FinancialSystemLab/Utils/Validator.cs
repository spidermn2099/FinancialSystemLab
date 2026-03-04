using System;

namespace FinancialSystemLab.Utils;

public static class Validator
{
    /// <summary>
    /// Проверяет, что строка не пустая и не состоит из пробелов.
    /// </summary>
    public static string ValidateNotEmpty(string? input, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new Exception($"{fieldName} не может быть пустым.");
        return input;
    }

    /// <summary>
    /// Проверяет, что строка является положительным целым числом.
    /// </summary>
    public static int ValidatePositiveInt(string? input, string fieldName)
    {
        if (!int.TryParse(input, out int value) || value <= 0)
            throw new Exception($"{fieldName} должно быть положительным целым числом.");
        return value;
    }

    /// <summary>
    /// Проверяет, что строка является положительным десятичным числом.
    /// </summary>
    public static decimal ValidatePositiveDecimal(string? input, string fieldName)
    {
        if (!decimal.TryParse(input, out decimal value) || value <= 0)
            throw new Exception($"{fieldName} должно быть положительным числом.");
        return value;
    }

    /// <summary>
    /// Проверяет, что введённый индекс находится в допустимом диапазоне.
    /// </summary>
    public static int ValidateIndex(string? input, int maxIndex, string fieldName = "Выбор")
    {
        if (!int.TryParse(input, out int index) || index < 1 || index > maxIndex)
            throw new Exception($"{fieldName} должен быть от 1 до {maxIndex}.");
        return index;
    }
}