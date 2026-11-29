using System;
using System.Globalization;
using System.Linq;

namespace Bannerlord.Affinities.Registry;

/// <summary>
/// Writes and reads one saved line: fields joined with '|', numbers in the invariant culture, and
/// an empty field for null. Ids and names never contain '|'.
/// </summary>
public sealed class SaveLine
{
    private const char Delimiter = '|';

    public string Write(params object?[] fields) =>
        string.Join(Delimiter.ToString(), fields.Select(Format));

    public string[] Read(string line) => line.Split(Delimiter);

    public string? Text(string field) => field.Length == 0 ? null : field;

    public float? Number(string field) =>
        float.TryParse(field, NumberStyles.Float, CultureInfo.InvariantCulture, out float number) ? number : null;

    public int Whole(string field) =>
        int.TryParse(field, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number) ? number : 0;

    public bool Flag(string field) => field == "1";

    public TEnum? Enum<TEnum>(string field) where TEnum : struct =>
        System.Enum.TryParse(field, out TEnum value) && System.Enum.IsDefined(typeof(TEnum), value) ? value : null;

    private static string Format(object? field) =>
        field is null ? "" :
        field is bool flag ? (flag ? "1" : "0") :
        field is float number ? number.ToString("R", CultureInfo.InvariantCulture) :
        field is IFormattable formattable ? formattable.ToString(null, CultureInfo.InvariantCulture) :
        field.ToString() ?? "";
}
