using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

using Robot.Singleton;
using System.Runtime.InteropServices;
using System.IO;
using SimpleJSON;

namespace Robot.GUI
{
    internal sealed class Customizing : MonoBehaviour
    {
        internal static readonly string[] nameOfParts = { "Head", "Body", "Arm_Left", "Arm_Right", "Leg_Left", "Leg_Right" };
        internal static readonly string[] nameOfColors = { "A", "B", "C" };
        readonly string[] customizingPanel = { "Parts", "Characters", "Gacha", "Color", "Scale" }; //, "Sticker" };

        struct ScaleInfo
        {
            public int indexOfActive;
            public float angle;

            public ScaleInfo(int indexOfActive, float angle)
            {
                this.indexOfActive = indexOfActive;
                this.angle = angle;
            }
        }

        struct ColorInfo
        {
            public string main;
            public string sub1;
            public string sub2;

            public ColorInfo(string main, string sub1, string sub2)
            {
                this.main = main;
                this.sub1 = sub1;
                this.sub2 = sub2;
            }
        }

        struct ActivatePurchase
        {
            public string name;
            public bool state;

            public ActivatePurchase(string name, bool state)
            {
                this.name = name;
                this.state = state;
            }
        }

        Dictionary<string, ColorInfo> pairOfPartAndColor;
        Dictionary<string, ScaleInfo> pairOfPartAndScale;

        internal string nameOfSelected;
        Transform highlightedObject;

        GameObject parts;
        GameObject characters;
        GameObject robot;
        GameObject selectedRobot;
        GameObject table;
        GameObject[] activePart;
        GameObject activeCharacter;

        AudioClip equipClip;
        AudioClip rotationClip;
        AudioClip completeClip;
        AudioSource robotAudioSource;

        string activeName;
        char currentColorSelection = 'A';

        void Update()
        {
            if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()) return;

            if (Input.GetMouseButtonDown(0))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

