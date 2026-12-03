
using System.Text.Json.Serialization;

public class WallType
{
    public string Name { get; }
    public bool IsWalkable { get; }
    public string TextureUrl { get; }

    [JsonIgnore]
    public byte[] TextureData { get; }

    public WallType(string name, bool isWalkable, 
                    string textureUrl, byte[] textureData)
    {
        Name = name;
        IsWalkable = isWalkable;
        TextureUrl = textureUrl;
        TextureData = textureData;
    }
}
