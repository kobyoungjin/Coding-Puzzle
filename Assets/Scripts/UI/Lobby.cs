using UnityEngine;
using System.Collections;
using UnityEngine.UI;


using Robot.Singleton;

namespace Robot.GUI
{
    internal class Lobby : MonoBehaviour
    {
        bool useTutorial = false;
        public bool UseTutorial { get { return useTutorial; } set { useTutorial = value; } }
        bool isLoaded = false;

        //옵션창 활성화 여부
        bool isOption = false;

        EntityType.BotInfo botInfo;

        void Start()
        {
            /* PlayerPrefs.SetInt("stage", 11);
             PlayerPrefs.SetInt("step", 2);
             PlayerPrefs.Save();*/
            //PlayerPrefs.DeleteAll();
            #region find object

            var money = GameObjectAgent.Instance.findChild("UI", "Money");
            var robot = GameObjectAgent.Instance.findChild("Object", "Robot");
            var selectedRobot = GameObjectAgent.Instance.findChild("Object", "SelectedRobot");
            var parts = GameObjectAgent.Instance.findChild("Object", "Parts");
            var characters = GameObjectAgent.Instance.findChild("Object", "Characters");
            var activePart = parts.GetComponent<PartsManager>().ActiveParts;
            var table = GameObjectAgent.Instance.findChild("Object", "Table");
            var light = GameObjectAgent.Instance.findChild("Light", "Base");
            var lightOfIngame = GameObjectAgent.Instance.findChild("Light", "Ingame");
            var lightOfChallenge = GameObjectAgent.Instance.findChild("Light", "Ingame_Challenge");
            var customizing = GameObjectAgent.Instance.getComponent<Customizing>("UI", "2_Customizing");
            var gameStart = GameObjectAgent.Instance.getComponent<GameStart>("UI", "7_GameStart");
            var storage = GameObjectAgent.Instance.getComponent<Storage>("UI", "6_Storage");
            //var dummyRobot = GameObjectAgent.Instance.findChild("Background", "1_Lobby/DummyBot");

            #endregion find object


            setRobotData("botInfo");
            if (botInfo.selectedRobotName != "" && PlayerPrefs.HasKey("selectedRobotName"))  // 캐릭터 불러오기
            {                
                for (int i = 0; i < botInfo.Parts.Length; i++)
                {
                    string character = botInfo.Parts[i].Name;
                    Debug.Log(character);
                    for (int k = 0; k < parts.transform.childCount; k++)
                    {
                        if (parts.transform.GetChild(k).name == character)
                        {
                            parts.transform.GetChild(k).transform.GetChild(0).SetParent(robot.transform.Find(botInfo.selectedRobotName).transform);
                        }
                    }
                }
            }

            #region set 1_Lobby
            {
                GUIAgent.Instance.addListener("UI", "1_Lobby/GameStart", () =>
                {
                    GameObjectAgent.Instance.setActive("UI", "7_GameStart/GameStartSound", true); //임시

                    if (selectedRobot.transform.childCount == 0) //선택된 로봇이 없이 게임시작한 경우
                    {
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby/Notice"].SetActive(true);
                        return;
                    }
                    //GameManager.Instance.transition(); 

                    if (GameObject.Find("Camera/Main Camera").GetComponent<HighlightingSystem.HighlightingRenderer>().enabled)
                    {
                        GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                        selectedRobot.transform.GetChild(0).gameObject.SetActive(true);
                        GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/1_Lobby"], false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(light, false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(lightOfIngame, true, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(lightOfChallenge, false, GameManager.Close + GameManager.Delay);
                        gameStart.init();

                        GameObject.Find("Camera/Main Camera").GetComponent<HighlightingSystem.HighlightingRenderer>().enabled = false;
                    }
                });

                GUIAgent.Instance.addListener("UI", "1_Lobby/Tutorial/GameStart", () =>
                {
                    GameObjectAgent.Instance.setActive("UI", "7_GameStart/GameStartSound", true); //임시
                    //GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby/Fader"], false, GameManager.Close + GameManager.Delay);

                    Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
                    {
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial"].gameObject.SetActive(false);
                    });

                    if (selectedRobot.transform.childCount == 0) //선택된 로봇이 없이 게임시작한 경우
                    {
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby/Notice"].SetActive(true);
                        return;
                    }
                    //GameManager.Instance.transition();

                    if (GameObject.Find("Camera/Main Camera").GetComponent<HighlightingSystem.HighlightingRenderer>().enabled)
                    {
                        GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                        selectedRobot.transform.GetChild(0).gameObject.SetActive(true);
                        GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/1_Lobby"], false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(light, false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(lightOfIngame, true, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(lightOfChallenge, false, GameManager.Close + GameManager.Delay);
                        gameStart.init();

                        GameObject.Find("Camera/Main Camera").GetComponent<HighlightingSystem.HighlightingRenderer>().enabled = false;
                    }
                });

                GUIAgent.Instance.addListener("UI", "1_Lobby/Notice/Cancel", () =>
                {
                    GUIAgent.Instance.GuiObjects["UI/1_Lobby/Notice"].SetActive(false);
                });

                GUIAgent.Instance.addListener("UI", "1_Lobby/Download", () =>
                {
                    GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby/Workbook_Download"], true, GameManager.Close + GameManager.Delay);
                    GUIAgent.Instance.GuiObjects["UI/1_Lobby/Workbook_Download/ScrollRect/Contents"].transform.Find("Blur").gameObject.SetActive(false);

                });

                GUIAgent.Instance.addListener("UI", "1_Lobby/Workbook_Download/ScrollRect/Contents/DownloadBox/Download_Btn", () =>
                {
                    if (useTutorial)
                    {
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby/Workbook_Download/Top/Hand (1)"].SetActive(true);
                    }
                });

                GUIAgent.Instance.addListener("UI", "1_Lobby/Workbook_Download/Top/Back_Btn", () =>
                {
                    GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();

                    Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
                    {
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby/Workbook_Download/ScrollRect/Contents/DownloadBox"].transform.Find("Download_Btn").gameObject.SetActive(true);
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby/Workbook_Download/ScrollRect/Contents/DownloadBox"].transform.Find("Download_Btn_Complete").gameObject.SetActive(false);
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby/Workbook_Download/ScrollRect/Contents"].transform.Find("Fader").gameObject.SetActive(false);
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby/Workbook_Download/ScrollRect/Contents"].transform.Find("Blur").gameObject.SetActive(false);
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby/Workbook_Download/ScrollRect/Contents/DownloadBox"].transform.Find("Hand_Download").gameObject.SetActive(false);
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby/Workbook_Download/Top/Hand (1)"].gameObject.SetActive(false);
                    });
                    
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby/Workbook_Download"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Customizing"], true, GameManager.Close + GameManager.Delay);
                    GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Customizing"].GetComponent<Button>().enabled = false;
                    if (useTutorial)
                    {
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Download"].SetActive(false);
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Steps"].transform.Find("Step (2)").gameObject.SetActive(false);
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Steps"].transform.Find("Step (3)").gameObject.SetActive(true);
                        StartCoroutine(MoveTextBoxAndHand(1.5f, new Vector3(326.0f, -442.0f, 0)));
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial"], true, GameManager.Close + GameManager.Delay);
                    }
                });

                GUIAgent.Instance.addListener("UI", "1_Lobby/Tutorial/Download", () =>
                {
                    GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();

                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Download"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby/Workbook_Download"], true, GameManager.Close + GameManager.Delay);


                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Hand"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Steps"].transform.Find("Step (1)").gameObject, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Steps"].transform.Find("Step (2)").gameObject, false, GameManager.Close + GameManager.Delay);

                    //StartCoroutine(MoveTextBoxAndHand(1.5f, new Vector3(-71.0f, 1200.0f, 0), new Vector3(-55.0f, 8.0f, 0)));

                });

                //IEnumerator MoveTextBoxAndHand(float timer, Vector3 textBoxPosition, Vector3 handPosition)
                //{
                //    yield return new WaitForSeconds(timer);

                //    GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/TextBox"].SetActive(true);

                //    GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/TextBox"].transform.localPosition = textBoxPosition;
                //    GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/TextBox/Hand"].transform.localPosition = handPosition;
                //}

                IEnumerator MoveTextBoxAndHand(float timer, Vector3 handPosition)
                {
                    yield return new WaitForSeconds(timer);

                    GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Hand"].transform.localPosition = handPosition;
                }

                //로비에서 커스텀 들어갈때
                GUIAgent.Instance.addListener("UI", "1_Lobby/Customizing", () => 
                {
                    GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                    GameObjectAgent.Instance.delaySetActive(parts, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(characters, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/1_Lobby"], false, GameManager.Close + GameManager.Delay);
                    GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Purchase"].SetActive(false);

                    //if (customizing.nameOfSelected != null) //선택된 로봇이 있다면
                    //    storage.loadPart(customizing.nameOfSelected); //선택된 로봇의 파츠를 불러온다
                    var partsManager = parts.GetComponent<PartsManager>();
                    var characterManager = characters.GetComponent<CharactersManager>();

                    if (selectedRobot.transform.childCount == 0)
                    {  // 기초 로봇 로딩
                        partsManager.activate("bot_head_1black");
                        partsManager.activate("bot_body_1black");
                        partsManager.activate("bot_arm_left_1black");
                        partsManager.activate("bot_arm_right_1black");
                        partsManager.activate("bot_leg_left_1black");
                        partsManager.activate("bot_leg_right_1black");
                    }
                    else  // 저장된 로봇이 있으면
                    {
                        Transform selectedRobotParent = selectedRobot.transform.GetChild(0);
                        for (int i = 0; i < selectedRobotParent.childCount; i++)
                        {
                            GameObject newPart = null;

                            if (selectedRobotParent.GetChild(i).name.Contains("bot"))
                                newPart = partsManager.activate(selectedRobotParent.GetChild(i).name);
                            else
                                newPart = characterManager.activate(selectedRobotParent.GetChild(0).name);

                            Debug.Log(newPart);
                            newPart.transform.localScale = selectedRobotParent.GetChild(i).localScale;
                            newPart.GetComponentInChildren<Renderer>().material = selectedRobotParent.GetChild(i).GetComponentInChildren<Renderer>().material;
                        }
                    }

                    parts.GetComponent<AudioSource>().clip = null;
                    customizing.init();
                });

                // 튜토리얼 커스텀
                GUIAgent.Instance.addListener("UI", "1_Lobby/Tutorial/Customizing", () =>
                {
                    GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                    GameObjectAgent.Instance.delaySetActive(parts, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(characters, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/1_Lobby"], false, GameManager.Close + GameManager.Delay);
                    GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Purchase"].SetActive(false);

                    Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
                    {
                        var step3 = GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Steps"].transform.GetChild(2);
                        step3.GetChild(0).gameObject.SetActive(true);
                        step3.GetChild(1).gameObject.SetActive(false);
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Customizing"].SetActive(false);
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Hand"].SetActive(false);
                    });

                    var partsManager = parts.GetComponent<PartsManager>();
                    partsManager.activate("bot_head_1black");
                    partsManager.activate("bot_body_1black");
                    partsManager.activate("bot_arm_left_1black");
                    partsManager.activate("bot_arm_right_1black");
                    partsManager.activate("bot_leg_left_1black");
                    partsManager.activate("bot_leg_right_1black");


                    parts.GetComponent<AudioSource>().clip = null;
                    customizing.init();
                });

                GUIAgent.Instance.addListener("UI", "1_Lobby/Setting", () =>
                {
                    GameObjectAgent.Instance.setActive(GameObjectAgent.Instance.findChild("UI", "4_Option"), true);
                    isOption = true;
                });

                GUIAgent.Instance.addListener("UI", "1_Lobby/Storage", () => //로비에서 창고로 가는 버튼. 현재는 사라진 기능.
                {
                    //로봇 생성 다음단계, 이전단계
                    //GameObjectAgent.Instance.getComponent<GameManager>("UI").changerSprite(GUIAgent.Instance.GuiObjects["UI/6_Storage/Title/Prev"]);
                    //GameObjectAgent.Instance.getComponent<GameManager>("UI").changerSprite(GUIAgent.Instance.GuiObjects["UI/6_Storage/Title/Next"]);

                    GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                    GameObjectAgent.Instance.setActive(parts, false);
                    GameObjectAgent.Instance.setActive(characters, false);
                    GameObjectAgent.Instance.delaySetActive(robot, true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(selectedRobot, true, GameManager.Close + GameManager.Delay);

                    robot.transform.rotation = Quaternion.identity;

                    if (selectedRobot.transform.childCount > 0) //선택된 로봇이 이미 있는 상태로 창고에 들어갈경우                   
                        selectedRobot.transform.GetChild(0).SetParent(robot.transform);

                    GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/1_Lobby"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/6_Storage"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/6_Storage"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(table, true, GameManager.Close + GameManager.Delay);


                    robot.transform.position = new Vector3(-1.3f, 0, 0);
                    table.transform.position = new Vector3(-1.1f, -2, 0);
                    robot.transform.rotation = Quaternion.Euler(0, 330, 0);

                    var scrollableOfStorage = GameObjectAgent.Instance.addComponent<GUIScrollable>(GUIAgent.Instance.GuiObjects["UI/6_Storage/Frame/ScrollPanel/Bot"]);
                    scrollableOfStorage.init("save_");
                    scrollableOfStorage.action = () =>
                    {
                        if (selectedRobot.transform.childCount > 0)
                            selectedRobot.transform.GetChild(0).SetParent(robot.transform);

                        for (int i = 0; i < robot.transform.childCount; i++)
                        {
                            var child = robot.transform.GetChild(i).gameObject;
                            if (child.name.CompareTo(scrollableOfStorage.MinButtonName) == 0)
                            {
                                child.SetActive(true);
                                child.transform.localPosition = Vector3.zero;
                                child.transform.localRotation = Quaternion.identity;
                                string temp = child.name.Split('_')[1];
                                GUIAgent.Instance.setText("UI", "6_Storage/Panel/Name", temp);
                                for (int j = 0; j < child.transform.childCount; j++)
                                    child.transform.GetChild(j).gameObject.SetActive(true);
                            }
                            else
                                child.SetActive(false);
                        }
                    };
                });

                GUIAgent.Instance.addListener("UI", "1_Lobby/Mission", () =>
                {
                    if (selectedRobot.transform.childCount == 0) //선택된 로봇이 없이 게임시작한 경우
                    {
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby/Notice"].SetActive(true);
                        return;
                    }
                    GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/8_Mission"], true);
                });

                GUIAgent.Instance.GuiObjects["UI/1_Lobby/Notice"].SetActive(false);
            }
            #endregion set 1_Lobby

            #region init

            GameObjectAgent.Instance.setActive(lightOfIngame, false);
            GameObjectAgent.Instance.setActive(lightOfChallenge, false);
            parts.gameObject.SetActive(false);
            characters.gameObject.SetActive(false);

            Debug.Log("selectedRobotName: " + PlayerPrefs.GetString("selectedRobotName"));
            if (robot.transform.childCount > 0 && PlayerPrefs.GetString("selectedRobotName") != "") //이전 플레이에 선택한 로봇이 있었다면 시작할때 그 로봇을 불러옴
            {
                string selectedRobotName = PlayerPrefs.GetString("selectedRobotName");
                robot.transform.Find(selectedRobotName).SetParent(selectedRobot.transform);

                for (int i = 0; i < selectedRobot.transform.GetChild(0).childCount; i++)
                {
                    selectedRobot.transform.GetChild(0).GetChild(i).gameObject.SetActive(true);
                }

            }
            
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/Money"], true);

            money.GetComponent<Money>().init();


            #endregion init
        }

        public IEnumerator Restart()
        {
            yield return new WaitForSeconds(1.0f);

            using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");

                AndroidJavaObject pm = currentActivity.Call<AndroidJavaObject>("getPackageManager");
                AndroidJavaObject intent = pm.Call<AndroidJavaObject>("getLaunchIntentForPackage", Application.identifier);
                intent.Call<AndroidJavaObject>("setFlags", 0x20000000);//Intent.FLAG_ACTIVITY_SINGLE_TOP

                AndroidJavaClass pendingIntent = new AndroidJavaClass("android.app.PendingIntent");
                AndroidJavaObject contentIntent = pendingIntent.CallStatic<AndroidJavaObject>("getActivity", currentActivity, 0, intent, 0x8000000); //PendingIntent.FLAG_UPDATE_CURRENT = 134217728 [0x8000000]
                AndroidJavaObject alarmManager = currentActivity.Call<AndroidJavaObject>("getSystemService", "alarm");
                AndroidJavaClass system = new AndroidJavaClass("java.lang.System");
                long currentTime = system.CallStatic<long>("currentTimeMillis");
                alarmManager.Call("set", 1, currentTime + 1000, contentIntent); // android.app.AlarmManager.RTC = 1 [0x1]

                Debug.LogError("alarm_manager set time " + currentTime + 1000);
                currentActivity.Call("finish");

                AndroidJavaClass process = new AndroidJavaClass("android.os.Process");
                int pid = process.CallStatic<int>("myPid");
                process.CallStatic("killProcess", pid);
            }
        }

        void OnEnable()
        {
            var selectedRobot = GameObjectAgent.Instance.findChild("Object", "SelectedRobot");
                       

            if (isLoaded)
            {
                if (selectedRobot.transform.childCount > 0) //로비에 올때마다, 선택된 로봇이 있다면 -> 로봇이 화면 밖에서 걸어오도록 함
                {
                    selectedRobot.transform.GetChild(0).gameObject.SetActive(true);
                    selectedRobot.transform.GetChild(0).rotation = new Quaternion(0f, 0f, 0f, 0f);

                    for (int i = 0; i < selectedRobot.transform.GetChild(0).childCount; i++)
                    {
                        selectedRobot.transform.GetChild(0).GetChild(i).gameObject.SetActive(true);
                        AnimationAgent.Instance.setSpeed(selectedRobot.transform.GetChild(0).GetChild(i).name, 1f);
                    }

                    ShowSelectedRobotInLobby(selectedRobot);
                    StartCoroutine(MoveSelectedRobotInLobby(selectedRobot));
                }

                else //선택된 로봇이 없다면 -> 다시 튜토리얼 켜기
                {
                    //StartCoroutine(Loading(3.0f));
                }
            }
            else
            {
                //PlayerPrefs.SetInt("hasRobot", 0);
                //PlayerPrefs.Save();

                isLoaded = true;
                GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial"].SetActive(false);
                if (PlayerPrefs.HasKey("hasRobot") && PlayerPrefs.GetInt("hasRobot") == 1)
                    StartCoroutine(Loading(3.0f));
                else
                {
                    useTutorial = true;
                }
            }
            
        }

        IEnumerator Loading(float timer)
        {
            yield return new WaitForSeconds(timer);

            GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/Loading"], false, GameManager.Close + GameManager.Delay);

            yield return new WaitForSeconds(1.5f);

            var selectedRobot = GameObjectAgent.Instance.findChild("Object", "SelectedRobot");

            if (selectedRobot.transform.childCount > 0) //로비에 올때마다, 선택된 로봇이 있다면 -> 로봇이 화면 밖에서 걸어오도록 함
            {
                selectedRobot.transform.GetChild(0).gameObject.SetActive(true);
                selectedRobot.transform.GetChild(0).rotation = new Quaternion(0f, 0f, 0f, 0f);

                for (int i = 0; i < selectedRobot.transform.GetChild(0).childCount; i++)
                {
                    selectedRobot.transform.GetChild(0).GetChild(i).gameObject.SetActive(true);
                    AnimationAgent.Instance.setSpeed(selectedRobot.transform.GetChild(0).GetChild(i).name, 1f);
                }

                ShowSelectedRobotInLobby(selectedRobot);
                StartCoroutine(MoveSelectedRobotInLobby(selectedRobot));
            }
            
            //AudioClip clip = Resources.Load<AudioClip>("Sounds/lobby");
            //Sound.Instance.playSound(GetComponent<AudioSource>(), clip, 1.0f);

            /*if (PlayerPrefs.GetInt("hadRestart") == 0)
            {
                Debug.Log("Restart");
                PlayerPrefs.SetInt("hadRestart", 1);
                StartCoroutine(Restart());
            }*/

        }

        void ShowSelectedRobotInLobby(GameObject selectedRobot)
        {
            //var dummyBot = GameObjectAgent.Instance.findChild("Background", "1_Lobby/DummyBot");
            Vector3 startPos = new Vector3(-2f, -0.93f, -3f);

            ////창고에서 선택된 로봇이 있다면 그 로봇을 보임
            //if (selectedRobot.transform.childCount > 0)
            //{
            //GameObjectAgent.Instance.delaySetActive(dummyBot, false);
            GameObjectAgent.Instance.delaySetActive(selectedRobot, true);
            selectedRobot.transform.localPosition = startPos;
            selectedRobot.transform.localRotation = Quaternion.Euler(0f, 280f, 0f);
            selectedRobot.transform.GetChild(0).localPosition = new Vector3(3.5f, 0.34f, 2.4f);
            selectedRobot.transform.GetChild(0).localRotation = Quaternion.Euler(0f, 0f, 0f);
            //selectedRobot.transform.Translate(0, -3.5f, 0);
            //}

            ////창고에서 선택된 로봇이 없다면 더미 로봇을 보임
            //else
            //{
            //    GameObjectAgent.Instance.delaySetActive(dummyBot, true);
            //    GameObjectAgent.Instance.delaySetActive(selectedRobot, false);
            //}
        }

        IEnumerator MoveSelectedRobotInLobby(GameObject selectedRobot)
        {
            if (selectedRobot.transform.childCount == 0) yield break;
            Vector3 endPos = new Vector3(1.5f, -1.16f, -3.5f);
            yield return new WaitForSeconds(0.01f);

            if (selectedRobot.transform.childCount == 0) yield break;
            for (int i = 0; i < selectedRobot.transform.GetChild(0).childCount; i++)
                AnimationAgent.Instance.setInteger(selectedRobot.transform.GetChild(0).GetChild(i).name, "State", 0);

            yield return new WaitForSeconds(0.01f);

            if (selectedRobot.transform.childCount == 0) yield break;
            for (int i = 0; i < selectedRobot.transform.GetChild(0).childCount; i++)
                AnimationAgent.Instance.setInteger(selectedRobot.transform.GetChild(0).GetChild(i).name, "State", 20);
            MoveAgent.Instance.MoveTo(selectedRobot, endPos, 2.0f);

            yield return new WaitForSeconds(2.0f);

            if (selectedRobot.transform.childCount == 0) yield break;
            for (int i = 0; i < selectedRobot.transform.GetChild(0).childCount; i++)
                AnimationAgent.Instance.setInteger(selectedRobot.transform.GetChild(0).GetChild(i).name, "State", 0);

            yield return new WaitForSeconds(0.01f);

            if (selectedRobot.transform.childCount == 0) yield break;
            for (int i = 0; i < selectedRobot.transform.GetChild(0).childCount; i++) // 로봇 생성 후 로비에서 창고 입장시 에러
                AnimationAgent.Instance.setInteger(selectedRobot.transform.GetChild(0).GetChild(i).name, "State", 6);
            StartCoroutine(MoveAgent.Instance.turnRight(selectedRobot.transform.GetChild(0).gameObject, 75, 1f));


            yield return new WaitForSeconds(1f);

            if (selectedRobot.transform.childCount == 0) yield break;
            for (int i = 0; i < selectedRobot.transform.GetChild(0).childCount; i++)
                AnimationAgent.Instance.setInteger(selectedRobot.transform.GetChild(0).GetChild(i).name, "State", 0);

        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                pressBackBt();
            }
        }

        void pressBackBt()
        {
            if (GameManager.isTranslate) return;
            if (transform.Find("Workbook_Download").gameObject.activeSelf)
            {
                GUIAgent.Instance.GuiObjects["UI/1_Lobby/Workbook_Download/Top/Back_Btn"].GetComponent<Button>().onClick.Invoke();

                return;
            }
            //옵션창이 켜져있을 경우, 옵션창만 꺼주기
            if (isOption)
            {
                isOption = false;
            }
            else
                MobileBackButton.Instance.QuitApplication();
        }


        public void setTutorial()
        {
            //GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial"].SetActive(true);
            //GUIAgent.Instance.GuiObjects["UI/1_Lobby/Fader"].SetActive(true);

            useTutorial = true;
            GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Download"].SetActive(false);
            GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/GameStart"].SetActive(false);
            GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Customizing"].SetActive(false);
            GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Hand"].transform.localPosition = new Vector3(326.0f, -647f, 0.0f);
            GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Hand"].SetActive(false);
            GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Steps"].SetActive(true);
            for (int i = 0; i < GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Steps"].transform.childCount; i++)
            {
                GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Steps"].transform.GetChild(i).gameObject.SetActive(false);
            }
            Transform step1 = GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/Steps"].transform.GetChild(0);
            step1.gameObject.SetActive(true);
            step1.GetChild(0).gameObject.SetActive(true);
            step1.transform.Find("BlockChip").gameObject.SetActive(false);


            Transform tutorial = GUIAgent.Instance.GuiObjects["UI/2_Customizing/Tutorial"].transform;
            tutorial.Find("Step 1").gameObject.SetActive(true);
            tutorial.Find("Step 2").gameObject.SetActive(false);
            tutorial.gameObject.SetActive(false);
        }

        void setRobotData(string fileName)
        {
            if (fileName == null) return;

            string data = StreamAgent.Instance.readFile("Level", fileName);
            Debug.Log(data);
            botInfo = Converter.Deserialize<EntityType.BotInfo>(data);
        }

        //private void OnApplicationQuit()
        //{
        //    if (useTutorial)
        //    {
        //        PlayerPrefs.SetInt("isFirstPlay", 0);
        //    }
        //}
    }
}