                RaycastHit hitObj;
                if (Physics.Raycast(ray, out hitObj, Mathf.Infinity))
                {
                    robotAudioSource.clip = equipClip;
                    robotAudioSource.Play();

                    if (hitObj.transform.gameObject.layer != LayerMask.NameToLayer("Default")) return;

                    highlightedObject = hitObj.transform;
                    HighlightAgent.Instance.constantOffImmediateAll();
                    if (GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/").gameObject.activeSelf &&
                        !GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/ScrollPanel/Sticker").gameObject.activeSelf)
                        HighlightAgent.Instance.constantOnImmediate(highlightedObject.parent.name, Color.cyan);

                    if (hitObj.transform.name.Contains("Sticker"))
                    {
                        GameObjectAgent.Instance.setActive("UI", "2_Customizing/Cancel", true);
                        GameObjectAgent.Instance.findChild("UI", "2_Customizing/Cancel").transform.position = hitObj.transform.position + new Vector3(0.15f, 0.15f, 0);
                        return;
                    }

                    matchPanelToObject(highlightedObject);

                    GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Head"], false);
                    GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Body"], false);
                    GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Arm_Left"], false);
                    GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Arm_Right"], false);
                    GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Leg_Left"], false);
                    GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Leg_Right"], false);

                    var name = highlightedObject.parent.name;
                    if (name.Contains("head")) GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Head"], true);
                    else if (name.Contains("body")) GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Body"], true);
                    else if (name.Contains("arm_left")) GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Arm_Left"], true);
                    else if (name.Contains("arm_right")) GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Arm_Right"], true);
                    else if (name.Contains("leg_left")) GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Leg_Left"], true);
                    else if (name.Contains("leg_right")) GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Leg_Right"], true);

                    GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/ScrollPanel/Color/A", true);
                    GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/ScrollPanel/Color/B", true);
                    GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/ScrollPanel/Color/C", true);

                    if (!name.Contains("characters"))
                    {
                        string colorName = colorToString(highlightedObject.GetComponent<SkinnedMeshRenderer>().material.GetColor("_Parts1Color"));
                        int index = transform.Find("Frame/ScrollPanel/Color/A/Panel/" + colorName).GetSiblingIndex();

                        StopCoroutine(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/ScrollPanel/Color/A").GetComponent<GUIScrollable>().CLerpTo(index));
                        StartCoroutine(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/ScrollPanel/Color/A").GetComponent<GUIScrollable>().CLerpToCurrent(index));

                        colorName = colorToString(highlightedObject.GetComponent<SkinnedMeshRenderer>().material.GetColor("_Parts2Color"));
                        index = transform.Find("Frame/ScrollPanel/Color/B/Panel/" + colorName).GetSiblingIndex();

                        StopCoroutine(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/ScrollPanel/Color/B").GetComponent<GUIScrollable>().CLerpTo(index));
                        StartCoroutine(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/ScrollPanel/Color/B").GetComponent<GUIScrollable>().CLerpToCurrent(index));

                        colorName = colorToString(highlightedObject.GetComponent<SkinnedMeshRenderer>().material.GetColor("_Parts3Color"));
                        index = transform.Find("Frame/ScrollPanel/Color/C/Panel/" + colorName).GetSiblingIndex();

                        StopCoroutine(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/ScrollPanel/Color/C").GetComponent<GUIScrollable>().CLerpTo(index));
                        StartCoroutine(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/ScrollPanel/Color/C").GetComponent<GUIScrollable>().CLerpToCurrent(index));
                    }
                    GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/ScrollPanel/Color/A", false);
                    GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/ScrollPanel/Color/B", false);
                    GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/ScrollPanel/Color/C", false);

                    GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/ScrollPanel/Color/" + currentColorSelection, true);

                }
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                goToBack();
            }

        }

        void Start()
        {
            pairOfPartAndColor = new Dictionary<string, ColorInfo>();
            pairOfPartAndScale = new Dictionary<string, ScaleInfo>();

            #region find object            

            selectedRobot = GameObjectAgent.Instance.findChild("Object", "SelectedRobot");
            parts = GameObjectAgent.Instance.findChild("Object", "Parts");
            characters = GameObjectAgent.Instance.findChild("Object", "Characters");
            robot = GameObjectAgent.Instance.findChild("Object", "Robot");
            table = GameObjectAgent.Instance.findChild("Object", "Table");

            equipClip = Resources.Load<AudioClip>("Sounds/Customizing/custom_quipped");
            completeClip = Resources.Load<AudioClip>("Sounds/Customizing/customizing_complete");
            robotAudioSource = parts.GetComponent<AudioSource>();

            var scriptOfBot = parts.GetComponent<PartsManager>();
            activePart = scriptOfBot.ActiveParts;

            for (int i = 0; i < parts.transform.childCount; i++)
            {
                var parentOfPart = parts.transform.GetChild(i);
                for (int j = 0; j < parentOfPart.childCount; j++)
                {
                    var part = parentOfPart.GetChild(j);

                    pairOfPartAndColor.Add(part.name, new ColorInfo());
                    pairOfPartAndScale.Add(part.name, new ScaleInfo(2, 0));
                }
            }

            robotAudioSource = characters.GetComponent<AudioSource>();

            var scriptOfCharacter = characters.GetComponent<CharactersManager>();
            activeCharacter = scriptOfCharacter.ActivePart;

            for (int i = 0; i < characters.transform.childCount; i++)
            {
                var parentOfPart = characters.transform.GetChild(i);

                scriptOfCharacter.AddPurchaseData(parentOfPart.name, false);
                //var activatess = scriptOfCharacter.GetActivatePurchases();
                //Debug.Log(activatess[i].state);

                for (int j = 0; j < parentOfPart.childCount; j++)
                {
                    var part = parentOfPart.GetChild(j);

                    pairOfPartAndColor.Add(part.name, new ColorInfo());
                    pairOfPartAndScale.Add(part.name, new ScaleInfo(2, 0));
                }
            }

            //for (int i = 0; i < characters.transform.childCount; i++)
            //{
            //    Color color = new Color(0f, 0f, 0f, 0f);
            //    GameObject child = characters.transform.GetChild(i).transform.GetChild(0).transform.GetChild(0).gameObject;

            //    if (child.name == "Mesh")
            //    {
            //        child.transform.GetChild(0).GetComponent<Renderer>().material.SetColor("_BaseColor", color);
            //        child.transform.GetChild(0).GetComponent<Renderer>().material.SetColor("_1st_ShadeColor", color);
            //        return;
            //    }
            //    child.GetComponent<Renderer>().material.SetColor("_BaseColor", color);
            //    child.GetComponent<Renderer>().material.SetColor("_1st_ShadeColor", color);
            //}
            for (int i = 0; i < characters.transform.childCount; i++)
            {
                
                scriptOfCharacter.ChangeShaderColor(characters.transform.GetChild(i).name, new Color(0f, 0f, 0f, 1f));
            }

            #endregion find object            

            var scrollableOfSticker = GameObjectAgent.Instance.addComponent<GUIScrollable>("UI", "2_Customizing/Frame/ScrollPanel/Sticker");
            //var scrollableOfColor = GameObjectAgent.Instance.addComponent<GUIScrollable>("UI", "2_Customizing/Frame/ScrollPanel/Color");

            #region add event           
            {
                //Parts                
                for (int i = 0; i < nameOfParts.Length; i++)
                {
                    var scrollable = GameObjectAgent.Instance.addComponent<GUIScrollable>(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/" + nameOfParts[i]]);
                    scrollable.init(nameOfParts[i].ToLower());
                    scrollable.action = () =>
                    {
                        if (!highlightedObject) return;
                        if (highlightedObject.name.Contains("Sticker")) return;
                        if (highlightedObject.parent.parent.name.CompareTo(scrollable.MinButtonName) == 0) return;

                        var newPart = scriptOfBot.activate(scrollable.MinButtonName);
                        activeName = newPart.name;

                        if (newPart == null) return;

                        scriptOfBot.matchJoint();
                        HighlightAgent.Instance.constantOnImmediate(newPart.name, Color.cyan);
                        highlightedObject = newPart.transform.GetChild(1);
                    };
                }

                //Characters
                var scroll = GameObjectAgent.Instance.addComponent<GUIScrollable>(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Characters"]);
                scroll.init("Characters".ToLower());
                scroll.action = () =>
                {
                    if (!highlightedObject) return;
                    if (highlightedObject.name.Contains("Sticker")) return;
                    if (highlightedObject.parent.parent.name.CompareTo(scroll.MinButtonName) == 0) return;

                    var newPart = scriptOfCharacter.activate(scroll.MinButtonName);
                    activeName = newPart.name;

                    if (newPart == null) return;

                    //scriptOfBot.matchJoint();
                    HighlightAgent.Instance.constantOnImmediate(newPart.name, Color.cyan);
                    highlightedObject = newPart.transform.GetChild(1);
                };

                //Color
                for (int i = 0; i < nameOfColors.Length; i++)
                {
                    var scrollableOfColor = GameObjectAgent.Instance.addComponent<GUIScrollable>(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Color/" + nameOfColors[i]]);

                    scrollableOfColor.init("color", "bt");

                    scrollableOfColor.action = () => //색을 눌렀을때 작동됨
                    {
                        if (highlightedObject.parent.name.Contains("characters"))
                            return;

                        if (!highlightedObject || highlightedObject.name.Contains("Sticker") ||
                            highlightedObject.parent.parent.name.CompareTo(scrollableOfColor.MinButtonName) == 0) return;

                        Color color = stringToColor(scrollableOfColor.MinButtonName, scrollableOfColor.name, highlightedObject.parent.name);
                        var renderer = highlightedObject.GetComponent<SkinnedMeshRenderer>();
                        var colorInfo = pairOfPartAndColor[highlightedObject.parent.name];
                        switch (scrollableOfColor.name)
                        {
                            case "A":
                                renderer.material.SetColor("_Parts1Color", color);
                                colorInfo.main = scrollableOfColor.MinButtonName;
                                break;

                            case "B":
                                renderer.material.SetColor("_Parts2Color", color);
                                colorInfo.sub1 = scrollableOfColor.MinButtonName;
                                break;

                            case "C":
                                renderer.material.SetColor("_Parts3Color", color);
                                colorInfo.sub2 = scrollableOfColor.MinButtonName;
                                break;
                        }

                        pairOfPartAndColor[highlightedObject.parent.name] = colorInfo;
                    };
                }


                // Scale
                EventTriggerAgent.Instance.addEvent("UI", "2_Customizing/Frame/ScrollPanel/Scale", EventTriggerType.Drag, () =>
                {
                    if (!highlightedObject) return;
                    Slider slider = GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale"].GetComponent<Slider>();
                    if (highlightedObject.parent.name.Contains("bot"))  // scale 13
                        highlightedObject.parent.localScale = new Vector3(12.5f + slider.value, 12.5f + slider.value, 12.5f + slider.value);
                    else if (highlightedObject.parent.name.Contains("characters"))
                    {
                        switch (highlightedObject.parent.name)
                        {
                            case string a when a.Contains("bear"):  // scale 7
                            case string b when b.Contains("bunny"):
                            case string c when c.Contains("catBox"):
                            case string d when d.Contains("chick"):
                            case string e when e.Contains("dog"):
                            case string f when f.Contains("pig"):
                                highlightedObject.parent.localScale = new Vector3(6.5f + slider.value, 6.5f + slider.value, 6.5f + slider.value);
                                break;
                            case string a when a.Contains("boar"):  // scale 3
                            case string b when b.Contains("penguin"):
                                highlightedObject.parent.localScale = new Vector3(2.5f + slider.value, 2.5f + slider.value, 2.5f + slider.value);
                                break;
                            case string a when a.Contains("cactus"): // scale 4
                                highlightedObject.parent.localScale = new Vector3(3.5f + slider.value, 3.5f + slider.value, 3.5f + slider.value);
                                break;
                            case string a when a.Contains("mushroom"): // scale 5
                                highlightedObject.parent.localScale = new Vector3(4.5f + slider.value, 4.5f + slider.value, 4.5f + slider.value);
                                break;
                            case string a when a.Contains("snake"): // scale 6
                                highlightedObject.parent.localScale = new Vector3(5.5f + slider.value, 5.5f + slider.value, 5.5f + slider.value);
                                break;
                            default:
                                break;
                        }
                    }
                    scriptOfBot.matchJoint();

                    var scaleInfo = new ScaleInfo(0, slider.value);
                    pairOfPartAndScale[highlightedObject.parent.name] = scaleInfo;
                });

                /*EventTriggerAgent.Instance.addEvent("UI", "2_Customizing/Frame/ScrollPanel/Scale/Center/Toggle", EventTriggerType.Drag, () =>
                {
                    if (!highlightedObject) return;

                    float x;
                    float y;

                    RaycastHit hit;
                    Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                    float ang = 0;
                    if (Physics.Raycast(ray, out hit, 100f))
                    {
                        x = transform.InverseTransformPoint(hit.point).x;

                        if (x < GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale/Left"].transform.localPosition.x)
                            x = GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale/Left"].transform.localPosition.x;
                        else if (x > GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale/Right"].transform.localPosition.x)
                            x = GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale/Right"].transform.localPosition.x;

                        y = Mathf.Sqrt(332 * 332 - x * x);

                        ang = Mathf.Atan2(y, x) / Mathf.PI * 180 - 90;
                        GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale/Center"].transform.rotation = Quaternion.Euler(0, 0, ang);
                        highlightedObject.parent.localScale = new Vector3(13 - ang / 90, 13 - ang / 90, 13 - ang / 90);

                        scriptOfBot.matchJoint();
                    }

                    float minangle = 360;
                    int closestButtonindex = 2;

                    for (int i = 0; i < GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale/Number"].transform.childCount; i++)
                    {
                        var child = GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale/Number"].transform.GetChild(i);
                        float angle = Mathf.Abs(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale/Center"].transform.rotation.z - child.rotation.z);

                        if (minangle > angle)
                        {
                            minangle = angle;
                            closestButtonindex = i;
                        }
                    }

                    for (int i = 0; i < GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale/Number"].transform.childCount; ++i)
                    {
                        if (closestButtonindex != i)
                            GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/ScrollPanel/Scale/Number/Number_" + (i + 1), ResourcesManager.Instance.sprites["number_" + (i + 1) + "_normal"]);
                        else
                            GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/ScrollPanel/Scale/Number/Number_" + (i + 1), ResourcesManager.Instance.sprites["number_" + (i + 1) + "_select"]);
                    }

                    var scaleInfo = new ScaleInfo(closestButtonindex, ang);
                    pairOfPartAndScale[highlightedObject.parent.name] = scaleInfo;
                });*/

                // Sticker
                scrollableOfSticker.init("StickerAtlas");
                var stickerCamera = GameObjectAgent.Instance.findChild("Camera", "Sticker Camera").GetComponent<Camera>();
                var uiCamera = GameObjectAgent.Instance.findChild("Camera", "UI Camera").GetComponent<Camera>();
                for (int i = 0; i < GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Sticker/Panel"].transform.childCount; i++)
                {
                    var button = GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Sticker/Panel"].transform.GetChild(i);
                    var image = button.Find("Image").gameObject;
                    var stickerParent = GameObjectAgent.Instance.findChild("Object", "Stickers/" + button.name).transform;
                    var dummySticker = GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/Sticker/" + button.name).transform;

                    EventTriggerAgent.Instance.addEvent(image, EventTriggerType.Drag, () =>
                    {
                        if (image.GetComponent<UnityEngine.UI.Image>().sprite.name.CompareTo(scrollableOfSticker.MinButtonName) != 0) return;
                        //if (!stickerParent || stickerParent.childCount == 0) return;

                        RaycastHit rh;
                        Ray ray = uiCamera.ScreenPointToRay(Input.mousePosition);

                        //Ray ray = stickerCamera.ScreenPointToRay(Input.mousePosition);
                        //RaycastHit rh;
                        if (Physics.Raycast(ray, out rh, Mathf.Infinity))
                            dummySticker.transform.localPosition = transform.InverseTransformPoint(rh.point) + new Vector3(0, 600, 0);

                        //sticker.transform.position = new Vector3(rh.point.x, rh.point.y, 0);
                    });

                    EventTriggerAgent.Instance.addEvent(image, EventTriggerType.EndDrag, () =>
                    {
                        if (image.GetComponent<UnityEngine.UI.Image>().sprite.name.CompareTo(scrollableOfSticker.MinButtonName) != 0) return;

                        stickerParent.GetChild(0).transform.position = new Vector3(1000, 1000, 1000);

                        if (!stickerParent || stickerParent.childCount == 1) return;

                        var sticker = stickerParent.GetChild(1);

                        Ray ray = stickerCamera.ScreenPointToRay(Input.mousePosition);
                        RaycastHit rh;

                        if (Physics.Raycast(ray, out rh, Mathf.Infinity) &&
                            rh.transform.gameObject.layer == LayerMask.NameToLayer("Default") &&
                            !rh.transform.name.Contains("Sticker"))
                        {

                            var decal = sticker.GetComponent<DecalSystem.Decal>();
                            if (decal)
                            {
                                sticker.transform.position = rh.point;
                                sticker.transform.SetParent(rh.transform);
                                DecalSystem.DecalBuilder.BuildDecal(decal);

                                if (rh.transform.parent.name.Contains("head"))
                                    sticker.transform.SetParent(rh.transform.parent.Find(Constants.stickerParent[(int)Constants.PART.HEAD]));
                                else if (rh.transform.parent.name.Contains("arm_left"))
                                {
                                    if (sticker.position.y > 2.3f)
                                        sticker.transform.SetParent(rh.transform.parent.Find(Constants.stickerParent[(int)Constants.PART.UPPPERARM_LEFT]));
                                    else
                                        sticker.transform.SetParent(rh.transform.parent.Find(Constants.stickerParent[(int)Constants.PART.ARM_LEFT]));
                                }
                                else if (rh.transform.parent.name.Contains("arm_right"))
                                {
                                    if (sticker.position.y > 2.3f)
                                        sticker.transform.SetParent(rh.transform.parent.Find(Constants.stickerParent[(int)Constants.PART.UPPERARM_RIGHT]));
                                    else
                                        sticker.transform.SetParent(rh.transform.parent.Find(Constants.stickerParent[(int)Constants.PART.ARM_RIGHT]));
                                }
                                else if (rh.transform.parent.name.Contains("leg_left"))
                                    sticker.transform.SetParent(rh.transform.parent.Find(Constants.stickerParent[(int)Constants.PART.LEG_LEFT]));
                                else if (rh.transform.parent.name.Contains("leg_right"))
                                    sticker.transform.SetParent(rh.transform.parent.Find(Constants.stickerParent[(int)Constants.PART.LEG_RIGHT]));
                                else if (rh.transform.parent.name.Contains("body"))
                                {
                                    if (sticker.position.y > 1f)
                                        sticker.transform.SetParent(rh.transform.parent.Find(Constants.stickerParent[(int)Constants.PART.UPPER_BODY]));
                                    else
                                        sticker.transform.SetParent(rh.transform.parent.Find(Constants.stickerParent[(int)Constants.PART.BODY]));
                                }
                            }
                        }

                        dummySticker.transform.localPosition = new Vector3(0, 3000, 0);
                    });
                }

                GUIAgent.Instance.addListener("UI", "2_Customizing/Button/Complete", () =>
                {
                    if (GUIAgent.Instance.GuiObjects["UI/2_Customizing/Complete"].gameObject.activeSelf) return;
                    if (GUIAgent.Instance.GuiObjects["UI/2_Customizing/Naming"].gameObject.activeSelf) return;

                    for (int i = 0; i < activePart.Length; i++)
                    {
                        GameObjectAgent.Instance.setActive(activePart[i], false);
                        GameObjectAgent.Instance.setActive(activePart[i], true);
                    }

                    var activechar = characters.GetComponent<CharactersManager>().ActivePart;
                    GameObjectAgent.Instance.setActive(activechar, false);
                    GameObjectAgent.Instance.setActive(activechar, true);


                    GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame"], false);
                    GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Naming"], true);
                    GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Cancel"], false);
                    GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Complete"].SetActive(false);
                });

                GUIAgent.Instance.addListener("UI", "2_Customizing/Button/Purchase", () =>
                {
                    GUIAgent.Instance.GuiObjects["UI/2_Customizing/Purchase_UIBox"].SetActive(true);
                });

                GUIAgent.Instance.addListener("UI", "2_Customizing/Frame/ScrollPanel/Gacha/Box/Determine", () =>
                {
                    //GUIAgent.Instance.GuiObjects["UI/2_Customizing/RandomGacha"].SetActive(true);
                });

                GUIAgent.Instance.addListener("UI", "2_Customizing/Purchase_UIBox/Box/Determine", () =>
                {
                    if (GUIAgent.Instance.GuiObjects["UI/2_Customizing/Purchase"].gameObject.activeSelf) return;

                    Money money = GUIAgent.Instance.GuiObjects["UI/Money"].GetComponent<Money>();
                    if(money.PurchaseCharacter(500))
                        money.init();
                    else
                    {
                        GUIAgent.Instance.GuiObjects["UI/2_Customizing/RefuseBox"].SetActive(true);
                        return;
                    }

                    var activates = scriptOfCharacter.GetActivatePurchases();
                    for (int i = 0; i < activates.Length; i++)
                    {
                        if (activates[i].name == scroll.MinButtonName)
                        {
                            scriptOfCharacter.ChangeData(activates[i].name, true);
                            //Debug.Log(activates[i].name);
                            scriptOfCharacter.ChangeShaderColor(activates[i].name, new Color(1f, 1f, 1f, 1f));

                            Transform panel = GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Characters"].transform.GetChild(0);
                            panel.GetChild(i).transform.GetChild(0).GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                            panel.GetChild(i).transform.GetChild(2).gameObject.SetActive(false);
                        }
                    }
                    GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Purchase"].SetActive(false);
                    GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Complete"].SetActive(true);
                    GUIAgent.Instance.GuiObjects["UI/2_Customizing/Purchase_UIBox"].SetActive(false);
                });

                GUIAgent.Instance.addListener("UI", "2_Customizing/RandomGacha/Box/Check", () =>
                {
                    Money money = GUIAgent.Instance.GuiObjects["UI/Money"].GetComponent<Money>();
                    if(money.PurchaseCharacter(300))
                        money.init();
                    else
                    {
                        GUIAgent.Instance.GuiObjects["UI/2_Customizing/RefuseBox"].SetActive(true);
                        return;
                    }

                    StopCoroutine(Delay());
                    StartCoroutine(Delay());
                    GUIAgent.Instance.GuiObjects["UI/2_Customizing/RandomGacha/Result"].SetActive(true);

                    var gacha = scriptOfCharacter.GetRandomGacha();
                    var activates = scriptOfCharacter.GetActivatePurchases();
                    if (gacha.Length == 0) return;

                    int randNumber = Random.Range(0, gacha.Length);
                    for (int i = 0; i < activates.Length; i++)
                    {
                        if (activates[i].name == gacha[randNumber].name)
                        {
                            scriptOfCharacter.ChangeData(activates[i].name, true);
                            scriptOfCharacter.ChangeShaderColor(activates[i].name, new Color(1f, 1f, 1f, 1f));

                            Transform panel = GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Characters"].transform.GetChild(0);
                            panel.GetChild(i).transform.GetChild(0).GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                            panel.GetChild(i).transform.GetChild(2).gameObject.SetActive(false);

                            GUIAgent.Instance.GuiObjects["UI/2_Customizing/RandomGacha/Result/ResultImage"].GetComponent<Image>().sprite = ResourcesManager.Instance.sprites[gacha[randNumber].name];
                            GUIAgent.Instance.GuiObjects["UI/2_Customizing/RandomGacha/Result/ResultImage"].GetComponent<Image>().SetNativeSize();
                            GUIAgent.Instance.GuiObjects["UI/2_Customizing/RandomGacha/Result/ResultImage"].transform.localScale = new Vector3(1.4f, 1.4f, 1.4f);                            
                        }
                    }
                });

                GUIAgent.Instance.addListener("UI", "2_Customizing/RandomGacha/Result", () =>
                {
                    GUIAgent.Instance.GuiObjects["UI/2_Customizing/RandomGacha/Result"].GetComponent<Button>().interactable = false;
                });

                GUIAgent.Instance.addListener("UI", "2_Customizing/Title/Prev", () =>
                 {
                     goToBack();
                 });

                for (int i = 0; i < customizingPanel.Length; i++)
                {
                    var nameOfPanel = customizingPanel[i];

                    EventTriggerAgent.Instance.addEvent("UI", "2_Customizing/Frame/Image/" + nameOfPanel, EventTriggerType.PointerClick, () =>
                    {
                        for (int j = 0; j < customizingPanel.Length; j++)
                        {
                            GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/" + customizingPanel[j]].transform.GetChild(0).gameObject.SetActive(true);
                            GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/" + customizingPanel[j]].transform.GetChild(1).gameObject.SetActive(false);
                            GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/" + customizingPanel[j]].SetActive(false);
                        }

                        GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/" + nameOfPanel].SetActive(true);
                        GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/" + nameOfPanel].transform.GetChild(0).gameObject.SetActive(false);
                        GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/" + nameOfPanel].transform.GetChild(1).gameObject.SetActive(true);

                        // if (nameOfPanel.Contains("Scale"))
                        GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/FrameVignetting"], false);
                        //  else
                        //     GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/FrameVignetting"], true);
                        GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Complete"].SetActive(true);
                        GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Purchase"].SetActive(false);

                        if (nameOfPanel.Contains("Color"))
                        {
                            GUIAgent.Instance.GuiObjects["UI/2_Customizing/TextGuide/Text"].GetComponent<Text>().text = "로봇의 색깔을 바꾸어보아요!";
                            GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/Image/A", true);
                            GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/Image/B", true);
                            GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/Image/C", true);
                        }
                        else
                        {
                            GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/Image/A", false);
                            GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/Image/B", false);
                            GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/Image/C", false);
                        }

                        if (nameOfPanel.Contains("Parts"))
                        {
                            GUIAgent.Instance.GuiObjects["UI/2_Customizing/TextGuide/Text"].GetComponent<Text>().text = "로봇의 부위를 선택해 마음대로 꾸며보아요!";
                            GameObjectAgent.Instance.setActive(parts, true);
                            GameObjectAgent.Instance.setActive(characters, false);
                        }

                        if (nameOfPanel.Contains("Gacha"))
                        {

                            GUIAgent.Instance.GuiObjects["UI/2_Customizing/TextGuide/Text"].GetComponent<Text>().text = "새로운 친구들을 뽑아보아요!";
                            GameObjectAgent.Instance.setActive("UI", "2_Customizing/Button", false);
                            GameObjectAgent.Instance.setActive(parts, false);
                            GameObjectAgent.Instance.setActive(characters, false);
                        }
                        else
                            GameObjectAgent.Instance.setActive("UI", "2_Customizing/Button", true);

                        if (nameOfPanel.Contains("Characters"))
                        {
                            GUIAgent.Instance.GuiObjects["UI/2_Customizing/TextGuide/Text"].GetComponent<Text>().text = "귀여운 동물 캐릭터를 선택해봐요!";
                            GameObjectAgent.Instance.setActive(parts, false);
                            GameObjectAgent.Instance.setActive(characters, true);

                            //Transform panel = GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Characters"].transform.GetChild(0);
                            //Debug.Log(panel.childCount);

                            var activates = scriptOfCharacter.GetActivatePurchases();
                            for (int i = 0; i < activates.Length; i++)
                            {
                                //Debug.Log(activates[i].name + " " + activates[i].state);
                                if (activates[i].state == false)
                                {
                                    GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Complete"].SetActive(false);
                                    GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Purchase"].SetActive(true);
                                }
                                else
                                {
                                    GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Complete"].SetActive(true);
                                    GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Purchase"].SetActive(false);
                                }
                            }
                        }


                        if (nameOfPanel.Contains("Scale"))
                        {
                            GUIAgent.Instance.GuiObjects["UI/2_Customizing/TextGuide/Text"].GetComponent<Text>().text = "로봇의 크기를 조절해보아요!";
                        }



                    });
                }

                EventTriggerAgent.Instance.addEvent(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/Image/A"), EventTriggerType.PointerDown, () =>
                {
                    GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/Image/A", ResourcesManager.Instance.sprites["Color_Main_select"]);
                    GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/Image/B", ResourcesManager.Instance.sprites["Color_Sub1"]);
                    GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/Image/C", ResourcesManager.Instance.sprites["Color_Sub2"]);

                    GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/ScrollPanel/Color/A", true);
                    GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/ScrollPanel/Color/B", false);
                    GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/ScrollPanel/Color/C", false);

                    currentColorSelection = 'A';

                    string colorName = colorToString(highlightedObject.GetComponent<SkinnedMeshRenderer>().material.GetColor("_Parts1Color"));
                    int index = transform.Find("Frame/ScrollPanel/Color/A/Panel/" + colorName).GetSiblingIndex();

                    StopCoroutine(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/ScrollPanel/Color/A").GetComponent<GUIScrollable>().CLerpTo(index));
                    StartCoroutine(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/ScrollPanel/Color/A").GetComponent<GUIScrollable>().CLerpToCurrent(index));


                });
                EventTriggerAgent.Instance.addEvent(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/Image/B"), EventTriggerType.PointerDown, () =>
                {
                    GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/Image/A", ResourcesManager.Instance.sprites["Color_Main"]);
                    GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/Image/B", ResourcesManager.Instance.sprites["Color_Sub1_select"]);
                    GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/Image/C", ResourcesManager.Instance.sprites["Color_Sub2"]);

                    GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/ScrollPanel/Color/A", false);
                    GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/ScrollPanel/Color/B", true);
                    GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/ScrollPanel/Color/C", false);

                    currentColorSelection = 'B';


                    string colorName = colorToString(highlightedObject.GetComponent<SkinnedMeshRenderer>().material.GetColor("_Parts2Color"));
                    int index = transform.Find("Frame/ScrollPanel/Color/B/Panel/" + colorName).GetSiblingIndex();

                    StopCoroutine(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/ScrollPanel/Color/B").GetComponent<GUIScrollable>().CLerpTo(index));
                    StartCoroutine(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/ScrollPanel/Color/B").GetComponent<GUIScrollable>().CLerpToCurrent(index));


                });
                EventTriggerAgent.Instance.addEvent(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/Image/C"), EventTriggerType.PointerDown, () =>
                {
                    GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/Image/A", ResourcesManager.Instance.sprites["Color_Main"]);
                    GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/Image/B", ResourcesManager.Instance.sprites["Color_Sub1"]);
                    GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/Image/C", ResourcesManager.Instance.sprites["Color_Sub2_select"]);

                    GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/ScrollPanel/Color/A", false);
                    GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/ScrollPanel/Color/B", false);
                    GameObjectAgent.Instance.setActive("UI", "2_Customizing/Frame/ScrollPanel/Color/C", true);

                    currentColorSelection = 'C';

                    string colorName = colorToString(highlightedObject.GetComponent<SkinnedMeshRenderer>().material.GetColor("_Parts3Color"));
                    int index = transform.Find("Frame/ScrollPanel/Color/C/Panel/" + colorName).GetSiblingIndex();

                    StopCoroutine(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/ScrollPanel/Color/C").GetComponent<GUIScrollable>().CLerpTo(index));
                    StartCoroutine(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Frame/ScrollPanel/Color/C").GetComponent<GUIScrollable>().CLerpToCurrent(index));
                });

                // Old Rotation
                /*
                Slider rotateSlider = GameObjectAgent.Instance.findChild("UI", "2_Customizing/Button/Slider").GetComponent<Slider>();
                rotateSlider.onValueChanged.AddListener((float a) =>
                {
                    parts.transform.rotation = Quaternion.Euler(new Vector3(0f, rotateSlider.value, 0f)); //new Quaternion(0f, rotateSlider.value, 0f, 1f); 했더니 회전속도가 일정하지 않음
                });
                */

                #region 삭제된 기능
                bool click = false;
                EventTriggerAgent.Instance.addEvent(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Button/Left"), EventTriggerType.PointerDown, () =>
                {
                    click = true;
                });

                EventTriggerAgent.Instance.addEvent(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Button/Left"), EventTriggerType.UpdateSelected, () =>
                {
                    if (!click) return;

                    iTween.RotateBy(parts.gameObject, iTween.Hash("y", -0.004f, "time", 0.005f));
                    iTween.RotateBy(characters.gameObject, iTween.Hash("y", -0.006f, "time", 0.005f));
                });

                EventTriggerAgent.Instance.addEvent(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Button/Left"), EventTriggerType.PointerUp, () =>
                {
                    iTween.Stop();
                    click = false;
                });

                EventTriggerAgent.Instance.addEvent(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Button/Right"), EventTriggerType.PointerDown, () =>
                {
                    click = true;
                });

                EventTriggerAgent.Instance.addEvent(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Button/Right"), EventTriggerType.UpdateSelected, () =>
                {
                    if (!click) return;

                    iTween.RotateBy(parts.gameObject, iTween.Hash("y", 0.004f, "time", 0.005f));
                    iTween.RotateBy(characters.gameObject, iTween.Hash("y", 0.006f, "time", 0.005f));
                    //iTween.RotateAdd(parts.gameObject, Vector3.down, 0.002f);
                });

                EventTriggerAgent.Instance.addEvent(GameObjectAgent.Instance.findChild("UI", "2_Customizing/Button/Right"), EventTriggerType.PointerUp, () =>
                {
                    iTween.Stop();
                    click = false;
                });
                #endregion 삭제된 기능

                GUIAgent.Instance.addListener("UI", "2_Customizing/Button/Storage", () =>
                {
                    //GameObjectAgent.Instance.getComponent<GameManager>("UI").changerSprite(GUIAgent.Instance.GuiObjects["UI/6_Storage/Title/Prev"]);
                    //GameObjectAgent.Instance.getComponent<GameManager>("UI").changerSprite(GUIAgent.Instance.GuiObjects["UI/6_Storage/Title/Next"]);

                    //GameManager.Instance.transition();
                    GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                    if (selectedRobot.transform.childCount > 0) //선택 -> 창고
                    {
                        nameOfSelected = selectedRobot.transform.GetChild(0).name;
                        selectedRobot.transform.GetChild(0).SetParent(robot.transform);
                    }

                    GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(selectedRobot, true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(parts, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(characters, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(robot, true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/2_Customizing"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/6_Storage"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive("Background", "6_Storage", true, GameManager.Close + GameManager.Delay);

                    Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
                    {
                        //되돌리기  // 캐릭터 추가 할수도
                        for (int i = 0; i < parts.transform.childCount; i++)
                        {
                            var part = parts.transform.GetChild(i).GetChild(0);
                            part.localScale = new Vector3(13f, 13f, 13f);
                            part.GetChild(1).GetComponent<Renderer>().material.color = new Color(0.784f, 0.784f, 0.784f);
                            for (int j = 0; j < Constants.stickerParent.Length; j++)
                            {
                                var stickerParent = part.Find(Constants.stickerParent[j]);

                                for (int k = 0; k < stickerParent.childCount; k++)
                                {
                                    var sticker = stickerParent.GetChild(k);

                                    if (!sticker.name.Contains("Sticker")) continue;

                                    var newParent = GameObjectAgent.Instance.findChild("Object", "Stickers/" + sticker.name);
                                    sticker.SetParent(newParent.transform);
                                    sticker.localPosition = new Vector3(2000, 2000, 0);
                                }
                            }
                        }

                        robot.transform.position = new Vector3(-1.3f, 0, 0);
                        table.transform.position = new Vector3(-1.1f, -2, 0);
                        robot.transform.rotation = Quaternion.Euler(0, 330, 0);
                    });

                    var scrollableOfStorage = GameObjectAgent.Instance.addComponent<GUIScrollable>(GUIAgent.Instance.GuiObjects["UI/6_Storage/Frame/ScrollPanel/Bot"]);

                    scrollableOfStorage.init("save_");
                    scrollableOfStorage.action = () =>
                    {
                        for (int i = 0; i < robot.transform.childCount; i++)
                        {
                            if (selectedRobot.transform.childCount > 0) selectedRobot.transform.GetChild(0).SetParent(robot.transform);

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
                            {
                                child.SetActive(false);
                            }
                        }
                    };

                    for (int i = 0; i < activePart.Length; i++)
                    {
                        if (GUIAgent.Instance.GuiObjects["UI/2_Customizing/Complete"].gameObject.activeSelf)
                            AnimationAgent.Instance.setInteger(activePart[i].name, "State", 9);
                    }

                    if (GUIAgent.Instance.GuiObjects["UI/2_Customizing/Complete"].gameObject.activeSelf)
                        AnimationAgent.Instance.setInteger(activeCharacter.name, "State", 9);
                });

                var inputField = GUIAgent.Instance.GuiObjects["UI/2_Customizing/Naming"].transform.Find("InputField").Find("Text").GetComponent<UnityEngine.UI.Text>();
                GUIAgent.Instance.addListener("UI", "2_Customizing/Naming/Complete", () => //로봇 이름 쓰고 완성하기 버튼
                {
                    PlayerPrefs.SetInt("hasRobot", 1);

                    if (activeName != null)
                    {
                        if (activeName.Contains("bot"))
                        {
                            //StartCoroutine(Complete(inputField, "bot"));
                            StartCoroutine(Complete("bot"));
                        }
                        else
                        {
                            //StartCoroutine(Complete(inputField, "characters"));
                            StartCoroutine(Complete("characters"));
                        }
                    }


                    if (GUIAgent.Instance.GuiObjects["UI/1_Lobby"].GetComponent<Lobby>().UseTutorial)
                    {
                        GUIAgent.Instance.GuiObjects["UI/2_Customizing/Panel"].SetActive(true);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Tutorial"], true, GameManager.Close);
                    }
                });

                var level = GameObject.Find("Level");

                GUIAgent.Instance.addListener("UI", "2_Customizing/Tutorial/Step 2", () =>
                {
                    GUIAgent.Instance.GuiObjects["UI/2_Customizing/Complete/Frame/Back"].GetComponent<Button>().onClick.Invoke();
                });

                GUIAgent.Instance.addListener("UI", "2_Customizing/Complete/Frame/Back", () => //로봇이 완성되고 로비로 돌아가기 버튼
                {
                    //GameManager.Instance.transition();
                    GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();

                    Debug.Log(activeName);

                    if(activeName != null)
                    {
                        if (activeName.Contains("bot"))
                        {
                            for (int i = 0; i < activePart.Length; i++)
                            {
                                if (GUIAgent.Instance.GuiObjects["UI/2_Customizing/Complete"].gameObject.activeSelf)
                                {
                                    AnimationAgent.Instance.setInteger(activePart[i].name, "State", 9);
                                }
                                else activePart[i].SetActive(false);
                                activePart[i] = null;
                            }
                        }
                        else
                        {
                            if (GUIAgent.Instance.GuiObjects["UI/2_Customizing/Complete"].gameObject.activeSelf)
                            {
                                AnimationAgent.Instance.setInteger(activeCharacter.name, "State", 9);
                            }
                            else activeCharacter.SetActive(false);
                            activeCharacter = null;
                        }
                    }
                    

                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/1_Lobby"], true, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/2_Customizing"], false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(parts, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(characters, false, GameManager.Close + GameManager.Delay);
                    //GameObjectAgent.Instance.delaySetActive(selectedRobot, false, GameManager.Close + GameManager.Delay);
                    GameObjectAgent.Instance.delaySetActive(table, false, GameManager.Close + GameManager.Delay);
                    //ShowSelectedRobotInLobby();

                    if (GUIAgent.Instance.GuiObjects["UI/1_Lobby"].GetComponent<Lobby>().UseTutorial)
                    {
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby"].GetComponent<Lobby>().UseTutorial = false;
                        //GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/TextBox/Hand"].transform.localPosition = new Vector3(354, -1470, 0);
                        GUIAgent.Instance.GuiObjects["UI/1_Lobby/Tutorial/GameStart"].GetComponent<Button>().onClick.Invoke();
                        GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/Planets/1_Earth"].GetComponent<Button>().onClick.Invoke();
                        GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/PlanetGuide/Button"].GetComponent<Button>().onClick.Invoke();
                        GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/Money"], false);
                        // Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () => { GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage1/ScrollPanel/1"].GetComponent<Button>().onClick.Invoke(); });

                        LogSave.Trace(", [" + selectedRobot.transform.GetChild(0).name.Split('_')[1] + "], [Stage 1], [Enter] ");
                        Ingame.stageTryCount = 0;
                        Ingame.getStageNumber = 1;
                        Ingame.getStepNumber = 1;
                        Ingame.isChallenge = false;

                        PuzzleGame.stage = 1;
                        PuzzleGame.step = 1;

                        GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/7_GameStart"], false, GameManager.Close + GameManager.Delay);

                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame"], true, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame"], true, GameManager.Close + GameManager.Delay);
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Bg"], true, GameManager.Close + GameManager.Delay);

                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Tutorial"], true, GameManager.Close + GameManager.Delay);
                        // GUIAgent.Instance.GuiObjects["UI/3_Ingame/Tutorial"].GetComponent<Animator>().enabled = true;
                        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Base/Button_Hints"], true, GameManager.Close + GameManager.Delay);

                        Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
                        {
                            var manager = GameObject.Find("Manager");
                            // var level = GameObject.Find("Level");
                            var mainCamera = GameObjectAgent.Instance.getComponent<Camera>("Camera", "Main Camera");
                            var orthographicCamera = GameObjectAgent.Instance.findChild("Camera", "Orthographic Camera").GetComponent<Camera>();

                            GameObjectAgent.Instance.setActive(level, true);
                            GameObjectAgent.Instance.setActive(manager, true);

                            manager.GetComponent<PuzzleGame>().init();

                            mainCamera.enabled = false;
                            orthographicCamera.enabled = true;
                            //orthographicCamera.transform.rotation = Quaternion.Euler(orthographicRotation);
                        });
                    }
                });

                GUIAgent.Instance.addListener("UI", "2_Customizing/Cancel", () =>
                {
                    if (!highlightedObject) return;

                    var parent = GameObjectAgent.Instance.findChild("Object", "Stickers/" + highlightedObject.name);

                    highlightedObject.SetParent(parent.transform);
                    highlightedObject.localPosition = new Vector3(1000, 1000, 1000);
                    GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Cancel"], false);
                });

                //GUIAgent.Instance.addListener("UI", "1_Lobby/Button", () =>
                //{
                //    if (selectedRobot.transform.childCount > 0)
                //        selectedRobot.transform.GetChild(0).SetParent(robot.transform);

                //    string saved = PlayerPrefs.GetString("name", "");
                //    for (int i = 0; i < robot.transform.childCount; i++)
                //    {
                //        if (robot.transform.GetChild(i).name.Contains("save_") && !saved.Contains(robot.transform.GetChild(i).name))
                //            saved += robot.transform.GetChild(i).name + "/";
                //    }

                //    if (selectedRobot.transform.childCount > 0)  saved += selectedRobot.transform.GetChild(0) + "/";

                //    PlayerPrefs.SetString("name", saved);
                //    //PlayerPrefs.SetString("nameOfSprite", nameOfSprite);


                //    Application.Quit();
                //});

            }
            #endregion add event

            #region

            GameObjectAgent.Instance.setActive(gameObject, false);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["Background/2_Customizing"], false);

            #endregion
        }

        //IEnumerator checkDuplication(bool isComplete, Text inputField)
        //{
        //    if (robot.transform.childCount > 0 || selectedRobot.transform.childCount > 0) //기존에 만들어진 로봇이 있다면
        //    {
        //        List<GameObject> allRobots = new List<GameObject>();

        //        if (selectedRobot.transform.childCount > 0)
        //            allRobots.Add(selectedRobot.transform.GetChild(0).gameObject);

        //        for (int i = 0; i < robot.transform.childCount; i++)
        //        {
        //            allRobots.Add(robot.transform.GetChild(i).gameObject);
        //        }
        //        Debug.Log(isComplete);
        //        Debug.Log(allRobots.Count);
        //        for (int i = 0; i < allRobots.Count; i++)
        //        {
        //            Debug.Log(isComplete);
        //            if (allRobots[i].name.Split('_')[1] == inputField.text) //모든 로봇의 이름과 사용자가 입력한 이름을 비교. 이 부분의 Debug.Log가 찍히지 않음
        //            {
        //                isComplete = false; //중복이 존재함
        //                Debug.Log(isComplete);
        //                break;
        //            }
        //        }
        //    }
        //    yield return null;

        //}

        /*#
                [DllImport("__Internal")]
                private static extern void CustomCompleteNotify(string name,string data);
        */
        Dictionary<string, JSONNode> dict = new Dictionary<string, JSONNode>();
        //IEnumerator Complete(Text inputField, string type)
        IEnumerator Complete(string type)
        {
            bool isComplete = true;

            /* if (robot.transform.childCount > 0) //기존에 만들어진 로봇이 있다면
             {
                 for (int i = 0; i < robot.transform.childCount; i++)
                 {
                     if (robot.transform.GetChild(i).name.Split('_')[1] == inputField.text || inputField.text.Contains("_"))
                     {
                         isComplete = false; //중복이 존재함
                         GameObjectAgent.Instance.findChild("UI", "2_Customizing/Naming/NamingFalse").SetActive(true);
                         break;
                     }
                 }
             }
             if (selectedRobot.transform.childCount > 0)
             {
                 if (selectedRobot.transform.GetChild(0).name.Split('_')[1] == inputField.text || inputField.text.Contains("_"))
                 {
                     isComplete = false; //중복이 존재함
                     GameObjectAgent.Instance.findChild("UI", "2_Customizing/Naming/NamingFalse").SetActive(true);
                 }
             }
            */
            yield return null;

            if (isComplete == true) //중복이 없으면 저장
            {
                EntityType.BotInfo obj = null; // = parts.GetComponent<PartsManager>().BotInfo;  //로봇
                GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Left"], false);
                GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Right"], false);
                if (type == "bot")
                {
                    obj = parts.GetComponent<PartsManager>().BotInfo;
                    parts.transform.rotation = Quaternion.identity;
                }
                else if (type == "characters")
                {
                    obj = characters.GetComponent<CharactersManager>().BotInfo;
                    characters.transform.rotation = Quaternion.identity;
                }

                robot.transform.rotation = Quaternion.identity;

                //GUIAgent.Instance.setText("UI", "2_Customizing/Complete/Panel/Text/Name", inputField.text);                

                //string botName = "save_" + inputField.text;
                string botName = "save_";
                obj.selectedRobotName = botName;
                nameOfSelected = botName;
                //Debug.Log(selectedRobot.name);

                // save
                var data = Converter.Serialize(obj);
                Debug.Log(data);
                //dict.Add("selectedRobotName", JSONNode.Parse(""));
                //dict.Add("Position", JSONNode.Parse(new Vector3(0.0f, 1f, 3f).ToString()));
                //WriteStringToFile(dict);

                PlayerPrefs.SetString(botName, data);
                string saved = PlayerPrefs.GetString("name", "") + botName + "/";
                PlayerPrefs.SetString("name", saved);
                PlayerPrefs.SetString("selectedRobotName", botName);
                PlayerPrefs.Save();
                StreamAgent.Instance.writeFile(data, "Assets/Resources/Level", "BotInfo", "json");
#if UNITY_EDITOR
                StreamWriter streamWriter = new StreamWriter("BotInfo.json");
                streamWriter.Write(data);
                streamWriter.Close();
#endif
                capture(botName);
                robot.gameObject.SetActive(true);
                selectedRobot.gameObject.SetActive(true);
                if (selectedRobot.transform.childCount > 0)
                {
                    //selectedRobot.transform.GetChild(0).SetParent(robot.transform);
                    Transform returnRobot = selectedRobot.transform.GetChild(0);
                    while (returnRobot.childCount > 0)
                    {
                        Transform returnPart = returnRobot.GetChild(0);

                        if (type == "bot")
                        {
                            for (int k = 0; k < parts.transform.childCount; k++)  //로봇
                            {
                                Transform parentOfReturnPart = parts.transform.GetChild(k);
                                if (returnPart.name.Contains(parentOfReturnPart.name))
                                {
                                    returnPart.SetParent(parentOfReturnPart);
                                    returnPart.localScale = Vector3.one * 13;
                                    returnPart.localPosition = new Vector3(0.0f, 0.3f, 0.0f);
                                    returnPart.gameObject.SetActive(false);
                                }
                            }
                            
                        }
                        else if (type == "characters")
                        {
                            for (int k = 0; k < characters.transform.childCount; k++)
                            {
                                Transform parentOfReturnPart = characters.transform.GetChild(k);
                                if (returnPart.name.Contains(parentOfReturnPart.name))
                                {
                                    returnPart.SetParent(parentOfReturnPart);
                                    returnPart.localScale = Vector3.one * 7;
                                    returnPart.localPosition = new Vector3(0.0f, 0.3f, 0.0f);
                                    returnPart.gameObject.SetActive(false);
                                }
                            }
                        }
                        break;
                    }
                    Destroy(returnRobot.gameObject);

                }
                Debug.Log(botName);
                var newRobot = new GameObject(botName);
                newRobot.transform.SetParent(selectedRobot.transform);

                //parts.gameObject.SetActive(false);
                robot.gameObject.SetActive(false);

                GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Naming"], false);
                GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Complete"], true);

                if (type == "bot")
                {
                    for (int i = 0; i < activePart.Length; i++)
                    {
                        activePart[i].transform.SetParent(newRobot.transform);
                        AnimationAgent.Instance.setInteger(activePart[i].name, "State", 0);
                    }
                }
                else if (type == "characters")
                {
                    activeCharacter = characters.GetComponent<CharactersManager>().ActivePart;
                    activeCharacter.transform.SetParent(newRobot.transform);
                    AnimationAgent.Instance.setInteger(activeCharacter.name, "State", 0);
                }

                robotAudioSource.clip = completeClip;
                robotAudioSource.Play();
                // CustomCompleteNotify(inputField.text, data); //Module.OnCustomizingComplete = function(name, data) { console.log(name); console.log(data); }
                
            }
        }

        internal void init()
        {
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Left"], true);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Right"], true);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Complete"], true);


            string selectedObjName = null;

            
            //GameObjectAgent.Instance.getComponent<GameManager>("UI").changerSprite();

            GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/Gacha"].transform.GetChild(0).gameObject.SetActive(true); //가챠 변경 아이콘
            GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/Gacha"].transform.GetChild(1).gameObject.SetActive(false); //가챠 변경 아이콘
            GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/Color"].transform.GetChild(0).gameObject.SetActive(true); //색 변경 아이콘
            GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/Color"].transform.GetChild(1).gameObject.SetActive(false); //색 변경 아이콘
            GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/Scale"].transform.GetChild(0).gameObject.SetActive(true); //스케일 조절 아이콘
            GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/Scale"].transform.GetChild(1).gameObject.SetActive(false); //스케일 조절 아이콘
            GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/A"].transform.gameObject.SetActive(false); //색 영역 아이콘
            GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/B"].transform.gameObject.SetActive(false); //색 영역 아이콘
            GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/C"].transform.gameObject.SetActive(false); //색 영역 아이콘
            GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/Image/A", ResourcesManager.Instance.sprites["Color_Main_select"]);
            GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/Image/B", ResourcesManager.Instance.sprites["Color_Sub1"]);
            GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/Image/C", ResourcesManager.Instance.sprites["Color_Sub2"]);
            currentColorSelection = 'A';
            GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Color/A"].SetActive(true);
            GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Color/B"].SetActive(false);
            GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Color/C"].SetActive(false);
            //GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/Image/Sticker", ResourcesManager.Instance.sprites["bt_sticker_normal"]); //스티커 아이콘
            //GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/ScrollPanel/Scale/Number/Number_3", ResourcesManager.Instance.sprites["number_" + 3 + "_select"]);

            if (selectedRobot.transform.childCount > 0 && selectedRobot.transform.GetChild(0).childCount != 0)
                selectedObjName = selectedRobot.transform.GetChild(0).transform.GetChild(0).gameObject.name;

            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Head"], true);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Body"], false);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Arm_Left"], false);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Arm_Right"], false);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Leg_Left"], false);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/Leg_Right"], false);
            if (selectedObjName == null || selectedObjName.Contains("bot"))
            {
                GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts"], true);
                GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Characters"], false);
                GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/Parts"].transform.GetChild(0).gameObject.SetActive(false);
                GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/Parts"].transform.GetChild(1).gameObject.SetActive(true);
                GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/Characters"].transform.GetChild(0).gameObject.SetActive(true);
                GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/Characters"].transform.GetChild(1).gameObject.SetActive(false);
            }
            else
            {
                GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts"], false);
                GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Characters"], true);
                GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/Parts"].transform.GetChild(0).gameObject.SetActive(true);
                GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/Parts"].transform.GetChild(1).gameObject.SetActive(false);
                GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/Characters"].transform.GetChild(0).gameObject.SetActive(false);
                GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/Image/Characters"].transform.GetChild(1).gameObject.SetActive(true);
            }

            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Color"], false);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Gacha"], false);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale"], false);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Sticker"], false);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame"], true);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Naming"], false);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Complete"], false);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Purchase"], false);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Purchase_UIBox"], false);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/RandomGacha"], false);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Cancel"], false);
            GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["Background/2_Customizing/Clear"], false);

            GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/2_Customizing"], true, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive(robot, false, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive(selectedRobot, false, GameManager.Close + GameManager.Delay);
            if (selectedObjName == null || selectedObjName.Contains("bot"))
            {
                GameObjectAgent.Instance.delaySetActive(parts, true, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(characters, false, GameManager.Close + GameManager.Delay);
            }
            else
            {
                GameObjectAgent.Instance.delaySetActive(parts, false, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(characters, true, GameManager.Close + GameManager.Delay);
            }
            GameObjectAgent.Instance.delaySetActive(gameObject, true, GameManager.Close + GameManager.Delay);
            GameObjectAgent.Instance.delaySetActive(table, true, GameManager.Close + GameManager.Delay);
            table.transform.position = new Vector3(0, -2f, 0);
            //iTween.MoveTo(table, iTween.Hash("x", 0f, "y", -2f, "delay", GameManager.Close, "time", 0));

            //GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale/Center"].transform.rotation = Quaternion.identity;


            parts.GetComponent<PartsManager>().matchJoint();

            for (int i = 0; i < nameOfParts.Length; i++)
            {
                var scrollable = GameObjectAgent.Instance.addComponent<GUIScrollable>(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Parts/" + nameOfParts[i]]);
                if (activePart[i].transform.parent.name != scrollable.MinButtonName)
                    scrollable.matchButtonToCenter(activePart[i].transform.parent.name);
                pairOfPartAndScale[activePart[i].name] = getScaleInfoByScale(activePart[i].transform.localScale.x);

                ColorInfo colorInfo = new ColorInfo();
                colorInfo.main = colorToString(activePart[i].GetComponentInChildren<Renderer>().material.GetColor("_Parts1Color"));
                colorInfo.sub1 = colorToString(activePart[i].GetComponentInChildren<Renderer>().material.GetColor("_Parts2Color"));
                colorInfo.sub2 = colorToString(activePart[i].GetComponentInChildren<Renderer>().material.GetColor("_Parts3Color"));
                pairOfPartAndColor[activePart[i].name] = colorInfo;
            }

            //// 캐릭터 추가
            //var scrollable1 = GameObjectAgent.Instance.addComponent<GUIScrollable>(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Characters"]);
            //if (activeCharacter.transform.parent.name != scrollable1.MinButtonName)
            //    scrollable1.matchButtonToCenter(activeCharacter.transform.parent.name);
            //pairOfPartAndScale[activeCharacter.name] = getScaleInfoByScale(activeCharacter.transform.localScale.x);


            highlightedObject = activePart[0].transform.GetChild(1);
            HighlightAgent.Instance.constantOnImmediate(highlightedObject.parent.name, Color.cyan);
            GameObjectAgent.Instance.addComponent<GUIScrollable>(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Color"]).matchButtonToCenter(pairOfPartAndColor[activePart[0].name].main);
            matchPanelToObject(highlightedObject);
            GUIAgent.Instance.GuiObjects["UI/2_Customizing/Naming"].transform.Find("InputField").Find("Text").GetComponent<UnityEngine.UI.Text>().text = "";

        }

        string colorToString(Color color)
        {
            if (color.Equals(Color.red))
                return "color_red";
            else if (color.Equals(Color.Lerp(Color.red, Color.white, 0.3f)))
                return "color_orange";
            else if (color.Equals(Color.yellow))
                return "color_yellow";
            else if (color.Equals(Color.green))
                return "color_green";
            else if (color.Equals(Color.cyan))
                return "color_blue";
            else
                return "color_base";
        }

        Color stringToColor(string colorName, string name, string botname)
        {
            if (colorName.CompareTo("color_base") == 0)
            {
                Color color = new Color();

                if (botname.Contains("red"))
                {
                    switch (name)
                    {
                        case "A":
                            color = new Color(251 / 255.0f, 85 / 255.0f, 81 / 255.0f);
                            break;
                        case "B":
                            color = new Color(227 / 255.0f, 201 / 255.0f, 93 / 255.0f);
                            break;
                        case "C":
                            color = new Color(1, 1, 1);
                            break;

                    }
                }
                else if (botname.Contains("black"))
                {
                    switch (name)
                    {
                        case "A":
                            color = new Color(250 / 255.0f, 159 / 255.0f, 62 / 255.0f);
                            break;
                        case "B":
                            color = new Color(6 / 255.0f, 10 / 255.0f, 7 / 255.0f);
                            break;
                        case "C":
                            color = new Color(159 / 255.0f, 159 / 255.0f, 159 / 255.0f);
                            break;
                    }
                }
                else if (botname.Contains("green"))
                {
                    switch (name)
                    {
                        case "A":
                            color = new Color(255 / 255.0f, 255 / 255.0f, 133 / 255.0f);
                            break;
                        case "B":
                            color = new Color(87 / 255.0f, 174 / 255.0f, 178 / 255.0f);
                            break;
                        case "C":
                            color = new Color(2 / 255.0f, 240 / 255.0f, 177 / 255.0f);
                            break;
                    }
                }
                else if (botname.Contains("blue"))
                {
                    switch (name)
                    {
                        case "A":
                            color = new Color(255 / 255.0f, 255 / 255.0f, 255 / 255.0f);
                            break;
                        case "B":
                            color = new Color(139 / 255.0f, 111 / 255.0f, 71 / 255.0f);
                            break;
                        case "C":
                            color = new Color(45 / 255.0f, 134 / 255.0f, 255 / 255.0f);
                            break;
                    }
                }


                return color;
            }
            else if (colorName.CompareTo("color_red") == 0) return Color.red;
            else if (colorName.CompareTo("color_orange") == 0) return Color.Lerp(Color.red, Color.white, 0.3f);
            else if (colorName.CompareTo("color_yellow") == 0) return Color.yellow;
            else if (colorName.CompareTo("color_green") == 0) return Color.green;
            else if (colorName.CompareTo("color_blue") == 0) return Color.cyan;

            return new Color(0.784f, 0.784f, 0.784f);
        }

        ScaleInfo getScaleInfoByScale(float scale)
        {
            /* float minangle = 360;
             int closestButtonindex = 2;
             for (int i = 0; i < GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale/Number"].transform.childCount; i++)
             {
                 var child = GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale/Number"].transform.GetChild(i);
                 float angle = Mathf.Abs(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale/Center"].transform.rotation.z - child.rotation.z);

                 if (minangle > angle)
                 {
                     minangle = angle;
                     closestButtonindex = i;
                 }
             }

             return new ScaleInfo(closestButtonindex, (13 - scale) * 90);*/

            return new ScaleInfo(0, scale - 12.5f);
        }

        void matchPanelToObject(Transform obj)
        {
            if (currentColorSelection == 'A')
            {
                var scrollable = GameObjectAgent.Instance.getComponent<GUIScrollable>(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Color/A"]);

                if (pairOfPartAndColor[obj.parent.name].main != scrollable.MinButtonName)
                    scrollable.matchButtonToCenter(pairOfPartAndColor[obj.parent.name].main);
            }
            else if (currentColorSelection == 'B')
            {
                var scrollable = GameObjectAgent.Instance.getComponent<GUIScrollable>(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Color/B"]);

                if (pairOfPartAndColor[obj.parent.name].sub1 != scrollable.MinButtonName)
                    scrollable.matchButtonToCenter(pairOfPartAndColor[obj.parent.name].sub1);
            }
            else if (currentColorSelection == 'C')
            {
                var scrollable = GameObjectAgent.Instance.getComponent<GUIScrollable>(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Color/C"]);

                if (pairOfPartAndColor[obj.parent.name].sub2 != scrollable.MinButtonName)
                    scrollable.matchButtonToCenter(pairOfPartAndColor[obj.parent.name].sub2);
            }

            /*if (GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale/Center"].transform.rotation.z != pairOfPartAndScale[obj.parent.name].angle)
            {
                var scaleInfo = pairOfPartAndScale[obj.parent.name];
                GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale/Center"].transform.rotation = Quaternion.Euler(0, 0, scaleInfo.angle);

                for (int i = 0; i < GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale/Number"].transform.childCount; ++i)
                    GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/ScrollPanel/Scale/Number/Number_" + (i + 1), ResourcesManager.Instance.sprites["number_" + (i + 1) + "_normal"]);

                GUIAgent.Instance.setSprite("UI", "2_Customizing/Frame/ScrollPanel/Scale/Number/Number_" + (scaleInfo.indexOfActive + 1), ResourcesManager.Instance.sprites["number_" + (scaleInfo.indexOfActive + 1) + "_select"]);
            }*/

            Slider slider = GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Scale"].GetComponent<Slider>();
            if (slider.value != pairOfPartAndScale[obj.parent.name].angle)
            {
                slider.value = pairOfPartAndScale[obj.parent.name].angle;
            }

        }

        void capture(string name)
        {
            var camera = GameObjectAgent.Instance.findChild("Camera", "SnapShot Camera").GetComponent<Camera>();

            RenderTexture rt = new RenderTexture(460, 460, 24);
            Texture2D texture = new Texture2D(460, 460, TextureFormat.ARGB32, false);
            camera.targetTexture = rt;
            camera.Render();
            RenderTexture.active = rt;
            texture.ReadPixels(new Rect(0, 0, 460, 460), 0, 0, false);
            texture.Apply();
            byte[] bytes = texture.EncodeToPNG();
            string temp = System.Convert.ToBase64String(bytes);
            string nameOfSprite = PlayerPrefs.GetString("nameOfSprite", "");
            PlayerPrefs.SetString(name + "+texture", temp);
            nameOfSprite += name + "+texture/";
            PlayerPrefs.SetString("nameOfSprite", nameOfSprite);
            PlayerPrefs.Save();

            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
            sprite.name = name;
            ResourcesManager.Instance.sprites[name] = sprite;
            //ResourcesManager.Instance.sprites.Add(name, sprite);


            camera.targetTexture = null;
            RenderTexture.active = null; // JC: added to avoid errors       
            Destroy(rt);
        }

        public void WriteStringToFile(Dictionary<string, JSONNode> dict)
        {
            string path = PathForDocumentsFile("Assets/" + "SimpleJsonTest" + ".json");

            FileStream file = new FileStream(path, FileMode.Create, FileAccess.Write);
            StreamWriter streamWriter = new StreamWriter(file);

            // serialize
            JSONNode serialize = new JSONClass();
            foreach (KeyValuePair<string, JSONNode> data in dict)
            {
                serialize.Add(data.Key, data.Value);
            }

            string str = null;
            str = serialize.ToString();

            streamWriter.WriteLine(str);

            streamWriter.Close();
            file.Close();
        }

        public string PathForDocumentsFile(string filename)
        {
            if (Application.platform == RuntimePlatform.IPhonePlayer)
            {
                string path = Application.dataPath.Substring(0, Application.dataPath.Length - 5);
                path = path.Substring(0, path.LastIndexOf('/'));
                return Path.Combine(Path.Combine(path, "Documents"), filename);
            }

            else if (Application.platform == RuntimePlatform.Android)
            {
                string path = Application.persistentDataPath;
                path = path.Substring(0, path.LastIndexOf('/'));
                return Path.Combine(path, filename);
            }

            else
            {
                string path = Application.dataPath;
                path = path.Substring(0, path.LastIndexOf('/'));
                return Path.Combine(path, filename);
            }
        }

        void goToBack()
        {
            if (GameManager.isTranslate) return;
            if (GUIAgent.Instance.GuiObjects["UI/2_Customizing/Complete"].gameObject.activeSelf) return;

            if (GUIAgent.Instance.GuiObjects["UI/2_Customizing/Naming"].gameObject.activeSelf == true) //이름 쓰는 화면에서 뒤로가기 눌렀을때
            {
                GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame"], true);
                GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Naming"], false);
                GameObjectAgent.Instance.setActive(GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Complete"], true);

                return;
            }
            else
            {
                GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                GameObjectAgent.Instance.delaySetActive(parts, false, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(characters, false, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(table, false, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/2_Customizing"], false, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/1_Lobby"], true, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/1_Lobby"], true, GameManager.Close + GameManager.Delay);
            }
        }

        IEnumerator Delay()  //랜덤가챠 button interactable 켜기
        {
            float timer = 2.0f;

            while (timer > 0)
            {
                timer -= Time.deltaTime;
                yield return null;

                if (timer <= 0)
                {
                    GUIAgent.Instance.GuiObjects["UI/2_Customizing/RandomGacha/Result"].GetComponent<Button>().interactable = true;
                }
            }
        }

    } // class Customizing

} // namespcae Robot.GUI