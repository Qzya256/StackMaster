public class AnyCubePlacementRule : IPlacementRule
{
    public bool CanPlace(CubeView draggedCube, CubeView targetCube)
    {
        return true;
    }
}