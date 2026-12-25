using System.IO;

namespace LudicrousSpeed.Core;

/// <summary>
///     Holds the numbers at the start of a made-up save file.
/// </summary>
public sealed class SaveHeader
{
    private readonly int floor;
    private readonly int version;

    /// <summary>
    ///     Reads the version, then the floor.
    /// </summary>
    public SaveHeader(BinaryReader reader)
    {
        version = reader.ReadInt32();
        floor = reader.ReadInt32();
    }

    /// <inheritdoc/>
    public override string ToString()
    {
        return $"version {version}, floor {floor}";
    }
}
