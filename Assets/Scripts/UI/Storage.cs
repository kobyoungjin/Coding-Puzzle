using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;
using Robot.Singleton;

namespace Robot.GUI
{
    internal class Storage : MonoBehaviour
    {
        Customizing customizing;

        GameObject parts;
        GameObject robot;
        GameObject selectedRobot;
        GameObject nameOfPanel;
        GameObject[] activePart;

        RectTransform statPanel;

        void Awake()
        {
            #region find object

            parts = GameObjectAgent.Instance.findChild("Object", "Parts");
            selectedRobot = GameObjectAgent.Instance.findChild("Object", "SelectedRobot");
            nameOfPanel = GameObjectAgent.Instance.findChild("UI", "6_Storage/Panel/Name");
            activePart = parts.GetComponent<PartsManager>().ActiveParts;
            robot = GameObjectAgent.Instance.findChild("Object", "Robot");
            customizing = GameObjectAgent.Instance.getComponent<Customizing>("UI", "2_Customizing");
            statPanel = GameObjectAgent.Instance.getComponent<RectTransform>("UI", "6_Storage/Panel");
            var table = GameObjectAgent.Instance.findChild("Object", "Table");

            #endregion find object

            #region add evnet
            {
                GUIAgent.Instance.addListener("UI", "6_Storage/Title/Prev", () => //창고에서 로비로 돌아가는 버튼
                {
                    if (selectedRobot.transform.childCount == 0 && customizing.nameOfSelected != null)
                    {
                        Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
                        {
                            var selected = robot.transform.Find(customizing.nameOfSelected);
                            if (robot.transform.childCount > 0)
                            {
                                selected.SetParent(selectedRobot.transform);
                                PlayerPrefs.SetString("selectedRobotName", selected.name);
                            }
                        });
                    }

                    GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                    GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/6_Storage"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/1_Lobby"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Left"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Right"], true, GameManager.Close + GameManager.Delay);


                    GameObjectAgent.Instance.delaySetActive(robot, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(table, false, GameManager.Close + GameManager.Delay);
                    //ShowSelectedRobotInLobby();
                    //GameObjectAgent.Instance.delaySetActive(selectedRobot, false, GameManager.Close + GameManager.Delay);
                });

                GUIAgent.Instance.addListener("UI", "6_Storage/FrameSub/Back", () => //원하는 로봇 삭제 확인창
                {
                    GameObjectAgent.Instance.setActive("UI", "6_Storage/DeletePanel", true);
                });
                GUIAgent.Instance.addListener("UI", "6_Storage/DeletePanel/Cancel", () =>
                {
                    GameObjectAgent.Instance.setActive("UI", "6_Storage/DeletePanel", false);
                });

