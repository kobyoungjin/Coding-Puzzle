using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

using Robot.Singleton;
using Robot.GUI;
using System.IO;

public class PuzzleGame : MonoBehaviour
{
    struct BaseInfo
    {
        public Transform BaseOfPanel { get; set; }
        public Transform BaseOfIndicator { get; set; }
        public int Index { get; set; }

        public BaseInfo(Transform baseOfPanel, Transform baseOfIndicator, int index)
        {
            BaseOfPanel = baseOfPanel;
            BaseOfIndicator = baseOfIndicator;
            Index = index;
        }
    }

    enum NODETYPE { NOTEXIST, TOP, MID, BOTTOM };

    AudioClip goClip;
    AudioClip turnClip;
    AudioClip jumpUpClip;
    AudioClip jumpDownClip;
    AudioClip attackClip;
    AudioClip enemyDownClip;
    AudioClip purifyClip;
    AudioClip warpClip;
    AudioClip missionCompleteClip;
    AudioClip stageCompleteClip;
    public AudioSource robotAudioSource;
    AudioSource walkAudioSource;

    GraphNode curNode; // should not be null.
    GameObject boxParent;
    GameObject objectsParent;
    GameObject selectedRobot;
    GameObject indicator_main;
    GameObject indicator_G1;
    GameObject indicator_G2;
    Camera orthographicCam;
    List<EntityType.BoxData> enemies = new List<EntityType.BoxData>();
    Level level;
    float speed = 1.5f;
    public static int stage = 1;
    public static int step = 1;
    public static int maxStage = 1;
    public static int maxStep = 1;
    public static float inGameSpeed = 1;
    Vector3 goPosRegulate = new Vector3(0, 0.02f, 0);
    Vector3 attackPosRegulate = new Vector3(-0.3f, 3f, -4f);
    Vector3 attackRotRegulate = new Vector3(0f, 270f, 0);

    Stack<BaseInfo> stackOfBase = new Stack<BaseInfo>();
    float pTime = 0.0f;
    void Awake()
    {
        //Screen.SetResolution(Screen.width, Screen.width * 16 / 9, true);

        ResourcesManager.Instance.initResourcesManager();
        HighlightAgent.Instance.initHighlightAgent();

        goClip = Resources.Load<AudioClip>("Sounds/Ingame/Go/robot_walk_1");
        turnClip = Resources.Load<AudioClip>("Sounds/Ingame/Turn/Robot_Turn01");
        jumpUpClip = Resources.Load<AudioClip>("Sounds/Ingame/Jump/JumpUp");
        jumpDownClip = Resources.Load<AudioClip>("Sounds/Ingame/Jump/JumpDown");
        attackClip = Resources.Load<AudioClip>("Sounds/Ingame/Action/Enemy_Hit1");
        enemyDownClip = Resources.Load<AudioClip>("Sounds/Ingame/Action/Enemy_Down01");
        purifyClip = Resources.Load<AudioClip>("Sounds/Ingame/Action/purify02");
        warpClip = Resources.Load<AudioClip>("Sounds/Ingame/Action/warp03");
        missionCompleteClip = Resources.Load<AudioClip>("Sounds/Ingame/MissionComplete01");
        stageCompleteClip = Resources.Load<AudioClip>("Sounds/Ingame/StageComplete");
        robotAudioSource = GameObject.Find("Object/SelectedRobot").GetComponent<AudioSource>();
        walkAudioSource = GameObject.Find("Object/WalkAudioSource").GetComponent<AudioSource>();

        selectedRobot = GameObjectAgent.Instance.findChild("Object", "SelectedRobot");
        boxParent = GameObjectAgent.Instance.findChild("Level", "ToBeActivated/Boxes");
        objectsParent = GameObjectAgent.Instance.findChild("Level", "ToBeActivated/Objects");
        level = GameObject.Find("Level").GetComponent<Level>();
        indicator_main = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Indicator_main");
        indicator_G1 = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Indicator_G1");
        indicator_G2 = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Indicator_G2");
        orthographicCam = GameObjectAgent.Instance.findChild("Camera", "Orthographic Camera").GetComponent<Camera>();

    }

