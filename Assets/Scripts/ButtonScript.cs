using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MarkerBasedARExample;


public class ButtonScript : MonoBehaviour
{
    public static ButtonScript instance;
    [SerializeField] Camera cam;
    [SerializeField] WebCamTextureMarkerBasedARExample webcamControl;
    [SerializeField] Transform objectsParent;
    [SerializeField] GameObject[] buttons;
    [SerializeField] GameObject[] objects;
    

    private enum button { start, stop, close};
    private List<string> layers = new List<string>();

    // Start is called before the first frame update
    void Start()
    {
        instance = this;
        layers.Add("UI");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void startAR()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            if (i != (int)button.stop)
            {
                if (buttons[i].activeInHierarchy)
                    buttons[i].SetActive(false);
            }
            else
            {
                if (!buttons[i].activeInHierarchy)
                    buttons[i].SetActive(true);
            }
        }

        if(cam.fieldOfView != 31.0f)
            cam.fieldOfView = 43.0f;

        webcamControl.deltaTime = 0.0f;
        webcamControl.delay = 0.0f;
        webcamControl.startAR();

        layers.Add("AR");
        cam.cullingMask = LayerMask.GetMask(layers.ToArray());

    }

    public void stopAR()
    {
        if (!objectsParent.gameObject.activeInHierarchy)
            objectsParent.gameObject.SetActive(true);
        else
            return;
        webcamControl.stopAR();
        for (int i = 0; i < buttons.Length; i++)
        {
            if (i != (int)button.close)
            {
                if (buttons[i].activeInHierarchy)
                    buttons[i].SetActive(false);
            }
            else
            {
                if (!buttons[i].activeInHierarchy)
                    buttons[i].SetActive(true);
            }
        }

        webcamControl.draw(objects);
        webcamControl.OnPauseButton();
    }

    public void closeAR()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            if (i != (int)button.start)
            {
                if (buttons[i].activeInHierarchy)
                    buttons[i].SetActive(false);
            }
            else
            {
                if (!buttons[i].activeInHierarchy)
                    buttons[i].SetActive(true);
            }
        }

        layers.Remove("AR");
        cam.cullingMask = LayerMask.GetMask(layers.ToArray());

        for (int i = 0; i < objectsParent.childCount; i++)
            Destroy(objectsParent.GetChild(i).gameObject);

        if (objectsParent.gameObject.activeInHierarchy)
            objectsParent.gameObject.SetActive(false);

        webcamControl.OnPlayButton();
    }
}
