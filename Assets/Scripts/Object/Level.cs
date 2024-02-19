using UnityEngine;

using Robot.Singleton;

public class Level : MonoBehaviour
{
    EntityType.MapData2 mapData;
    Graph graph;

    internal GraphNode StartNode { get; private set; }
    internal int Count { get; set; }

    Transform heosEffect;

    internal void setLevel(string fileName)
    {
        Count = 0;
        graph.clear();

        setMapData(fileName);
        activateObjectsByMapData();

        foreach (var boxData in mapData.Boxes)
        {
            //if (boxData.IsTransport == false) continue;
            //Debug.Log(boxData.Name);
            var newNode = new GraphNode();
            newNode.BoxData = boxData;

            if (boxData.Name.Contains("Plague"))
            {
                boxData.IsTransport = false;
                Count++;
            }

            if (boxData.Name.Contains("Transport"))
            {
                bool checker = false;

                foreach (var tempBoxData in mapData.Boxes)
                {
                    if (tempBoxData != boxData && tempBoxData.Name == boxData.Name)
                    {
                        checker = true;
                        break;
                    }
                }

                if (!checker) Count++;
            }

            graph.add(newNode);

            if (newNode.BoxData.IsStart)
                StartNode = newNode;
        }

        graph.buildGraph();

        var objectParent = GameObjectAgent.Instance.findChild("Level", "ToBeActivated/Objects");
        var orthographicCam = GameObjectAgent.Instance.findChild("Camera", "Orthographic Camera");

        orthographicCam.GetComponent<Camera>().orthographicSize = mapData.Cameras.IngameCamera.Size;
        orthographicCam.transform.position = mapData.Cameras.IngameCamera.Pos;

        if (mapData.Cameras.MainCamera.Rotation == Quaternion.Euler(new Vector3(0, 0, 0)))
            orthographicCam.transform.localRotation = Quaternion.Euler(new Vector3(45, -45, 0));
        else
            orthographicCam.transform.rotation = mapData.Cameras.MainCamera.Rotation * Quaternion.Euler(new Vector3(45, 0, 0));

        for (int i = 0; i < objectParent.transform.childCount; i++)
        {
            var obj = objectParent.transform.GetChild(i);

            if (obj.name.Contains("BoringMachine"))
            {
                Count++;
                obj.position = mapData.Objs[i].Pos + new Vector3(0, 0.3f, 0);
                obj.localScale = new Vector3(0.4f, 0.4f, 0.4f);

                foreach (var tempBoxData in mapData.Boxes)
                {
                    if (tempBoxData.Pos.x == obj.position.x &&
                        tempBoxData.Pos.z == obj.position.z)
                        tempBoxData.IsTransport = false;
                }
            }
            else if (obj.name.Contains("star_gate02"))
            {
                heosEffect.SetParent(obj.transform);
                heosEffect.localPosition = new Vector3(0f, 0.1f, 0.25f);
                heosEffect.localRotation = new Quaternion(0f, 0f, 180f, 0f);
                //Debug.Log(orthographicCam.transform.localRotation.eulerAngles);
                if ((int)orthographicCam.transform.localRotation.eulerAngles.y == -135 ||
                    (int)orthographicCam.transform.localRotation.eulerAngles.y == 45 ||
                    (int)orthographicCam.transform.localRotation.eulerAngles.y == 135 ||
                    (int)orthographicCam.transform.localRotation.eulerAngles.y == 225)
                {
                    obj.transform.Rotate(0f, 0f, 180f);
                }
            }
        }

        GameObjectAgent.Instance.getComponent<Robot.GUI.Ingame>("UI", "3_Ingame").countOfBase = mapData.Limits.Main;
        GameObjectAgent.Instance.getComponent<Robot.GUI.Ingame>("UI", "3_Ingame").countOfG1 = mapData.Limits.G1;
        GameObjectAgent.Instance.getComponent<Robot.GUI.Ingame>("UI", "3_Ingame").countOfG2 = mapData.Limits.G2;



        var buttonX = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Panel/PanelX");
        var mainP = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Base/MainX").transform;
        var g1P = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Base/G1X").transform;
        var g2P = GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Base/G2X").transform;

        for (int i = mainP.transform.childCount - 1; i > -1; i--)
        {
            var child = mainP.transform.GetChild(i);
            child.SetParent(GameObjectAgent.Instance.findChild("UI", "3_Ingame/Bottom/Panel/PanelX").transform);
            child.transform.position = new Vector2(0, -1200);
        }

        for (int i = g1P.transform.childCount - 1; i > -1; i--)
        {
            var child = g1P.transform.GetChild(i);
            child.SetParent(buttonX.transform);
            child.transform.position = new Vector2(0, -1200);
        }

        for (int i = g2P.transform.childCount - 1; i > -1; i--)
        {
            var child = g2P.transform.GetChild(i);
            child.SetParent(buttonX.transform);
            child.transform.position = new Vector2(0, -1200);
        }

        for (int i = 0; i < 16 - mapData.Limits.Main; i++)
            buttonX.transform.GetChild(0).SetParent(mainP);

        for (int i = 0; i < 8 - mapData.Limits.G1; i++)
            buttonX.transform.GetChild(0).SetParent(g1P);

        for (int i = 0; i < 8 - mapData.Limits.G2; i++)
            buttonX.transform.GetChild(0).SetParent(g2P);

        Transform gridTile = GameObject.Find("UI/3_Ingame/GridTile").transform;

        gridTile.position = new Vector3(orthographicCam.transform.position.x, gridTile.position.y, orthographicCam.transform.position.z);
    }

