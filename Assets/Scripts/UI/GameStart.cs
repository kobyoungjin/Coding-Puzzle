using UnityEngine;
using System.Collections;

using Robot.Singleton;
using UnityEngine.UI;

namespace Robot.GUI
{
    internal sealed class GameStart : MonoBehaviour
    {
        //GameObject robot;
        GameObject selectedRobot;
        GameObject parts;
        Camera orthographicCamera;
        Vector3 orthographicRotation = new Vector3(44.996f, -44.751f, 0f);

        Transform steps;
        int selectedStep;
        void Start()
        {
            #region find object

            orthographicCamera = GameObjectAgent.Instance.findChild("Camera", "Orthographic Camera").GetComponent<Camera>();

            parts = GameObjectAgent.Instance.findChild("Object", "Parts");
            //robot = GameObjectAgent.Instance.findChild("Object", "Robot");
            selectedRobot = GameObjectAgent.Instance.findChild("Object", "SelectedRobot");

            //var activePart = parts.GetComponent<PartsManager>().ActiveParts;
            var manager = GameObject.Find("Manager");
            var level = GameObject.Find("Level");
            var mainCamera = GameObjectAgent.Instance.getComponent<Camera>("Camera", "Main Camera");
            var planetGuide = GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/PlanetGuide"];
            var selectedMarks = GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/SelectedMarks"].transform;
            steps = GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps"].transform;
            #endregion find object

            #region add event

            GUIAgent.Instance.addListener("UI", "7_GameStart/Space/Back", () =>
            {
                goToBack();
            });
            
            GUIAgent.Instance.addListener("UI", "7_GameStart/Planet/Back", () =>
            {
                GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet"], false, GameManager.Close + GameManager.Delay);
            });

            GUIAgent.Instance.addListener("UI", "7_GameStart/Space/PlanetGuide/Button", () => {
                GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet"], true, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps"], true, GameManager.Close + GameManager.Delay);
                for (int j = 0; j < GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps"].transform.childCount; j++)
                {
                    if (selectedStep == j + 1)
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + (j + 1).ToString()], true, GameManager.Close + GameManager.Delay);
                    else
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + (j + 1).ToString()], false, GameManager.Close + GameManager.Delay);
                }

                Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>//임시
                {
                    GameObjectAgent.Instance.setActive("UI", "7_GameStart/GameStartSound", false);
                    if (PuzzleGame.maxStep == 1 && PuzzleGame.maxStage == 1)
                    {
                        GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage1/ScrollPanel/1"].transform.Find("Hand").gameObject.SetActive(true);
                    }
                });

            });

            if (PlayerPrefs.HasKey("stage") && PlayerPrefs.HasKey("step"))
            {
                Debug.Log("Cash : MaxStage Load");
                PuzzleGame.maxStage = PlayerPrefs.GetInt("stage");
                PuzzleGame.maxStep = PlayerPrefs.GetInt("step");
            }

            var planets = GameObjectAgent.Instance.findChild("UI", "7_GameStart/Space/Planets");
            for(int i = 0; i < planets.transform.childCount; i++)
            {
                var planet = planets.transform.GetChild(i).gameObject;
                int numOfStep = i + 1;

                GUIAgent.Instance.addListener("UI", "7_GameStart/Space/Planets/" + planet.name, () =>
                {
                    if(selectedMarks.GetChild(numOfStep - 1).gameObject.activeSelf == false)
                    {
                        OffSelectedMarks();
                        selectedMarks.GetChild(numOfStep - 1).gameObject.SetActive(true);
                        planetGuide.SetActive(true);
                        GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/Guide"].SetActive(false);
                        
                        GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/Planets/" + planet.name].GetComponent<UnityEngine.UI.Button>().enabled = false;
                        if(selectedStep != -1)
                            GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/Planets"].transform.GetChild(selectedStep - 1).GetComponent<UnityEngine.UI.Button>().enabled = true;
                        selectedStep = numOfStep;
                    }
                });

                planet.GetComponent<Animator>().enabled = false;

                if (PuzzleGame.maxStep < numOfStep) // maxStep 초과면 잠금, 이하면 열림
                {
                    planet.GetComponent<Button>().enabled = false;
                    planet.GetComponent<Image>().color = new Color(0.4f, 0.4f, 0.4f, 1.0f);
                }
                else
                {
                    if(PuzzleGame.maxStep == numOfStep)
                    {
                        planet.GetComponent<Animator>().enabled = true;
                    }
                    planet.GetComponent<Button>().enabled = true;
                    planet.GetComponent<Image>().color = Color.white;

                }
            }

            for(int i = 0; i < steps.childCount; i++)
            {
                var step = steps.GetChild(i).transform.Find("ScrollPanel").gameObject;
                int numOfStep = i + 1;

                for(int j = 0; j < step.transform.childCount; j++) //스테이지 수
                {
                    var stage = step.transform.GetChild(j).gameObject;
                    int numOfStage = j + 1;

                    GUIAgent.Instance.addListener("UI", "7_GameStart/Planet/Steps/Stage" + numOfStep.ToString() + "/ScrollPanel/" + numOfStage.ToString(), () => {
                        if (GameManager.isTranslate) return;

                        LogSave.Trace(", [" + selectedRobot.transform.GetChild(0).name.Split('_')[1] + "], [Step " + numOfStep + ", Stage " + numOfStage + "], [Enter] ");
                        Ingame.stageTryCount = 0;
                        Ingame.getStageNumber = numOfStage;
                        Ingame.getStepNumber = numOfStep ;
                        Ingame.isChallenge = false;
                        

                        #region 고쳐야할 부분
                        if (true)
                        {
                            PuzzleGame.stage = numOfStage;
                            PuzzleGame.step = numOfStep;
                        }
                        #endregion

                        GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                        GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);

                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame"], true, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame"], true, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Bg"], true, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/Money"], false, GameManager.Close + GameManager.Delay);

                        if (numOfStage == 1 && PuzzleGame.maxStage == 1 && numOfStep == 1 && PuzzleGame.maxStep == 1)
                        {
                            GUIAgent.Instance.GuiObjects["UI/3_Ingame/Tutorial/Step1"].SetActive(true);
                            GUIAgent.Instance.GuiObjects["UI/3_Ingame/Tutorial/Step2"].SetActive(false);

                            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Tutorial"], true, GameManager.Close + GameManager.Delay);
                            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Button_Hints"], true, GameManager.Close + GameManager.Delay);
                        }
                        else if (numOfStage == 2 && PuzzleGame.maxStage == 2 && numOfStep == 1 && PuzzleGame.maxStep == 1 && PlayerPrefs.GetInt("2stage") == 0)
                        {
                            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Tutorial"], true, GameManager.Close + GameManager.Delay);

                            GUIAgent.Instance.GuiObjects["UI/3_Ingame/Tutorial/Step1"].SetActive(false);
                            GUIAgent.Instance.GuiObjects["UI/3_Ingame/Tutorial/Step2"].SetActive(true);
                            PlayerPrefs.SetInt("2stage", 1);
                            PlayerPrefs.Save();
                        }
                        else {
                            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Tutorial"], false, GameManager.Close + GameManager.Delay);
                            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Button_Hints"], false, GameManager.Close + GameManager.Delay);
                        }

                        Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
                        {
                            GameObjectAgent.Instance.setActive(level, true);
                            GameObjectAgent.Instance.setActive(manager, true);

                            manager.GetComponent<PuzzleGame>().init();

                            GameObjectAgent.Instance.delaySetActive("Light", "Ingame", true, GameManager.Close + GameManager.Delay);

                            mainCamera.enabled = false;
                            orthographicCamera.enabled = true;
                            //orthographicCamera.transform.rotation = Quaternion.Euler(orthographicRotation);
                        });
                    });

                    GUIAgent.Instance.addListener("UI", "7_GameStart/Planet/Steps/Stage" + numOfStep.ToString() + "/ScrollPanel/" + numOfStage.ToString() + "/60Coin", () => {

                        Money money = GUIAgent.Instance.GuiObjects["UI/Money"].GetComponent<Money>();
                        money.AddMoney(60);
                        money.init();

                    });

                    //숫자 셋팅
                    var numberImage = stage.transform.GetChild(0);
                    //if(numOfStage >= 10)
                    //{
                        int digit = (int)Mathf.Log10(numOfStage) + 1;
                        while(numberImage.childCount < digit) {
                            Instantiate(numberImage.GetChild(0).gameObject, numberImage);
                        }
                        int number = numOfStage;
                        for(int k = digit - 1; k >= 0; k--)
                        {
                            var image = numberImage.GetChild(k).GetComponent<Image>();
                        image.gameObject.SetActive(true);
                            if(PuzzleGame.maxStep > numOfStep || (PuzzleGame.maxStep == numOfStep && PuzzleGame.maxStage > numOfStage))
                                image.sprite = ResourcesManager.Instance.sprites[number % 10 + "-g"];
                            else
                                image.sprite = ResourcesManager.Instance.sprites[number % 10 + "-y"];
                            number /= 10;
                        }
                   // }

                    if (PuzzleGame.maxStep == numOfStep && PuzzleGame.maxStage == numOfStage)//스테이지 목록에서 maxStage 이상이면 잠금, maxStage 미만이면 별 on, 동일하면 파란색
                    {
                        stage.GetComponent<UnityEngine.UI.Button>().enabled = true;
                        //stage.GetComponent<Animator>().enabled = true;
                        stage.GetComponent<UnityEngine.UI.Image>().sprite = ResourcesManager.Instance.sprites["Stage_star_on"];
                        stage.transform.GetChild(0).gameObject.SetActive(true);
                    }
                    else if(PuzzleGame.maxStep > numOfStep ||(PuzzleGame.maxStep == numOfStep && PuzzleGame.maxStage > numOfStage))
                    {
                        stage.GetComponent<UnityEngine.UI.Button>().enabled = true;
                        stage.GetComponent<UnityEngine.UI.Image>().sprite = ResourcesManager.Instance.sprites["Stage_star_on"];
                        stage.transform.GetChild(0).gameObject.SetActive(true);
                    }
                }
            }

            #region 스테이지 1개일 때 사용했던 구문
            /*
            var parent = GameObjectAgent.Instance.findChild("UI", "7_GameStart/Planet/Steps/Stage1/ScrollPanel"); //여기서 stage + i 해야할 듯..
            for (int i = 0; i < parent.transform.childCount; i++)
            {
                var stage = parent.transform.GetChild(i).gameObject;
                int numOfStage = i + 1;

                GUIAgent.Instance.addListener("UI", "7_GameStart/Stage/ScrollPanel/" + (i + 1).ToString(), () =>
                {
                    if (GameManager.isTranslate) return;

                    LogSave.Trace(", [" + selectedRobot.transform.GetChild(0).name.Split('_')[1] + "], [Stage " + numOfStage + "], [Enter] ");
                    Ingame.stageTryCount = 0;
                    Ingame.getStageNumber = numOfStage;
                    Ingame.isChallenge = false;

                    #region 고쳐야할 부분
                    if (true)
                    {
                        PuzzleGame.stage = numOfStage;
                        PuzzleGame.step = 1;
                    }
                    #endregion

                    GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                    GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);

                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Bg"], true, GameManager.Close + GameManager.Delay);

                    if (numOfStage == 1 && PuzzleGame.maxStage == 1)
                    {
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Tutorial"], true, GameManager.Close + GameManager.Delay);
                        GUIAgent.Instance.GuiObjects["UI/3_Ingame/Tutorial"].GetComponent<Animator>().enabled = true;
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Button_Hints"], true, GameManager.Close + GameManager.Delay);
                    }

                    Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
                    {
                        GameObjectAgent.Instance.setActive(level, true);
                        GameObjectAgent.Instance.setActive(manager, true);

                        manager.GetComponent<PuzzleGame>().init();

                        mainCamera.enabled = false;
                        orthographicCamera.enabled = true;
                        //orthographicCamera.transform.rotation = Quaternion.Euler(orthographicRotation);
                    });
                });

                if (PuzzleGame.maxStage == i + 1) //스테이지 목록에서 maxStage 이상이면 잠금, maxStage 미만이면 별 on, 동일하면 파란색
                {
                    stage.GetComponent<UnityEngine.UI.Button>().enabled = true;
                    stage.GetComponent<Animator>().enabled = true;
                    stage.GetComponentInChildren<Text>().enabled = true;
                }
                else if (PuzzleGame.maxStage > i)
                {
                    stage.GetComponent<UnityEngine.UI.Button>().enabled = true;
                    stage.GetComponent<UnityEngine.UI.Image>().sprite = ResourcesManager.Instance.sprites["Stage_star_on"];
                    stage.GetComponentInChildren<Text>().enabled = true;
                }
            }
            */
            #endregion 스테이지 1개일 때 사용했던 구문

            GUIAgent.Instance.addListener("UI", "7_GameStart/Space/PlanetGuide/Button", () =>
            {

            });

            #endregion add event

            #region set active

            orthographicCamera.enabled = false;
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet"], false);
            GameObjectAgent.Instance.setActive(gameObject, false);

            #endregion set active
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                goToBack();
            }

            if (steps.gameObject.activeSelf)
            {
                for(int i = 0; i < steps.childCount; i++)
                {
                    if (steps.GetChild(i).gameObject.activeSelf)
                    {
                        if(steps.GetChild(i).Find("ScrollPanel").GetComponent<RectTransform>().anchoredPosition.x > 1208.9f * 0.7f)
                        {
                            GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Arrow"].transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);
                        }
                        if (steps.GetChild(i).Find("ScrollPanel").GetComponent<RectTransform>().anchoredPosition.x < -1208.9f * 0.7f)
                        {
                            GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Arrow"].transform.rotation = Quaternion.Euler(0.0f, 0.0f, 180.0f);
                        }

                        break;
                    }
                }
            }
        }
        private void OnEnable()
        {
            GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage1/ScrollPanel/1"].transform.Find("Hand").gameObject.SetActive(false);

            if (PuzzleGame.maxStep == 1 && PuzzleGame.maxStage == 1)
            {
                GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/Guide"].SetActive(true);
                if(GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage1"].activeSelf)
                {
                    GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage1/ScrollPanel/1"].transform.Find("Hand").gameObject.SetActive(true);
                }
                else
                {
                    GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage1/ScrollPanel/1"].transform.Find("Hand").gameObject.SetActive(false);
                }
            }
            else
            {
                GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/Guide"].SetActive(false);
                GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage1/ScrollPanel/1"].transform.Find("Hand").gameObject.SetActive(false);

            }
            OffSelectedMarks();
            GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/PlanetGuide"].SetActive(false);

            selectedStep = -1;
        }

        internal void init()
        {
            GameObjectAgent.Instance.delaySetActive(selectedRobot, true, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive(parts, false, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive(gameObject, true, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet"], false, GameManager.Close + GameManager.Delay);
            GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Button/Play"].GetComponent<Button>().enabled = true;
        }

        void ShowSelectedRobotInLobby()
        {
            //var dummyBot = GameObjectAgent.Instance.findChild("Background", "1_Lobby/DummyBot");

            Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
            {
                //창고에서 선택된 로봇이 있다면 그 로봇을 보임
                if (selectedRobot.transform.childCount > 0) //문제점 : 선택한 로봇이 있어도 0개로 뜸
                {
                    //GameObjectAgent.Instance.delaySetActive(dummyBot, false);
                    GameObjectAgent.Instance.delaySetActive(selectedRobot, true);
                    selectedRobot.transform.localPosition = new Vector3(-3f, -1f, -4f); //로봇마다 다 위치가 다름. localposition 으로도 해보기
                    selectedRobot.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
                    selectedRobot.transform.GetChild(0).localPosition = new Vector3(1.7f, -2.4f, 3f);
                    selectedRobot.transform.GetChild(0).localRotation = Quaternion.Euler(0f, 330f, 0f);
                    //selectedRobot.transform.Translate(0,-3.5f,0);
                }

                //창고에서 선택된 로봇이 없다면 더미 로봇을 보임
                else
                {
                    //GameObjectAgent.Instance.delaySetActive(dummyBot, true);
                    GameObjectAgent.Instance.delaySetActive(selectedRobot, false);
                }
            });
        }

        void goToBack()
        {
            if (GameManager.isTranslate) return;

            var level = GameObject.Find("Level");
            var mainCamera = GameObjectAgent.Instance.getComponent<Camera>("Camera", "Main Camera");


            GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
            GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame"], false, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame"], false, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby"], true, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/1_Lobby"], true, GameManager.Close + GameManager.Delay);
            //GameObjectAgent.Instance.delaySetActive(selectedRobot, false, GameManager.Close + GameManager.Delay);
           // GameObjectAgent.Instance.delaySetActive(level, false, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive("Light", "Ingame", false, GameManager.Close + GameManager.Delay);

            //GUIAgent.Instance.GuiObjects["UI/7_GameStart/Earth"].GetComponent<UnityEngine.UI.Button>().enabled = true;
            //행성 버튼 조작
            var planets = GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/Planets"].gameObject;
            for(int i = 0; i < planets.transform.childCount; i++)
            {
                int numOfStep = i + 1;
                if(numOfStep <= PuzzleGame.maxStep)
                {
                    var planet = planets.transform.GetChild(i);
                    planet.GetComponent<Button>().enabled = true;
                }
            }

            GameObject.Find("Camera/Main Camera").GetComponent<HighlightingSystem.HighlightingRenderer>().enabled = true;
            //ShowSelectedRobotInLobby();

            GameObjectAgent.Instance.delaySetActive("Light", "Base", true, GameManager.Close + GameManager.Delay);
            Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
            {
                mainCamera.enabled = true;
                orthographicCamera.enabled = false;
                //selectedRobot.transform.position = Vector3.zero;
                selectedRobot.transform.GetChild(0).localScale = Vector3.one;
            });
        }

        void OffSelectedMarks()
        {
            var selectedMarks = GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/SelectedMarks"].transform;
            for(int i = 0; i < selectedMarks.childCount; i++)
            {
                selectedMarks.GetChild(i).gameObject.SetActive(false);
            }
        }

    } // class GameStart

} // namespace Robot.GUI