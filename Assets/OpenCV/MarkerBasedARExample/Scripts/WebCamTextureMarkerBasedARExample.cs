using UnityEngine;
using UnityEngine.Assertions;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine.EventSystems;
using Robot.Singleton;
using Robot.GUI;

#if UNITY_5_3 || UNITY_5_3_OR_NEWER
using UnityEngine.SceneManagement;
#endif
using OpenCVForUnity;
using OpenCVMarkerBasedAR;

namespace MarkerBasedARExample
{
    /// <summary>
    /// Web cam texture marker based AR example.
    /// </summary>
    [RequireComponent(typeof(WebCamTextureToMatHelper))]
    public class WebCamTextureMarkerBasedARExample : MonoBehaviour
    {

        /// <summary>
        /// The texture.
        /// </summary>
        Texture2D texture;

        /// <summary>
        /// The AR camera.
        /// </summary>
        public Camera ARCamera;

        /// <summary>
        /// The cam matrix.
        /// </summary>
        Mat camMatrix;


        /// <summary>
        /// The dist coeffs.
        /// </summary>
        MatOfDouble distCoeffs;

        /// <summary>
        /// The marker detector.
        /// </summary>
        MarkerDetector markerDetector;

        /// <summary>
        /// The invert Y.
        /// </summary>
        Matrix4x4 invertYM;


        /// <summary>
        /// The transformation m.
        /// </summary>
        Matrix4x4 transformationM;

        /// <summary>
        /// The invert Z.
        /// </summary>
        Matrix4x4 invertZM;

        /// <summary>
        /// The ar m.
        /// </summary>
        Matrix4x4 ARM;

        /// <summary>
        /// The marker settings.
        /// </summary>
        public MarkerSettings[] markerSettings;

        /// <summary>
        /// The should move AR camera.
        /// </summary>
        [Tooltip("If true, only the first element of markerSettings will be processed.")]
        public bool
            shouldMoveARCamera;

        public int parameter = 3600;

        /// <summary>
        /// The web cam texture to mat helper.
        /// </summary>
        public WebCamTextureToMatHelper webCamTextureToMatHelper;

        Animator animator;
        RectTransform arBorder;
        Camera uiCamera;
        
        void Start()
        {
            webCamTextureToMatHelper = gameObject.GetComponent<WebCamTextureToMatHelper>();
            webCamTextureToMatHelper.Initialize();
           // OnWebCamTextureToMatHelperInited();
            result.Clear();
            Invoke("OnWebCamTextureToMatHelperInited", 2);
            animator = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning"].GetComponent<Animator>();
            arBorder = GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning/Result"].GetComponent<RectTransform>();
            uiCamera = GameObjectAgent.Instance.findChild("Camera", "UI Camera").GetComponent<Camera>();
        }

