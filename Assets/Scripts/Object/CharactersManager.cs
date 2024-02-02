using UnityEngine;
using System.Collections;
using System.Collections.Generic;

using Robot.Singleton;

public class CharactersManager : MonoBehaviour
{
    readonly string[] nameOfCharacters = { "bear", "boar", "bunny", "cactus", "catBox", "chick", "dog", "mushroom", "penguin", "pig", "snake" };
    enum State : int { IDLE1 = 0, IDLE2, WALK, JUMP1, JUMP2, TURNLEFT, TURNRIGHT, ATTACK, SPELL, BASE };

    //[System.Serializable]
    public struct ActivatePurchase
    {
        public string name;
        public bool state;
    }

    private List<GameObject> character;

    private EntityType.BotInfo botInfo;

    public GameObject ActivePart { get; private set; }
    List<ActivatePurchase> activatePurchases;


    string selectedRobotName;
    public EntityType.BotInfo BotInfo
    {
        get
        {
            if (botInfo == null)
                BotInfo = new EntityType.BotInfo(gameObject, selectedRobotName);
            else
                botInfo.set(gameObject, selectedRobotName);

            return botInfo;
        }
        set
        {
            botInfo = value;
        }
    }

    void Awake()
    {
        AnimationAgent.Instance.registerAnimator(gameObject.name, gameObject.GetComponent<Animator>());
        //matchJoint();
    }

    void Start()
    {
        activatePurchases = new List<ActivatePurchase>();
        loadCharacters();
    }

    private void loadCharacters()  // object/characters
    {
        if (character != null) character.Clear();
        else character = new List<GameObject>();

        var prefabs = ResourcesManager.Instance.getValues<GameObject>(ResourcesManager.Instance.prefabs, "characters");

        foreach (var prefab in prefabs)
        {
            var parent = transform.Find(prefab.name);

            for (int j = 0; j < 10; j++)
            {
                GameObject part = Instantiate(prefab) as GameObject;
                part.transform.position = new Vector3(0f, 0.3f, 0f);

                part.transform.SetParent(parent);
                part.name = j + "_" + prefab.name;

                var rendered = part.transform.GetChild(1).gameObject;
                AnimationAgent.Instance.registerAnimator(part.name, part.GetComponent<Animator>());
                HighlightAgent.Instance.registerHighlighter(part.name, rendered.GetComponent<HighlightingSystem.Highlighter>());
                if (j == 0 && part.name.Contains("1bear")) activate(parent.name);
                else part.SetActive(false);

                character.Add(part);
            }
        }
    }
    //public void matchjoint()
    //{
    //    for (int i = 0; i < activeparts.length; i++)
    //    {
    //        if (activeparts[i] == null) return;
    //    }

    //    vector3 gap;
    //    var jointofbody = activeparts[(int)constants.part.body].transform.find("joint_head");
    //    gap = jointofbody.transform.position - activeparts[(int)constants.part.head].transform.find("joint_head").position;
    //    activeparts[(int)constants.part.head].transform.position += gap;

    //    jointofbody = activeparts[(int)constants.part.body].transform.find("joint_larm");
    //    gap = jointofbody.transform.position - activeparts[(int)constants.part.arm_left].transform.find("joint_larm").position;
    //    activeparts[(int)constants.part.arm_left].transform.position += gap;

    //    jointofbody = activeparts[(int)constants.part.body].transform.find("joint_rarm");
    //    gap = jointofbody.transform.position - activeparts[(int)constants.part.arm_right].transform.find("joint_rarm").position;
    //    activeparts[(int)constants.part.arm_right].transform.position += gap;

    //    jointofbody = activeparts[(int)constants.part.body].transform.find("joint_lfoot");
    //    gap = jointofbody.transform.position - activeparts[(int)constants.part.leg_left].transform.find("joint_lfoot").position;
    //    activeparts[(int)constants.part.leg_left].transform.position += gap;

    //    jointofbody = activeparts[(int)constants.part.body].transform.find("joint_rfoot");
    //    gap = jointofbody.transform.position - activeparts[(int)constants.part.leg_right].transform.find("joint_rfoot").position;
    //    activeparts[(int)constants.part.leg_right].transform.position += gap;
    //}

    public GameObject activate(string partName)
    {
        //Debug.Log(partName);
        for (int i = 0; i < transform.childCount; i++)
        {
            var parentOfPart = transform.GetChild(i);

            if (!partName.Contains(parentOfPart.name)) continue;

            for (int j = 0; j < nameOfCharacters.Length; j++)
            {
                if (activatePurchases.Count != 0)
                {
                    if (activatePurchases[j].state && activatePurchases[j].name == partName)
                    {
                        GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Complete"].SetActive(true);
                        GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Purchase"].SetActive(false);

                        ChangeShaderColor(parentOfPart.name, new Color(1f, 1f, 1f, 1f));
                    }
                    else if (!activatePurchases[j].state && activatePurchases[j].name == partName)
                    {
                        GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Complete"].SetActive(false);
                        GUIAgent.Instance.GuiObjects["UI/2_Customizing/Button/Purchase"].SetActive(true);

                        ChangeShaderColor(parentOfPart.name, new Color(0, 0, 0, 1f));
                    }
                }
            }

            for (int j = 0; j < nameOfCharacters.Length; j++)
            {
                if (partName.Contains(nameOfCharacters[j]))
                {
                    if (ActivePart)
                        ActivePart.SetActive(false);

                    var newPart = parentOfPart.GetChild(0).gameObject;
                    ActivePart = newPart;
                    newPart.SetActive(true);

                    return newPart;
                }
            }
        }

        return null;
    }

    public void AddPurchaseData(string name, bool type)
    {
        ActivatePurchase purchaseData = new ActivatePurchase();
        purchaseData.name = name;
        purchaseData.state = type;

        activatePurchases.Add(purchaseData);
    }

    public ActivatePurchase[] GetActivatePurchases()
    {
        return activatePurchases.ToArray();
    }

    public ActivatePurchase[] GetRandomGacha()
    {
        List<ActivatePurchase> random = new List<ActivatePurchase>();

        for (int i = 0; i < activatePurchases.Count; i++)
        {
            if (activatePurchases[i].state == false)
            {
                random.Add(activatePurchases[i]);
            }
        }

        return random.ToArray();
    }

    public void ChangeData(string name, bool type)  // false 바꿔주는 함수
    {
        for (int i = 0; i < activatePurchases.Count; i++)
        {
            if(activatePurchases[i].name == name)
            {
                ActivatePurchase temp = activatePurchases[i];
                temp.state = type;
                activatePurchases[i] = temp;
            }
        }
    }

    public void ChangeShaderColor(string name, Color color)
    {
        if (name == null) return;

        string sub = name.Substring(name.IndexOf('_') + 1).Trim();

        for (int i = 0; i < transform.childCount; i++)
        {
            if(this.transform.GetChild(i).name.Contains(sub))
            {
                GameObject child = this.transform.GetChild(i).transform.GetChild(0).transform.GetChild(0).gameObject;
                if (child.name == "Mesh")
                {
                    for (int j = 0; j < child.transform.childCount; j++)
                    {
                        child.transform.GetChild(j).GetComponent<Renderer>().material.SetColor("_BaseColor", color);
                        child.transform.GetChild(j).GetComponent<Renderer>().material.SetColor("_1st_ShadeColor", color);
                    }
                    return;
                }

                child.GetComponent<Renderer>().material.SetColor("_BaseColor", color);
                child.GetComponent<Renderer>().material.SetColor("_1st_ShadeColor", color);
            }
        }
    }
}
