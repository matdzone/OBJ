
public class WallTypeFactory
{
    private readonly Dictionary<string, WallType> _types = new();

    public WallType GetWallType(string name, bool isWalkable)
    {
        if (!_types.TryGetValue(name, out WallType? wallType))
        {
            string textureUrl = "/textures/bricks.png";

            ITexture texture = TextureLibrary.Default.Get("bricks.png");

            wallType = new WallType(
                name, isWalkable, textureUrl, texture
            );

            _types.Add(name, wallType);
        }

        return wallType;
    }
}
