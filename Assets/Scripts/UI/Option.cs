using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.SceneManagement;

using Robot.Singleton;


namespace Robot.GUI
{
    internal class Option : MonoBehaviour
    {
        void Start()
        {
            #region find object
            //var activePart = GameObjectAgent.Instance.getComponent<PartsManager>("Object", "Parts").ActiveParts;
            var ingame = GameObjectAgent.Instance.getComponent<Ingame>("UI", "3_Ingame");
            var lobby = GameObjectAgent.Instance.getComponent<Lobby>("UI", "1_Lobby");

            #endregion

            #region set 4_Option
            {
                GUIAgent.Instance.addListener("UI", "4_Option/Setting/Bt_Cancel", () =>
                {
                    Debug.Log("ASD");
                    QuitOption();
                });

                GUIAgent.Instance.addListener("UI", "4_Option/Setting/ScrollRect/Contents/Bt_Answer_Normal", () =>
                {
                    GameObjectAgent.Instance.setActive(transform.Find("Setting").gameObject, false);
                    GameObjectAgent.Instance.setActive(transform.Find("Answer_Normal").gameObject, true);
                });
                GUIAgent.Instance.addListener("UI", "4_Option/Setting/ScrollRect/Contents/Bt_Answer_Challenge", () =>
                {
                    GameObjectAgent.Instance.setActive(transform.Find("Setting").gameObject, false);
                    GameObjectAgent.Instance.setActive(transform.Find("Answer_Challenge").gameObject, true);
                });
                GUIAgent.Instance.addListener("UI", "4_Option/Setting/ScrollRect/Contents/Bt_Progress", () =>
                {
                    GameObjectAgent.Instance.setActive(transform.Find("Setting").gameObject, false);
                    GameObjectAgent.Instance.setActive(transform.Find("Progress").gameObject, true);
                });



                GUIAgent.Instance.addListener("UI", "4_Option/Answer_Normal/Bt_Cancel", () =>
                {
                    GameObjectAgent.Instance.setActive(transform.Find("Setting").gameObject, true);
                    GameObjectAgent.Instance.setActive(transform.Find("Answer_Normal").gameObject, false);
                });



                GUIAgent.Instance.addListener("UI", "4_Option/Answer_Challenge/Bt_Cancel", () =>
                {
                    GameObjectAgent.Instance.setActive(transform.Find("Setting").gameObject, true);
                    GameObjectAgent.Instance.setActive(transform.Find("Answer_Challenge").gameObject, false);
                });


                GUIAgent.Instance.addListener("UI", "4_Option/Progress/Bt_Cancel", () =>
                {
                    GameObjectAgent.Instance.setActive(transform.Find("Setting").gameObject, true);
                    GameObjectAgent.Instance.setActive(transform.Find("Progress").gameObject, false);
                });

                transform.Find("Setting/ScrollRect/Contents/Bt_BGM/Toggle").GetComponent<Toggle>().onValueChanged.AddListener((BGM) =>
                {
                    MuteBGM(BGM);
                });
                transform.Find("Setting/ScrollRect/Contents/Bt_SoundEffect/Toggle").GetComponent<Toggle>().onValueChanged.AddListener((SE) =>
                {
                    MuteSoundEffect(SE);
                });

                GUIAgent.Instance.addListener("UI", "4_Option/Setting/ScrollRect/Contents/Bt_DeleteData", () =>
                {
                    GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();

                    Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
                    {
                        //데이터 삭제
                        string name = PlayerPrefs.GetString("name", "");
                        name = name.Substring(0, name.Length - 1);

                        ResourcesManager.Instance.initResourcesManager();

                        Debug.Log("DeleteData");
                        PlayerPrefs.DeleteAll(); //Android Java 

                        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

                        //데이터 초기화 하기
                        PuzzleGame.stage = 1;
                        PuzzleGame.step = 1;
                        PuzzleGame.maxStage = 1;
                        PuzzleGame.maxStep = 1;

                        PlayerPrefs.SetInt("stage", 1);
                        PlayerPrefs.SetInt("step", 1);
                        PlayerPrefs.Save();

                        //로봇 삭제
                        var seletedRobot = GameObjectAgent.Instance.findChild("Object", "SelectedRobot");
                        foreach (Transform parts in seletedRobot.transform)
                        {
                            Destroy(parts.gameObject);
                        }
                        GameObjectAgent.Instance.setActive(seletedRobot, false);

                        var robot = GameObjectAgent.Instance.findChild("Object", "Robot");
                        foreach (Transform parts in robot.transform)
                        {
                            Destroy(parts.gameObject);
                        }
                        GameObjectAgent.Instance.setActive(robot, false);

                        //옵션 끄기
                        QuitOption();

                        // 인게임 step 1로 바꾸고(background)
                        //   stage icon 바꾸기
                        ingame.resetGameStart();
                    });


                    // 인게임->로비
                    
                    // 로비로 가기
                    ingame.goToLobby();


                    //로딩창 띄우기
                    PlayerPrefs.SetInt("hasRobot", 0);
                    var loading = GUIAgent.Instance.GuiObjects["UI/Loading"].transform;
                    GameObjectAgent.Instance.delaySetActive(loading.gameObject, true, GameManager.Close + GameManager.Delay );
                    for(int i = 0; i < loading.childCount; i++)
                    {
                        loading.GetChild(i).gameObject.SetActive(true);
                    }

                    for(int i = 0; i < GUIAgent.Instance.GuiObjects["UI/Loading/Tutorial/Guides"].transform.childCount; i++)
                    {
                        GUIAgent.Instance.GuiObjects[string.Format("UI/Loading/Tutorial/Guides/Guide ({0})", i+1)].SetActive(false);
                    }
                    GUIAgent.Instance.GuiObjects["UI/Loading/Tutorial/Guides/Guide (1)"].SetActive(true);
                    GUIAgent.Instance.GuiObjects["UI/Loading/Tutorial/Skip"].SetActive(true);
                    
                    // 로비->로비
                    // 튜토리얼 활성화
                    lobby.setTutorial();


                    //GameObjectAgent.Instance.setActive(GameObjectAgent.Instance.findChild("UI", "4_Option"), false);

                });

                GUIAgent.Instance.addListener("UI", "4_Option/Setting/ScrollRect/Contents/Bt_QuitGame", () => 
                {
                    Debug.Log("Quit");
                    Application.Quit();
                });

                //GUIAgent.Instance.addListener("UI", "4_Option/Setting/Bt_BGM", () =>
                //{
                //    //로비, 팩토리, 창고, 게임시작, 스테이지선택
                //    mute = !mute;
                //    GameObjectAgent.Instance.findChild("UI", "1_Lobby").GetComponent<AudioSource>().mute = !mute;
                //    GameObjectAgent.Instance.findChild("UI", "2_Customizing").GetComponent<AudioSource>().mute = !mute;
                //    GameObjectAgent.Instance.findChild("UI", "6_Storage").GetComponent<AudioSource>().mute = !mute;
                //    GameObjectAgent.Instance.findChild("UI", "7_GameStart/GameStartSound").GetComponent<AudioSource>().mute = !mute;
                //    GameObjectAgent.Instance.findChild("UI", "7_GameStart/Stage").GetComponent<AudioSource>().mute = !mute;
                //});

                //GUIAgent.Instance.addListener("UI", "4_Option/Setting/Bt_SoundEffect", () =>
                //{
                //    //트랜지션, 파츠선택, 로봇회전, 생성완료, 전진, 점프, 회전, 정화, 공격, 시추기피격, 시추기다운, 미션클리어, 스테이지클리어
                //    mute = !mute;
                //    GameObjectAgent.Instance.findChild("UI", "0_Transition").GetComponent<AudioSource>().mute = !mute;
                //    GameObjectAgent.Instance.findChild("Object", "SelectedRobot").GetComponent<AudioSource>().mute = !mute;
                //    GameObjectAgent.Instance.findChild("Object", "Parts").GetComponent<AudioSource>().mute = !mute;
                //    GameObjectAgent.Instance.findChild("Object", "WalkAudioSource").GetComponent<AudioSource>().mute = !mute;
                //});

            }
            #endregion set 4_Option

