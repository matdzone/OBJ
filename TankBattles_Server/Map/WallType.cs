
using System.Text.Json.Serialization;

public class WallType
{
    public string Name { get; }
    public bool IsWalkable { get; }
    public string TextureUrl { get; }

    [JsonIgnore]
    public ITexture Texture { get; }

    public WallType(string name, bool isWalkable, 
                    string textureUrl, ITexture texture)
    {
        Name = name;
        IsWalkable = isWalkable;
        TextureUrl = textureUrl;
        Texture = texture;
    }
}
