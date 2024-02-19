using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Robot.GUI;
using System.IO;
using Robot.Singleton;

public class Money : MonoBehaviour
{
    public int c_money { get; set; }
    private int max_money = 99999;

    Money money;

    void Awake()
    {
        money = new Money();
        //money.c_money = 50000;
        PlayerPrefs.SetInt("money", money.c_money);
        if (PlayerPrefs.HasKey("money"))
        {
            money.c_money = PlayerPrefs.GetInt("money");
        }
        else
        {
            money.c_money = 0;
            PlayerPrefs.SetInt("money", money.c_money);
        }
        PlayerPrefs.Save();
    }

    internal void init()
    {
        if (money.c_money <= 0) money.c_money = 0;
        if (money.c_money > 99999) money.c_money = max_money;

        int cnt = SetDigit(money.c_money);

        if (cnt >= 4) GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/Money/Comma"], true);

        for (int i = 0; i < cnt; i++)
        {
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/Money"].transform.GetChild(i + 1).gameObject, true);
        }

        int temp = 0;
        GUIAgent.Instance.setSprite("UI", "Money/M_Number_StepTenThousands", ResourcesManager.Instance.sprites[(money.c_money / 10000).ToString()]);        
        temp = money.c_money % 10000;
        GUIAgent.Instance.setSprite("UI", "Money/M_Number_StepThousansds", ResourcesManager.Instance.sprites[(temp / 1000).ToString()]);        
        temp = money.c_money % 1000;        
        GUIAgent.Instance.setSprite("UI", "Money/M_Number_StepHunreds", ResourcesManager.Instance.sprites[(temp / 100).ToString()]);        
        temp = money.c_money % 100;        
        GUIAgent.Instance.setSprite("UI", "Money/M_Number_StepTens", ResourcesManager.Instance.sprites[(temp / 10).ToString()]);        
        temp = money.c_money % 10;        
        GUIAgent.Instance.setSprite("UI", "Money/M_Number_StepUnits", ResourcesManager.Instance.sprites[(temp % 10).ToString()]);

        PlayerPrefs.SetInt("money", money.c_money);
        PlayerPrefs.Save();

        //Debug.Log("만" + money.c_money / 10000 + "천" + (money.c_money % 10000) / 1000 + "백" + (money.c_money % 1000) / 100 + "십" + (money.c_money % 100) / 10 + "일" + (money.c_money % 10) % 10);
    }

    public int SetDigit(int money)
    {
        if(money < 0) return 0;

        GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/Money/M_Number_StepTenThousands"], false);
        GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/Money/M_Number_StepThousansds"], false);
        GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/Money/M_Number_StepHunreds"], false);
        GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/Money/M_Number_StepTens"], false);
        GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/Money/M_Number_StepUnits"], false);
        GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/Money/Comma"], false);

        int cnt = 0;
        while (money > 0)
        {
            money = money / 10;
            cnt++;
        }
        cnt = cnt > 0 ? cnt : 1;
        //Debug.Log("개수"+ cnt);

        return cnt;
    }

    internal bool PurchaseCharacter(int money)
    {
        if (this.money.c_money - money < 0)
            return false;

        this.money.c_money -= money;

        return true;
    }

    internal void AddMoney(int money)
    {
        this.money.c_money += money;
    }
}
