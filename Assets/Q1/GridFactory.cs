using UnityEngine;
using UnityEngine.UI;

public struct Grid
{
    public Color m_color;
    public Image item;
}

public struct GridInfo
{
    public int width;
    public int height;
    public GameObject item;
    public float cellSize;
    public Vector3 startPos;
    public Transform parentRoot;
}

public class GridFactory: IGridFactory
{
    #region 变量
    Grid[] gridArray;
    int factor;
    IColorPlanner IColorPlanner;
    #endregion

    /// <summary>
   /// 初始化
   /// </summary>
   /// <param name="info"></param>
   /// <param name="colorArray"></param>
    public void Init(GridInfo info,Color[] colorArray)
    {
        gridArray = new Grid[info.width * info.height];
        factor = info.width;   

        for (int i = 0; i < info.width; i++)
        {
            for (int j = 0; j < info.height; j++)
            {  
                //��������
                GameObject obj = GameObject.Instantiate(info.item);
                Vector3 pos = new Vector3(info.startPos.x + i * info.cellSize, info.startPos.y - j * info.cellSize);
                obj.transform.parent = info.parentRoot;
                obj.transform.localPosition= pos;
                Grid grid = new Grid();
                grid.item = obj.GetComponent<Image>();
                grid.m_color = Color.white;
                gridArray[i + j * factor] = grid;
            }
        }
        IColorPlanner = new ColorPlanner();
        IColorPlanner.Init(colorArray);


    }

    /// <summary>
    /// 生成格子颜色入口
    /// </summary>
    /// <param name="item"></param>
    /// <param name="xFactor"></param>
    /// <param name="yFactor"></param>
    /// <param name="zFactor"></param>
    public void GenerateGridColor(GameObject item,float xFactor,float yFactor,float zFactor)
    {
        IColorPlanner.ColorCalculate(gridArray, factor, xFactor, yFactor, zFactor);
    }

}