        public void OnWebCamTextureToMatHelperInited()
        {
            Debug.Log("webCamTextureToMatHelper: " + webCamTextureToMatHelper);
            Mat webCamTextureMat = webCamTextureToMatHelper.GetMat();

            Debug.Log("webCamTextureMat: " + webCamTextureMat);

            texture = new Texture2D(webCamTextureMat.cols(), webCamTextureMat.rows(), TextureFormat.RGBA32, false);

            gameObject.GetComponent<Renderer>().material.mainTexture = texture;
            gameObject.transform.localScale = new Vector3(webCamTextureMat.cols(), webCamTextureMat.rows(), 1);

            float width = webCamTextureMat.width();
            float height = webCamTextureMat.height();

            float imageSizeScale = 1.0f;
            float widthScale = (float)Screen.width / width;
            float heightScale = (float)Screen.height / height;
            if (widthScale < heightScale)
            {
                Camera.main.orthographicSize = (width * (float)Screen.height / (float)Screen.width) / 2;
                imageSizeScale = (float)Screen.height / (float)Screen.width;
            }
            else
            {
                Camera.main.orthographicSize = height / 2;
            }

            //set cameraparam
            int max_d = (int)Mathf.Max(width, height);
            double fx = max_d;
            double fy = max_d;
            double cx = width / 2.0f;
            double cy = height / 2.0f;
            camMatrix = new Mat(3, 3, CvType.CV_64FC1);
            camMatrix.put(0, 0, fx);
            camMatrix.put(0, 1, 0);
            camMatrix.put(0, 2, cx);
            camMatrix.put(1, 0, 0);
            camMatrix.put(1, 1, fy);
            camMatrix.put(1, 2, cy);
            camMatrix.put(2, 0, 0);
            camMatrix.put(2, 1, 0);
            camMatrix.put(2, 2, 1.0f);

            distCoeffs = new MatOfDouble(0, 0, 0, 0);

            //calibration camera
            Size imageSize = new Size(width * imageSizeScale, height * imageSizeScale);
            double apertureWidth = 0;
            double apertureHeight = 0;
            double[] fovx = new double[1];
            double[] fovy = new double[1];
            double[] focalLength = new double[1];
            Point principalPoint = new Point(0, 0);
            double[] aspectratio = new double[1];

            Calib3d.calibrationMatrixValues(camMatrix, imageSize, apertureWidth, apertureHeight, fovx, fovy, focalLength, principalPoint, aspectratio);

            //To convert the difference of the FOV value of the OpenCV and Unity. 
            double fovXScale = (2.0 * Mathf.Atan((float)(imageSize.width / (2.0 * fx)))) / (Mathf.Atan2((float)cx, (float)fx) + Mathf.Atan2((float)(imageSize.width - cx), (float)fx));
            double fovYScale = (2.0 * Mathf.Atan((float)(imageSize.height / (2.0 * fy)))) / (Mathf.Atan2((float)cy, (float)fy) + Mathf.Atan2((float)(imageSize.height - cy), (float)fy));

            //Adjust Unity Camera FOV https://github.com/opencv/opencv/commit/8ed1945ccd52501f5ab22bdec6aa1f91f1e2cfd4
            if (widthScale < heightScale)
            {
                ARCamera.fieldOfView = (float)(fovx[0] * fovXScale);
            }
            else
            {
                ARCamera.fieldOfView = (float)(fovy[0] * fovYScale);
            }
            ARCamera.fieldOfView = 43f;

            MarkerDesign[] markerDesigns = new MarkerDesign[markerSettings.Length];
            for (int i = 0; i < markerDesigns.Length; i++)
            {
                markerDesigns[i] = markerSettings[i].markerDesign;
            }

            markerDetector = new MarkerDetector(camMatrix, distCoeffs, markerDesigns);

            invertYM = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(1, -1, 1));
            invertZM = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(1, 1, -1));

            //if WebCamera is frontFaceing,flip Mat.
            if (webCamTextureToMatHelper.GetWebCamDevice().isFrontFacing)
            {
                webCamTextureToMatHelper.flipHorizontal = true;
            }

