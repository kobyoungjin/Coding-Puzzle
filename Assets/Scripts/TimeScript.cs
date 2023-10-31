using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MarkerBasedARExample;

public class TimeScript : MonoBehaviour
{
    [SerializeField] Transform objectsParent;
    [SerializeField] WebCamTextureMarkerBasedARExample webcamControl;
    [SerializeField] Camera cam;
    [SerializeField] GameObject closeButton;
    [SerializeField] GameObject[] objects;

    private List<string> layers = new List<string>();

    // Start is called before the first frame update
    void Start()
    {
        layers.Add("UI");
        StartCoroutine(startAR());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator startAR()
    {
        yield return new WaitForSeconds(5.0f);
        if (cam.fieldOfView != 31.0f)
            cam.fieldOfView = 31.0f;

        layers.Add("AR");
        cam.cullingMask = LayerMask.GetMask(layers.ToArray());

        yield return new WaitForSeconds(5.0f);
        if (!objectsParent.gameObject.activeInHierarchy)
            objectsParent.gameObject.SetActive(true);
        webcamControl.draw(objects);
        webcamControl.OnPauseButton();

        if (!closeButton.activeInHierarchy)
            closeButton.SetActive(true);
    }

    public void closeAR()
    {
        layers.Remove("AR");
        cam.cullingMask = LayerMask.GetMask(layers.ToArray());

        for (int i = 0; i < objectsParent.childCount; i++)
            Destroy(objectsParent.GetChild(i).gameObject);

        if (objectsParent.gameObject.activeInHierarchy)
            objectsParent.gameObject.SetActive(false);

        webcamControl.OnPlayButton();
        if(closeButton.activeInHierarchy)
            closeButton.SetActive(false);

        StartCoroutine(startAR());
    }
}
