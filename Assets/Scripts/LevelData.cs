using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Levels/Level Data")]
public class LevelData : ScriptableObject
{
    public int rows = 5;
    public int cols = 5;
    public List<DotPairData> dotPairs;
}
