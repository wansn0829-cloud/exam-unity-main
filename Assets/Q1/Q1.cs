using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/**
界面上有三个输入框，分别对应 X,Y,Z 的值，请实现 {@link Q1.onGenerateBtnClick} 函数，生成一个 10 × 10 的可控随机矩阵，并显示到界面上，矩阵要求如下：
1. {@link COLORS} 中预定义了 5 种颜色
2. 每个点可选 5 种颜色中的 1 种
3. 按照从左到右，从上到下的顺序，依次为每个点生成颜色，(0, 0)为左上⻆点，(9, 9)为右下⻆点，(0, 9)为右上⻆点
4. 点(0, 0)随机在 5 种颜色中选取
5. 其他各点的颜色计算规则如下，设目标点坐标为(m, n）：
    a. (m, n - 1)所属颜色的概率为基准概率加 X%
    b. (m - 1, n)所属颜色的概率为基准概率加 Y%
    c. 如果(m, n - 1)和(m - 1, n)同色，则该颜色的概率为基准概率加 Z%
    d. 其他颜色平分剩下的概率
*/

public class Q1 : MonoBehaviour
{
    private static readonly Color[] COLORS = new Color[]
    {
        Color.red,
        Color.green,
        Color.blue,
        Color.yellow,
        new Color(1f, 0.5f, 0f) // Orange
    };

    // 每个格子的大小
    private const float GRID_ITEM_SIZE = 75f;
    [SerializeField]
    private InputField xInputField = null;
    [SerializeField]
    private InputField yInputField = null;
    [SerializeField]
    private InputField zInputField = null;
    [SerializeField]
    private Transform gridRootNode = null;
    [SerializeField]
    private GameObject gridItemPrefab = null;
    [SerializeField]
    private IGridFactory IGridFactory;
    [SerializeField]
    private int gridWidth;
    [SerializeField]
    private int gridHeight;
    [SerializeField]
    private GameObject startItem;
    [SerializeField]
    private Transform parent;
    [SerializeField]
    GridInfo gridInfo;
    private void Start()
    {
        IGridFactory = new GridFactory();
        //格子信息初始化
        gridInfo.width = gridWidth;
        gridInfo.height = gridHeight;
        gridInfo.item = gridItemPrefab;
        gridInfo.parentRoot = parent;
        RectTransform gridRectTrans = gridItemPrefab.GetComponent<RectTransform>();
        gridInfo.cellSize = gridRectTrans.sizeDelta.x * gridRectTrans.localScale.x;
        gridInfo.startPos = startItem.transform.localPosition;
        gridInfo.parentRoot = parent;
        //格子工厂初始化
        IGridFactory.Init(gridInfo, COLORS);
    }
    public void OnGenerateBtnClick()
    {  
        //输入框已做Decimal格式限制
        float xFacor = float.Parse(xInputField.text)* 0.01F;
        float yFacor = float.Parse(yInputField.text) * 0.01F;
        float zFacor = float.Parse(zInputField.text) * 0.01F;
        IGridFactory.GenerateGridColor(gridItemPrefab, xFacor,yFacor, zFacor);
    }
}