    void Awake()
    {
        graph = new Graph();

        createPrefabs();

        createObjects();
    }
    void Start()
    {
        heosEffect = transform.Find("Effects/Heos2");
    }

    void createPrefabs()  // Json 파싱 데이터 프리팹 만들기
    {
        Vector3 tempPos = new Vector3(-2000, 0, 0);
        int numberOfTexture;

        foreach (GameObject tempModel in ResourcesManager.Instance.getValues<GameObject>(ResourcesManager.Instance.entities, ""))
        {
            if (tempModel.name == "Plague" || tempModel.name == "BoringMachine")
            {
                continue;
            }

            var tempPrefab = Instantiate<GameObject>(tempModel);

            tempPrefab.name = tempModel.name;
            tempPrefab.transform.position = tempPos;
            tempPrefab.AddComponent<HighlightingSystem.Highlighter>();

            numberOfTexture = 1;

            foreach (var material in tempPrefab.GetComponent<Renderer>().materials)
            {
                material.SetTexture("_MainTex", ResourcesManager.Instance.textures[tempPrefab.name + "_" + numberOfTexture]);

                switch (tempPrefab.name)
                {
                    case "dorm":
                        material.SetFloat("_Metallic", 0);
                        material.SetFloat("_Glossiness", 0.58f);
                        break;
                    case "tube":
                        material.SetFloat("_Metallic", 0);
                        material.SetFloat("_Glossiness", 1.0f);
                        break;                    
                    case "column_m":
                    case "pyramid":
                        material.SetFloat("_Metallic", 0);
                        material.SetFloat("_Glossiness", 1.0f);
                        break;
                    case "toy02":
                    case "toy_block":
                    case "duck":
                    case "rocket":
                    case "fastfood01":
                    case "fastfood02":                    
                    case "leaf":
                    case "patternRock":
                        material.SetFloat("_Metallic", 0);
                        material.SetFloat("_Glossiness", 0);
                        break;
                    case "cola":
                        material.SetFloat("_Metallic", 0.1f);
                        material.SetFloat("_Glossiness", 0.5f);
                        break;
                    case "cola_nocap":
                        material.SetFloat("_Metallic", 0.1f);
                        material.SetFloat("_Glossiness", 0.1f);
                        break;
                    case "pizza":
                        material.SetFloat("_Metallic", 0);
                        material.SetFloat("_Glossiness", 0.02f);
                        break;
                    default:
                        material.SetFloat("_Metallic", 0);
                        material.SetFloat("_Glossiness", 0.22f);
                        break;
                }

                ++numberOfTexture;
            }

            if (tempModel.name.Contains("Tile_Plague"))
            {
                var plague = Instantiate<GameObject>(ResourcesManager.Instance.entities["Plague"]);
                plague.name = "Plague";
                plague.transform.SetParent(tempPrefab.transform);
                plague.transform.localPosition = new Vector3(0.02f, -0.003f, 0.25f);
                plague.transform.localRotation = Quaternion.Euler(new Vector3(0, 0, 89));
                plague.transform.localScale = new Vector3(0.8f, 0.7f, 0.32f);

                numberOfTexture = 1;

                foreach (var material in plague.GetComponent<Renderer>().materials)
                {
                    material.SetTexture("_MainTex", ResourcesManager.Instance.textures[plague.name + "_" + numberOfTexture]);
                    material.SetFloat("_Metallic", 0);
                    material.SetFloat("_Glossiness", 0.22f);

                    ++numberOfTexture;
                }
            }

            ResourcesManager.Instance.createdPrefabs.Add(tempPrefab.name, tempPrefab);

            var objectParent = Instantiate<GameObject>(ResourcesManager.Instance.prefabs["EmptyObject"]);
            objectParent.name = tempPrefab.name;
            objectParent.transform.SetParent(GameObjectAgent.Instance.findChild("Level", "Objects").transform);

            tempPrefab.transform.SetParent(objectParent.transform);
            tempPrefab.AddComponent<BoxCollider>();
            tempPrefab.SetActive(false);
        }

        ResourcesManager.Instance.createdPrefabs.Add("BoringMachine", ResourcesManager.Instance.prefabs["BoringMachine"]);

        var objParent = Instantiate<GameObject>(ResourcesManager.Instance.prefabs["EmptyObject"]);
        objParent.name = "BoringMachine";
        objParent.transform.SetParent(GameObjectAgent.Instance.findChild("Level", "Objects").transform);
    }

