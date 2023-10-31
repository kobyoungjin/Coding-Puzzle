using UnityEngine;
using System.Collections;

using Robot.Singleton;
using UnityEngine.UI;

namespace Robot.GUI
{
    internal class Mission : MonoBehaviour
    {
        GameObject robot;
        GameObject selectedRobot;
        GameObject parts;
        GameObject light;
        Camera orthographicCamera;
        //Vector3 orthographicRotation = new Vector3(44.996f, -44.751f, 0f);

        void Start()
        {
            #region find object
            robot = GameObjectAgent.Instance.findChild("Object", "Robot");
            selectedRobot = GameObjectAgent.Instance.findChild("Object", "SelectedRobot");
            parts = GameObjectAgent.Instance.findChild("Object", "Parts");
            orthographicCamera = GameObjectAgent.Instance.findChild("Camera", "Orthographic Camera").GetComponent<Camera>();
            light = GameObjectAgent.Instance.findChild("Light", "Base");

            var manager = GameObject.Find("Manager");
            var level = GameObject.Find("Level");
            var mainCamera = GameObjectAgent.Instance.getComponent<Camera>("Camera", "Main Camera");
            #endregion find object


            #region set 8_Mission
            {
                GUIAgent.Instance.addListener("UI", "8_Mission/Space/Bt_Cancel", () =>
                {
                    GameObjectAgent.Instance.setActive(gameObject, false);
                });
                GUIAgent.Instance.addListener("UI", "8_Mission/Space/Bt_ChallengeStage", () =>
                {
                    GameObjectAgent.Instance.setActive(transform.Find("Space").gameObject, false);
                    GameObjectAgent.Instance.setActive(transform.Find("ChallengeStage").gameObject, true);
                });
                GUIAgent.Instance.addListener("UI", "8_Mission/Space/Bt_ShowCode", () =>
                {
                    GameObjectAgent.Instance.setActive(transform.Find("Space").gameObject, false);
                    GameObjectAgent.Instance.setActive(transform.Find("ShowCode").gameObject, true);
                });


                GUIAgent.Instance.addListener("UI", "8_Mission/ChallengeStage/Bt_Cancel", () =>
                {
                    GameObjectAgent.Instance.setActive(transform.Find("Space").gameObject, true);
                    GameObjectAgent.Instance.setActive(transform.Find("ChallengeStage").gameObject, false);
                });
                Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () => //챌린지 스테이지 버튼에 챌린지 스테이지 불러오는 기능
                {
                    Transform chapters = transform.Find("ChallengeStage/Accordion");
                    int chapterCount = 1; //현재는 1구역만 사용. 임시로 1로 해둠. -> int chapterCount = chapters.childCount; && 하이어라키에서 chapter2, 3에 setActive 체크하기

                    for (int chapterIndex = 0; chapterIndex < chapterCount; chapterIndex++) //챕터 수 만큼 반복
                    {
                        int stageCount = chapters.GetChild(chapterIndex).childCount-1; //각 챕터마다 스테이지의 개수. Headline이 하나씩 들어있으니, 자식의 개수-1
                        for (int stageIndex=0; stageIndex < stageCount; stageIndex++)
                        {
                            int numOfChapter = chapterIndex + 1;
                            int numOfStage = stageIndex + 1;
                            string stageButtonPath = "8_Mission/ChallengeStage/Accordion/Chapter" + numOfChapter + "/Challenge Stage " + numOfChapter + "-" + numOfStage;

                            GameObjectAgent.Instance.findChild("UI", stageButtonPath).GetComponent<Button>().onClick.AddListener(() =>
                            {
                                //LogSave.Trace(", [" + selectedRobot.transform.GetChild(0).name.Split('_')[1] + "], [Challenge Stage " + numOfStage + "], [Enter] ");
                                //Ingame.stageTryCount = 0;
                                //Ingame.getStageNumber = numOfStage;
                                
                                #region 고쳐야할 부분
                                if (true)
                                {
                                    Ingame.isChallenge = true;
                                    PuzzleGame.stage = numOfStage;
                                    PuzzleGame.step = 1;
                                }
                                #endregion

                                GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                                GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);

                                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby"], false, GameManager.Close + GameManager.Delay);
                                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame"], true, GameManager.Close + GameManager.Delay);
                                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame"], true, GameManager.Close + GameManager.Delay);
                                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Bg"], true, GameManager.Close + GameManager.Delay);
                                GameObjectAgent.Instance.delaySetActive("Light", "Base", false, GameManager.Close + GameManager.Delay);
                                GameObjectAgent.Instance.delaySetActive("Light", "Ingame", false, GameManager.Close + GameManager.Delay);
                                GameObjectAgent.Instance.delaySetActive("Light", "Ingame_Challenge", true, GameManager.Close + GameManager.Delay);


                                Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
                                {
                                    GameObjectAgent.Instance.setActive(level, true);
                                    GameObjectAgent.Instance.setActive(manager, true);

                                    manager.GetComponent<PuzzleGame>().init();

                                    mainCamera.enabled = false;
                                    orthographicCamera.enabled = true;
                                    //orthographicCamera.transform.rotation = Quaternion.Euler(orthographicRotation);

                                    light.SetActive(false);
                                });
                            });
                        }
                    }
                });


