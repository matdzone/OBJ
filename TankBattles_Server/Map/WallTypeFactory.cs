
public class WallTypeFactory
{
    private readonly Dictionary<string, WallType> _types = new();

    public WallType GetWallType(string name, bool isWalkable)
    {
        if (!_types.TryGetValue(name, out WallType? wallType))
        {
            string textureUrl = "/texture/bricks.png";

            byte[] textureData = File.ReadAllBytes(
                Path.Combine("wwwroot", "texture", "bricks.png")
            );

            wallType = new WallType(
                name, isWalkable, textureUrl, textureData
            );

            _types.Add(name, wallType);
        }

        return wallType;
    }
}