            result.Clear();
        }

        /// <summary>
        /// Raises the web cam texture to mat helper disposed event.
        /// </summary>
        public void OnWebCamTextureToMatHelperDisposed()
        {
            Debug.Log("OnWebCamTextureToMatHelperDisposed");
        }

        [System.Serializable]
        public class ARCommands
        {
            public List<string> commands;
        }
        Dictionary<int, string> markerId2command = new Dictionary<int, string>() {
            {16777242, "Go"},
            { 17825818, "Right"},
            {3145769, "Left"}, {48, "Jump"},
            {16810522, "Action"}, {17825865, "G1"},
            {16810026, "G2"}, {33216206, "Main"}
        };

        struct MarkerLocation
        {
            public Point location;
            public int id;
        }

        List<MarkerLocation> result = new List<MarkerLocation>();

        int startNumber = 0;
        int nFramesWaiting = -3;
        float first_start_time;

        public float deltaTime = 0.0f;
        public float interval = 100.0f;
        public float delay = 0.0f;
        public bool startHere = false;

        struct RecognitionStat
        {
            public float time;
            public int count;
        }
        List<RecognitionStat> stat = new List<RecognitionStat>();

        public void startAR()
        {
            deltaTime = 0.0f;
            delay = 0.0f;
            startNumber++;

            stat.Clear();
            first_start_time = Time.time;
            startHere = true;
        }

        public void stopAR()
        {
            startHere = false;
            //for (int i = 0; i < stat.Count; i++)
            //{
            //    //writeData((i + 1).ToString() + "," + stat[i].time.ToString() + ", " + stat[i].count.ToString());
            //}
        }

        void Update()
        {
            // 마커를 찾는 업데이트
            if (webCamTextureToMatHelper.IsPlaying() && webCamTextureToMatHelper.DidUpdateThisFrame())
            {
                Mat rgbaMat = webCamTextureToMatHelper.GetMat();

                if (startHere == false)
                {
                    Utils.matToTexture2D(rgbaMat, texture, webCamTextureToMatHelper.GetBufferColors());
                    return;
                }

                deltaTime++;
                delay = Time.time - first_start_time;

                //AR카메라 작동 시간이 1시간 지나면 작동 멈추기
                if (delay >= parameter)
                {
                    ButtonScript.instance.stopAR();
                    return;
                }

                //인식 주기 줄이기
                if (deltaTime % interval != 0)
                {
                    Utils.matToTexture2D(rgbaMat, texture, webCamTextureToMatHelper.GetBufferColors());
                    webCamTextureToMatHelper.Play();
                    return;
                }

                //버튼 누른 후 작동 멈춤
                if(animator.GetBool("IsScanning"))
                    return;

                markerDetector.processFrame(rgbaMat, 1);

                foreach (MarkerSettings settings in markerSettings)
                {
                    settings.setAllARGameObjectsDisable();
                }

                List<Marker> findMarkers = markerDetector.getFindMarkers();

                if (findMarkers.Count > 0)
                {
                    if (!animator.GetBool("IsReady"))
                    {
                        animator.SetBool("IsReady", true);
                    }
                }
                else
                    animator.SetBool("IsReady", false);

                for (int i = 0; i < findMarkers.Count; i++)
                {
                    Marker marker = findMarkers[i];

                    print("MARKER ID: " + marker.id);

                    foreach (MarkerSettings settings in markerSettings)
                    {
                        if (marker.id == settings.getMarkerId())
                        {
                            transformationM = marker.transformation;
                            ARM = ARCamera.transform.localToWorldMatrix * invertYM * transformationM * invertZM;
                            GameObject ARGameObject = settings.getARGameObject();
                            if (ARGameObject != null)
                            {
                                ARUtils.SetTransformFromMatrix(ARGameObject.transform, ref ARM);
                                Point[] points = marker.points.toArray();
                                Point center = new Point(0,0);
                                for(int pointIndex = 0; pointIndex < points.Length; pointIndex++)
                                {
                                    center.x += points[pointIndex].x;
                                    center.y += points[pointIndex].y;
                                }
                                center.x /= 4.0f;
                                center.y /= 4.0f;


                                if (RectTransformUtility.RectangleContainsScreenPoint(arBorder, new Vector2((float)center.x, (float)center.y), uiCamera))
                                {
                                    ARGameObject.SetActive(true);
                                }
                                else
                                {
                                    ARGameObject.SetActive(false);
                                    marker.id = -1;

                                }
                            }
                        }
                    }
                }

                stat.Add(new RecognitionStat { time = delay, count = findMarkers.Count });

                //writeData(deltaTime.ToString() + ",  " + delay.ToString() + ",   " + findMarkers.Count.ToString());

                // 마커를 찾았을때 처리
                if (true) //(result.Count < findMarkers.Count)
                {
                    Debug.Log("Result Count: " + result.Count + " FindMarkers.Count: " + findMarkers.Count + "\n");
                    Debug.Log("Result Position: " + GUIAgent.Instance.GuiObjects["UI/3_Ingame/Frame/Scanning/Result"].transform.position);
                    List<MarkerLocation> markersLocation = new List<MarkerLocation>();
                    int totalHeights = 0;
                    for (int i = 0; i < findMarkers.Count; i++)
                    {
                        // 마커를 받아서
                        Marker marker = findMarkers[i];
                        if (marker.id == -1) continue;
                        // 마커의 정보들을 받는다
                        transformationM = marker.transformation;
                        Point[] points = marker.points.toArray();

                        Debug.Log("marker: " + markerId2command[marker.id]);
                        for (int number = 0; number < points.Length; number++)
                        {
                            Debug.Log(points[number]);
                        }

                        markersLocation.Add(new MarkerLocation
                        {
                            // 로케이션에 저장해준다.
                            location =
                            new Point((points[0].x + points[1].x + points[2].x + points[3].x) / 4,
                                        (points[0].y + points[1].y + points[2].y + points[3].y) / 4),
                            id = marker.id
                        });

                        //print("marker id = " + marker.id);
                        //if ((points[3].y < points[0].y) || (points[2].y < points[1].y))
                        //{
                        //    print("inversed : " + markerId2command[marker.id]);
                        //}

                        totalHeights += (Mathf.Abs((int)points[3].y - (int)points[0].y) + Mathf.Abs((int)points[2].y - (int)points[1].y)) / 2;
                    }

                    //foreach (var item in markersLocation)
                    //{
                    //    print(markerId2command[item.id] + "( " + item.location.x + ", " + item.location.y + ")");
                    //}
                    int avgHeight = (totalHeights / findMarkers.Count) / 2;
                    //print("averageHeight: " + avgHeight);

                    Assert.AreNotEqual(0, findMarkers.Count);
                    Assert.AreNotEqual(0, markersLocation.Count);

                    result.Clear();

                    while (avgHeight > 0.0 && markersLocation.Count > 0)
                    {
                        double minY = markersLocation[0].location.y;
                        for (int i = 1; i < markersLocation.Count; i++)
                        {
                            if (markersLocation[i].location.y < minY)
                            {
                                minY = markersLocation[i].location.y;
                            }
                        }
                        List<MarkerLocation> filtered = markersLocation.FindAll(item => item.location.y <= minY + avgHeight);
                        Assert.IsNotNull(filtered);
                        markersLocation.RemoveAll(item => item.location.y <= minY + avgHeight);
                        filtered.Sort((a, b) => a.location.x.CompareTo(b.location.x));
                        result.AddRange(filtered);
                    }
                }

                Utils.matToTexture2D(rgbaMat, texture, webCamTextureToMatHelper.GetBufferColors());
            }

            //버튼 누른 후 작동 멈춤

            if (animator.isActiveAndEnabled && animator.GetBool("IsScanning"))
            {
                if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f 
                    || !animator.GetCurrentAnimatorStateInfo(0).IsName("Camera_Scanning"))
                {
                    //     Debug.Log("Scaning");
                    return;
                }
                if (!animator.GetBool("IsComplete"))
                {
                    Debug.Log("Scanning Time: " + animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
                    animator.SetBool("IsScanning", false);
                    animator.SetBool("IsComplete", true);
                    StartCoroutine(completeScanning());
                }
                //  Debug.Log("Scanning Complete!");
                return;
            }

            if (animator.isActiveAndEnabled && animator.GetBool("IsComplete"))
            {
                //   Debug.Log("Complete");
                return;
            }
        }

        /// <summary>
        /// Raises the disable event.
        /// </summary>
        void OnDisable()
        {
            recordCommands();
            webCamTextureToMatHelper.Dispose();
            print("disable");
        }

        /// <summary>
        /// Raises the back button event.
        /// </summary>
        public void OnBackButton()
        {
#if UNITY_5_3 || UNITY_5_3_OR_NEWER
            //SceneManager.LoadScene ("ar_3dbot");
#else
            //Application.LoadLevel("ar_3dbot");

#endif

        }

        /// <summary>
        /// Raises the play button event.
        /// </summary>
        public void OnPlayButton()
        {
            // 플레이하기전에 결과를 비워준다. // 변경 : 게임화면으로 돌아와서 화면에 뿌려준다음 지우는것으로 변경
            nFramesWaiting = -3;
            result.Clear();
            webCamTextureToMatHelper.Play();
        }


        private void recordCommands()//----------------------------------------------------------------
        {
            /*
            if (GameObject.Find("UI") == null) return;
            var ingameObj = GameObject.Find("UI/3_Ingame");
            if (ingameObj == null) return;
            var ingame = ingameObj.GetComponent<Robot.GUI.Ingame>();
            if (ingame == null) return;

            ingame.ClearActiveBase();

            ARCommands commands = new ARCommands();
            commands.commands = new List<string>();
            for (int i = 0; i < result.Count; i++)
            {
                var item = result[i];
                //print("Order [" + i + "] " + markerId2command[item.id]);
                commands.commands.Add(markerId2command[item.id]);
                if (markerId2command[item.id] == "Main") continue;
                ingame.InputCommandName(markerId2command[item.id]);
            }
            print(JsonUtility.ToJson(commands));
            if (commands.commands.Count > 0)
            {
                PlayerPrefs.SetString("readFromAR", JsonUtility.ToJson(commands));
                //PlayerPrefs.Save();
            }
            commands = null;
            */
        }

        public void draw(GameObject[] objects)
        {
            Debug.Log("draw");
            int count = 0;
            GameObject obj = null;
            Transform prt = GameObject.Find("Clones").transform;
            for (int i = 0; i < result.Count; i++)
            {
                var item = result[i];
                print("Order [" + i + "] " + markerId2command[item.id]);

                if (i < 6) count = i;
                else count = i % 6;

                switch (markerId2command[item.id])
                {
                    case "Action": obj = Instantiate(objects[0], prt.transform); break;
                    case "Go": obj = Instantiate(objects[1], prt.transform); break;
                    case "Left": obj = Instantiate(objects[2], prt.transform); break;
                    case "Right": obj = Instantiate(objects[3], prt.transform); break;
                    case "G1": obj = Instantiate(objects[4], prt.transform); break;
                    case "G2": obj = Instantiate(objects[5], prt.transform); break;
                    case "Jump": obj = Instantiate(objects[6], prt.transform); break;
                    case "Main": obj = Instantiate(objects[7], prt.transform); break;
                }
                obj.SetActive(true);
                obj.transform.localPosition = new Vector3((count * 85.0f) + (-213.0f), (190.0f - (i / 6) * 85.0f), 0.0f);
            }
        }

        public void draw(GameObject target)
        {
            Transform prt = target.transform;

            for (int i = 0; i < result.Count; i++)
            {
                var item = result[i];

                if (i != 0 && markerId2command[result[i - 1].id] == "Right" && markerId2command[item.id] == "Right")
                    continue;

                GameObject.Find("3_Ingame").GetComponent<Ingame>().createButton(markerId2command[item.id]);
            }
        }

        IEnumerator completeScanning()
        {
            for (int i = 0; i < result.Count; i++)
            {
                if (i >= 16) break;
                var item = result[i];
                if(result[i].id == -1)
                {
                    continue;
                }
                    GUIAgent.Instance.GuiObjects["UI/3_Ingame"].GetComponent<Ingame>().showResult(markerId2command[item.id]);
                yield return new WaitForSeconds(0.5f);
            }
            animator.SetTrigger("Complete");
        }

        /// <summary>
        /// Raises the pause button event.
        /// </summary>
        public void OnPauseButton()
        {
            recordCommands();
            webCamTextureToMatHelper.Pause();

            foreach (MarkerSettings settings in markerSettings)
            {
                settings.setAllARGameObjectsDisable();
            }

            // 모두 뿌려준다음 지운다.
            result.Clear();
        }

        /// <summary>
        /// Raises the stop button event.
        /// </summary>
        public void OnStopButton()
        {
            recordCommands();
            webCamTextureToMatHelper.Stop();

            foreach (MarkerSettings settings in markerSettings)
            {
                settings.setAllARGameObjectsDisable();
            }

            
            Debug.Log("stop");
        }

        /// <summary>
        /// Raises the change camera button event.
        /// </summary>
        public void OnChangeCameraButton()
        {
            Debug.Log("OnChangeCameraButton!");
            webCamTextureToMatHelper.Initialize(null, webCamTextureToMatHelper.requestedWidth, webCamTextureToMatHelper.requestedHeight, !webCamTextureToMatHelper.requestedIsFrontFacing);
        }

        int parameterCached = -1;

        private void writeData(string strData)
        {
            if (parameterCached == -1)
            {
                parameterCached = parameter;
            }
            // FileMode.Create는 덮어쓰기.
            if (parameter != parameterCached)
            {
                startNumber = 1;
                parameterCached = parameter;
            }
            FileStream f = new FileStream(Application.dataPath + "/StreamingAssets" + "/" + parameter.ToString() + "_" + startNumber.ToString() + ".txt", FileMode.Append, FileAccess.Write);
            //ScreenCapture.CaptureScreenshot(parameter.ToString() + "_" + startNumber.ToString() + ".png");
            //ScreenCapture.CaptureScreenshotAsTexture();
            //ScreenCapture.CaptureScreenshot("SomeLevel");
            StreamWriter writer = new StreamWriter(f, System.Text.Encoding.Unicode);
            writer.WriteLine(strData);
            writer.Close();
        }

    }
}
