public class SameColorPlacementRule : IPlacementRule
{
    public bool CanPlace(CubeView draggedCube, CubeView targetCube)
    {
        return draggedCube.spriteIndex == targetCube.spriteIndex;
    }
}