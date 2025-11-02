public interface IPlacementRule
{
    bool CanPlace(CubeView draggedCube, CubeView targetCube);
}