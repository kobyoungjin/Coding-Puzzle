using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReturnBack : MonoBehaviour
{
    WebCamHelper webCamHelper = null;
    // Start is called before the first frame update
    void Start()
    {
        webCamHelper = GameObject.Find("WebCam Objects").GetComponent<WebCamHelper>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            webCamHelper.returnToGameMode();
            print("webcamhelper.returnToGameMode()");
        }
       
    }
    
}