            #region init
            {
                //GameObjectAgent.Instance.setActive(gameObject, false);
                GameObjectAgent.Instance.setActive(GameObjectAgent.Instance.findChild("UI", "4_Option/Setting"), true);
                GameObjectAgent.Instance.setActive(GameObjectAgent.Instance.findChild("UI", "4_Option/Answer_Normal"), false);
                GameObjectAgent.Instance.setActive(GameObjectAgent.Instance.findChild("UI", "4_Option/Answer_Challenge"), false);
                GameObjectAgent.Instance.setActive(GameObjectAgent.Instance.findChild("UI", "4_Option/Progress"), false);
                //GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/4_Option/Connect"], false);
                //GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/4_Option/Account"], false);
                //GameObjectAgent.Instance.setActive("UI", "4_Option/Account/Login_2", false);

                SetAnswerNormal();
                SetAnswerChallenge();
            }
            #endregion init
        }

        private void OnEnable()
        {
            //옵션 맨 위쪽 보여주기
            var scrollRect = GUIAgent.Instance.GuiObjects["UI/4_Option/Setting/ScrollRect/Contents"].GetComponent<RectTransform>();
            
        }
        private void Update()
        {

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                QuitOption();

            }
        }

        public void MuteBGM(bool mute)
        {
            mute = !mute;
            GameObjectAgent.Instance.findChild("UI", "1_Lobby").GetComponent<AudioSource>().mute = mute;
            GameObjectAgent.Instance.findChild("UI", "2_Customizing").GetComponent<AudioSource>().mute = mute;
            GameObjectAgent.Instance.findChild("UI", "6_Storage").GetComponent<AudioSource>().mute = mute;
            GameObjectAgent.Instance.findChild("UI", "7_GameStart/GameStartSound").GetComponent<AudioSource>().mute = mute;
            GameObjectAgent.Instance.findChild("UI", "7_GameStart/Planet/Steps").GetComponent<AudioSource>().mute = mute;
        }
        public void MuteSoundEffect(bool mute)
        {
            mute = !mute;
            GameObjectAgent.Instance.findChild("UI", "0_Transition").GetComponent<AudioSource>().mute = mute;
            GameObjectAgent.Instance.findChild("Object", "SelectedRobot").GetComponent<AudioSource>().mute = mute;
            GameObjectAgent.Instance.findChild("Object", "Parts").GetComponent<AudioSource>().mute = mute;
            GameObjectAgent.Instance.findChild("Object", "WalkAudioSource").GetComponent<AudioSource>().mute = mute;
        }


        void SetAnswerNormal()
        {
            Transform chapters = transform.Find("Answer_Normal/Accordion"); //("Answer_Normal/Scroll View/Viewport/Content/Chapters")
            Transform buttons;
            var prefab = ResourcesManager.Instance.prefabs["StageAnswer"];

            int maxPlanet = chapters.childCount; //행성의 개수. 만약 새로운 행성이 추가되면 하이어라키에 Chapter2를 추가
            int maxStage = 0;

            for (int planetIndex = 0; planetIndex < maxPlanet; planetIndex++) //행성의 개수만큼 반복
            {
                //각 행성의 스테이지 개수
                buttons = chapters.GetChild(planetIndex); //.FindChild("Buttons")
                maxStage = 5;
                for (int stageIndex = 0; stageIndex < maxStage; stageIndex++) //행성의 스테이지 개수만큼
                {
                    //button instantiate
                    var stageButton = Instantiate(prefab);
                    stageButton.transform.SetParent(buttons);
                    stageButton.name = "Stage " + (planetIndex + 1) + "-" + (stageIndex + 1);
                    stageButton.transform.Find("Text_Chapter").GetComponent<Image>().sprite = ResourcesManager.Instance.sprites[(planetIndex + 1) + "_option"];
                    if (((stageIndex + 1) / 10) % 10 > 0) //스테이지 10 이상
                    {
                        stageButton.transform.Find("Text_level (1)").gameObject.SetActive(true);
                        stageButton.transform.Find("Text_level").GetComponent<Image>().sprite = ResourcesManager.Instance.sprites[((stageIndex + 1) / 10) % 10 + "_option"]; //십의자리
                        stageButton.transform.Find("Text_level (1)").GetComponent<Image>().sprite = ResourcesManager.Instance.sprites[(stageIndex + 1) % 10 + "_option"]; //일의자리
                    }
                    else
                    {
                        stageButton.transform.Find("Text_level").GetComponent<Image>().sprite = ResourcesManager.Instance.sprites[(stageIndex + 1) + "_option"];
                    }
                    stageButton.transform.localPosition = new Vector2(0, -77f - (156f * stageIndex));
                    stageButton.transform.localScale = new Vector3(1, 1, 1);
                }
            }

            //Vector2 scrollEndPoint = chapters.GetChild(maxPlanet-1).FindChild("Buttons").GetChild(maxStage-1).GetComponent<RectTransform>().localPosition; //마지막 행성의 마지막 스테이지의 RectTransform
            //float y = Mathf.Abs(scrollEndPoint.y);
            //chapters.parent.GetComponent<RectTransform>().sizeDelta = new Vector2(0, y+ 156f*2); //Content의 길이를 30스테이지까지 늘려서 스크롤 길이를 맞춤
        }

        void SetAnswerChallenge()
        {
            Transform chapters = transform.Find("Answer_Challenge/Accordion"); //("Answer_Challenge/Scroll View/Viewport/Content/Chapters")
            Transform buttons;
            var prefab = ResourcesManager.Instance.prefabs["ChallengeAnswer"];
            Debug.Log("prefab : " + prefab);

            int maxPlanet = chapters.childCount; //행성의 개수. 만약 새로운 행성이 추가되면 하이어라키에 Chapter2를 추가
            int maxStage = 0;

            for (int planetIndex = 0; planetIndex < maxPlanet; planetIndex++) //행성의 개수만큼 반복
            {
                //각 행성의 스테이지 개수
                buttons = chapters.GetChild(planetIndex); //.FindChild("Buttons")
                maxStage = 5;
                for (int stageIndex = 0; stageIndex < maxStage; stageIndex++) //행성의 스테이지 개수만큼
                {
                    //button instantiate
                    var stageButton = Instantiate(prefab);
                    stageButton.transform.SetParent(buttons);
                    stageButton.name = "Challenge Stage " + (planetIndex + 1) + "-" + (stageIndex + 1);
                    stageButton.transform.Find("Text_Chapter").GetComponent<Image>().sprite = ResourcesManager.Instance.sprites[(planetIndex + 1) + "_option"];
                    if (((stageIndex + 1) / 10) % 10 > 0) //스테이지 10 이상
                    {
                        stageButton.transform.Find("Text_level (1)").gameObject.SetActive(true);
                        stageButton.transform.Find("Text_level").GetComponent<Image>().sprite = ResourcesManager.Instance.sprites[((stageIndex + 1) / 10) % 10 + "_option"]; //십의자리
                        stageButton.transform.Find("Text_level (1)").GetComponent<Image>().sprite = ResourcesManager.Instance.sprites[(stageIndex + 1) % 10 + "_option"]; //일의자리
                    }
                    else
                    {
                        stageButton.transform.Find("Text_level").GetComponent<Image>().sprite = ResourcesManager.Instance.sprites[(stageIndex + 1) + "_option"];
                    }
                    stageButton.transform.localPosition = new Vector2(0, -77f - (156f * stageIndex));
                    stageButton.transform.localScale = new Vector3(1, 1, 1);
                }
            }

            //Vector2 scrollEndPoint = chapters.GetChild(maxPlanet - 1).FindChild("Buttons").GetChild(maxStage - 1).GetComponent<RectTransform>().localPosition; //마지막 행성의 마지막 스테이지의 RectTransform
            //float y = Mathf.Abs(scrollEndPoint.y);
            //chapters.parent.GetComponent<RectTransform>().sizeDelta = new Vector2(0, y + 156f * 2); //Content의 길이를 30스테이지까지 늘려서 스크롤 길이를 맞춤
        }

        void SetProgressSliders()
        {

        }

        void QuitOption()
        {
            GameObjectAgent.Instance.setActive(gameObject, false);
        }
    }
}