    void createObjects()
    {
        foreach (var prefab in ResourcesManager.Instance.getValues<GameObject>(ResourcesManager.Instance.createdPrefabs, ""))
        {
            var itsParent = findParent(prefab.name);

            for (int j = 0; j < 200; j++)
            {
                var obj = Instantiate<GameObject>(prefab);

                obj.transform.position = new Vector3(0, 1000, 0);
                obj.name = prefab.name;
                obj.transform.SetParent(itsParent.transform);
                obj.SetActive(false);
            }
        }
    }

    void setMapData(string fileName)
    {
        if (fileName == null) return;

        string data = StreamAgent.Instance.readFile("Level", fileName);
        Debug.Log("Level" + fileName);
        Debug.Log(data);
        mapData = Converter.Deserialize<EntityType.MapData2>(data);
        GUIAgent.Instance.GuiObjects["UI/3_Ingame/Bottom/Button/Play"].GetComponent<UnityEngine.UI.Button>().enabled = true;
    }

    void activateObjectsByMapData()
    {
        clear();

        var parent = GameObjectAgent.Instance.findChild("Level", "Objects/Tile_Basic");
        var newParent = GameObjectAgent.Instance.findChild("Level", "ToBeActivated/Boxes");

        for (int i = 0; i < mapData.Boxes.Count; i++)
        {
            var box = findParent(mapData.Boxes[i].Name).transform.GetChild(0);

            if (box.name.Contains("Plague"))
                box.transform.GetChild(0).gameObject.SetActive(true);

            box.gameObject.SetActive(true);
            box.position = mapData.Boxes[i].Pos;
            box.rotation = mapData.Boxes[i].Rotation;
            //Debug.Log("check obj name  :  " + box.name);
            if (box.name.Contains("Transport"))
            {
                if (box.transform.childCount == 0) //child에 이펙트가 없을때
                {
                    GameObject warpEffect = ResourcesManager.Instance.prefabs["WarpEffectBlue"];
                    warpEffect = Instantiate(warpEffect, new Vector3(box.transform.position.x, box.transform.position.y + 0.3f, box.transform.position.z), Quaternion.Euler(-90, 0, 0));
                    warpEffect.transform.SetParent(box.transform);
                }
            }
            else if (box.name.Contains("Start"))
            {
                var StartRing = transform.Find("Effects/StartRing");

                if (StartRing)
                {
                    StartRing.SetParent(box);
                    StartRing.localPosition = Vector3.zero + new Vector3(0f, 0f, 0.26f);
                    Utility.Instance.delayAction(3f, () =>
                    {
                        StartRing.SetParent(transform.Find("Effects"));
                    });
                }
            }
            box.SetParent(newParent.transform);
        }

        var toBeActivated = GameObjectAgent.Instance.findChild("Level", "ToBeActivated");
        newParent = GameObjectAgent.Instance.findChild("Level", "ToBeActivated/Objects");

        for (int i = 0; i < mapData.Objs.Count; i++)
        {
            parent = findParent(mapData.Objs[i].Name);

            if (parent.transform.childCount == 0) continue;

            var obj = parent.transform.GetChild(0);
            obj.gameObject.SetActive(true);
            obj.position = mapData.Objs[i].Pos;
            obj.rotation = mapData.Objs[i].Rotation;
            obj.Rotate(new Vector3(90, 0, 0));
            obj.localScale = mapData.Objs[i].Scale;
            obj.SetParent(newParent.transform);
        }
    }

    internal void clear()
    {
        var parentOfBox = GameObjectAgent.Instance.findChild("Level", "ToBeActivated/Boxes");
        var parentOfObject = GameObjectAgent.Instance.findChild("Level", "ToBeActivated/Objects");

        for (int i = parentOfBox.transform.childCount - 1; i > -1; i--)
        {
            var box = parentOfBox.transform.GetChild(i);
            box.SetParent(parentOfObject.transform);
            box.gameObject.SetActive(false);
        }

        var newParentOfObject = parentOfObject;
        for (int i = parentOfObject.transform.childCount - 1; i > -1; i--)
        {
            var obj = parentOfObject.transform.GetChild(i);

            newParentOfObject = findParent(obj.name);
            if (newParentOfObject) obj.SetParent(newParentOfObject.transform);
            obj.gameObject.SetActive(false);
        }
    }

    GameObject findParent(string name)
    {
        return GameObjectAgent.Instance.findChild("Level", "Objects/" + name);
    }

    public void resetEffect()
    {
        heosEffect.SetParent(transform.Find("Effects"));
    }
}