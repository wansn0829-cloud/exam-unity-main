using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IGridFactory
{
    void Init(GridInfo info, Color[] colorArray);
    void GenerateGridColor(GameObject item, float xFactor, float yFactor, float zFactor);


}
