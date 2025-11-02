using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Configs/GameConfig")]
public class GameConfig : ScriptableObject
{
    [Header("Bottom pool")]
    [Range(1, 50)]
    public int bottomCount = 20;

    [Header("Sprites for cubes (will be used sequentially)")]
    public List<Sprite> bottomSprites = new();

    [Header("Cube UI settings (px)")]
    public Vector2 cubeSize = new Vector2(100f, 100f);
}
