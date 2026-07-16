using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IColorPlanner 
{
    void Init(Color[] colorArray);
    void ColorCalculate(Grid[] gridArray, int factor, float xFactor, float yFactor, float zFactor);
}