                GUIAgent.Instance.addListener("UI", "6_Storage/DeletePanel/Check", () => //원하는 로봇 삭제
                {
                    if (robot.transform.childCount == 0) return;

                    GameObjectAgent.Instance.setActive("UI", "6_Storage/DeletePanel", false);

                    //PlayerPrefs.SetString(botName, data); 을 삭제
                    GUIScrollable storageGUIScrollable = GUIAgent.Instance.GuiObjects["UI/6_Storage/Frame/ScrollPanel/Bot"].GetComponent<GUIScrollable>();

                    string botName = storageGUIScrollable.getCurrentRobotName();
                    string nameOfSprite = PlayerPrefs.GetString("nameOfSprite");
                    string name = PlayerPrefs.GetString("name");


                    PlayerPrefs.DeleteKey(botName);
                    PlayerPrefs.DeleteKey(botName + "+texture");


                    string nameOfSprite2 = nameOfSprite.Replace(botName + "+texture/", "");
                    PlayerPrefs.SetString("nameOfSprite", nameOfSprite2);
                    Debug.Log("nameOfSprite : " + nameOfSprite2);


                    string name2 = name.Replace(botName + "/", "");
                    PlayerPrefs.SetString("name", name2);
                    Debug.Log("name : " + name2);

                    //창고 갱신 : 마지막을 지웠을때, 모조리 지웠을때 OutOfRange에러
                    ResourcesManager.Instance.sprites.Remove(botName);
                    GUIAgent.Instance.setText("UI", "6_Storage/Panel/Name", "");
                    GameObject garbageRobot = robot.transform.Find(botName).gameObject;
                    garbageRobot.name = "robot_deleted";
                    garbageRobot.SetActive(false);
                    garbageRobot.transform.SetParent(GameObjectAgent.Instance.findChild("RobotDeleted", "").transform);
                    if (selectedRobot.transform.Find("robot_deleted"))
                    {
                        selectedRobot.transform.GetChild(0).SetParent(robot.transform);
                        selectedRobot.transform.Find("robot_deleted").gameObject.SetActive(false);
                    }
                    //Destroy(robot.transform.FindChild("robot_deleted").gameObject);

                    storageGUIScrollable.init("save_");
                    storageGUIScrollable.action = () =>
                    {
                        if (selectedRobot.transform.childCount > 0)
                            selectedRobot.transform.GetChild(0).SetParent(robot.transform);

                        for (int i = 0; i < robot.transform.childCount; i++)
                        {
                            var child = robot.transform.GetChild(i).gameObject;
                            if (child.name.CompareTo(storageGUIScrollable.MinButtonName) == 0)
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
                    StartCoroutine(storageGUIScrollable.CLerpToCenter());
                });


                GUIAgent.Instance.addListener("UI", "6_Storage/bt", () => //창고 로봇 초기화
                {
                    //savedAllRobotNames를 받아오고, /로 구분된 로봇 이름들 하나하나씩 잘라서(botName), 각 botName[i]마다 data와 캡쳐를 지우고, 마지막에 PlayerPrefs.DeleteKey("name");
                    string savedAllRobotNames = PlayerPrefs.GetString("name");
                    string[] botName = savedAllRobotNames.Split('/');

                    for (int i = 0; i < botName.Length; i++)
                    {
                        PlayerPrefs.DeleteKey(botName[i]); //Customizing의 PlayerPrefs.SetString(botName, data); 으로 저장된걸 지운다
                        PlayerPrefs.DeleteKey(botName[i] + "+texture");
                    }

                    PlayerPrefs.DeleteKey("nameOfSprite");
                    PlayerPrefs.DeleteKey("name");
                });

                GUIAgent.Instance.addListener("UI", "6_Storage/FrameSub/Customizing", () =>
                {
                    GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();

                    if (selectedRobot.transform.childCount == 0 && customizing.nameOfSelected != null)
                    {
                        Debug.Log(customizing.nameOfSelected);
                        Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
                        {
                            var selected = robot.transform.Find(customizing.nameOfSelected);
                            if (robot.transform.childCount > 0) selected.SetParent(selectedRobot.transform);
                        });
                    }

                    GameObjectAgent.Instance.setActive(parts, false);
                    GameObjectAgent.Instance.delaySetActive(selectedRobot, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/6_Storage"], false, GameManager.Close + GameManager.Delay);

                    //if (customizing.nameOfSelected != null) //선택된 로봇이 있다면
                    //    loadPart(customizing.nameOfSelected); //선택된 로봇의 파츠를 불러온다
                    //else
                    //{
                    var partsManager = parts.GetComponent<PartsManager>();
                    partsManager.activate("bot_head_1black");
                    partsManager.activate("bot_body_1black");
                    partsManager.activate("bot_arm_left_1black");
                    partsManager.activate("bot_arm_right_1black");
                    partsManager.activate("bot_leg_left_1black");
                    partsManager.activate("bot_leg_right_1black");
                    //}

                    customizing.init();
                });

                //수정하기
                // scrollableOfSaved = GameObjectAgent.Instance.findChild("UI", "6_Storage/Frame/ScrollPanel/Bot");
                GUIAgent.Instance.addListener("UI", "6_Storage/FrameSub/Choice", () =>
                {

                    //if(selectedRobot.transform.childCount >0 && robot.transform.childCount != 0)
                    //{
                    //    selectedRobot.transform.GetChild(0).gameObject.SetActive(false);
                    //    selectedRobot.transform.GetChild(0).SetParent(robot.transform);
                    //}

                    for (int i = 0; i < robot.transform.childCount; i++)
                    {
                        var toBeSelected = robot.transform.GetChild(i);
                        if (toBeSelected.gameObject.activeSelf)
                            customizing.nameOfSelected = toBeSelected.name;

                        //toBeSelected.SetParent(selectedRobot.transform);                        
                    }

                });
            }
            #endregion add event

            #region init
            {
                GameObjectAgent.Instance.setActive("UI", "6_Storage", false);
                GameObjectAgent.Instance.setActive("Background", "6_Storage", false);
            }
            #endregion
        }

