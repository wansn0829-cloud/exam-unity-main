using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/*
录屏路径：`Assets/Q2/CandyCrush.MP4`

请仔细观察根目录中提供的知名消除游戏 Candy Crush 录屏中，选关界面对话框 Play 按钮的动画效果，请复刻这一效果，使用代码实现或者 Animation 均可，动画包括：
1. 按钮出现
2. 按钮按下
3. 按钮弹起
*/

public class Q2 : MonoBehaviour
{
    [SerializeField]
    private Button button = null;
    Animator animator;
    RectTransform btnTrans;
    float zoomOutVal = 0.7f;
    float rectTransWidth,rectTransHeight;
    float speedAnimNormal = 1;
    float speedAnimSlow = 0.3f;
    float zoomAnimWaitTIme = 1.2f;
    private void Start()
    {
        animator = button.GetComponent<Animator>();
        btnTrans = button.GetComponent<RectTransform>();
        rectTransWidth = btnTrans.rect.width;
        rectTransHeight = btnTrans.rect.height;
      
    }

    public void OnShowBtnClick()
    {
        button.interactable = true;
        animator.speed = speedAnimNormal; 
        animator.Play("Show");
        //防止点OnTouchDownBtn后再点ShowBtn的动画错误
        animator.SetBool("zoom", false);
    }

    public void OnTouchDownBtnClick()
    {
        // TODO: 请在此处开始作答
        button.interactable = false;
        animator.SetBool("zoom", true);
        StartCoroutine(WaitAndExecute(zoomAnimWaitTIme));
    }

    public void OnTouchUpBtnClick()
    {
        // TODO: 请在此处开始作答
        button.interactable = true;
        animator.SetBool("zoom", false);
        animator.speed = speedAnimNormal;
    }

    IEnumerator WaitAndExecute(float delay)
    {
        yield return new WaitForSeconds(delay);
        animator.speed = speedAnimSlow;
  
    }
}
