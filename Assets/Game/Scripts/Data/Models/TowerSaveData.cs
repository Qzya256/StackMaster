using System;
using System.Collections.Generic;

[Serializable]
public class TowerSaveData
{
    public List<CubeData> cubes = new();

    [Serializable]
    public class CubeData
    {
        public int spriteIndex;
        public float posX;
        public float posY;
    }
}