        void OnEnable()
        {
            resetStatPanel();
            if (robot.transform.childCount > 0) //창고에 입장할때마다 한번 실행됨
            {
                StartCoroutine(moveStatPanel()); //lerp panel
            }
            parts.gameObject.SetActive(false);
        }
        IEnumerator moveStatPanel()
        {
            float newStatPanelPos = 0f;
            Debug.Log("tlqkf");

            while (true)
            {
                newStatPanelPos = Mathf.Lerp(statPanel.anchoredPosition.x, 280f, Time.deltaTime * 5f);
                statPanel.anchoredPosition = new Vector2(newStatPanelPos, statPanel.anchoredPosition.y);
                yield return null;
            }
        }
        internal void resetStatPanel()
        {
            statPanel.anchoredPosition = new Vector2(800f, statPanel.anchoredPosition.y);
        }

        internal void loadPart(string fileName)
        {
            GUIAgent.Instance.setText("UI", "6_Storage/Panel/Name", fileName);
            var data = PlayerPrefs.GetString(fileName, "N/A");
            var botInfo = Converter.Deserialize<EntityType.BotInfo>(data);

            for (int i = 0; i < botInfo.Parts.Length; i++)
            {
                string partName = botInfo.Parts[i].Name.Split('/')[0];
                var part = parts.transform.Find(partName).GetChild(0);
                part.position = botInfo.Parts[i].Position;
                part.rotation = botInfo.Parts[i].Rotation;
                part.localScale = botInfo.Parts[i].Scale;
                #region 수정필요 Ziwon
                {
                    part.GetChild(1).GetComponent<SkinnedMeshRenderer>().material.SetColor("_Parts1Color", botInfo.Parts[i].ColorA);
                    part.GetChild(1).GetComponent<SkinnedMeshRenderer>().material.SetColor("_Parts2Color", botInfo.Parts[i].ColorB);
                    part.GetChild(1).GetComponent<SkinnedMeshRenderer>().material.SetColor("_Parts3Color", botInfo.Parts[i].ColorC);
                }
                #endregion
                part.gameObject.SetActive(true);
                parts.GetComponent<PartsManager>().activate(partName);
            }

            for (int i = 0; i < botInfo.StickerMesh.Count; i++)
            {
                var parent = GameObjectAgent.Instance.findChild("Object", "Stickers/" + botInfo.StickerMesh[i].Name);

                if (parent.transform.childCount == 1) continue;

                var sticker = parent.transform.GetChild(1);
                var stickerInfo = botInfo.StickerMesh[i];

                sticker.GetComponent<DecalSystem.Decal>().Info = stickerInfo;
                sticker.GetComponent<DecalSystem.Decal>().createMesh();

                var newParent = GameObjectAgent.Instance.findChild("Object/", "Parts/" + stickerInfo.GParentName).transform.GetChild(0).Find(stickerInfo.BoneName);
                sticker.SetParent(newParent);
                DecalSystem.DecalBuilder.BuildDecal(sticker.GetComponent<DecalSystem.Decal>());

            }
        }

