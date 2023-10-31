using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class WebCamHelper : MonoBehaviour
{
    [SerializeField]
    private MeshRenderer webCamRenderer;

    [SerializeField]
    private Camera webCamera;

    [SerializeField]
    private Canvas webCamCanvas;

    [SerializeField]
    private MarkerBasedARExample.WebCamTextureMarkerBasedARExample webCamController;

    [SerializeField] Transform objectsParent;
    [SerializeField] GameObject[] objects;

    private List<string> layers = new List<string>();

    void Start()
    {
        layers.Add("UI");
    }

    public void changeToWebCamMode()
    {
        //소리 끄는 코드
        AudioSource[] clipsInGame = GameObject.FindObjectsOfType<AudioSource>();

        for (int i = 0; i < clipsInGame.Length; i++)
            clipsInGame[i].enabled = false;

        //웹캠 촬영화면 보는 카메라 제어 및 웹캠 텍스쳐 키기
        webCamera.depth = 10;
        webCamRenderer.enabled = true;

        //웹캠 플레이 시켜주기
        webCamController.ARCamera.depth = 12;
        webCamController.OnPlayButton();
        webCamController.deltaTime = 0.0f;
        webCamController.delay = 0.0f;
        webCamController.startAR();
    }

    public void returnToGameMode()
    {
        //껐던 소리 키는 코드
        AudioSource[] clipsInGame = GameObject.FindObjectsOfType<AudioSource>();

        for (int i = 0; i < clipsInGame.Length; i++)
            clipsInGame[i].enabled = true;

        webCamController.stopAR();

        Utility.Instance.delayAction(GameManager.Close + GameManager.Delay + 4.0f, () => {
            //웹캠 촬영화면 보는 카메라 제어 및 웹캠 텍스쳐 끄기
            webCamera.depth = -1;
            webCamRenderer.enabled = false;

            //webCamController.stopAR();
            webCamController.OnPauseButton();
            webCamController.ARCamera.depth = -1;
        });
       
    }

    public void returnToGameMode(GameObject target, float startTime = 0.0f)
    {
        //껐던 소리 키는 코드
        AudioSource[] clipsInGame = GameObject.FindObjectsOfType<AudioSource>();


        for (int i = 0; i < clipsInGame.Length; i++)
            clipsInGame[i].enabled = true;

        webCamController.stopAR();

        Utility.Instance.delayAction(GameManager.Close + GameManager.Delay + startTime, () => {
            //웹캠 촬영화면 보는 카메라 제어 및 웹캠 텍스쳐 끄기
            webCamera.depth = -1;
            webCamRenderer.enabled = false;

            // webCamController.stopAR();
            webCamController.draw(target);
            webCamController.OnPauseButton();
            webCamController.ARCamera.depth = -1;
        });
       
    }

    public void startAR()
    {
        AudioSource[] clipsInGame = GameObject.FindObjectsOfType<AudioSource>();

        for (int i = 0; i < clipsInGame.Length; i++)
            clipsInGame[i].enabled = false;

        webCamController.ARCamera.depth = 12;

        //웹캠 촬영화면 보는 카메라 제어 및 웹캠 텍스쳐 키기
        webCamera.depth = 2;
        webCamRenderer.enabled = true;

        if (webCamera.fieldOfView != 31.0f)
            webCamera.fieldOfView = 43.0f;

        webCamController.deltaTime = 0.0f;
        webCamController.delay = 0.0f;
        webCamController.startAR();

        layers.Add("AR");
        webCamera.cullingMask = LayerMask.GetMask(layers.ToArray());

    }

    //public void stopAR(GameObject target)
    //{
    //    AudioSource[] clipsInGame = GameObject.FindObjectsOfType<AudioSource>();

    //    for (int i = 0; i < clipsInGame.Length; i++)
    //        clipsInGame[i].enabled = true;

    //    //웹캠 촬영화면 보는 카메라 제어 및 웹캠 텍스쳐 끄기
    //    webCamera.depth = -1;
    //    webCamRenderer.enabled = false;

    //    if (!objectsParent.gameObject.activeInHierarchy)
    //        objectsParent.gameObject.SetActive(true);
    //    else
    //        return;

    //    webCamController.stopAR();
    //    webCamController.draw(target);
    //    webCamController.OnPauseButton();

    //}

    public void closeAR()
    {
        layers.Remove("AR");
        webCamera.cullingMask = LayerMask.GetMask(layers.ToArray());

        for (int i = 0; i < objectsParent.childCount; i++)
            Destroy(objectsParent.GetChild(i).gameObject);

        if (objectsParent.gameObject.activeInHierarchy)
            objectsParent.gameObject.SetActive(false);

        webCamController.OnPlayButton();
    }

    public void StopAR()
    {
        webCamController.OnStopButton();
    }

    public void PlayAR()
    {
        webCamController.OnPlayButton();
    }
}