                GUIAgent.Instance.addListener("UI", "8_Mission/ShowCode/Bt_Cancel", () =>
                {
                    GameObjectAgent.Instance.setActive(transform.Find("Space").gameObject, true);
                    GameObjectAgent.Instance.setActive(transform.Find("ShowCode").gameObject, false);
                });
            }
            #endregion set 8_Mission


            #region init
            {
                GameObjectAgent.Instance.setActive(gameObject, false);
                GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/8_Mission/Space"], true);
                GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/8_Mission/ChallengeStage"], false);
                GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/8_Mission/ShowCode"], false);

                for (int i=0; i<transform.Find("ChallengeStage/Accordion").childCount; i++) //("ChallengeStage/Accordion").childCount == 행성의 개수
                {
                    transform.Find("ChallengeStage/Accordion").GetChild(i).GetComponent<UIAccordionElement>().enabled = true;
                    transform.Find("ShowCode/Accordion").GetChild(i).GetComponent<UIAccordionElement>().enabled = true;
                }

                SetChallengeStage();
                SetShowCode();
            }
            #endregion init
        }




        void SetChallengeStage()
        {
            Transform chapters = transform.Find("ChallengeStage/Accordion");
            Transform buttons;
            var prefab = ResourcesManager.Instance.prefabs["ChallengeStage"];

            int maxPlanet = chapters.childCount; //행성의 개수. 만약 새로운 행성이 추가되면 하이어라키에 Chapter2를 추가
            int maxStage = 0;

            for (int planetIndex = 0; planetIndex < maxPlanet; planetIndex++) //행성의 개수만큼 반복
            {
                //각 행성의 스테이지 개수
                buttons = chapters.GetChild(planetIndex);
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
            //스크롤 길이 맞추는 부분
            //Vector2 scrollEndPoint = chapters.GetChild(maxPlanet - 1).FindChild("Buttons").GetChild(maxStage - 1).GetComponent<RectTransform>().localPosition; //마지막 행성의 마지막 스테이지의 RectTransform
            //float y = Mathf.Abs(scrollEndPoint.y);
            //chapters.parent.GetComponent<RectTransform>().sizeDelta = new Vector2(0, y + 156f * 2); //Content의 길이를 30스테이지까지 늘려서 스크롤 길이를 맞춤
        }

        void SetShowCode()
        {
            Transform chapters = transform.Find("ShowCode/Accordion");
            Transform buttons;
            var prefab = ResourcesManager.Instance.prefabs["ShowCode"];

            int maxPlanet = chapters.childCount; //행성의 개수. 만약 새로운 행성이 추가되면 하이어라키에 Chapter2를 추가
            int maxStage = 0;

            for (int planetIndex = 0; planetIndex < maxPlanet; planetIndex++) //행성의 개수만큼 반복
            {
                //각 행성의 스테이지 개수
                buttons = chapters.GetChild(planetIndex);
                maxStage = 5;
                for (int stageIndex = 0; stageIndex < maxStage; stageIndex++) //행성의 스테이지 개수만큼
                {
                    //button instantiate
                    var stageButton = Instantiate(prefab);
                    stageButton.transform.SetParent(buttons);
                    stageButton.name = "ShowCode " + (planetIndex + 1) + "-" + (stageIndex + 1);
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
            ////스크롤 길이 맞추는 부분
            //Vector2 scrollEndPoint = chapters.GetChild(maxPlanet - 1).FindChild("Buttons").GetChild(maxStage - 1).GetComponent<RectTransform>().localPosition; //마지막 행성의 마지막 스테이지의 RectTransform
            //float y = Mathf.Abs(scrollEndPoint.y);
            //chapters.parent.GetComponent<RectTransform>().sizeDelta = new Vector2(0, y + 156f * 2); //Content의 길이를 30스테이지까지 늘려서 스크롤 길이를 맞춤
        }
    }
}