        internal void loadPart2(string fileName)
        {
            GUIAgent.Instance.setText("UI", "6_Storage/Panel/Name", fileName);
            var data = PlayerPrefs.GetString(fileName, "N/A");
            var botInfo = Converter.Deserialize<EntityType.BotInfo>(data);

            if (parts == null) Debug.Log("??");

            for (int i = 0; i < botInfo.Parts.Length; i++)
            {
                var part = parts.transform.Find(botInfo.Parts[i].Name).GetChild(0);
                part.position = botInfo.Parts[i].Position;
                part.rotation = botInfo.Parts[i].Rotation;
                part.localScale = botInfo.Parts[i].Scale;
                #region 수정필요 Ziwon
                {
                    part.GetChild(1).GetComponent<SkinnedMeshRenderer>().material.SetColor("_Parts1Color", botInfo.Parts[i].ColorA);
                    part.GetChild(1).GetComponent<SkinnedMeshRenderer>().material.SetColor("_Parts2Color", botInfo.Parts[i].ColorB);
                    part.GetChild(1).GetComponent<SkinnedMeshRenderer>().material.SetColor("_Parts3Color", botInfo.Parts[i].ColorC);
                }
                #endregion
                part.gameObject.SetActive(true);
                parts.GetComponent<PartsManager>().activate(part.parent.name);
                part.SetParent(robot.transform.Find(fileName));
            }

            for (int i = 0; i < botInfo.StickerMesh.Count; i++)
            {
                var parent = GameObjectAgent.Instance.findChild("Object", "Stickers/" + botInfo.StickerMesh[i].Name);

                if (parent.transform.childCount == 1) continue;

                var sticker = parent.transform.GetChild(1);
                var stickerInfo = botInfo.StickerMesh[i];

                sticker.GetComponent<DecalSystem.Decal>().Info = stickerInfo;
                sticker.GetComponent<DecalSystem.Decal>().createMesh();
                var newParent = GameObjectAgent.Instance.findChild("Object/", "Robot/" + fileName + "/" + stickerInfo.ParentName + "/" + stickerInfo.BoneName);
                sticker.SetParent(newParent.transform);
                DecalSystem.DecalBuilder.BuildDecal(sticker.GetComponent<DecalSystem.Decal>());
            }
        }


        //void ShowSelectedRobotInLobby()
        //{
        //    var dummyBot = GameObjectAgent.Instance.findChild("Background", "1_Lobby/DummyBot");

        //    Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
        //    {
        //        //창고에서 선택된 로봇이 있다면 그 로봇을 보임
        //        if (selectedRobot.transform.childCount > 0)
        //        {
        //            GameObjectAgent.Instance.delaySetActive(dummyBot, false);
        //            GameObjectAgent.Instance.delaySetActive(selectedRobot, true);
        //            selectedRobot.transform.localPosition = new Vector3(-3f, -1f, -4f); //로봇마다 다 위치가 다름. localposition 으로도 해보기
        //            selectedRobot.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
        //            selectedRobot.transform.GetChild(0).localPosition = new Vector3(1.7f, -2.4f, 3f);
        //            selectedRobot.transform.GetChild(0).localRotation = Quaternion.Euler(0f, 330f, 0f);
        //            //selectedRobot.transform.Translate(0, -3.5f, 0);
        //        }

        //        //창고에서 선택된 로봇이 없다면 더미 로봇을 보임
        //        else
        //        {
        //            GameObjectAgent.Instance.delaySetActive(dummyBot, true);
        //            GameObjectAgent.Instance.delaySetActive(selectedRobot, false);
        //        }
        //    });
        //}


    }
}