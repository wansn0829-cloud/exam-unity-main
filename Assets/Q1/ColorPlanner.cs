using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ColorPlanner:IColorPlanner
{
    #region 变量
    //概率字典
    Dictionary<Color, float> colorChanceDic = new Dictionary<Color, float>();
    //概率数组
    float[] colorChanceArray;
    //颜色数组
    Color[] ColorArray;
    int colorCount = 0;
    int gridFactor;
    #endregion
    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="colorArray"></param>
    public void Init(Color[] colorArray)
    {
        colorChanceDic = new Dictionary<Color, float>();
        colorChanceArray = new float[colorArray.Length];
        for (int i = 0; i < colorArray.Length; i++)
        {
            colorChanceDic[colorArray[i]] =  (float)1/ colorArray.Length;

        }
        ColorArray = colorArray;
        colorCount = colorArray.Length;
    }

    /// <summary>
    /// 重置概率
    /// </summary>
    void ResetChance()
    {
        for (int i = 0; i < ColorArray.Length; i++)
        {

            colorChanceDic[ColorArray[i]] = (float)1 / ColorArray.Length;
        }

    }

    /// <summary>
    /// 颜色计算主方法
    /// </summary>
    /// <param name="gridArray"></param>
    /// <param name="factor"></param>
    /// <param name="xFactor"></param>
    /// <param name="yFactor"></param>
    /// <param name="zFactor"></param>
    /// <returns></returns>
    public void ColorCalculate(Grid[] gridArray, int factor, float xFactor, float yFactor, float zFactor)
    {
        gridFactor = factor;

        for (int i = 0; i < gridArray.Length; i++)
        {
            ResetChance();
            int n = i % factor;
            int m = i / factor;
            //(m-1, n )
            int topIndex = n + factor * (m - 1);
            //(m , n-1)
            int leftIndex = (n - 1) + factor * m;
            //上格子是否存在
            bool topValid = JudgeGridVaild(gridArray, n, m - 1);
            //左格子是否存在
            bool leftValid = JudgeGridVaild(gridArray, n - 1, m);
            //上格子和左格子是否同色
            bool sameColor = topValid && leftValid && JudgeColorSame(gridArray, topIndex, leftIndex);
            // 计算特别颜色概率
            if (topValid)  colorChanceDic[gridArray[topIndex].m_color] += yFactor;   
            if (leftValid) colorChanceDic[gridArray[leftIndex].m_color] += xFactor;  
            if (topValid && leftValid && sameColor)
            {
                // 先恢复基准概率，再加zFactor
                colorChanceDic[gridArray[topIndex].m_color] = colorChanceDic[gridArray[topIndex].m_color] - yFactor - xFactor + zFactor;
            }

            // 其余色平分剩余概率
            if (topValid && leftValid && sameColor)
            {
                AverageOtherColors(gridArray[topIndex].m_color);
            }
            else if (topValid && leftValid)
            {
                AverageOtherColors(gridArray[topIndex].m_color, gridArray[leftIndex].m_color);   
            }
            else if (topValid)
            {
                AverageOtherColors(gridArray[topIndex].m_color);
            }
            else if (leftValid)
            {
                AverageOtherColors(gridArray[leftIndex].m_color);
            }
            // 拷贝权重并归一化.防止XYZ填太大时总概率合超过1。
            float weightSum = 0f;
            for (int id = 0; id < ColorArray.Length; id++)
            {
                float w = Math.Max(colorChanceDic[ColorArray[id]], 0f);
                colorChanceArray[id] = w;
                weightSum += w;
            }
            if (weightSum > 0f)
            {
                for (int id = 0; id < ColorArray.Length; id++)
                {
                    colorChanceArray[id] /= weightSum;
                }
            }
            int colorID = PickIndex(colorChanceArray);
            gridArray[i].item.color = ColorArray[colorID];
            gridArray[i].m_color = ColorArray[colorID];
        }
 
    }

   /// <summary>
   /// 常规颜色做概率均分
   /// </summary>
   /// <param name="keepColors"></param>
    void AverageOtherColors(params Color[] keepColors)
    {
        float keepSum = 0f;
        foreach (Color c in keepColors) keepSum += colorChanceDic[c];
        float otherChance = (1f - keepSum) / (colorCount - keepColors.Length);
        for (int id = 0; id < ColorArray.Length; id++)
        {
            if (!keepColors.Contains(ColorArray[id])) colorChanceDic[ColorArray[id]] = otherChance;
        }
    }

    /// <summary>
    /// 判断某格子是否有效
    /// </summary>
    /// <param name="m_gridArray"></param>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns></returns>
    bool JudgeGridVaild(Grid[] m_gridArray, int x,int y)
    {
        return x >= 0 && x < gridFactor && y >= 0 && y < gridFactor;

    }

    /// <summary>
    /// 判断两个格子是否是同一颜色
    /// </summary>
    /// <param name="m_gridArray"></param>
    /// <param name="index1"></param>
    /// <param name="index2"></param>
    /// <returns></returns>
    bool JudgeColorSame(Grid[] m_gridArray, int index1, int index2)
    {
        return m_gridArray[index1].m_color == m_gridArray[index2].m_color;
    }

    /// <summary>
    /// 对不同权重分布的颜色随机
    /// </summary>
    /// <param name="ColorChanceArray"></param>
    /// <returns></returns>
    int PickIndex(float[] ColorChanceArray)
    {
        float r = UnityEngine.Random.value;
        float acc = 0f;
        for (int i = 0; i < ColorChanceArray.Length; i++)
        {
            acc += ColorChanceArray[i];
            if (r < acc) return i;
        }
        return ColorChanceArray.Length - 1;
    }
}

