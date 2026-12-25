using System.IO;

namespace LudicrousSpeed.Core;

/// <summary>
///     Holds the numbers at the start of a made-up save file.
/// </summary>
public sealed class SaveHeader(BinaryReader reader)
{
    private readonly int floor = reader.ReadInt32();
    private readonly int version = reader.ReadInt32();

    /// <inheritdoc />
    public override string ToString()
    {
        return $"version {version}, floor {floor}";
    }
}
