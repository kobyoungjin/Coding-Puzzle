using UnityEngine;
using System.Collections;
using System.Collections.Generic;

using Robot.Singleton;

//어떻게 바꿀지 생각하기
//public을 쓸바엔 internal로 바꾸자
//나중에 ObjectManager에서 처리하기
public class PartsManager : MonoBehaviour //ObjectResourceManager
{
    readonly string[] nameOfParts = { "head", "body", "arm_left", "arm_right", "leg_left", "leg_right" };
    enum State : int { IDLE1 = 0, IDLE2, WALK, JUMP1, JUMP2, TURNLEFT, TURNRIGHT, ATTACK, SPELL, BASE };

    private List<GameObject> parts;
    private EntityType.BotInfo botInfo;

    public GameObject[] ActiveParts { get; private set; }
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
        ActiveParts = new GameObject[6];
        loadParts(); //로봇 파츠 로딩에 메모리 40MB 가량
        matchJoint();
    }

    #region manage parts

    private void loadParts()  // object/Parts
    {
        if (parts != null) parts.Clear();
        else parts = new List<GameObject>();
        var prefabs = ResourcesManager.Instance.getValues<GameObject>(ResourcesManager.Instance.prefabs, "bot");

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
                if (j == 0 && part.name.Contains("1black")) activate(parent.name);
                else part.SetActive(false);

                parts.Add(part);
            }
        }
    }

    public void matchJoint()
    {
        for(int i = 0; i < ActiveParts.Length; i++)
        {
            if (ActiveParts[i] == null) return;
        }

        Vector3 gap;
        var jointOfBody = ActiveParts[(int)Constants.PART.BODY].transform.Find("Joint_Head");
        gap = jointOfBody.transform.position - ActiveParts[(int)Constants.PART.HEAD].transform.Find("Joint_Head").position;
        ActiveParts[(int)Constants.PART.HEAD].transform.position += gap;

        jointOfBody = ActiveParts[(int)Constants.PART.BODY].transform.Find("Joint_LArm");
        gap = jointOfBody.transform.position - ActiveParts[(int)Constants.PART.ARM_LEFT].transform.Find("Joint_LArm").position;
        ActiveParts[(int)Constants.PART.ARM_LEFT].transform.position += gap;

        jointOfBody = ActiveParts[(int)Constants.PART.BODY].transform.Find("Joint_RArm");
        gap = jointOfBody.transform.position - ActiveParts[(int)Constants.PART.ARM_RIGHT].transform.Find("Joint_RArm").position;
        ActiveParts[(int)Constants.PART.ARM_RIGHT].transform.position += gap;

        jointOfBody = ActiveParts[(int)Constants.PART.BODY].transform.Find("Joint_LFoot");
        gap = jointOfBody.transform.position - ActiveParts[(int)Constants.PART.LEG_LEFT].transform.Find("Joint_LFoot").position;
        ActiveParts[(int)Constants.PART.LEG_LEFT].transform.position += gap;

        jointOfBody = ActiveParts[(int)Constants.PART.BODY].transform.Find("Joint_RFoot");
        gap = jointOfBody.transform.position - ActiveParts[(int)Constants.PART.LEG_RIGHT].transform.Find("Joint_RFoot").position;
        ActiveParts[(int)Constants.PART.LEG_RIGHT].transform.position += gap;
    }

    public GameObject activate(string partName)
    {

        for (int i = 0; i < transform.childCount; i++)
        {
            var parentOfPart = transform.GetChild(i);

            if (!partName.Contains(parentOfPart.name)) continue;

            for (int j = 0; j < nameOfParts.Length; j++)
            {
                if (partName.Contains(nameOfParts[j]))
                {
                    if (ActiveParts[j]) {
                        ActiveParts[j].SetActive(false);
                    }

                    var newPart = parentOfPart.GetChild(0).gameObject;
                    ActiveParts[j] = newPart;
                    newPart.SetActive(true);
                    return newPart;
                }
            }
        }

        return null;
    }
    
    #endregion manage parts
}
