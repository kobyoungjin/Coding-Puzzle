using UnityEngine;
using System.Collections;
using Robot.Singleton;
using Robot.GUI;


public class GameManager : MonoBehaviour
{
    AudioClip closeClip;
    AudioClip openClip;
    AudioSource transitionAudioSource;
    public static bool isTranslate = false;

    private void Awake()
    {
        Application.targetFrameRate = 60;
        Screen.SetResolution(1080, 1920, true);
    }

    void Start()
    {
        closeClip = Resources.Load<AudioClip>("Sounds/door_close_1");
        openClip = Resources.Load<AudioClip>("Sounds/door_open_1");
        transitionAudioSource = GameObject.Find("0_Transition").GetComponent<AudioSource>();

        var parts = GameObjectAgent.Instance.findChild("Object", "Parts");
        var selectedBot = GameObjectAgent.Instance.findChild("Object", "SelectedRobot");
        var activePart = parts.GetComponent<PartsManager>().ActiveParts;
        var table = GameObjectAgent.Instance.findChild("Object", "Table");
        var robot = GameObjectAgent.Instance.findChild("Object", "Robot");
        var characters = GameObjectAgent.Instance.findChild("Object", "Characters");

        GUIAgent.Instance.registerObject("UI", "Loading");
        GUIAgent.Instance.registerObject("UI", "Loading/Tutorial");
        GUIAgent.Instance.registerObject("UI", "Loading/Tutorial/Background");
        GUIAgent.Instance.registerObject("UI", "Loading/Tutorial/Skip");
        GUIAgent.Instance.registerObject("UI", "Loading/Tutorial/Guides");
        for (int i = 0; i < GUIAgent.Instance.GuiObjects["UI/Loading/Tutorial/Guides"].transform.childCount; i++)
            GUIAgent.Instance.registerObject("UI", string.Format("Loading/Tutorial/Guides/Guide ({0})", i + 1));
        GUIAgent.Instance.registerObject("UI", "Loading/Tutorial/Guides/Guide (4)/GameStart");

        GUIAgent.Instance.registerObject("UI", "1_Lobby");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Notice");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Notice/Cancel");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/GameStart");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Workbook_Download");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Customizing");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Workbook_Download/Top/Back_Btn");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Workbook_Download/Top/Hand (1)");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Workbook_Download/ScrollRect/Contents");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Workbook_Download/ScrollRect/Contents/DownloadBox");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Workbook_Download/ScrollRect/Contents/DownloadBox/Download_Btn");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Workbook_Download/ScrollRect/Contents/DownloadBox/Delete_Btn");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Setting");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Close");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Storage");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Mission");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/BlockDownload");
        // GUIAgent.Instance.registerObject("UI", "1_Lobby/Fader");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Download");


        GUIAgent.Instance.registerObject("UI", "1_Lobby/Tutorial/Steps");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Tutorial/Download");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Tutorial");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Tutorial/Hand");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Tutorial/GameStart");
        GUIAgent.Instance.registerObject("UI", "1_Lobby/Tutorial/Customizing");

        GUIAgent.Instance.registerObject("UI", "2_Customizing/Button");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Button/Left");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Button/Right");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Button/Complete");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Button/Purchase");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Scale/Center");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/Image/Parts");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/Image/Characters");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/Image/Gacha");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/Image/Color");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/Image/Scale");
        //GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/Image/Sticker");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/Image/A");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/Image/B");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/Image/C");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Parts");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Parts/Head");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Parts/Body");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Parts/Arm_Left");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Parts/Arm_Right");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Parts/Leg_Left");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Parts/Leg_Right");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Characters");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Gacha");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Color");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Color/A");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Color/B");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Color/C");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Scale");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Sticker");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Naming");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Complete");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Purchase");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Purchase/Image");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Purchase_UIBox");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/RandomGacha");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/RefuseBox");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Cancel");
        //GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Scale/Number");
        /* for (int i = 0; i < GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale/Number"].transform.childCount; ++i)
             GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Scale/Number/Number_" + (i + 1));*/
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Sticker/Panel");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/FrameVignetting");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Complete/Panel/Text/Name");
        //GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Scale/Center/Toggle");
        //GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Scale/Right");
        //GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Scale/Left");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Frame/ScrollPanel/Scale/Handle Slide Area/Handle");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Title/Prev");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/TextGuide/Text");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Button/Storage");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Naming/Complete");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Complete/Frame/Back");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Purchase_UIBox/Panel");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Purchase_UIBox/Box");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Purchase_UIBox/Box/Determine");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Purchase_UIBox/Box/Delete");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/RandomGacha/Panel");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/RandomGacha/Box");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/RandomGacha/Box/Check");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/RandomGacha/Result");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/RandomGacha/Result/ResultImage");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/RefuseBox/Delete");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Panel");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Tutorial");
        GUIAgent.Instance.registerObject("UI", "2_Customizing/Tutorial/Step 2");

        GUIAgent.Instance.registerObject("UI", "3_Ingame");
        // GUIAgent.Instance.registerObject("UI", "3_Ingame/PopUp");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Bottom/Base/ArMain");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Bottom/Base/Main");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Bottom/Base/G1");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Bottom/Base/G2");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Bottom/Base/Main_camera");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Bottom/Base/G1_camera");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Bottom/Base/G2_camera");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Bottom/Base/Disabled_camera");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Bottom/Base/Temp_position");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Bottom/Base/Button_Hints");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Top");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Top/Image/Stage");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Top/GameSpeed");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Top/GameSpeed/GameSpeedText");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Bottom");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Bottom/Panel");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Top/Option");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Bottom/Button/Play");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Pause");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Pause/Button/Cancel");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Pause/Button/Exit");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Pause/Button/Main");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Pause/Button/Sound");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Pause/Button/Warnning");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Pause/Button/Warnning/Yes");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Pause/Button/Warnning/No");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Clear");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Clear/Bottom/Panel/Text/Stage");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Clear/Bottom/Button/Next");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Clear/Bottom/Button/Back");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Clear/Bottom/Button/Exit");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Bottom/Title/Main");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Bottom/Title/G1");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Bottom/Title/G2");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Top/Image/Number_Stage");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Top/Image/Number_Zero");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Top/Image/Number_Step");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Top/Image/Number_StepTens");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Frame");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Frame/Scanning");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Frame/Scanning/ARMask/PictureButton");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Frame/Scanning/ARChips");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Frame/Scanning/Result");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Frame/Scanning/BackBT");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Frame/Scanning/Complete/RetryBT");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Frame/Scanning/Complete/NextBT");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Tutorial");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Tutorial/Step1");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Tutorial/Step1/Main_camera");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Tutorial/Step2");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/Panel");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/NextUpdateInfo");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/NextUpdateInfo/UpdatePanel");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/SoundSelect");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/RandomGacha");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/RandomGacha/Result");
        GUIAgent.Instance.registerObject("UI", "3_Ingame/RandomGacha/Result/ResultImage");

        GUIAgent.Instance.registerObject("UI", "4_Option");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/Window_Option");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/Bt_Cancel");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/Text_Title");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/Icon_Title");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/Line_Title");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/ScrollRect/Contents");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/ScrollRect/Contents/Parent");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/ScrollRect/Contents/Bt_Answer_Normal");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/ScrollRect/Contents/Bt_Answer_Challenge");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/ScrollRect/Contents/Bt_Progress");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/ScrollRect/Contents/Sound");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/ScrollRect/Contents/Bt_BGM");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/ScrollRect/Contents/Bt_SoundEffect");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/ScrollRect/Contents/Bt_Vibration");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/ScrollRect/Contents/About");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/ScrollRect/Contents/Bt_HomePage");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/ScrollRect/Contents/Bt_Account");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/ScrollRect/Contents/Bt_DeleteData");
        GUIAgent.Instance.registerObject("UI", "4_Option/Setting/ScrollRect/Contents/Bt_QuitGame");
        GUIAgent.Instance.registerObject("UI", "4_Option/Answer_Normal");
        GUIAgent.Instance.registerObject("UI", "4_Option/Answer_Normal/Bt_Cancel");
        GUIAgent.Instance.registerObject("UI", "4_Option/Answer_Challenge");
        GUIAgent.Instance.registerObject("UI", "4_Option/Answer_Challenge/Bt_Cancel");
        GUIAgent.Instance.registerObject("UI", "4_Option/Progress");
        GUIAgent.Instance.registerObject("UI", "4_Option/Progress/Bt_Cancel");


        GUIAgent.Instance.registerObject("UI", "6_Storage/FrameSub/Back");
        GUIAgent.Instance.registerObject("UI", "6_Storage/bt");
        GUIAgent.Instance.registerObject("UI", "6_Storage/FrameSub/Customizing");
        GUIAgent.Instance.registerObject("UI", "6_Storage/FrameSub/Choice");
        for (int i = 0; i < Constants.imageNames.Length; i++)
            GUIAgent.Instance.registerObject("UI", "3_Ingame/Bottom/Button/Layout/" + Constants.imageNames[i]);
        GUIAgent.Instance.registerObject("UI", "6_Storage");
        GUIAgent.Instance.registerObject("UI", "6_Storage/Title/Prev");
        GUIAgent.Instance.registerObject("UI", "6_Storage/Title/Locked_right");
        GUIAgent.Instance.registerObject("UI", "6_Storage/Title/Locked_left");
        GUIAgent.Instance.registerObject("UI", "6_Storage/Frame/ScrollPanel/Bot");
        GUIAgent.Instance.registerObject("UI", "6_Storage/Panel/Name");
        GUIAgent.Instance.registerObject("UI", "6_Storage/DeletePanel");
        GUIAgent.Instance.registerObject("UI", "6_Storage/DeletePanel/Check");
        GUIAgent.Instance.registerObject("UI", "6_Storage/DeletePanel/Cancel");


        GUIAgent.Instance.registerObject("UI", "7_GameStart");
        GUIAgent.Instance.registerObject("UI", "7_GameStart/Space/Back");
        GUIAgent.Instance.registerObject("UI", "7_GameStart/Space/Guide");
        GUIAgent.Instance.registerObject("UI", "7_GameStart/Space/PlanetGuide");
        GUIAgent.Instance.registerObject("UI", "7_GameStart/Space/PlanetGuide/Button");
        GUIAgent.Instance.registerObject("UI", "7_GameStart/Space/SelectedMarks");
        GUIAgent.Instance.registerObject("UI", "7_GameStart/Space/Planets");
        foreach (Transform planet in GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/Planets"].transform)
            GUIAgent.Instance.registerObject("UI", "7_GameStart/Space/Planets/" + planet.name);

        GUIAgent.Instance.registerObject("UI", "7_GameStart/Planet");
        GUIAgent.Instance.registerObject("UI", "7_GameStart/Planet/Steps");
        
        for (int i = 0; i < GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps"].transform.childCount; i++)
        {
            GUIAgent.Instance.registerObject("UI", "7_GameStart/Planet/Steps/Stage" + (i + 1));
            GUIAgent.Instance.registerObject("UI", "7_GameStart/Planet/Steps/Stage" + (i + 1) + "/ScrollPanel");
            for (int j = 0; j < GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + (i + 1) + "/ScrollPanel"].transform.childCount; j++)
            {
                GUIAgent.Instance.registerObject("UI", "7_GameStart/Planet/Steps/Stage" + (i + 1) + "/ScrollPanel/" + (j + 1));
                GUIAgent.Instance.registerObject("UI", "7_GameStart/Planet/Steps/Stage" + (i + 1) + "/ScrollPanel/" + (j + 1) +"/60Coin");
            }

        }
        GUIAgent.Instance.registerObject("UI", "7_GameStart/Planet/Back");
        GUIAgent.Instance.registerObject("UI", "7_GameStart/Planet/Arrow");


        /*
         GUIAgent.Instance.registerObject("UI", "7_GameStart/Stage/ScrollPanel");
         for (int i = 0; i < GUIAgent.Instance.GuiObjects["UI/7_GameStart/Stage/ScrollPanel"].transform.childCount; i++)
                    GUIAgent.Instance.registerObject("UI", "7_GameStart/Stage/ScrollPanel/" + (i + 1));
        */

        GUIAgent.Instance.registerObject("UI", "8_Mission");
        GUIAgent.Instance.registerObject("UI", "8_Mission/Space");
        GUIAgent.Instance.registerObject("UI", "8_Mission/Space/Bt_Cancel");
        GUIAgent.Instance.registerObject("UI", "8_Mission/Space/Bt_ChallengeStage");
        GUIAgent.Instance.registerObject("UI", "8_Mission/Space/Bt_ShowCode");
        GUIAgent.Instance.registerObject("UI", "8_Mission/ChallengeStage");
        GUIAgent.Instance.registerObject("UI", "8_Mission/ChallengeStage/Bt_Cancel");
        GUIAgent.Instance.registerObject("UI", "8_Mission/ShowCode");
        GUIAgent.Instance.registerObject("UI", "8_Mission/ShowCode/Bt_Cancel");


        GUIAgent.Instance.registerObject("Background/1_Lobby");
        //GUIAgent.Instance.registerObject("Background", "1_Lobby");
        GUIAgent.Instance.registerObject("Background/2_Customizing");
        GUIAgent.Instance.registerObject("Background/2_Customizing/Clear");
        GUIAgent.Instance.registerObject("Background/3_Ingame/Clear");
        GUIAgent.Instance.registerObject("Background/3_Ingame/Bg");
        GUIAgent.Instance.registerObject("Background/3_Ingame");
        GUIAgent.Instance.registerObject("Background/6_Storage");


        GUIAgent.Instance.registerObject("0_Transition", "Top");
        GUIAgent.Instance.registerObject("0_Transition", "Bottom");

        GUIAgent.Instance.registerObject("0_Transition", "Top_AR");
        GUIAgent.Instance.registerObject("0_Transition", "Bottom_AR");
        //GUIAgent.Instance.registerObject("0_Transition", "Top_AR/Exit_AR");


        GUIAgent.Instance.registerObject("UI", "Money");
        GUIAgent.Instance.registerObject("UI", "Money/Money_BackGround");
        GUIAgent.Instance.registerObject("UI", "Money/M_Number_StepTenThousands");
        GUIAgent.Instance.registerObject("UI", "Money/M_Number_StepThousansds");
        GUIAgent.Instance.registerObject("UI", "Money/M_Number_StepHunreds");
        GUIAgent.Instance.registerObject("UI", "Money/M_Number_StepTens");
        GUIAgent.Instance.registerObject("UI", "Money/M_Number_StepUnits");
        GUIAgent.Instance.registerObject("UI", "Money/Comma");


        GUIAgent.Instance.registerObject("JoyStickGUI");
        GUIAgent.Instance.registerObject("JoyStickGUI", "BTPanel/Start");
        GUIAgent.Instance.registerObject("BlueToothGUI");
        GUIAgent.Instance.registerObject("MainGUI");



        AnimationAgent.Instance.registerAnimator(selectedBot.name, selectedBot.GetComponent<Animator>());
        for (int i = 0; i < activePart.Length; i++)
            AnimationAgent.Instance.setInteger(activePart[i].name, "State", 0);

        GameObjectAgent.Instance.addComponent<Lobby>("UI", "1_Lobby");
        GameObjectAgent.Instance.addComponent<Customizing>("UI", "2_Customizing");
        GameObjectAgent.Instance.addComponent<Ingame>("UI", "3_Ingame");
        GameObjectAgent.Instance.addComponent<Option>("UI", "4_Option");
        GameObjectAgent.Instance.addComponent<Storage>("UI", "6_Storage");
        GameObjectAgent.Instance.addComponent<GameStart>("UI", "7_GameStart");
        GameObjectAgent.Instance.addComponent<Mission>("UI", "8_Mission");
        GameObjectAgent.Instance.addComponent<Loading>("UI", "Loading");
        GameObjectAgent.Instance.addComponent<Money>("UI", "Money");

        GameObjectAgent.Instance.setActive(GameObjectAgent.Instance.findChild("UI", "4_Option"), false); //셋팅 다 해주고 옵션 한 번 꺼주기
        GameObjectAgent.Instance.setActive(GameObjectAgent.Instance.findChild("UI", "3_Ingame/Tutorial"), false);
        GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/Money"], false);

        string tmp = PlayerPrefs.GetString("name", "N/A");
        string[] nameOfBots = tmp.Split('/');
        if (!tmp.Contains("N/A") && nameOfBots != null && nameOfBots.Length > 0)
        {
            /*
            for (int i = 0; i < nameOfBots.Length - 1; i++) //창고가 있었을 때 유효했던 기능
            {
                GameObject newBot = new GameObject(nameOfBots[i]);
                newBot.SetActive(true);
                newBot.name = nameOfBots[i];
                newBot.transform.SetParent(robot.transform);
                GameObjectAgent.Instance.getComponent<Storage>(GUIAgent.Instance.GuiObjects["UI/6_Storage"]).loadPart2(nameOfBots[i]);
            }*/

            GameObject newBot = new GameObject(nameOfBots[0]);
            newBot.SetActive(true);
            newBot.name = nameOfBots[0];
            newBot.transform.SetParent(robot.transform);
           // GameObjectAgent.Instance.getComponent<Storage>(GUIAgent.Instance.GuiObjects["UI/6_Storage"]).loadPart2(nameOfBots[0]);  //창고
        }

        string[] nameOfSprites = PlayerPrefs.GetString("nameOfSprite").Split('/');
        for (int i = 0; i < nameOfSprites.Length - 1; i++)
        {
            Texture2D text = new Texture2D(460, 460, TextureFormat.ARGB32, false);
            string temp = PlayerPrefs.GetString(nameOfSprites[i]);
            byte[] bytes = System.Convert.FromBase64String(temp);
            text.LoadImage(bytes);

            Sprite sprite = Sprite.Create(text, new Rect(0, 0, text.width, text.height), new Vector2(.5f, .5f));
            sprite.name = nameOfSprites[i].Split('+')[0];

            ResourcesManager.Instance.sprites[sprite.name] = sprite;
            //ResourcesManager.Instance.sprites.Add(sprite.name, sprite);
        }

        GameObjectAgent.Instance.setActive(parts, false);
        GameObjectAgent.Instance.setActive(characters, false);
        GameObjectAgent.Instance.setActive(robot, false);
        GameObjectAgent.Instance.setActive(table, false);
        GameObjectAgent.Instance.setActive(selectedBot, false);
    }

    internal void transition()
    {
        StopCoroutine("internalTransition");
        StartCoroutine("internalTransition");
    }
    internal static float Close = 1;
    internal static float Delay = 0.5f;
    internal static float Open = 1;

    internal void transitionARMode()
    {
        StopCoroutine("internalTransitionARMode");
        StartCoroutine("internalTransitionARMode");
    }

    internal void transitionIngameMode()
    {
        StopCoroutine("internalTransitionIngameMode");
        StartCoroutine("internalTransitionIngameMode");
    }

    IEnumerator internalTransitionARMode()
    {
        var top = GUIAgent.Instance.GuiObjects["0_Transition/Top_AR"];
        var bottom = GUIAgent.Instance.GuiObjects["0_Transition/Bottom_AR"];
        iTween.Stop(top);
        iTween.Stop(bottom);
        var posYOfTop = top.GetComponent<RectTransform>().TransformVector(new Vector3(0, 440.5f, 0)).y + transform.GetComponent<RectTransform>().position.y;
        var posYOfBottom = bottom.GetComponent<RectTransform>().TransformVector(new Vector3(0, -452.0f, 0)).y + transform.GetComponent<RectTransform>().position.y;

        iTween.MoveTo(top, iTween.Hash("y", posYOfTop, "time", Close));
        iTween.MoveTo(bottom, iTween.Hash("y", posYOfBottom, "time", Close));

        transitionAudioSource.clip = closeClip;
        transitionAudioSource.Play();

        yield return new WaitForSeconds(Close + Delay);

        posYOfTop = top.GetComponent<RectTransform>().TransformVector(new Vector3(0, 1275, 0)).y + transform.GetComponent<RectTransform>().position.y;
        posYOfBottom = bottom.GetComponent<RectTransform>().TransformVector(new Vector3(0, -1275, 0)).y + transform.GetComponent<RectTransform>().position.y;

        iTween.MoveTo(top, iTween.Hash("y", posYOfTop, "time", Open));
        iTween.MoveTo(bottom, iTween.Hash("y", posYOfBottom, "time", Open));

        transitionAudioSource.clip = openClip;
        transitionAudioSource.Play();
    }

    IEnumerator internalTransitionIngameMode()
    {
        var top = GUIAgent.Instance.GuiObjects["0_Transition/Top_AR"];
        var bottom = GUIAgent.Instance.GuiObjects["0_Transition/Bottom_AR"];
        iTween.Stop(top);
        iTween.Stop(bottom);
        var posYOfTop = top.GetComponent<RectTransform>().TransformVector(new Vector3(0, 440.5f, 0)).y + transform.GetComponent<RectTransform>().position.y;
        var posYOfBottom = bottom.GetComponent<RectTransform>().TransformVector(new Vector3(0, -452.0f, 0)).y + transform.GetComponent<RectTransform>().position.y;

        iTween.MoveTo(top, iTween.Hash("y", posYOfTop, "time", Close));
        iTween.MoveTo(bottom, iTween.Hash("y", posYOfBottom, "time", Close));

        transitionAudioSource.clip = closeClip;
        transitionAudioSource.Play();

        isTranslate = true;

        yield return new WaitForSeconds(Close + Delay);

        posYOfTop = top.GetComponent<RectTransform>().TransformVector(new Vector3(0, 1480, 0)).y + transform.GetComponent<RectTransform>().position.y;
        posYOfBottom = bottom.GetComponent<RectTransform>().TransformVector(new Vector3(0, -1480, 0)).y + transform.GetComponent<RectTransform>().position.y;

        iTween.MoveTo(top, iTween.Hash("y", posYOfTop, "time", Open));
        iTween.MoveTo(bottom, iTween.Hash("y", posYOfBottom, "time", Open));

        transitionAudioSource.clip = openClip;
        transitionAudioSource.Play();

        isTranslate = false;
    }

    IEnumerator internalTransition()
    {
        var top = GUIAgent.Instance.GuiObjects["0_Transition/Top"];
        var bottom = GUIAgent.Instance.GuiObjects["0_Transition/Bottom"];
        iTween.Stop(top);
        iTween.Stop(bottom);
        var posYOfTop = top.GetComponent<RectTransform>().TransformVector(new Vector3(0, 440.5f, 0)).y + transform.GetComponent<RectTransform>().position.y;
        var posYOfBottom = bottom.GetComponent<RectTransform>().TransformVector(new Vector3(0, -452.0f, 0)).y + transform.GetComponent<RectTransform>().position.y;

        iTween.MoveTo(top, iTween.Hash("y", posYOfTop, "time", Close));
        iTween.MoveTo(bottom, iTween.Hash("y", posYOfBottom, "time", Close));

        //AudioClip closeClip = Resources.Load<AudioClip>("Sounds/door_close_1");                                //임시
        //Sound.Instance.playSound(GameObject.Find("0_Transition").GetComponent<AudioSource>(), closeClip, 1.0f);//임시
        transitionAudioSource.clip = closeClip;
        transitionAudioSource.Play();

        isTranslate = true;

        yield return new WaitForSeconds(Close + Delay);

        posYOfTop = top.GetComponent<RectTransform>().TransformVector(new Vector3(0, 1480, 0)).y + transform.GetComponent<RectTransform>().position.y;
        posYOfBottom = bottom.GetComponent<RectTransform>().TransformVector(new Vector3(0, -1480, 0)).y + transform.GetComponent<RectTransform>().position.y;

        iTween.MoveTo(top, iTween.Hash("y", posYOfTop, "time", Open));
        iTween.MoveTo(bottom, iTween.Hash("y", posYOfBottom, "time", Open));

        //AudioClip openClip = Resources.Load<AudioClip>("Sounds/door_open_1");                                 //임시
        //Sound.Instance.playSound(GameObject.Find("0_Transition").GetComponent<AudioSource>(), openClip, 1.0f);//임시
        transitionAudioSource.clip = openClip;
        transitionAudioSource.Play();

        isTranslate = false;
    }


    internal void changerSprite()
    {
        StopCoroutine("internalChangeSprite");
        StartCoroutine("internalChangeSprite");
    }

    float time = 0.5f;

    //사용하지 않는 코드
    /*IEnumerator internalChangeSprite()
    {
        UnityEngine.UI.Image prev = GUIAgent.Instance.GuiObjects["UI/2_Customizing/Title/Prev"].GetComponent<UnityEngine.UI.Image>();
        UnityEngine.UI.Image next = GUIAgent.Instance.GuiObjects["UI/2_Customizing/Title/Next"].GetComponent<UnityEngine.UI.Image>();

        bool selected = prev.sprite.name.Contains("select") ? true : false;

        while (prev.gameObject.activeSelf && next.gameObject.activeSelf)
        {
            if (GUIAgent.Instance.GuiObjects["UI/2_Customizing/Naming"].activeSelf)
                next.sprite = ResourcesManager.Instance.sprites["Locked_right"];

            else
                next.sprite = ResourcesManager.Instance.sprites["bt_right" + (selected ? "_normal" : "_select")];

            prev.sprite = ResourcesManager.Instance.sprites["bt_left" + (selected ? "_normal" : "_select")];
            selected = !selected;


            ////Customizing 에서 GUIAgent.Instance.setSprite("UI", "2_Customizing/Title/Next", ResourcesManager.Instance.sprites["Locked_right"]); 가 필요
            //if (GUIAgent.Instance.GuiObjects["UI/2_Customizing/Naming"].activeSelf == false) //next 이미지가 locked 이면 깜빡이지 않게
            //{
            //    next.sprite = ResourcesManager.Instance.sprites["bt_right" + (selected ? "_normal" : "_select")];
            //}
            //prev.GetComponent<UnityEngine.UI.Image>().sprite = ResourcesManager.Instance.sprites["bt_left" + (selected ? "_normal" : "_select")];
            //selected = !selected;

            yield return new WaitForSeconds(time);
        }

        yield break;
    }
    */


    //IEnumerator internalChangeSprite(GameObject obj) 
    //{
    //    string spriteName = obj.name.Contains("Prev") ? "bt_left" : "bt_right";

    //    bool selected = obj.GetComponent<UnityEngine.UI.Image>().sprite.name.Contains("select") ? true : false;

    //    while (obj.activeSelf)
    //    {
    //        obj.GetComponent<UnityEngine.UI.Image>().sprite = Robot.Singleton.ResourcesManager.Instance.sprites[spriteName + (selected ? "_normal" : "_select")];
    //        selected = !selected;

    //        yield return new WaitForSeconds(time);
    //    }
    //}


}   //class GUIManager