    void Start()
    {
        GUIAgent.Instance.addListener("UI", "3_Ingame/RandomGacha/Result", () =>
        {
            GUIAgent.Instance.GuiObjects["UI/3_Ingame/RandomGacha/Result"].GetComponent<Button>().interactable = false;
        });

        if(PlayerPrefs.HasKey(0 + "-" + 0))
        {
            return;
        }
        else
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 20; j++)
                {
                    string temp = i + "-" + j;
                    PlayerPrefs.SetString(temp, "0");
                }
            }
            PlayerPrefs.Save();
        }
    }

    internal void init() //play 할때마다 실행됨
    {
        //setSpeed();
        Time.timeScale = PuzzleGame.inGameSpeed;




        iTween.Stop(selectedRobot);
        MoveAgent.Instance.stop();
        StopCoroutine("start");
        enemies.Clear();

        //읽어야할 레벨 문자열 가져오기
        level.setLevel(string.Format("{0}{1:D2}{2:D2}", (Ingame.isChallenge == true) ? "challenge" : "", step, stage));
        orthographicCam.nearClipPlane = -30f;

        curNode = level.StartNode;

        selectedRobot.transform.position = curNode.BoxData.Pos + new Vector3(0, 0.21f, 0);
        selectedRobot.transform.GetChild(0).localScale = new Vector3(0.1f, 0.1f, 0.1f);
        selectedRobot.transform.GetChild(0).localPosition = new Vector3(0, 0, 0f);
        selectedRobot.transform.GetChild(0).localRotation = Quaternion.identity;
        selectedRobot.transform.rotation = Quaternion.identity;
        indicator_main.transform.position = new Vector3(0, -1500, 0);
        indicator_G1.transform.position = new Vector3(0, -1500, 0);
        indicator_G2.transform.position = new Vector3(0, -1500, 0);
        robotAudioSource.volume = 0.7f;

        // TODO:
        // just in case there is no neighbor to visit, you may try to change your rotation.
        // unfortunately, this will cause infinite loop.
        // please try to avoid the infinite loop.
        float y = Mathf.Abs(selectedRobot.transform.rotation.y) % 360; // 0 <= y  < 360
                                                                       // if y is less than -360, it means that the code tried enough iteration to find a visitable node.

        GameObject tileStart = GameObject.Find("Level/ToBeActivated/Boxes/Tile_Start");
        //로봇이 화살표 방향을 바라보도록 변경 해야함.

        Debug.Log(tileStart.transform.rotation.eulerAngles.x);
        Debug.Log(tileStart.transform.rotation.eulerAngles.y);
        Debug.Log(tileStart.transform.rotation.eulerAngles.z);
        selectedRobot.transform.rotation = Quaternion.Euler(new Vector3(0, tileStart.transform.rotation.eulerAngles.y, 0));

        /*
        while (findFrontNode(curNode.Neighbour) == null && y >= -360) 
        {
            y -= 90;
            selectedRobot.transform.rotation =  Quaternion.Euler(0, y, 0);
        }
        */

        GUIAgent.Instance.GuiObjects["UI/3_Ingame/SoundSelect"].transform.GetChild(step - 1).gameObject.SetActive(true);  // IngameBGM on

        GUIAgent.Instance.setSprite("UI", "3_Ingame/Top/Image/Number_StepTens", ResourcesManager.Instance.sprites[(step / 10).ToString()]);
        GUIAgent.Instance.setSprite("UI", "3_Ingame/Top/Image/Number_Step", ResourcesManager.Instance.sprites[(step % 10).ToString()]);
        GUIAgent.Instance.setSprite("UI", "3_Ingame/Top/Image/Number_Zero", ResourcesManager.Instance.sprites[(stage / 10).ToString()]);
        GUIAgent.Instance.setSprite("UI", "3_Ingame/Top/Image/Number_Stage", ResourcesManager.Instance.sprites[(stage % 10).ToString()]);

        for (int j = 0; j < selectedRobot.transform.GetChild(0).childCount; j++)
            AnimationAgent.Instance.setInteger(selectedRobot.transform.GetChild(0).GetChild(j).name, "State", 0);
        AnimationAgent.Instance.Animators[selectedRobot.name].Play("Dummy", 0, 0);

        //GUIAgent.Instance.GuiObjects["UI/3_Ingame/PopUp"].GetComponent<RectTransform>().sizeDelta = new Vector2(1, 1);
        //GUIAgent.Instance.GuiObjects["UI/3_Ingame/PopUp"].SetActive(false);        
    }

    internal void play()
    {
        //init();        
        StartCoroutine("start");
    }

    void setSpeed()
    {
        var inputfield = GameObjectAgent.Instance.getComponent<UnityEngine.UI.InputField>("UI", "3_Ingame/InputField");

        if (inputfield.text.Length == 0) return;

        speed = float.Parse(inputfield.text);
    }
    void setAnimState(int index)
    {
        for (int i = 0; i < selectedRobot.transform.GetChild(0).childCount; i++)
        {
            if (selectedRobot.transform.GetChild(0).GetChild(i).name.Contains("bot"))
            {
                AnimationAgent.Instance.setInteger(selectedRobot.transform.GetChild(0).GetChild(i).name, "State", index);
            }
        }
    }

    public void openURL()
    {
        Application.OpenURL("https://drive.google.com/file/d/1Y07tcpwuf4TXAUh_H6I1tqXbCgGvhkcS/view?usp=sharing");
    }

    public void openTextBook()
    {
        Application.OpenURL("https://drive.google.com/file/d/17YERPyx0CjTi8CDO6zd_PLDB_wKz_INl/view?usp=sharing");
    }
    float moveByPanel(string panelName)
    {
        Debug.Log("moveByPanel");
        GraphNode node = null;
        NODETYPE type = NODETYPE.NOTEXIST;

        if ((panelName.CompareTo("Go") == 0 || panelName.CompareTo("Jump") == 0 || panelName.CompareTo("Action") == 0))
        {
            node = findFrontNode(curNode.Neighbour);
            if (node != null) type = getNodeType(node);
        }
        for (int i = 0; i < selectedRobot.transform.GetChild(0).childCount; i++)
        {
            if (selectedRobot.transform.GetChild(0).GetChild(i).name.Contains("bot"))
            {
                AnimationAgent.Instance.Animators[selectedRobot.transform.GetChild(0).GetChild(i).name].speed = Constants.Time * speed;
            }
        }

        float time = AnimationAgent.Instance.Animators[selectedRobot.transform.GetChild(0).GetChild(0).name].GetCurrentAnimatorClipInfo(0)[0].clip.length;

        selectedRobot.transform.position = curNode.BoxData.Pos + new Vector3(0, 0.21f, 0);

        switch (panelName)
        {
            case "Go":
                setAnimState(2);

                time = ResourcesManager.Instance.animationClips["robot_walk"].length - 0.1f;

                if (node != null && !node.Equals(curNode) && type == NODETYPE.MID)// && node.BoxData.IsTransport == true)
                {
                    MoveAgent.Instance.MoveTo(selectedRobot.gameObject, node.BoxData.Pos - goPosRegulate, time / speed);
                    curNode = node;
                }

                //AudioClip goClip = Resources.Load<AudioClip>("Sounds/robot_walk_1");                                 //임시
                //Sound.Instance.playSound(GameObject.Find("Object/SelectedRobot").GetComponent<AudioSource>(), goClip, 1.0f);//임시
                robotAudioSource.clip = goClip;
                robotAudioSource.Play();
                walkAudioSource.PlayDelayed(0.5f);
                break;

            case "Jump":
                Debug.Log("Jump");
                setAnimState(0);
                if (node != null)// && node.BoxData.IsTransport == true)
                {

                    if (type == NODETYPE.TOP)
                    {
                        setAnimState(4);

                        AnimationAgent.Instance.Animators[selectedRobot.name].speed = Constants.Time * speed;
                        AnimationAgent.Instance.Animators[selectedRobot.name].Play("JumpUp", 0, 0);
                        robotAudioSource.clip = jumpUpClip;
                        robotAudioSource.Play();

                        time = ResourcesManager.Instance.animationClips["JumpUp"].length;

                        curNode = node;
                    }
                    else if (type == NODETYPE.BOTTOM)
                    {
                        setAnimState(3);

                        AnimationAgent.Instance.Animators[selectedRobot.name].speed = Constants.Time * speed;
                        AnimationAgent.Instance.Animators[selectedRobot.name].Play("JumpDown", 0, 0);
                        robotAudioSource.clip = jumpDownClip;
                        robotAudioSource.Play();

                        time = ResourcesManager.Instance.animationClips["JumpDown"].length;

                        curNode = node;
                    }

                }

                //AudioClip jumpClip = Resources.Load<AudioClip>("Sounds/robot_jump");                                 //임시
                //Sound.Instance.playSound(GameObject.Find("Object/SelectedRobot").GetComponent<AudioSource>(), jumpClip, 1.0f);//임시

                break;
            case "Left":
                setAnimState(5);
                robotAudioSource.clip = turnClip;
                robotAudioSource.Play();

                time = ResourcesManager.Instance.animationClips["robot_turn_L"].length;
                StartCoroutine(MoveAgent.Instance.turnLeft(selectedRobot, time / speed));
                break;
            case "Right":
                setAnimState(6);
                robotAudioSource.clip = turnClip;
                robotAudioSource.Play();

                time = ResourcesManager.Instance.animationClips["robot_turn_R"].length;
                StartCoroutine(MoveAgent.Instance.turnRight(selectedRobot, time / speed));
                break;
            case "Action":
                setAnimState(0);

                Debug.Log("Action");
                time = ResourcesManager.Instance.animationClips["robot_idle1"].length;
                if (curNode.BoxData.IsEnd.Equals(true) && level.Count.Equals(0))
                {

                    StartCoroutine(clearStage());
                    //break;

                }

                //NOTEXIST를 체크할 필요가 없을것으로 보임.
                //type != NODETYPE.NOTEXIST && 삭제
                //node null 체크를 해주지않을 경우, 아래에서 참조하는 node 관련부분에 null reference exception 이 발생
                //node != null &&
                else if (!curNode.BoxData.Name.Contains("Transport"))
                {

                    if (node == null)
                    {
                        Debug.Log("node null attack");
                        GameObject oilTank = null;
                        /*
                        for (int i = 0; i < objectsParent.transform.childCount; i++)
                        {
                            //child 가 BoringMachine일 경우
                            //var child = objectsParent.transform.GetChild(i);
                            //if (!child.name.Contains("BoringMachine")) continue;

                           
                            //if (Vector3.Distance(selectedRobot.transform.position, child.transform.position) <= 0.3f)
                            //oilTank = child.gameObject;
                            break;
                        }

                        */
                        RaycastHit hit;
                        if (Physics.Raycast(selectedRobot.transform.position, selectedRobot.transform.forward * -1, out hit))
                        {
                            //collider 가 BoringMachine 의 자식인 Object22 에 있기때문에, Object22로 체크하고 그 부모인 BoringMachine에 접근.
                            if (hit.transform.name.Contains("Object022"))
                            {
                                oilTank = hit.transform.parent.gameObject;
                            }
                        }

                        if (oilTank != null && oilTank.transform.GetChild(1).gameObject.activeSelf)
                        {
                            setAnimState(7);


                            Utility.Instance.delayAction(0.5f, () =>
                            {
                                oilTank.transform.GetChild(1).GetComponent<Boringmachine>().playAnimation(speed);
                                robotAudioSource.clip = attackClip;
                                robotAudioSource.Play();

                                var attackEffect = level.transform.Find("Effects/Attack1");
                                attackEffect.SetParent(selectedRobot.transform.GetChild(0).transform);
                                attackEffect.localPosition = attackPosRegulate;
                                attackEffect.localRotation = Quaternion.Euler(attackRotRegulate);
                                var enemyEffect2 = level.transform.Find("Effects/EnemyDown2");
                                enemyEffect2.SetParent(oilTank.transform);
                                enemyEffect2.localPosition = Vector3.zero;
                                Utility.Instance.delayAction(3f, () =>
                                {
                                    attackEffect.SetParent(level.transform.Find("Effects"));
                                    enemyEffect2.SetParent(level.transform.Find("Effects"));
                                });
                            });
                            Utility.Instance.delayAction(1.5f, () =>
                            {
                                robotAudioSource.clip = enemyDownClip;
                                robotAudioSource.Play();

                                var enemyEffect1 = level.transform.Find("Effects/EnemyDown1");
                                enemyEffect1.SetParent(oilTank.transform);
                                enemyEffect1.localPosition = Vector3.zero;
                                Utility.Instance.delayAction(3f, () =>
                                {
                                    enemyEffect1.SetParent(level.transform.Find("Effects"));
                                });
                            });

                            time = 1.5f;
                            level.Count--;

                            //node.BoxData.Traversable = true;
                        }
                    }

                    else if (type != NODETYPE.NOTEXIST && !node.BoxData.Name.Contains("Plague"))
                    {

                        GameObject oilTank = null;
                        for (int i = 0; i < objectsParent.transform.childCount; i++)
                        {
                            var child = objectsParent.transform.GetChild(i);
                            if (!child.name.Contains("BoringMachine")) continue;


                            if (node.BoxData.Pos + new Vector3(0, 0.55f, 0) == child.position)
                                oilTank = child.gameObject;
                        }

                        if (oilTank != null && oilTank.transform.GetChild(1).gameObject.activeSelf)
                        {
                            setAnimState(7);


                            Utility.Instance.delayAction(0.5f, () =>
                            {
                                oilTank.transform.GetChild(1).GetComponent<Boringmachine>().playAnimation(speed);
                                robotAudioSource.clip = attackClip;
                                robotAudioSource.Play();

                                var attackEffect = level.transform.Find("Effects/Attack1");
                                attackEffect.SetParent(selectedRobot.transform.GetChild(0).transform);
                                attackEffect.localPosition = attackPosRegulate;
                                attackEffect.localRotation = Quaternion.Euler(attackRotRegulate);
                                var enemyEffect2 = level.transform.Find("Effects/EnemyDown2");
                                enemyEffect2.SetParent(oilTank.transform);
                                enemyEffect2.localPosition = Vector3.zero;
                                Utility.Instance.delayAction(3f, () =>
                                {
                                    attackEffect.SetParent(level.transform.Find("Effects"));
                                    enemyEffect2.SetParent(level.transform.Find("Effects"));
                                });
                            });
                            Utility.Instance.delayAction(1.5f, () =>
                            {
                                robotAudioSource.clip = enemyDownClip;
                                robotAudioSource.Play();

                                var enemyEffect1 = level.transform.Find("Effects/EnemyDown1");
                                enemyEffect1.SetParent(oilTank.transform);
                                enemyEffect1.localPosition = Vector3.zero;
                                Utility.Instance.delayAction(3f, () =>
                                {
                                    enemyEffect1.SetParent(level.transform.Find("Effects"));
                                });
                            });

                            time = 1.5f;
                            level.Count--;

                            node.BoxData.IsTransport = true;
                        }
                    }
                    else if (node.BoxData.Name.Contains("Plague") && !enemies.Contains(node.BoxData))
                    {
                        Debug.Log("plague");
                        setAnimState(8);

                        time = ResourcesManager.Instance.animationClips["robot_spell2"].length + ResourcesManager.Instance.animationClips["robot_spell2"].length;


                        node.BoxData.IsTransport = true;
                        level.Count--;
                        for (int i = 0; i < boxParent.transform.childCount; i++)
                        {
                            var box = boxParent.transform.GetChild(i);
                            if (box.position == node.BoxData.Pos)
                            {
                                robotAudioSource.clip = purifyClip;
                                robotAudioSource.PlayDelayed(0.5f);

                                Utility.Instance.delayAction(time / speed, () =>
                                {
                                    box.transform.GetChild(0).gameObject.SetActive(false);
                                    //var materials = box.GetComponent<Renderer>().materials;
                                    //materials[1].mainTexture = ResourcesManager.Instance.textureOfentity["Tile_Basic_2"];
                                    //box.GetComponent<Renderer>().materials = materials;
                                });
                                var plagueEffect = level.transform.Find("Effects/Plague");
                                plagueEffect.SetParent(box);
                                plagueEffect.localPosition = Vector3.zero + new Vector3(0f, 0f, 0.26f);
                                Utility.Instance.delayAction(3f, () =>
                                {
                                    plagueEffect.SetParent(level.transform.Find("Effects"));
                                });
                            }
                        }
                        enemies.Add(node.BoxData);
                    }
                }
                else if (curNode.BoxData.Name.Contains("Transport"))
                {
                    Debug.Log("Transport");
                    setAnimState(1);
                    robotAudioSource.clip = warpClip;
                    robotAudioSource.PlayDelayed(0.5f);

                    time = ResourcesManager.Instance.animationClips["robot_idle1"].length;

                    bool Checker = false;
                    for (int j = 0; j < curNode.Neighbour.Count; j++)
                    {
                        var neighbour = curNode.Neighbour[j];

                        if (curNode.BoxData.Pos == neighbour.BoxData.Pos || curNode.BoxData.Name.CompareTo(neighbour.BoxData.Name) != 0) continue;

                        curNode = neighbour;
                        Checker = true;
                        break;
                    }

                    var warpEffect = level.transform.Find("Effects/WarpEffects").GetChild(0);
                    warpEffect.SetParent(selectedRobot.transform);
                    warpEffect.localPosition = new Vector3(0f, 0.2f, 0f);
                    Utility.Instance.delayAction(3f, () =>
                    {
                        warpEffect.SetParent(level.transform.Find("Effects/WarpEffects"));
                    });

                    if (!Checker)
                        level.Count--;
                }
                else
                {
                    GameObject oilTank = null;
                    for (int i = 0; i < objectsParent.transform.childCount; i++)
                    {
                        var child = objectsParent.transform.GetChild(i);
                        if (!child.name.Contains("BoringMachine")) continue;

                        int rotationY = ((int)Mathf.Round(selectedRobot.transform.localEulerAngles.y / 10) * 10) % 360;

                        switch (rotationY)
                        {
                            case 0:
                                if (child.position == selectedRobot.transform.position + new Vector3(0, 0.07f, -0.25f) ||
                                    child.position == selectedRobot.transform.position + new Vector3(0, -0.07f, -0.25f) ||
                                    child.position == selectedRobot.transform.position + new Vector3(0, 0.07f, -0.25f))
                                    oilTank = child.gameObject;
                                break;
                            case 90:
                                if (child.position == selectedRobot.transform.position + new Vector3(-0.25f, 0.07f, 0) ||
                                    child.position == selectedRobot.transform.position + new Vector3(-0.25f, -0.07f, 0) ||
                                    child.position == selectedRobot.transform.position + new Vector3(-0.25f, 0.07f, 0))
                                    oilTank = child.gameObject;
                                break;
                            case 180:
                                if (child.position == selectedRobot.transform.position + new Vector3(0, 0.07f, 0.25f) ||
                                    child.position == selectedRobot.transform.position + new Vector3(0, -0.07f, 0.25f) ||
                                    child.position == selectedRobot.transform.position + new Vector3(0, 0.07f, 0.25f))
                                    oilTank = child.gameObject;
                                break;
                            case 270:
                                if (child.position == selectedRobot.transform.position + new Vector3(0.25f, 0.07f, 0) ||
                                    child.position == selectedRobot.transform.position + new Vector3(0.25f, -0.07f, 0) ||
                                    child.position == selectedRobot.transform.position + new Vector3(0.25f, 0.07f, 0))
                                    oilTank = child.gameObject;
                                break;
                        }

                    }
                    if (oilTank != null && oilTank.transform.GetChild(1).gameObject.activeSelf && oilTank.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Idle")) //시추기 애니메이션이 다 끝난 후 setactive(false) 되기 때문에 그전에 액션을 다시하면 level.Count--;가 중복으로 먹힘
                    {
                        setAnimState(7);


                        Utility.Instance.delayAction(0.5f, () =>
                        {
                            oilTank.transform.GetChild(1).GetComponent<Boringmachine>().playAnimation(speed);
                            robotAudioSource.clip = attackClip;
                            robotAudioSource.Play();

                            var attackEffect = level.transform.Find("Effects/Attack1");
                            attackEffect.SetParent(selectedRobot.transform.GetChild(0).transform);
                            attackEffect.localPosition = attackPosRegulate;
                            attackEffect.localRotation = Quaternion.Euler(attackRotRegulate);
                            var enemyEffect1 = level.transform.Find("Effects/EnemyDown1");
                            enemyEffect1.SetParent(oilTank.transform);
                            enemyEffect1.localPosition = Vector3.zero;
                            Utility.Instance.delayAction(3f, () =>
                            {
                                attackEffect.SetParent(level.transform.Find("Effects"));
                                enemyEffect1.SetParent(level.transform.Find("Effects"));
                            });
                        });
                        Utility.Instance.delayAction(1.5f, () =>
                        {
                            robotAudioSource.clip = enemyDownClip;
                            robotAudioSource.Play();

                            var enemyEffect2 = level.transform.Find("Effects/EnemyDown2");
                            enemyEffect2.SetParent(oilTank.transform);
                            enemyEffect2.localPosition = Vector3.zero;
                            Utility.Instance.delayAction(3f, () =>
                            {
                                enemyEffect2.SetParent(level.transform.Find("Effects"));
                            });
                        });


                        time = 1.5f;
                        level.Count--;
                    }

                }
                //AudioClip actionClip = Resources.Load<AudioClip>("Sounds/robot_attack");                                 //임시
                //Sound.Instance.playSound(GameObject.Find("Object/SelectedRobot").GetComponent<AudioSource>(), actionClip, 1.0f, 0.5f);//임시

                break;
        }

        return time / speed;
    }

    /*IEnumerator popUp()
    {
        var popUp = GUIAgent.Instance.GuiObjects["UI/3_Ingame/PopUp"];
        popUp.SetActive(true);

        float size = 1;
        while(popUp.GetComponent<RectTransform>().sizeDelta.x < 1400)
        {
            size += 30;
            popUp.GetComponent<RectTransform>().sizeDelta = new Vector2(size, size);
            yield return new WaitForSeconds(0.02f);
        }
    }*/
    IEnumerator cameraMove()
    {
        Vector3 targetToCam = Vector3.zero;
        orthographicCam.orthographicSize = 1.4f;
        float degree;
        Vector3 characterFoward;
        float d360 = 0;
        while (true)
        {
            //어느 시점에 회전을 멈춰 줄지 구해야함.
            targetToCam = (selectedRobot.transform.position - orthographicCam.transform.position).normalized * -1.0f;
            orthographicCam.transform.RotateAround(selectedRobot.transform.position, new Vector3(0.0f, 1.0f, 0.0f), 20 * Time.deltaTime * 10.0f);
            d360 += 20 * Time.deltaTime * 10.0f;

            orthographicCam.orthographicSize = Mathf.Lerp(orthographicCam.orthographicSize, 0.6f, Time.deltaTime * 0.8f);


            orthographicCam.transform.position = new Vector3(orthographicCam.transform.position.x,
                Mathf.Lerp(selectedRobot.transform.GetChild(0).transform.position.y, orthographicCam.transform.position.y, Time.deltaTime * 2.0f),
                orthographicCam.transform.position.z);




            if (selectedRobot.transform.GetChild(0).name.Contains("character"))
            {
                characterFoward = selectedRobot.transform.forward * -1;
            }
            else
            {
                characterFoward = selectedRobot.transform.forward;
            }
            degree = ContAngle(characterFoward, orthographicCam.transform.forward);
            //TODO: 20171019 카메라가 멈추는 조건 재설정 필요

            if ((degree < 10 || degree > 370) && d360 >= 360)
            {
                break;
            }



            orthographicCam.transform.LookAt(selectedRobot.transform);//makes the camera look to it
            yield return null;
        }

        yield break;



        //////카메라무브
        ////Vector3 startPos = orthographicCam.transform.position;
        ////Vector3 targetPos = selectedRobot.transform.position + selectedRobot.transform.forward * -5f;
        ////float startSize = orthographicCam.orthographicSize;
        ////float targetSize = 0.6f;
        ////float distance = 0.0f;
        ////orthographicCam.nearClipPlane = 4.5f;

        ////while (distance < 1f)
        ////{
        ////    orthographicCam.transform.position = Vector3.Lerp(startPos, targetPos, distance);
        ////    orthographicCam.orthographicSize = Mathf.Lerp(startSize, targetSize, distance);
        ////    orthographicCam.transform.LookAt(selectedRobot.transform);
        ////    distance += Time.deltaTime / 2.0f;

        ////    yield return null;
        ////}
        ////StartCoroutine(rayCastBoxAll());
    }

    public float ContAngle(Vector3 fwd, Vector3 targetDir)
    {
        float angle = Vector3.Angle(fwd, targetDir);

        if (AngleDir(fwd, targetDir, Vector3.up) == -1)
        {
            angle = 360.0f - angle;
            if (angle > 359.9999f)
                angle -= 360.0f;
            return angle;
        }
        else
            return angle;
    }
    public int AngleDir(Vector3 fwd, Vector3 targetDir, Vector3 up)
    {
        Vector3 perp = Vector3.Cross(fwd, targetDir);
        float dir = Vector3.Dot(perp, up);

        if (dir > 0.0)
            return 1;
        else if (dir < 0.0)
            return -1;
        else
            return 0;
    }

    IEnumerator rayCastBoxAll()
    {
        float timer = 0;
        GameObject cam = orthographicCam.gameObject;
        GameObject bot = selectedRobot;
        RaycastHit[] objs;

        while (true)
        {
            timer += Time.deltaTime;
            float distanceOfCamAndPlayer = Vector2.Distance(cam.transform.position, bot.transform.position);

            objs = Physics.BoxCastAll(bot.transform.position, bot.transform.lossyScale * 0.3f, bot.transform.forward * -1, bot.transform.rotation, 10.0f);
            //Debug.Log(bot.transform.lossyScale);
            //Debug.Log(bot.transform.lossyScale * 0.3f);
            yield return new WaitForFixedUpdate();

            foreach (RaycastHit obj in objs)
            {
                if (!obj.transform.name.Contains("Tile"))
                {
                    try
                    {
                        obj.transform.GetComponent<MeshRenderer>().enabled = false;
                    }
                    catch
                    {

                    }
                }

            }
            if (timer >= 2f) break;
        }


    }



    // this coroutine is called when a user clicks a "Play" button.
    IEnumerator start()
    {
        var baseMain = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Base/Main").transform;
        var baseG1 = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Base/G1").transform;
        var baseG2 = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Base/G2").transform;

        float waitTime = Random.Range(0.1f, 0.8f);
        WaitForSeconds waitForSeconds = new WaitForSeconds(waitTime);

        yield return new WaitForSeconds(0.3f);



        var curBase = baseMain;
        var curIndicator = indicator_main;
        Color alphaColor = curIndicator.GetComponent<Image>().color; alphaColor.a = 0.5f;
        Color originColor = curIndicator.GetComponent<Image>().color; originColor.a = 1.0f;

        for (int i = 0; i < curBase.childCount; i++)
        {
            var panel = curBase.GetChild(i);
            curIndicator.transform.position = panel.position;

            if (panel.name.CompareTo("G1") == 0 && baseG1.childCount != 0)
            {

                curIndicator.GetComponent<Image>().color = alphaColor;

                stackOfBase.Push(new BaseInfo(curBase, curIndicator.transform, i));
                curBase = baseG1;
                curIndicator = indicator_G1;

                curIndicator.GetComponent<Image>().color = originColor;

                i = -1;
                yield return waitForSeconds;
                continue;
            }
            if (panel.name.CompareTo("G2") == 0 && baseG2.childCount != 0)
            {
                curIndicator.GetComponent<Image>().color = alphaColor;

                stackOfBase.Push(new BaseInfo(curBase, curIndicator.transform, i));
                curBase = baseG2;
                curIndicator = indicator_G2;

                curIndicator.GetComponent<Image>().color = originColor;
                i = -1;
                yield return waitForSeconds;
                continue;
            }

            float time = moveByPanel(panel.name);
            pTime = time;
            curIndicator.transform.position = panel.position;
            yield return new WaitForSeconds(0.2f);
            resetAnimation();
            yield return new WaitForSeconds(0.2f);

            #region old
            //if (selectedRobot.transform.GetChild(0).GetChild(0).GetComponent<Animator>().GetInteger("State") != 2) //walk 상태일때reset이 안되게 하면 (State != 2일때 reset 되도록 하면) walk는 자연스럽게 이어지는데 turn 애니메이션 재생이 안됨
            //{
            //    resetAnimation();
            //    yield return new WaitForSeconds(0.2f);
            //}

            /*
            if (level.Count == 5) //스테이지를 클리어 했을때 갱신되는 사항
            {
                Debug.Log("maxStage : "  + maxStage);
                LogSave.Trace(", [" + selectedRobot.transform.GetChild(0).name.Split('_')[1] + "], [Stage " + Ingame.getStageNumber + "], [Stage Clear !] ");
                GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Button/Play"].GetComponent<Button>().enabled = false;
                if (stage == maxStage)
                {
                    GUIAgent.Instance.GuiObjects["UI/7_GameStart/Stage/ScrollPanel"].transform.GetChild(maxStage - 1).GetComponent<Image>().sprite = ResourcesManager.Instance.sprites["Stage_star_on"];
                    if (maxStage < 25) //최대25 스테이지
                        GUIAgent.Instance.GuiObjects["UI/7_GameStart/Stage/ScrollPanel"].transform.GetChild(maxStage).GetComponent<Button>().enabled = true;
                        
                    maxStage++;
                    Debug.Log("maxStage : " + maxStage);
                    PlayerPrefs.SetInt("stage", maxStage);
                    PlayerPrefs.Save();
                }
                
                stage++;

                yield return new WaitForSeconds(time+1.5f);

                StartCoroutine(cameraMove());

                for (int j = 0; j < selectedRobot.transform.GetChild(0).childCount; j++)
                {
                    if (selectedRobot.transform.GetChild(0).GetChild(j).name.Contains("bot"))
                    {
                        AnimationAgent.Instance.Animators[selectedRobot.transform.GetChild(0).GetChild(j).name].speed = Constants.Time;
                    }
                }

                for (int j = 0; j < selectedRobot.transform.GetChild(0).childCount; j++)
                {
                    if (selectedRobot.transform.GetChild(0).GetChild(j).name.Contains("bot"))
                    {
                        AnimationAgent.Instance.setInteger(selectedRobot.transform.GetChild(0).GetChild(j).name, "State", 0);
                    }
                }

                yield return new WaitForSeconds(0.7f);

                for (int j = 0; j < selectedRobot.transform.GetChild(0).childCount; j++)
                {
                    if (selectedRobot.transform.GetChild(0).GetChild(j).name.Contains("bot"))
                    {
                        AnimationAgent.Instance.setInteger(selectedRobot.transform.GetChild(0).GetChild(j).name, "State", 10); //포즈취하기
                    }
                }

                yield return new WaitForSeconds(1.7f);
                
                StartCoroutine(popUp());
                robotAudioSource.clip = missionCompleteClip;
                robotAudioSource.PlayDelayed(1f);

                var StartRing = level.transform.Find("Effects/StartRing");
                StartRing.SetParent(selectedRobot.transform.GetChild(0));
                StartRing.localPosition = Vector3.zero + new Vector3(0f, 0.55f, 0.0f);
                Utility.Instance.delayAction(3f, () =>
                {
                    StartRing.SetParent(level.transform.Find("Effects"));
                });


                indicator_main.transform.position = new Vector3(0, -1500, 0);
                indicator_G1.transform.position = new Vector3(0, -1500, 0);
                indicator_G2.transform.position = new Vector3(0, -1500, 0);

                yield return new WaitForSeconds(4.0f);                

                GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
                stackOfBase.Clear();

                GameObjectAgent.Instance.delaySetActive("Light", "Base", true, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive("Light", "Ingame", false, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive("Light", "Ingame_Challenge", false, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Top"], false, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom"], false, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Clear"], true, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Clear"], true, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Bg"], false, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(level.gameObject, false, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);

                for (int j = 0; j < selectedRobot.transform.GetChild(0).childCount; j++)
                    AnimationAgent.Instance.setSpeed(selectedRobot.transform.GetChild(0).GetChild(j).name, 1f);
                for (int j = 0; j < selectedRobot.transform.GetChild(0).childCount; j++)
                    AnimationAgent.Instance.setInteger(selectedRobot.transform.GetChild(0).GetChild(j).name, "State", 0);

                level.resetEffect();

                Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
                {
                    //GameObjectAgent.Instance.getComponent<GameManager>("UI").changerSprite(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Clear/Top/Title/Prev"]);
                    //GameObjectAgent.Instance.getComponent<GameManager>("UI").changerSprite(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Clear/Top/Title/Next"]);
                    selectedRobot.transform.GetChild(0).localScale = Vector3.one;
                    selectedRobot.transform.rotation = Quaternion.identity;
                    selectedRobot.transform.position = Vector3.zero;
                    orthographicCam.enabled = false;
                    GameObjectAgent.Instance.getComponent<Camera>("Camera", "Main Camera").enabled = true;
                    GUIAgent.Instance.GuiObjects["UI/3_Ingame/PopUp"].SetActive(false);

                    robotAudioSource.clip = stageCompleteClip;
                    robotAudioSource.Play();
                });

                yield break;
            }
            */
            #endregion old

            yield return new WaitForSeconds(time);

            while (i == curBase.childCount - 1 && stackOfBase.Count > 0) //다른베이스가 실행이 끝나고 이전베이스로 되돌아감
            {
                var baseInfo = stackOfBase.Pop();
                curBase = baseInfo.BaseOfPanel;
                curIndicator.transform.position = new Vector3(0, -1500, 0);
                curIndicator = baseInfo.BaseOfIndicator.gameObject;
                i = baseInfo.Index;

                curIndicator.GetComponent<Image>().color = originColor;
            }

            if (curNode.BoxData.Name.Contains("Transport") && panel.name.CompareTo("Action") == 0)
            {
                selectedRobot.transform.position = curNode.BoxData.Pos + new Vector3(0, 0.21f, 0);
                //selectedRobot.transform.rotation = Quaternion.identity;
                /*
                float y = selectedRobot.transform.rotation.y;

                
                while (curNode.Neighbour.Count != 1 && findFrontNode(curNode.Neighbour) == null)
                {
                    y -= 90;
                    selectedRobot.transform.rotation = Quaternion.Euler(0, y, 0);
                }
                */
                var warpEffect = level.transform.Find("Effects/WarpEffects").GetChild(0);

                //var warpEffect = level.transform.Find("Effects/Heos");
                warpEffect.SetParent(selectedRobot.transform);
                warpEffect.localPosition = new Vector3(0f, 0.2f, 0f);
                Utility.Instance.delayAction(3f, () =>
                {
                    warpEffect.SetParent(level.transform.Find("Effects/WarpEffects"));
                });
            }
            AnimationAgent.Instance.Animators[selectedRobot.name].Play("Dummy", 0, 0);
        }
        stackOfBase.Clear();
        indicator_main.transform.position = new Vector3(0, -1500, 0);
        indicator_G1.transform.position = new Vector3(0, -1500, 0);
        indicator_G2.transform.position = new Vector3(0, -1500, 0);

        for (int j = 0; j < selectedRobot.transform.GetChild(0).childCount; j++)
            AnimationAgent.Instance.setInteger(selectedRobot.transform.GetChild(0).GetChild(j).name, "State", 0);
    }

    NODETYPE getNodeType(GraphNode data)
    {
        if (data == null) return NODETYPE.NOTEXIST;
        return data.BoxData.Pos.y > curNode.BoxData.Pos.y ? NODETYPE.TOP :
                  (data.BoxData.Pos.y < curNode.BoxData.Pos.y ? NODETYPE.BOTTOM : NODETYPE.MID); // else
    }

    GraphNode findFrontNode(List<GraphNode> neighbors)
    {
        int rotationY = ((int)Mathf.Round(selectedRobot.transform.localEulerAngles.y / 10) * 10) % 360;
        var cur_pos = curNode.BoxData.Pos;


        // BJSEO:
        // Note: I need a more detailed explanation on the following logic, which seems important to note.
        GraphNode found = null;
        for (int i = 0; i < neighbors.Count; i++)
        {
            var neighbor_pos = neighbors[i].BoxData.Pos;

            if ((rotationY == 0 && cur_pos.z - 0.25f == neighbor_pos.z && cur_pos.x == neighbor_pos.x
                     && (found == null || found.BoxData.Pos.y < neighbor_pos.y))
              || (rotationY == 90 && cur_pos.x - 0.25f == neighbor_pos.x && cur_pos.z == neighbor_pos.z
                     && (found == null || found.BoxData.Pos.y < neighbor_pos.y))
              || (rotationY == 180 && cur_pos.z + 0.25f == neighbor_pos.z && cur_pos.x == neighbor_pos.x
                     && (found == null || found.BoxData.Pos.y < neighbor_pos.y))
              || (rotationY == 270 && cur_pos.x + 0.25f == neighbor_pos.x && cur_pos.z == neighbor_pos.z
                     && (found == null || found.BoxData.Pos.y < neighbor_pos.y)))
                found = neighbors[i];
        }

        return found;
    }

    public void resetAnimation()
    {
        for (int j = 0; j < selectedRobot.transform.GetChild(0).childCount; j++)
            AnimationAgent.Instance.setInteger(selectedRobot.transform.GetChild(0).GetChild(j).name, "State", 0);
    }

    IEnumerator clearStage()
    {
        //iTween.Stop(selectedRobot);
        //MoveAgent.Instance.stop();

        //if (level.Count == 0) //스테이지를 클리어 했을때 갱신되는 사항
        //{

        // Time.timeScale = 1f;
        GUIAgent.Instance.GuiObjects["UI/3_Ingame/SoundSelect"].transform.GetChild(step - 1).gameObject.SetActive(false); // IngameBGM off
        setAnimState(1);
        robotAudioSource.clip = warpClip;
        robotAudioSource.Play();

        yield return new WaitForSeconds(1.8f);
        //   yield return new WaitForSeconds(1.5f);
        Debug.Log("maxStep: " + maxStep + " maxStage : " + maxStage);
        LogSave.Trace(", [" + selectedRobot.transform.GetChild(0).name.Split('_')[1] + "], [Step " + Ingame.getStepNumber + ", Stage " + Ingame.getStageNumber + "], [Stage Clear !] ");
        GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Button/Play"].GetComponent<Button>().enabled = false;
        GUIAgent.Instance.GuiObjects["UI/3_Ingame"].transform.Find("Panel").gameObject.SetActive(true);
        GUIAgent.Instance.GuiObjects["UI/3_Ingame/Clear/Bottom/Panel/Text/Stage"].GetComponent<Text>().text = string.Format("스테이지 {0}-{1}", step, stage);

        if (stage == maxStage && step == maxStep)
        {
            //GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + step.ToString() + "/ScrollPanel"].transform.GetChild(maxStage - 1).GetComponent<Image>().sprite = ResourcesManager.Instance.sprites["Stage_star_on"];
            var numberImage = GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + step.ToString() + "/ScrollPanel"].transform.GetChild(maxStage - 1).GetChild(0);
            int digit = (int)Mathf.Log10(maxStage) + 1;
            int number = maxStage;
            for (int i = digit - 1; i >= 0; i--)
            {
                var image = numberImage.GetChild(i).GetComponent<Image>();
                image.sprite = ResourcesManager.Instance.sprites[number % 10 + "-g"];
                number /= 10;
            }

            //GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + step.ToString() + "/ScrollPanel"].transform.GetChild(maxStage - 1).GetComponent<Animator>().enabled = false;
            //GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + step.ToString() + "/ScrollPanel"].transform.GetChild(maxStage - 1).GetComponent<RectTransform>().sizeDelta = new Vector2(117, 167);
            if (maxStage < GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + step.ToString() + "/ScrollPanel"].transform.childCount)
            {
                GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + step.ToString() + "/ScrollPanel"].transform.GetChild(maxStage).GetComponent<Button>().enabled = true;
                GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + step.ToString() + "/ScrollPanel"].transform.GetChild(maxStage).GetComponent<Image>().sprite = ResourcesManager.Instance.sprites["Stage_star_on"];
                GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + step.ToString() + "/ScrollPanel"].transform.GetChild(maxStage).GetChild(0).gameObject.SetActive(true);
                // GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + step.ToString() + "/ScrollPanel"].transform.GetChild(maxStage).GetComponent<Animator>().enabled = true;
                //GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + step.ToString() + "/ScrollPanel"].transform.GetChild(maxStage).GetComponentInChildren<Text>().enabled = true;

                maxStage++;
            }
            else if (maxStep < GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps"].transform.childCount)
            {
                maxStep++;
                maxStage = 1;
                GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + maxStep.ToString() + "/ScrollPanel"].transform.GetChild(maxStage - 1).GetComponent<Button>().enabled = true;
                GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + step.ToString() + "/ScrollPanel"].transform.GetChild(maxStage - 1).GetComponent<Image>().sprite = ResourcesManager.Instance.sprites["Stage_star_on"];
                GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + step.ToString() + "/ScrollPanel"].transform.GetChild(maxStage - 1).GetChild(0).gameObject.SetActive(true);

                //GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + maxStep.ToString() + "/ScrollPanel"].transform.GetChild(maxStage - 1).GetComponent<Animator>().enabled = true;
                //GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + maxStep.ToString() + "/ScrollPanel"].transform.GetChild(maxStage - 1).GetComponentInChildren<Text>().enabled = true;

                if (maxStep <= GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/Planets"].transform.childCount)
                {
                    GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/Planets"].transform.GetChild(maxStep - 2).GetComponent<Animator>().enabled = false; //이전 행성 애니메이터 끄기
                    GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/Planets"].transform.GetChild(maxStep - 1).GetComponent<Animator>().enabled = true; //새로운 행성 설정
                    GUIAgent.Instance.GuiObjects["UI/7_GameStart/Space/Planets"].transform.GetChild(maxStep - 1).GetComponent<Image>().color = Color.white;
                }
            }



            Debug.Log("maxStep: " + maxStep + ", maxStage : " + maxStage);
            PlayerPrefs.SetInt("stage", maxStage);
            PlayerPrefs.SetInt("step", maxStep);
            PlayerPrefs.Save();
        }

        stage++;

        yield return StartCoroutine(cameraMove());
        StartCoroutine(rayCastBoxAll());
        //yield return new WaitForSeconds(pTime + 1.5f);



        for (int j = 0; j < selectedRobot.transform.GetChild(0).childCount; j++)
        {
            if (selectedRobot.transform.GetChild(0).GetChild(j).name.Contains("bot"))
            {
                selectedRobot.transform.GetChild(0).GetChild(j).GetComponent<Animator>().speed = Constants.Time;
                //AnimationAgent.Instance.Animators[selectedRobot.transform.GetChild(0).GetChild(j).name].speed = Constants.Time;
            }
        }
        print("t2");
        setAnimState(0);
        yield return new WaitForSeconds(0.3f);
        print("t3");
        setAnimState(10);


        #region old
        ////if (level.Count == 0) //스테이지를 클리어 했을때 갱신되는 사항
        ////{
        //setAnimState(10);
        //yield return new WaitForSeconds(1.5f);
        //Debug.Log("maxStage : " + maxStage);
        //LogSave.Trace(", [" + selectedRobot.transform.GetChild(0).name.Split('_')[1] + "], [Stage " + Ingame.getStageNumber + "], [Stage Clear !] ");
        //GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Button/Play"].GetComponent<Button>().enabled = false;
        //if (stage == maxStage)
        //{
        //    GUIAgent.Instance.GuiObjects["UI/7_GameStart/Stage/ScrollPanel"].transform.GetChild(maxStage - 1).GetComponent<Image>().sprite = ResourcesManager.Instance.sprites["Stage_star_on"];
        //    if (maxStage < 25) //최대25 스테이지
        //        GUIAgent.Instance.GuiObjects["UI/7_GameStart/Stage/ScrollPanel"].transform.GetChild(maxStage).GetComponent<Button>().enabled = true;

        //    maxStage++;
        //    Debug.Log("maxStage : " + maxStage);
        //    PlayerPrefs.SetInt("stage", maxStage);
        //    PlayerPrefs.Save();
        //}

        //stage++;

        //yield return new WaitForSeconds(pTime + 1.5f);

        //StartCoroutine(cameraMove());

        //for (int j = 0; j < selectedRobot.transform.GetChild(0).childCount; j++)
        //{
        //    if (selectedRobot.transform.GetChild(0).GetChild(j).name.Contains("bot"))
        //    {
        //        AnimationAgent.Instance.Animators[selectedRobot.transform.GetChild(0).GetChild(j).name].speed = Constants.Time;
        //    }
        //}

        //for (int j = 0; j < selectedRobot.transform.GetChild(0).childCount; j++)
        //{
        //    if (selectedRobot.transform.GetChild(0).GetChild(j).name.Contains("bot"))
        //    {
        //        AnimationAgent.Instance.setInteger(selectedRobot.transform.GetChild(0).GetChild(j).name, "State", 0);
        //    }
        //}

        // yield return new WaitForSeconds(0.7f);


        /*
        for (int j = 0; j < selectedRobot.transform.GetChild(0).childCount; j++)
        {
            if (selectedRobot.transform.GetChild(0).GetChild(j).name.Contains("bot"))
            {
                AnimationAgent.Instance.setInteger(selectedRobot.transform.GetChild(0).GetChild(j).name, "State", 10); //포즈취하기
            }
        }
        */
        #endregion old

        //yield return new WaitForSeconds(1.7f);

        robotAudioSource.clip = missionCompleteClip;
        robotAudioSource.PlayDelayed(0f);


        // if(step ==6 && stage == 21) GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/NextUpdateInfo"], true, GameManager.Close + GameManager.Delay);

        Time.timeScale = 1f;

        // 60벨
        //Debug.Log(Ingame.getStepNumber + "-" + (Ingame.getStageNumber - 1));
        string str = Ingame.getStepNumber.ToString() + "-" + (Ingame.getStageNumber - 1).ToString();
        string temp = PlayerPrefs.GetString(str);

        if(int.Parse(temp) == 0)
        {
            Money money = GUIAgent.Instance.GuiObjects["UI/Money"].GetComponent<Money>();
            money.AddMoney(60);
            money.init();

            
            PlayerPrefs.SetString(str, "1");
            PlayerPrefs.Save();
        }
        

        //if(GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + Ingame.getStepNumber + "/ScrollPanel"].transform.GetChild(Ingame.getStageNumber - 1).transform.Find("60Coin").GetComponent<Button>().enabled != false)
        //   GUIAgent.Instance.GuiObjects["UI/7_GameStart/Planet/Steps/Stage" + Ingame.getStepNumber + "/ScrollPanel"].transform.GetChild(Ingame.getStageNumber - 1).transform.Find("60Coin").gameObject.SetActive(true);

        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Clear"], true, GameManager.Close + GameManager.Delay);
        GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Panel"], false, GameManager.Close + GameManager.Delay);
        // StartCoroutine(popUp());

        var StartRing = level.transform.Find("Effects/StartRing");
        StartRing.SetParent(selectedRobot.transform.GetChild(0));
        StartRing.localPosition = Vector3.zero + new Vector3(0f, 0.55f, 0.0f);
        Utility.Instance.delayAction(3f, () =>
        {
            StartRing.SetParent(level.transform.Find("Effects"));
        });


        indicator_main.transform.position = new Vector3(0, -1500, 0);
        indicator_G1.transform.position = new Vector3(0, -1500, 0);
        indicator_G2.transform.position = new Vector3(0, -1500, 0);

        yield return new WaitForSeconds(3.0f);

        robotAudioSource.clip = stageCompleteClip;
        robotAudioSource.Play();

        yield return new WaitForSeconds(1.0f);

        //GameObjectAgent.Instance.getComponent<GameManager>("UI").transition();
        stackOfBase.Clear();
        /*GameObjectAgent.Instance.delaySetActive("Light", "Base", true, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive("Light", "Ingame", false, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive("Light", "Ingame_Challenge", false, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Top"], false, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom"], false, GameManager.Close + GameManager.Delay);
                //GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Bg"], false, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(GUIAgent.Instance.GuiObjects["Background/3_Ingame/Clear"], true, GameManager.Close + GameManager.Delay);

                GameObjectAgent.Instance.delaySetActive(level.gameObject, false, GameManager.Close + GameManager.Delay);
                GameObjectAgent.Instance.delaySetActive(gameObject, false, GameManager.Close + GameManager.Delay);
                //GUIAgent.Instance.GuiObjects["UI/3_Ingame"].transform.Find("Panel").gameObject.SetActive(false);

                for (int j = 0; j < selectedRobot.transform.GetChild(0).childCount; j++)
                    AnimationAgent.Instance.setSpeed(selectedRobot.transform.GetChild(0).GetChild(j).name, 1f);
                for (int j = 0; j < selectedRobot.transform.GetChild(0).childCount; j++)
                    AnimationAgent.Instance.setInteger(selectedRobot.transform.GetChild(0).GetChild(j).name, "State", 0);

                level.resetEffect();

                Utility.Instance.delayAction(GameManager.Close + GameManager.Delay, () =>
                {
                    //GameObjectAgent.Instance.getComponent<GameManager>("UI").changerSprite(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Clear/Top/Title/Prev"]);
                    //GameObjectAgent.Instance.getComponent<GameManager>("UI").changerSprite(GUIAgent.Instance.GuiObjects["UI/3_Ingame/Clear/Top/Title/Next"]);
                    selectedRobot.transform.GetChild(0).localScale = Vector3.one;
                    selectedRobot.transform.rotation = Quaternion.identity;
                    selectedRobot.transform.position = Vector3.zero;
                    orthographicCam.enabled = false;
                    GameObjectAgent.Instance.getComponent<Camera>("Camera", "Main Camera").enabled = true;
                    GUIAgent.Instance.GuiObjects["UI/3_Ingame/PopUp"].SetActive(false);

                    robotAudioSource.clip = stageCompleteClip;
                    robotAudioSource.Play();

                });*/

        //}
        yield return new WaitForSeconds(1.0f);

        if (stage >= maxStep)  // 스테이지 가챠
        {
            GameObject characters = GameObjectAgent.Instance.findChild("Object", "Characters");
            var scriptOfCharacter = characters.GetComponent<CharactersManager>();
            //StopCoroutine(Delay());
           // StartCoroutine(Delay());
            GUIAgent.Instance.GuiObjects["UI/3_Ingame/RandomGacha"].SetActive(true);

            var gacha = scriptOfCharacter.GetRandomGacha();
            var activates = scriptOfCharacter.GetActivatePurchases();

            int randNumber = Random.Range(0, gacha.Length);
            for (int i = 0; i < activates.Length; i++)
            {
                if (activates[i].name == gacha[randNumber].name)
                {
                    scriptOfCharacter.ChangeData(activates[i].name, true);
                    //scriptOfCharacter.ChangeShaderColor(new Color(1f, 1f, 1f, 1f));

                    Transform panel = GUIAgent.Instance.GuiObjects["UI/2_Customizing/Frame/ScrollPanel/Characters"].transform.GetChild(0);
                    panel.GetChild(i).transform.GetChild(0).GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    panel.GetChild(i).transform.GetChild(2).gameObject.SetActive(false);

                    GUIAgent.Instance.GuiObjects["UI/3_Ingame/RandomGacha/Result/ResultImage"].GetComponent<Image>().sprite = ResourcesManager.Instance.sprites[gacha[randNumber].name];
                    GUIAgent.Instance.GuiObjects["UI/3_Ingame/RandomGacha/Result/ResultImage"].GetComponent<Image>().SetNativeSize();
                    GUIAgent.Instance.GuiObjects["UI/3_Ingame/RandomGacha/Result/ResultImage"].transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
                }
            }
        }
    }



    //IEnumerator Delay()  //랜덤가챠 button interactable 켜기
    //{
    //    float timer = 2.0f;

    //    while (timer > 0)
    //    {
    //        timer -= Time.deltaTime;
    //        yield return null;

    //        if (timer <= 0)
    //        {
    //            GUIAgent.Instance.GuiObjects["UI/2_Customizing/RandomGacha/Result"].GetComponent<Button>().interactable = true;
    //        }
    //    }
    //}
}