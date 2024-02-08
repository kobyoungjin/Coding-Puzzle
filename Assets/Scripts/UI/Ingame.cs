using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using UnityEngine.UI;
using Robot.Singleton;

namespace Robot.GUI
{
    internal class Ingame : MonoBehaviour
    {
        enum PageName
        {
            GamePlay,
            ARCamera
        }

        GameObject selected;
        public static int stageTryCount;
        public static int getStageNumber;
        public static int getStepNumber;
        public static bool isChallenge = false;
        private bool isTranslation = false;

        //IEnumerator aroundView(Camera orthographicCamera, Vector3 target, float dragDistance)
        //{
        //    while (true)
        //    {
        //        orthographicCamera.transform.RotateAround(target, Vector3.up, dragDistance * Time.deltaTime);

        //        yield return null;
        //    }
        //}

        WebCamHelper webCamHelper = null;

        //float currentPressedTime = 0.0f;
        //[SerializeField]
        //float maxPressedTime = 0.50f;
        PageName currentPage = PageName.GamePlay;
        /*
       // const float fixedTimeStep = 0.02f;


        //private void FixedUpdate()
        //{
        //    if (Input.GetMouseButton(0))
        //    {
        //        currentPressedTime += fixedTimeStep;
        //    }
        //    else //if (Input.GetMouseButtonUp(0))
        //    {
        //        Invoke("resetPressedTime", 0.25f);
        //      //  print("up");
        //    }

        //}

        //private void OnMouseDrag()
        //{
        //    currentPressedTime += Time.deltaTime;
        //}

        //private void OnMouseUp()
        //{
        //    currentPressedTime = 0.0f;
        //}

        //private void resetPressedTime()
        //{
        //    currentPressedTime = 0.0f;
        //}
        */


        //bool isPressedLong()
        //{
        //    return currentPressedTime >= maxPressedTime;
        //}

        void changeToARCamera()
        {
            //webCamHelper.startAR();
            webCamHelper.changeToWebCamMode();
            currentPage = PageName.ARCamera;
        }

        void changeToGamePlay()
        {
            //webCamHelper.stopAR(selected);
            webCamHelper.returnToGameMode(selected);
            currentPage = PageName.GamePlay;
        }


        bool isPaused = false;
        bool isOption = false;

        private void OnApplicationPause(bool pause)
        {
            //changeToGamePlay();
        }
        private void OnApplicationQuit()
        {
            //changeToGamePlay();
        }


        void Start()
        {

            #region find object


            PlayerPrefs.SetInt("step", 20);
            PlayerPrefs.SetInt("stage", 8);
            PlayerPrefs.SetInt("2stage", 0);
           
            var selectedRobot = GameObjectAgent.Instance.findChild("Object", "SelectedRobot");
            var parts = GameObjectAgent.Instance.findChild("Object", "Parts");
            var robot = GameObjectAgent.Instance.findChild("Object", "Robot");
            var table = GameObjectAgent.Instance.findChild("Object", "Table");
            var level = GameObject.Find("Level");
            var manager = GameObject.Find("Manager");
            var mainCamera = GameObjectAgent.Instance.findChild("Camera", "Main Camera").GetComponent<Camera>();
            var orthographicCamera = GameObjectAgent.Instance.findChild("Camera", "Orthographic Camera").GetComponent<Camera>();
            //var orthographicRotation = new Vector3(44.996f, -44.751f, 0f);
            var light = GameObjectAgent.Instance.findChild("Light", "Base");
            var lightOfIngame = GameObjectAgent.Instance.findChild("Light", "Ingame");
            var lightOfChallenge = GameObjectAgent.Instance.findChild("Light", "Ingame_Challenge");

            var baseArMain = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/ArMain"];
            var baseMain = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Main"];
            var baseG1 = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/G1"];
            var baseG2 = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/G2"];
            var basetemp = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Temp_position"];
            var gameStart = GameObjectAgent.Instance.getComponent<GameStart>("UI", "7_GameStart");
            var money = GameObjectAgent.Instance.findChild("UI", "Money");

            var prefab = ResourcesManager.Instance.prefabs["panel"];
            var spriteOfIndicatorChange = ResourcesManager.Instance.sprites["indicator_change"];
            var spriteOfIndicatorBetween = ResourcesManager.Instance.sprites["indicator_between"];

            var indictorChange = GUIAgent.Instance.createSub(prefab, new Vector2(0, -1200), spriteOfIndicatorChange, "IndicatorChange", GUIAgent.Instance.GuiObjects["UI/3_Ingame"], true);
            var indictorBetween = GUIAgent.Instance.createSub(prefab, new Vector2(0, -1200), spriteOfIndicatorBetween, "IndicatorBetween", GUIAgent.Instance.GuiObjects["UI/3_Ingame"], true);

            webCamHelper = GameObject.Find("WebCam Objects").GetComponent<WebCamHelper>();
            if (PlayerPrefs.HasKey("freadFromAR")) PlayerPrefs.DeleteKey("readFromAR");
            // webCamHelper.returnToGameMode();

            Vector3 startPoint = Vector3.zero;

            

            #endregion find object           
            #region add event
            {
                #region 배경드래그
                //EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Bg"], EventTriggerType.BeginDrag, () =>
                //{
                //    //setStartPoint
                //    startPoint = orthographicCamera.ScreenToWorldPoint(Input.GetTouch(0).position);
                //    Debug.Log(startPoint);
                //});

                //EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Bg"], EventTriggerType.Drag, () => //배경 드래그 시 
                //{
                //    //aroundView
                //    Vector3 currentPoint = Input.GetTouch(0).position;
                //    float dragDistance = Vector3.Distance(startPoint, currentPoint);
                //    Debug.Log(dragDistance);

                //    StartCoroutine(aroundView(orthographicCamera, selectedRobot.transform.GetChild(0).position, dragDistance));
                //});
                #endregion 배경드래그



                // ARCamera > GamePlay
                EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/ArMain"], EventTriggerType.PointerUp, () =>
                {
                    if (currentPage == PageName.ARCamera && isTranslation == false)
                    {
                        StartCoroutine(internalDelayChangeGameMode(GameManager.Close + GameManager.Delay));

                    }
                });

                /*EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["0_Transition/Top_AR/Exit_AR"], EventTriggerType.PointerUp, () =>
                {
                    if (currentPage == PageName.ARCamera && isTranslation == false)
                    {
                        StartCoroutine(internalDelayChangeGameMode(GameManager.Close + GameManager.Delay));

                    }
                });*/

                EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Main"], EventTriggerType.PointerDown, () =>
                {
                    if (currentPage == PageName.GamePlay && isTranslation == false)
                    {
                        activeMain();
                    }
                });

                EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Main_camera"], EventTriggerType.PointerDown, () =>
                {
                    if (currentPage == PageName.GamePlay && isTranslation == false)
                    {
                        activeCam();
                    }
                });

                EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Tutorial/Step1/Main_camera"], EventTriggerType.PointerDown, () =>
                {
                    if (currentPage == PageName.GamePlay && isTranslation == false)
                    {
                        activeCam();
                    }

                    Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () => {
                        Transform tutorial = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Tutorial"].transform;
                        Transform step1 = tutorial.Find("Step1");
                        step1.Find("Robot").gameObject.SetActive(true);
                        step1.Find("TextBox").gameObject.SetActive(true);
                        step1.Find("TextBox (4)").gameObject.SetActive(false);
                        step1.Find("TextBox (5)").gameObject.SetActive(false);
                        tutorial.gameObject.SetActive(false);
                        GUIAgent.Instance.GuiObjects["UI/3_Ingame/Tutorial/Step1/Main_camera"].SetActive(false);
                    });
                });

                EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning/ARMask/PictureButton"], EventTriggerType.PointerDown, () =>
                {
                    GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning"].GetComponent<Animator>().SetTrigger("Scanning");
                    GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning"].GetComponent<Animator>().SetBool("IsReady", false);
                    GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning"].GetComponent<Animator>().SetBool("IsScanning", true);

                    webCamHelper.StopAR();
                });

                EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning/Complete/NextBT"], EventTriggerType.PointerDown, () =>
                {
                    if (currentPage == PageName.ARCamera && isTranslation == false)
                    {

                        var result = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning/Result"].transform;
                        StartCoroutine(internalDelayChangeGameMode(GameManager.Close + GameManager.Delay));
                        //GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning"].GetComponent<Animator>().SetBool("IsScanning", false);
                        Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, ()=> {
                            GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning"].GetComponent<Animator>().SetBool("IsComplete", false);
                            returnResult();
                            });
                    }
                });

                EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning/Complete/RetryBT"], EventTriggerType.PointerDown, () => {
                    GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning"].GetComponent<Animator>().SetTrigger("Retry");
                    GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning"].GetComponent<Animator>().SetBool("IsReady", false);
                    GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning"].GetComponent<Animator>().SetBool("IsScanning", false);
                    GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning"].GetComponent<Animator>().SetBool("IsComplete", false);

                    clearResult();
                    webCamHelper.PlayAR();
                });

                EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning/BackBT"], EventTriggerType.PointerUp, () =>
                {
                    Animator animator = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning"].GetComponent<Animator>();
                    if (animator.GetBool("IsScanning") || animator.GetBool("isComplete")) return;

                    if (currentPage == PageName.ARCamera && isTranslation == false)
                    {
                        StartCoroutine(internalDelayChangeGameMode(GameManager.Close + GameManager.Delay));
                    }
                    returnResult();
                });

                //EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Main"], EventTriggerType.PointerDown, () =>
                //{
                //    currentPressedTime = Time.time;
                //});

                EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Main"], EventTriggerType.PointerUp, () =>
                {
                    //currentPressedTime = Time.time - currentPressedTime;

                    //if (/*isPressedLong() &&*/ currentPage == PageName.ARCamera)
                    //    changeToGamePlay();
                    //// 하드코딩 나중에 수정
                    //else if (currentPage == PageName.GamePlay)
                    //    changeToARCamera();

                    // currentPressedTime = 0.0f;
                });


                // GamePlay > ARCamera
                EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/G1"], EventTriggerType.PointerDown, () =>
                {
                    if (currentPage == PageName.GamePlay && isTranslation == false)
                    {
                        activeG1();
                    }
                });

                EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/G1_camera"], EventTriggerType.PointerDown, () =>
                {
                    if (currentPage == PageName.GamePlay && isTranslation == false)
                    {
                        activeG1Cam();
                    }
                });

                //EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/G1"], EventTriggerType.PointerDown, () =>
                //{
                //    currentPressedTime = Time.time;
                //});

                EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/G1"], EventTriggerType.PointerUp, () =>
                {
                    //// currentPressedTime = Time.time - currentPressedTime;

                    // if (/*isPressedLong() &&*/ currentPage == PageName.ARCamera)
                    //     changeToGamePlay();
                    // // 하드코딩 나중에 수정
                    // else if (currentPage == PageName.GamePlay)
                    //     changeToARCamera();

                    //// currentPressedTime = 0.0f;
                });


                // GamePlay > ARCamera
                EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/G2"], EventTriggerType.PointerDown, () =>
                {
                    if (currentPage == PageName.GamePlay && isTranslation == false)
                    {
                        activeG2();
                    }
                });

                EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/G2_camera"], EventTriggerType.PointerDown, () =>
                {
                    if (currentPage == PageName.GamePlay && isTranslation == false)
                    {
                        activeG2Cam();
                    }
                });

                //EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/G2"], EventTriggerType.PointerDown, () =>
                //{
                //    currentPressedTime = Time.time;
                //});

                EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/G2"], EventTriggerType.PointerUp, () =>
                {
                    //currentPressedTime = Time.time - currentPressedTime;

                    //if (/*isPressedLong() &&*/ currentPage == PageName.ARCamera)
                    //    changeToGamePlay();
                    //// 하드코딩 나중에 수정
                    //else if (currentPage == PageName.GamePlay)
                    //    changeToARCamera();

                    //currentPressedTime = 0.0f;
                });

                GUIAgent.Instance.addListener("UI", "3_Ingame/Top/GameSpeed", () =>
                {
                    switch (PuzzleGame.inGameSpeed)
                    {
                        case 1f:
                            PuzzleGame.inGameSpeed = 2f;
                            break;
                        case 2f:
                            PuzzleGame.inGameSpeed = 3f;
                            break;
                        case 3f:
                            PuzzleGame.inGameSpeed = 1f;
                            break;
                    }
                    GameObject.Find("GameSpeedText").GetComponent<Text>().text = "X"+(int)PuzzleGame.inGameSpeed;
                    Time.timeScale = PuzzleGame.inGameSpeed;
                });

                GUIAgent.Instance.addListener("UI", "3_Ingame/Top/Option", () =>
                {
                    GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Pause"], true);
                });

                GUIAgent.Instance.addListener("UI", "3_Ingame/Pause/Button/Cancel", () =>
                {
                    GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Pause"], false);
                });

                GUIAgent.Instance.addListener("UI", "3_Ingame/Pause/Button/Exit", () => //게임도중 설정 - 그만하기
                {
                    level.GetComponent<Level>().resetEffect();

                    Time.timeScale = 1;

                    for(int i = 0; i < GUIAgent.Instance.GuiObjects["UI/3_Ingame/SoundSelect"].transform.childCount; i++)
                    {
                        GUIAgent.Instance.GuiObjects["UI/3_Ingame/SoundSelect"].transform.GetChild(i).gameObject.SetActive(false); // IngameBGM off
                    }

                    
                    if (isChallenge == true)
                    {
                        clearBase();
                        GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Button/Play", ResourcesManager.Instance.sprites["bt_play"]);
                        GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                        GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(selectedRobot, true, GameManager.Close + GameManager.Delay);

                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby"], true, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/1_Lobby"], true, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame"], false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame"], false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/8_Mission"], true, GameManager.Close + GameManager.Delay);

                        GameObjectAgent.Instance.delaySetActive(level, false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive("Light", "Ingame", false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive("Light", "Ingame_Challenge", false, GameManager.Close + GameManager.Delay);

                        for(int i = 0; i < getStepNumber; i++)
                        {
                            GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/Planets"].transform.GetChild(i).GetComponent<Button>().enabled = true;
                        }
                       // GUIAgent.Instance.GuiObjects["UI/7_GameStart/Earth"].GetComponent<UnityEngine.UI.Button>().enabled = true;

                        GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Button/Play"].GetComponent<UnityEngine.UI.Button>().enabled = true;
                        GameObject.Find("Camera/Main Camera").GetComponent<HighlightingSystem.HighlightingRenderer>().enabled = true;

                        GameObjectAgent.Instance.delaySetActive("Light", "Base", true, GameManager.Close + GameManager.Delay);
                        Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
                        {
                            mainCamera.enabled = true;
                            orthographicCamera.enabled = false;
                            selectedRobot.transform.GetChild(0).localScale = Vector3.one;
                        });

                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Pause"], false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/Money"], true, GameManager.Close + GameManager.Delay);
                    }
                    else
                    {
                        LogSave.Trace(", [" + selectedRobot.transform.GetChild(0).name.Split('_')[1] + "], [Step " + getStepNumber + ", Stage " + getStageNumber + "], [Out] ");
                        clearBase();
                        GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Button/Play", ResourcesManager.Instance.sprites["bt_play"]);
                        GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                        GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(selectedRobot, true, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart"], true, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + getStepNumber], true, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Pause"], false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Top"], true, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom"], true, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Tutorial"], false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Button_Hints"], false, GameManager.Close + GameManager.Delay);

                        GameObjectAgent.Instance.delaySetActive(level, false, GameManager.Close + GameManager.Delay);
                        
                        GameObjectAgent.Instance.delaySetActive("Light", "Ingame", true, GameManager.Close + GameManager.Delay);
                        GameObject.Find("Camera/Main Camera").GetComponent<HighlightingSystem.HighlightingRenderer>().enabled = true;
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/Money"], true, GameManager.Close + GameManager.Delay);
                        
                        money.GetComponent<Money>().init();
                    }
                });

                GUIAgent.Instance.addListener("UI", "3_Ingame/Pause/Button/Main", () => //로비로 돌아가기
                {
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/Money"], true, GameManager.Close + GameManager.Delay);
                    Time.timeScale = 1;
                    
                    money.GetComponent<Money>().init();

                    goToLobby();
                    /*GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Button/Play", ResourcesManager.Instance.sprites["bt_play"]);
                    GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                    clearBase();
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Pause"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Clear"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart"], false, GameManager.Close + GameManager.Delay);

                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/1_Lobby"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Clear"], false, GameManager.Close + GameManager.Delay);

                    GameObjectAgent.Instance.delaySetActive(level, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive("Light", "Ingame_Challenge", false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive("Light", "Ingame", false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive("Light", "Base", true, GameManager.Close + GameManager.Delay);
                    GUIAgent.Instance.GuiObjects["UI/7_GameStart/Earth"].GetComponent<UnityEngine.UI.Button>().enabled = true;

                    GameObject.Find("Camera/Main Camera").GetComponent<HighlightingSystem.HighlightingRenderer>().enabled = true;

                    Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
                    {
                        mainCamera.enabled = true;
                        orthographicCamera.enabled = false;
                        selectedRobot.transform.GetChild(0).localScale = Vector3.one;
                    });
                    */

                });

                GUIAgent.Instance.addListener("UI", "3_Ingame/NextUpdateInfo/UpdatePanel", () => //업데이트를 기대해주세요 - 임시 UI 추후 삭제
                {
                    goToLobby();
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/NextUpdateInfo"], false, GameManager.Close + GameManager.Delay);
                });

                GUIAgent.Instance.addListener("UI", "3_Ingame/Pause/Button/Sound", () =>
                {
                    GameObjectAgent.Instance.setActive(GameObjectAgent.Instance.findChild("UI", "4_Option"), true);
                    isOption = true;
                });

                var puzzleGame = manager.GetComponent<PuzzleGame>();
                GUIAgent.Instance.addListener("UI", "3_Ingame/Pause/Button/Replay", () =>
                {
                    GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Pause"], false);
                    puzzleGame.init();
                    clearBase();
                });

                GUIAgent.Instance.addListener("UI", "3_Ingame/Bottom/Button/Play", () =>
                {
                    var sprite = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Button/Play"].GetComponent<UnityEngine.UI.Image>().sprite;

                    if (sprite.Equals(ResourcesManager.Instance.sprites["bt_play"]))
                    {
                        stageTryCount++;
                        GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Button/Play", ResourcesManager.Instance.sprites["bt_stop"]);
                        puzzleGame.play();

                        LogSave.Trace(", [" + selectedRobot.transform.GetChild(0).name.Split('_')[1] + "], [Stage " + getStageNumber + "], [Play] ");
                    }
                    else
                    {
                        GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Button/Play", ResourcesManager.Instance.sprites["bt_play"]);
                        puzzleGame.init();

                        LogSave.Trace(", [" + selectedRobot.transform.GetChild(0).name.Split('_')[1] + "], [Stage " + getStageNumber + "], [Stop] ");
                    }
                });

                GUIAgent.Instance.addListener("UI", "3_Ingame/Clear/Bottom/Button/Next", () => //클리어 화면에서 다음미션 누를경우
                {
                    getStageNumber++;
                    if(getStageNumber > GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + getStepNumber + "/ScrollPanel"].transform.childCount)
                    {
                        getStageNumber = 1;
                        getStepNumber++;
                    }

                    LogSave.Trace(", [" + selectedRobot.transform.GetChild(0).name.Split('_')[1] + "], [Step " + getStageNumber + ", Stage " + getStageNumber + "], [Enter] ");
                    stageTryCount = 0;
                    GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();

                    if(PuzzleGame.stage > GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + PuzzleGame.step + "/ScrollPanel"].transform.childCount) //작동 확인하기
                    {
                        PuzzleGame.step++;
                        PuzzleGame.stage = 1;
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + (PuzzleGame.step - 1)], false, GameManager.Close + GameManager.Delay);
                        if(PuzzleGame.step < GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps"].transform.childCount)
                            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + PuzzleGame.step], true, GameManager.Close + GameManager.Delay);
                    }

                    if (PuzzleGame.step > GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps"].transform.childCount) //행성 선택으로 넘어가기
                    {
                        clearBase();
                        GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);

                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Clear"], false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Top"], true, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom"], true, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart"], true, GameManager.Close + GameManager.Delay);
                       // GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/Planets/1_Desert"], true, GameManager.Close + GameManager.Delay);
                        //GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart/Stage"], false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet"], false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(light, false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(lightOfIngame, true, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(lightOfChallenge, false, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(level, false, GameManager.Close + GameManager.Delay);
                        //GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/Planets/1_Desert"].GetComponent<UnityEngine.UI.Button>().enabled = true;
                        GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Button/Play", ResourcesManager.Instance.sprites["bt_play"]);
                        gameStart.init();
                        return;
                    }

                    GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Button/Play", ResourcesManager.Instance.sprites["bt_play"]);
                    GameObjectAgent.Instance.delaySetActive(light, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(lightOfIngame, true, GameManager.Close + GameManager.Delay);

                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Clear"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Top"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Clear"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Bg"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Button_Hints"], false, GameManager.Close + GameManager.Delay);


                    Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
                    {
                        orthographicCamera.enabled = true;
                        //orthographicCamera.transform.rotation = Quaternion.Euler(orthographicRotation);
                        mainCamera.enabled = false;

                        GameObjectAgent.Instance.setActive(level, true);
                        GameObjectAgent.Instance.setActive(manager, true);

                        manager.GetComponent<PuzzleGame>().init();
                        for (int i = 0; i < selectedRobot.transform.GetChild(0).childCount; i++)
                            AnimationAgent.Instance.setInteger(selectedRobot.transform.GetChild(0).GetChild(i).name, "State", 0);
                    });

                    clearBase();
                });

                GUIAgent.Instance.addListener("UI", "3_Ingame/Clear/Bottom/Button/Back", () =>
                {
                    PuzzleGame.stage = getStageNumber;

                    LogSave.Trace(", [" + selectedRobot.transform.GetChild(0).name.Split('_')[1] + "], [Stage " + getStageNumber + "], [Restart] ");
                    stageTryCount = 0;
                    GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();

                    GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Button/Play", ResourcesManager.Instance.sprites["bt_play"]);
                    GameObjectAgent.Instance.delaySetActive(light, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(lightOfIngame, true, GameManager.Close + GameManager.Delay);

                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Button_Hints"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Clear"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Top"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Clear"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Bg"], true, GameManager.Close + GameManager.Delay);

                    Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
                    {
                        orthographicCamera.enabled = true;
                        //orthographicCamera.transform.rotation = Quaternion.Euler(orthographicRotation);
                        mainCamera.enabled = false;

                        GameObjectAgent.Instance.setActive(level, true);
                        GameObjectAgent.Instance.setActive(manager, true);

                        manager.GetComponent<PuzzleGame>().init();
                        money.GetComponent<Money>().init();
                        for (int i = 0; i < selectedRobot.transform.GetChild(0).childCount; i++)
                            AnimationAgent.Instance.setInteger(selectedRobot.transform.GetChild(0).GetChild(i).name, "State", 0);
                    });

                    clearBase();
                });

                GUIAgent.Instance.addListener("UI", "3_Ingame/Clear/Bottom/Button/Exit", () =>
                {
                    LogSave.Trace(", [" + selectedRobot.transform.GetChild(0).name.Split('_')[1] + "], [Step " + getStepNumber + ", Stage " + getStageNumber + "], [Out] ");
                    GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Button/Play"].GetComponent<UnityEngine.UI.Button>().enabled = true;

                    GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + getStepNumber], true, GameManager.Close + GameManager.Delay);

                    GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(selectedRobot, true, GameManager.Close + GameManager.Delay);

                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Clear"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Clear"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Top"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Button_Hints"], false, GameManager.Close + GameManager.Delay);


                    GameObjectAgent.Instance.delaySetActive(light, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(lightOfIngame, true, GameManager.Close + GameManager.Delay);

                    GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Button/Play", ResourcesManager.Instance.sprites["bt_play"]);

                    level.GetComponent<Level>().resetEffect();

                    GameObjectAgent.Instance.delaySetActive(level, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);

                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/Money"], true, GameManager.Close + GameManager.Delay);
                    money.GetComponent<Money>().init();

                    clearBase();
                });


                EventTriggerAgent.Instance.addEvent(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Top/Image/Stage"], EventTriggerType.PointerUp, () =>
                {
                    GUIAgent.Instance.GuiObjects["UI/3_Ingame/Pause/Button/Exit"].GetComponent<Button>().onClick.Invoke();
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/Money"], true, GameManager.Close + GameManager.Delay);
                });

            }

            for (int i = 0; i < Constants.imageNames.Length; i++)
            {
                var name = Constants.imageNames[i];
                var parentOfPanel = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Panel/" + name);
                var clickbutton = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Button/Layout/" + name);
                var Cameratemp = GameObjectAgent.Instance.findChild("Camera", "UI Camera").GetComponent<Camera>();
                var parent = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Panel/" + Constants.imageNames[i]);

                GameObject button = null;

                var width = 1f;//124.5f;//Mathf.Abs(selected.transform.GetChild(0).position.x - selected.transform.GetChild(0).position.x);
                var height = 1f;//124.5f;// Mathf.Abs(selected.transform.GetChild(0).position.y - selected.transform.GetChild(0).position.y);

                bool tempcheck = false;

                var tempbutton = GUIAgent.Instance.createSub(prefab, Vector3.one, null, Constants.imageNames[i] + "temp", parent, true);
                tempbutton.GetComponent<UnityEngine.UI.Image>().enabled = false;

                GUIAgent.Instance.addListener("UI", "3_Ingame/Bottom/Button/Layout/" + name, () =>
                {
                    //LogSave.Trace(", [" + selectedRobot.transform.GetChild(0).name.Split('_')[1] + "], [Stage " + getStageNumber + "], [input], [" + selected.name + "], [" + name + "]");

                    if (!selected) return;
                    int countOfContainer = 0;// = selected.name.Contains("Main") ? 16 : 8;
                    if (selected.name.Contains("Main")) countOfContainer = countOfBase;
                    if (selected.name.Contains("G1")) countOfContainer = countOfG1;
                    if (selected.name.Contains("G2")) countOfContainer = countOfG2;

                    if (selected.transform.childCount < countOfContainer && parentOfPanel.transform.childCount > 0)
                        parentOfPanel.transform.GetChild(1).SetParent(selected.transform);
                });

                Vector3 startPos = Vector3.zero;
                Vector3 curPos = Vector3.zero;
                EventTriggerAgent.Instance.addEvent(clickbutton, UnityEngine.EventSystems.EventTriggerType.BeginDrag, () =>
                {
                    startPos = Input.mousePosition;
                });
                EventTriggerAgent.Instance.addEvent(clickbutton, UnityEngine.EventSystems.EventTriggerType.Drag, () =>
                {
                    curPos = Input.mousePosition;
                    float distance = Vector3.Distance(startPos, curPos);
                    if (distance < 100f) return;
                    // LogSave.Trace(", [" + selectedRobot.transform.GetChild(0).name.Split('_')[1] + "], [Stage " + getStageNumber + "], [input], [" + selected.name + "], [" + name + "]");

                    if (!tempcheck)
                    {
                        if (!selected) return;
                        int countOfContainer = 0;// = selected.name.Contains("Main") ? 16 : 8;
                        if (selected.name.Contains("Main")) countOfContainer = countOfBase;
                        if (selected.name.Contains("G1")) countOfContainer = countOfG1;
                        if (selected.name.Contains("G2")) countOfContainer = countOfG2;

                        if (selected.transform.childCount < countOfContainer && parentOfPanel.transform.childCount > 0)
                        {
                            button = parentOfPanel.transform.GetChild(1).gameObject;
                            button.transform.SetParent(selected.transform);
                            tempcheck = true;
                        }
                        else
                        {
                            tempcheck = false;
                        }

                        basetemp.transform.position = selected.transform.position;
                        tempbutton.transform.SetParent(selected.transform.parent.GetChild(6));
                    }

                    tempbutton.transform.position = Cameratemp.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                    tempbutton.transform.localPosition = new Vector3(tempbutton.transform.localPosition.x, tempbutton.transform.localPosition.y, 92);

                    if (tempbutton.transform.position.x < 0 && tempbutton.transform.position.y > -3 && baseMain.transform.childCount < countOfBase && selected.name != "Main")
                    {
                        activeMain();
                        basetemp.transform.position = selected.transform.position;
                        tempbutton.transform.position = Cameratemp.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                        tempbutton.transform.localPosition = new Vector3(tempbutton.transform.localPosition.x, tempbutton.transform.localPosition.y, 92);
                        if (button)
                        {
                            button.transform.SetParent(selected.transform);
                            indictorChange.transform.position = button.transform.position;
                        }
                    }

                    else if (tempbutton.transform.position.x > 0 && tempbutton.transform.position.y > -3)
                    {
                        if (tempbutton.transform.position.y > -1.2f && baseG1.transform.childCount < countOfG1 && selected.name != "G1")
                        {
                            activeG1();
                            basetemp.transform.position = selected.transform.position;
                            tempbutton.transform.position = Cameratemp.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                            tempbutton.transform.localPosition = new Vector3(tempbutton.transform.localPosition.x, tempbutton.transform.localPosition.y, 92);


                            if (button)
                            {
                                button.transform.SetParent(selected.transform);
                                indictorChange.transform.position = button.transform.position;
                            }
                        }

                        else if (tempbutton.transform.position.y <= -1.2f && baseG2.transform.childCount < countOfG2 && selected.name != "G2")
                        {
                            activeG2();
                            basetemp.transform.position = selected.transform.position;
                            tempbutton.transform.position = Cameratemp.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                            tempbutton.transform.localPosition = new Vector3(tempbutton.transform.localPosition.x, tempbutton.transform.localPosition.y, 92);

                            if (button)
                            {
                                button.transform.SetParent(selected.transform);
                                indictorChange.transform.position = button.transform.position;
                            }
                        }
                    }

                    if (button)
                    {
                        int tempk = selected.transform.childCount - 1;

                        for (int k = 0; k < selected.transform.childCount; k++)
                        {
                            if (k == 0)
                            {
                                if (tempbutton.transform.position.x < selected.transform.GetChild(k).position.x &&
                                tempbutton.transform.position.y > selected.transform.GetChild(k).position.y)
                                {
                                    tempk = k;
                                }

                            }
                            Debug.Log(string.Format("{0}: {1} \n tempbutton: {2}", k, selected.transform.GetChild(k).position, tempbutton.transform.position));


                            if (tempbutton.transform.position.x < selected.transform.GetChild(k).position.x + width / 2 &&
                                tempbutton.transform.position.x > selected.transform.GetChild(k).position.x - width / 2 &&
                                tempbutton.transform.position.y < selected.transform.GetChild(k).position.y + height / 2 &&
                                tempbutton.transform.position.y > selected.transform.GetChild(k).position.y - height / 2 ||
                                tempbutton.transform.position.x > selected.transform.GetChild(k).position.x &&
                                tempbutton.transform.position.y < selected.transform.GetChild(k).position.y + height / 2 &&
                                tempbutton.transform.position.y > selected.transform.GetChild(k).position.y - height / 2)
                            {
                                #region Between 추후에 수정 할 것
                                {
                                    //indictorBetween.transform.position = selected.transform.GetChild(k).position;
                                    //indictorBetween.transform.localPosition += new Vector3(width / 2, 0, 0);
                                }
                                #endregion

                                tempk = k;
                            }
                        }

                        button.transform.SetSiblingIndex(tempk);
                        indictorChange.transform.position = button.transform.position;
                    }

                });

                EventTriggerAgent.Instance.addEvent(clickbutton, UnityEngine.EventSystems.EventTriggerType.EndDrag, () =>
                {
                    tempcheck = false;
                    indictorChange.transform.position = new Vector2(0, -1200);
                    //indictorBetween.transform.position = new Vector2(0, -1200);
                    if (!selected || !button) return;

                    int countOfContainer = selected.name.Contains("Main") ? 16 : 8;

                    if (selected.transform.childCount < countOfContainer)
                        button.transform.SetParent(selected.transform);

                    int tempk = selected.transform.childCount - 1;

                    for (int k = 0; k < selected.transform.childCount; k++)
                    {
                        if (k == 0)
                        {
                            if (tempbutton.transform.position.x < selected.transform.GetChild(k).position.x &&
                            tempbutton.transform.position.y > selected.transform.GetChild(k).position.y)
                            {
                                tempk = k;
                            }

                        }
                        if (tempbutton.transform.position.x < selected.transform.GetChild(k).position.x + width / 2 &&
                            tempbutton.transform.position.x > selected.transform.GetChild(k).position.x - width / 2 &&
                            tempbutton.transform.position.y < selected.transform.GetChild(k).position.y + height / 2 &&
                            tempbutton.transform.position.y > selected.transform.GetChild(k).position.y - height / 2 ||
                            tempbutton.transform.position.x > selected.transform.GetChild(k).position.x &&
                            tempbutton.transform.position.y < selected.transform.GetChild(k).position.y + height / 2 &&
                            tempbutton.transform.position.y > selected.transform.GetChild(k).position.y - height / 2)
                        {
                            tempk = k;
                        }
                    }

                    button.transform.SetSiblingIndex(tempk);
                    tempbutton.transform.position = new Vector2(0, -1200);
                    tempbutton.transform.SetParent(parent.transform);
                    button = null;
                    //button.GetComponent<UnityEngine.UI.Image>().enabled = true;
                });

            }
            #endregion add event

            #region init

            createPanel(32);
            selected = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Main"];
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/Main", ResourcesManager.Instance.sprites["title_MAIN_select"]);
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/G1", ResourcesManager.Instance.sprites["title_G1_normal"]);
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/G2", ResourcesManager.Instance.sprites["title_G2_normal"]);
            GameObjectAgent.Instance.setActive(gameObject, false);
            GameObjectAgent.Instance.setActive("UI", "3_Ingame/Pause", false);
            GameObjectAgent.Instance.setActive("UI", "3_Ingame/Clear", false);
            GameObjectAgent.Instance.setActive("Background", "3_Ingame/Clear", false);
            GameObjectAgent.Instance.setActive("Background", "3_Ingame", false);


            var arChips = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning/ARChips"].transform;
            for(int i = 0; i < arChips.childCount; i++)
            {
                var parentOfARChip = arChips.GetChild(i);
                var archipClone = GameObject.Instantiate(parentOfARChip);
                archipClone.transform.SetParent(parentOfARChip);
                archipClone.name = parentOfARChip.name;
                archipClone.gameObject.SetActive(false);
                archipClone.localScale = Vector3.one;
                archipClone.position = Vector3.zero;

                for (int j = 0; j < 17; j++)
                {
                    archipClone = GameObject.Instantiate(parentOfARChip.GetChild(0));
                    archipClone.SetParent(parentOfARChip);
                    archipClone.name = parentOfARChip.name;
                    archipClone.gameObject.SetActive(false);
                    archipClone.localScale = Vector3.one;
                    archipClone.position = Vector3.zero;
                }
            }

            #endregion init
             
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                pressBackBt();
            }
        }

        public void createButton(string name)
        {
            var parentOfPanel = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Panel/" + name);

            if (!selected) return;
            int countOfContainer = 0;// = selected.name.Contains("Main") ? 16 : 8;
            if (selected.name.Contains("Main")) countOfContainer = countOfBase;
            if (selected.name.Contains("G1")) countOfContainer = countOfG1;
            if (selected.name.Contains("G2")) countOfContainer = countOfG2;

            if (selected.transform.childCount < countOfContainer && parentOfPanel.transform.childCount > 0)
                parentOfPanel.transform.GetChild(1).SetParent(selected.transform);
        }

        internal int countOfBase = 16;
        internal int countOfG1 = 8;
        internal int countOfG2 = 8;


        public void showResult(string name)
        {
            var parentOfARChip = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning/ARChips"].transform.Find(name);
            var result = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning/Result"].transform;
            var archip = parentOfARChip.transform.GetChild(0);
            archip.SetParent(result);
            archip.gameObject.SetActive(true);
            StartCoroutine(SetSparklingPosition(archip));
        }

        public void clearResult()
        {
            var parentOfARChips = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning/ARChips"].transform;
            var result = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning/Result"].transform;
            
            while(result.childCount > 0)
            {
                var archip = result.GetChild(0);
                archip.SetParent(parentOfARChips.Find(archip.name));
                archip.gameObject.SetActive(false);
            }
        }

        IEnumerator SetSparklingPosition(Transform archip)
        {
            yield return new WaitForEndOfFrame();
            var sparkling = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning/ARChips"].transform.Find("Sparkling").GetChild(0);
            sparkling.position = archip.position;
            sparkling.SetParent(archip.parent);
            sparkling.gameObject.SetActive(true);
        }

        public void returnResult()
        {
            var result = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning/Result"].transform;
            var parentOfARChips = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Frame/Scanning/ARChips").transform;
            while(result.childCount > 0)
            {
                var archip = result.GetChild(0);
                archip.SetParent(parentOfARChips.Find(archip.name));
                archip.gameObject.SetActive(false);
            }
        }

        internal void init()
        {
            selected = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Main"];
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/Main", ResourcesManager.Instance.sprites["title_MAIN_select"]);
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/G1", ResourcesManager.Instance.sprites["title_G1_normal"]);
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/G2", ResourcesManager.Instance.sprites["title_G2_normal"]);
            GameObjectAgent.Instance.setActive(gameObject, true);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Clear"], false);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame"], true);
        }

        void createPanel(int count)
        {
            var prefab = ResourcesManager.Instance.prefabs["panel"];

            var baseMain = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Main"];
            var baseG1 = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/G1"];
            var baseG2 = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/G2"];
            var basetemp = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Temp_position"];

            var indictorBetween = GameObjectAgent.Instance.findChild("UI", "3_Ingame/IndicatorBetween");
            var indictorChange = GameObjectAgent.Instance.findChild("UI", "3_Ingame/IndicatorChange");

            var p = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Panel/PanelX");
            var s = ResourcesManager.Instance.sprites["panel_limit"];

            for (int i = 0; i < count; i++)
            {
                var button = GUIAgent.Instance.createSub(prefab, Vector3.one, s, "X", p, true);
                button.GetComponent<UnityEngine.UI.Image>().raycastTarget = false;
                button.transform.position = new Vector2(0, -1200);
                if (button.transform.childCount > 0)
                    button.transform.GetChild(0).GetComponent<UnityEngine.UI.Text>().raycastTarget = false;
            }

            for (int i = 0; i < Constants.imageNames.Length; i++)
            {
                var sprite = ResourcesManager.Instance.sprites["panel_" + Constants.imageNames[i].ToLower()];
                var parent = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Panel/" + Constants.imageNames[i]);

                var tempbutton = parent.transform.GetChild(0);

                var width = 124.5f;//Mathf.Abs(selected.transform.GetChild(0).position.x - selected.transform.GetChild(0).position.x);
                var height = 124.5f;// Mathf.Abs(selected.transform.GetChild(0).position.y - selected.transform.GetChild(0).position.y);

                for (int j = 0; j < count; j++)
                {
                    var Cameratemp = GameObjectAgent.Instance.findChild("Camera", "UI Camera").GetComponent<Camera>();
                    var button = GUIAgent.Instance.createSub(prefab, Vector3.one, sprite, Constants.imageNames[i], parent, true);

                    bool tempcheck = false;

                    EventTriggerAgent.Instance.addEvent(button, UnityEngine.EventSystems.EventTriggerType.Drag, () =>
                    {
                        if (!tempcheck)
                        {
                            tempcheck = true;
                            if (button.transform.parent.name == "Main") activeMain();
                            else if (button.transform.parent.name == "G1") activeG1();
                            else activeG2();
                            basetemp.transform.position = selected.transform.position;
                            tempbutton.transform.SetParent(selected.transform.parent.GetChild(6));
                            button.GetComponent<UnityEngine.UI.Image>().enabled = false;

                        }

                        tempbutton.transform.position = Cameratemp.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                        tempbutton.transform.localPosition = new Vector3(tempbutton.transform.localPosition.x, tempbutton.transform.localPosition.y, 92);

                        if (tempbutton.transform.position.x < 0 && baseMain.transform.childCount < countOfBase && selected.name != "Main")
                        {
                            activeMain();
                            basetemp.transform.position = selected.transform.position;
                            tempbutton.transform.position = Cameratemp.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                            tempbutton.transform.localPosition = new Vector3(tempbutton.transform.localPosition.x, tempbutton.transform.localPosition.y, 92);
                            button.transform.SetParent(selected.transform);
                            indictorChange.transform.position = button.transform.position;
                        }
                        else if (tempbutton.transform.position.x > 0)
                        {
                            if (tempbutton.transform.position.y > -1.2f && baseG1.transform.childCount < countOfG1 && selected.name != "G1")
                            {
                                activeG1();
                                basetemp.transform.position = selected.transform.position;
                                tempbutton.transform.position = Cameratemp.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                                tempbutton.transform.localPosition = new Vector3(tempbutton.transform.localPosition.x, tempbutton.transform.localPosition.y, 92);
                                button.transform.SetParent(selected.transform);
                                indictorChange.transform.position = button.transform.position;
                            }
                            else if (tempbutton.transform.position.y <= -1.2f && baseG2.transform.childCount < countOfG2 && selected.name != "G2")
                            {
                                activeG2();
                                basetemp.transform.position = selected.transform.position;
                                tempbutton.transform.position = Cameratemp.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
                                tempbutton.transform.localPosition = new Vector3(tempbutton.transform.localPosition.x, tempbutton.transform.localPosition.y, 92);
                                button.transform.SetParent(selected.transform);
                                indictorChange.transform.position = button.transform.position;
                            }
                        }

                        int tempk = selected.transform.childCount - 1;

                        //Start 함수와 작동법이 달라졌습니다. 어디서 다르게 작동하는지 확인필요합니다.
                        for (int k = 0; k < selected.transform.childCount; k++)
                        {
                            if ((k == 0 && Input.mousePosition.x + selected.transform.localPosition.x < selected.transform.GetChild(k).localPosition.x &&
                                Input.mousePosition.y + selected.transform.localPosition.y > selected.transform.GetChild(k).localPosition.y)
                                || (Input.mousePosition.x + selected.transform.localPosition.x < selected.transform.GetChild(k).localPosition.x + width / 2 &&
                                Input.mousePosition.x + selected.transform.localPosition.x > selected.transform.GetChild(k).localPosition.x - width / 2 &&
                               Input.mousePosition.y + selected.transform.localPosition.y < selected.transform.GetChild(k).localPosition.y + height &&
                                Input.mousePosition.y + selected.transform.localPosition.y > selected.transform.GetChild(k).localPosition.y))
                            {
                                tempk = k;
                                break;
                            }
                        }

                        button.transform.SetSiblingIndex(tempk);
                        indictorChange.transform.position = tempbutton.transform.position;
                        indictorBetween.transform.position = selected.transform.GetChild(tempk).position;
                        indictorBetween.transform.localPosition += new Vector3(width / 2, 0, 0);
                        button.GetComponent<UnityEngine.UI.Image>().enabled = false;
                    });


                    EventTriggerAgent.Instance.addEvent(button, UnityEngine.EventSystems.EventTriggerType.EndDrag, () =>
                    {
                        tempcheck = false;
                        indictorChange.transform.position = new Vector2(0, -1200);
                        indictorBetween.transform.position = new Vector2(0, -1200);
                        if (!selected) return;

                        int countOfContainer = selected.name.Contains("Main") ? 16 : 8;

                        if (selected.transform.childCount < countOfContainer)
                            button.transform.SetParent(selected.transform);

                        int tempk = selected.transform.childCount - 1;
                        for (int k = 0; k < selected.transform.childCount; k++)
                        {
                            if ((k == 0 && Input.mousePosition.x + selected.transform.localPosition.x < selected.transform.GetChild(k).localPosition.x &&
                                Input.mousePosition.y + selected.transform.localPosition.y > selected.transform.GetChild(k).localPosition.y)
                                || (Input.mousePosition.x + selected.transform.localPosition.x < selected.transform.GetChild(k).localPosition.x + width / 2 &&
                                Input.mousePosition.x + selected.transform.localPosition.x > selected.transform.GetChild(k).localPosition.x - width / 2 &&
                               Input.mousePosition.y + selected.transform.localPosition.y < selected.transform.GetChild(k).localPosition.y + height &&
                                Input.mousePosition.y + selected.transform.localPosition.y > selected.transform.GetChild(k).localPosition.y))
                            {
                                tempk = k;
                                break;
                            }
                        }

                        button.transform.SetSiblingIndex(tempk);
                        tempbutton.transform.position = new Vector2(0, -1200);
                        tempbutton.transform.SetParent(parent.transform);
                        button.GetComponent<UnityEngine.UI.Image>().enabled = true;
                    });

                    EventTriggerAgent.Instance.addEvent(button, UnityEngine.EventSystems.EventTriggerType.PointerClick, () =>
                    {
                        var selectedRobot = GameObjectAgent.Instance.findChild("Object", "SelectedRobot");
                        //LogSave.Trace(", [" + selectedRobot.transform.GetChild(0).name.Split('_')[1] + "], [Stage " + getStageNumber + "], [output], [" + button.transform.parent.name + "], [" + button.name + "]");
                        button.transform.position = new Vector2(0, -1200);
                        button.transform.SetParent(parent.transform);
                    });
                }
            }
        }

        IEnumerator internalDelayChangeGameMode(float time = 0, float startTime = 0)
        {
            isTranslation = true;

            GameObject.Find("Manager").GetComponent<PuzzleGame>().robotAudioSource.clip = null;

            if (currentPage == PageName.ARCamera)
            {
                webCamHelper.returnToGameMode(selected, startTime);
                GUIAgent.Instance.GuiObjects["UI/3_Ingame/Tutorial"].SetActive(false);
            }

            yield return new WaitForSeconds(startTime);

            if (currentPage == PageName.ARCamera)
                GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                //GameObjectAgent.Instance.getComponent<GameManager>("UI").transitionIngameMode();
            else if (currentPage == PageName.GamePlay)
                GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                //GameObjectAgent.Instance.getComponent<GameManager>("UI").transitionARMode();

            yield return new WaitForSeconds(time);

            isTranslation = false;

            if (webCamHelper/* && isPressedLong()*/)
            {
                if (PlayerPrefs.HasKey("readFromAR"))
                    PlayerPrefs.DeleteKey("readFromAR");
                //   webCamHelper.changeToWebCamMode();
                //  resetPressedTime();
            }

            if (currentPage == PageName.ARCamera)
            {
                GUIAgent.Instance.GuiObjects["UI/3_Ingame/Top"].SetActive(true);
                GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom"].SetActive(true);
                GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame"].SetActive(false);

                currentPage = PageName.GamePlay;
            }
            else if (currentPage == PageName.GamePlay) // GamePlay => ARCamera
            {
                GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom"].SetActive(false);
                GUIAgent.Instance.GuiObjects["UI/3_Ingame/Top"].SetActive(false);
                GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame"].SetActive(true);

                int cnt = selected.transform.childCount;
                for (int i = 0; i < cnt; i++)
                {
                    GameObject parent = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Panel/" + selected.transform.GetChild(0).name);
                    selected.transform.GetChild(0).transform.position = new Vector2(0, -1200);
                    selected.transform.GetChild(0).transform.SetParent(parent.transform);
                }


                changeToARCamera();
            }

        }

        void activeMain()
        {
            selected = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Main"];
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/Main", ResourcesManager.Instance.sprites["title_MAIN_select"]);
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/G1", ResourcesManager.Instance.sprites["title_G1_normal"]);
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/G2", ResourcesManager.Instance.sprites["title_G2_normal"]);
        }

        public void activeCam()
        {
            //selected = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Main"];


            //GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/Main", ResourcesManager.Instance.sprites["title_MAIN_select"]);
            //GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/G1", ResourcesManager.Instance.sprites["title_G1_normal"]);
            //GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/G2", ResourcesManager.Instance.sprites["title_G2_normal"]);
            
            StartCoroutine(internalDelayChangeGameMode(GameManager.Close + GameManager.Delay));
        }

        void activeG1()
        {
            selected = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/G1"];
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/Main", ResourcesManager.Instance.sprites["title_MAIN_normal"]);
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/G1", ResourcesManager.Instance.sprites["title_G1_select"]);
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/G2", ResourcesManager.Instance.sprites["title_G2_normal"]);
        }

        void activeG1Cam()
        {
            selected = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/G1"];
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/Main", ResourcesManager.Instance.sprites["title_MAIN_normal"]);
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/G1", ResourcesManager.Instance.sprites["title_G1_select"]);
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/G2", ResourcesManager.Instance.sprites["title_G2_normal"]);

            StartCoroutine(internalDelayChangeGameMode(GameManager.Close + GameManager.Delay));
        }

        void activeG2()
        {
            selected = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/G2"];
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/Main", ResourcesManager.Instance.sprites["title_MAIN_normal"]);
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/G1", ResourcesManager.Instance.sprites["title_G1_normal"]);
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/G2", ResourcesManager.Instance.sprites["title_G2_select"]);
        }

        void activeG2Cam()
        {
            selected = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/G2"];
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/Main", ResourcesManager.Instance.sprites["title_MAIN_normal"]);
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/G1", ResourcesManager.Instance.sprites["title_G1_normal"]);
            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Title/G2", ResourcesManager.Instance.sprites["title_G2_select"]);

            StartCoroutine(internalDelayChangeGameMode(GameManager.Close + GameManager.Delay));
        }

        void openURL()
        {
            Application.OpenURL("http://www.hongik.ac.kr/index.do");
        }

        public void InputCommandName(string command)
        {
            var parentOfPanel = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Panel/" + command);
            if (!parentOfPanel || !selected) return;
            int countOfContainer = 0;
            countOfContainer = countOfBase;
            if (selected.name.Contains("G1")) countOfContainer = countOfG1;
            if (selected.name.Contains("G2")) countOfContainer = countOfG2;

            if (selected.transform.childCount < countOfContainer && parentOfPanel.transform.childCount > 0)
                parentOfPanel.transform.GetChild(1).SetParent(selected.transform);
        }

        public void ClearActiveBase()
        {

            var parent = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Panel"];
            if (!selected || !parent) return;
            var child = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/" + selected.name];
            for (int i = selected.transform.childCount - 1; i >= 0; --i)
            {
                child.transform.GetChild(i).position = new Vector2(0, -1200);
                child.transform.GetChild(i).SetParent(parent.transform.Find(child.transform.GetChild(i).name));
            }
        }

        internal void clearBase()
        {
            var parent = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Panel"];
            foreach (var child_text in new string[] { "Main", "G1", "G2" })
            {
                var child = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/" + child_text];
                for (int i = child.transform.childCount - 1; i > -1; --i)
                {
                    child.transform.GetChild(i).position = new Vector2(0, -1200);
                    child.transform.GetChild(i).SetParent(parent.transform.Find(child.transform.GetChild(i).name));
                }
            }
        }

        public void goToLobby()
        {
            var selectedRobot = GameObjectAgent.Instance.findChild("Object", "SelectedRobot");

            var level = GameObject.Find("Level");

            var mainCamera = GameObjectAgent.Instance.findChild("Camera", "Main Camera").GetComponent<Camera>();
            var orthographicCamera = GameObjectAgent.Instance.findChild("Camera", "Orthographic Camera").GetComponent<Camera>();


            for (int i = 0; i < getStepNumber; i++)
            {
                GUIAgent.Instance.GuiObjects["UI/3_Ingame/SoundSelect"].transform.GetChild(i).gameObject.SetActive(false); // IngameBGM off
            }


            GUIAgent.Instance.setSprite("UI", "3_Ingame/Bottom/Button/Play", ResourcesManager.Instance.sprites["bt_play"]);
            GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
            clearBase();
            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby"], true, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame"], false, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Pause"], false, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Clear"], false, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart"], false, GameManager.Close + GameManager.Delay);

            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/1_Lobby"], true, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame"], false, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Clear"], false, GameManager.Close + GameManager.Delay);

            GameObjectAgent.Instance.delaySetActive(level, false, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive("Light", "Ingame_Challenge", false, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive("Light", "Ingame", false, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive("Light", "Base", true, GameManager.Close + GameManager.Delay);
            for (int i = 0; i < getStepNumber; i++)
            {
                GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/Planets"].transform.GetChild(i).GetComponent<Button>().enabled = true;
            }
            //GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/PlanetsEarth"].GetComponent<UnityEngine.UI.Button>().enabled = true;

            GameObject.Find("Camera/Main Camera").GetComponent<HighlightingSystem.HighlightingRenderer>().enabled = true;

            Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
            {
                mainCamera.enabled = true;
                orthographicCamera.enabled = false;
                if (selectedRobot.transform.childCount > 0)
                    selectedRobot.transform.GetChild(0).localScale = Vector3.one;
            });
        }

        public void resetGameStart()
        {
            //스테이지 버튼 비활성화
            //스테이지 버튼 SPRITE 바꾸기

            if (PlayerPrefs.HasKey("stage"))
            {
                Debug.Log("Cash : MaxStage Load");
                PuzzleGame.maxStage = PlayerPrefs.GetInt("stage");
            }
            if (PlayerPrefs.HasKey("step"))
            {
                Debug.Log("Cash: MaxStep Load");
                PuzzleGame.maxStep = PlayerPrefs.GetInt("step");
            }

            var planets = GameObjectAgent.Instance.findChild("UI", "7_GameStart/Space/Planets");
            for (int i = 0; i < planets.transform.childCount; i++)
            {
                var planet = planets.transform.GetChild(i).gameObject;
                int numOfStep = i + 1;

                planet.GetComponent<Animator>().enabled = false;

                if (PuzzleGame.maxStep < numOfStep)
                {
                    planet.GetComponent<Button>().enabled = false;
                    planet.GetComponent<Image>().color = new Color(0.4f, 0.4f, 0.4f, 1.0f);
                }
                else
                {
                    planet.GetComponent<Button>().enabled = true;
                    planet.GetComponent<Image>().color = Color.white;
                    if (PuzzleGame.maxStep == numOfStep)
                    {
                        planet.GetComponent<Animator>().enabled = true;

                    }
                }
            }


            var steps = GameObjectAgent.Instance.findChild("UI", "7_GameStart/Planet/Steps");
            for (int i = 0; i < steps.transform.childCount; i++)
            {
                var step = steps.transform.GetChild(i).transform.Find("ScrollPanel").gameObject;
                int numOfStep = i + 1;

                for (int j = 0; j < step.transform.childCount; j++) //스테이지 수
                {
                    var stage = step.transform.GetChild(j).gameObject;
                    int numOfStage = j + 1;

                    //숫자 셋팅
                    var numberImage = stage.transform.GetChild(0);
                    int digit = (int)Mathf.Log10(numOfStage) + 1;
                    int number = numOfStage;
                    for (int k = digit - 1; k >= 0; k--)
                    {
                        var image = numberImage.GetChild(k).GetComponent<Image>();
                        image.gameObject.SetActive(true);
                        if (PuzzleGame.maxStep > numOfStep || (PuzzleGame.maxStep == numOfStep && PuzzleGame.maxStage > numOfStage))
                            image.sprite = ResourcesManager.Instance.sprites[number % 10 + "-g"];
                        else
                            image.sprite = ResourcesManager.Instance.sprites[number % 10 + "-y"];
                        number /= 10;
                    }

                    if (PuzzleGame.maxStep == numOfStep && PuzzleGame.maxStage == numOfStage)//스테이지 목록에서 maxStage 이상이면 잠금, maxStage 미만이면 별 on, 동일하면 파란색
                    {
                        stage.GetComponent<UnityEngine.UI.Button>().enabled = true;
                        // stage.GetComponent<Animator>().enabled = true;
                        stage.transform.GetChild(0).gameObject.SetActive(true);
                    }
                    else if (PuzzleGame.maxStep > numOfStep || (PuzzleGame.maxStep == numOfStep && PuzzleGame.maxStage > numOfStage))
                    {
                        stage.GetComponent<UnityEngine.UI.Button>().enabled = true;
                        stage.GetComponent<UnityEngine.UI.Image>().sprite = ResourcesManager.Instance.sprites["Stage_star_on"];
                        stage.transform.GetChild(0).gameObject.SetActive(true);
                    }
                    else
                    {
                        stage.GetComponent<Image>().sprite = ResourcesManager.Instance.sprites["Stage_star_off"];
                        stage.transform.GetChild(0).gameObject.SetActive(false);
                        stage.GetComponent<UnityEngine.UI.Button>().enabled = false;
                        //   stage.GetComponent<Animator>().enabled = false;
                    }
                }
            }

            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps"], false);
            GameObjectAgent.Instance.setActive(gameObject, false);
        }

        void pressBackBt()
        {
            if (transform.Find("Tutorial").gameObject.activeSelf) return;
            if (isTranslation) return;
            if (currentPage == PageName.ARCamera && isTranslation == false)
            {
                Animator animator = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning"].GetComponent<Animator>();
                if (animator.GetBool("IsScanning") || animator.GetBool("isComplete")) return;
                StartCoroutine(internalDelayChangeGameMode(GameManager.Close + GameManager.Delay));
                return;
            }
            if (!isPaused)
            {
                GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Pause"], true);
                isPaused = true;
            }
            else
            {

                if (isOption) //만약 옵션창이 켜져 있다면, 옵션창만 꺼지도록 구현
                {
                    isOption = false;
                }
                else
                {
                    GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Pause"], false);
                    isPaused = false;
                }
            }
        }
    } // class
}//namespcae