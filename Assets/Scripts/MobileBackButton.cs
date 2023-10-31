using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 모바일 뒤로가기 버튼 함수
/// </summary>
public class MobileBackButton : Singleton<MobileBackButton>
{
    int ClickCount = 0;

    public void QuitApplication()
    {
        ClickCount++;
        if (!IsInvoking("DoubleClick"))
        {
            Invoke("DoubleClick", 1.0f);
        }
        else if(ClickCount == 2)
        {
            CancelInvoke("DoubleClick");
            Application.Quit();
        }
    }
    
    void DoubleClick()
    {
        ClickCount = 0;
    }
}
