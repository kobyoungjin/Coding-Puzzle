using UnityEngine;
using UnityEngine.Assertions;
using System.Collections;
using System.Collections.Generic;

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
    public class MeasurementWebCamTextureMarkerBasedARExample : MonoBehaviour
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

        /// <summary>
        /// The web cam texture to mat helper.
        /// </summary>
        public WebCamTextureToMatHelper webCamTextureToMatHelper;
        private WebCamHelper webCamHelper;
        
        // Use this for initialization
        void Start ()
        {

            webCamTextureToMatHelper = gameObject.GetComponent<WebCamTextureToMatHelper> ();
            webCamTextureToMatHelper.Initialize ();
            result.Clear();
            webCamHelper = transform.parent.gameObject.GetComponent<WebCamHelper>();
        }

        void OnMouseDown()
        {
            webCamHelper.returnToGameMode();
        }

        /// <summary>
        /// Raises the web cam texture to mat helper inited event.
        /// </summary>
        /// 

        public void OnWebCamTextureToMatHelperInited ()
        {
            Debug.Log ("OnWebCamTextureToMatHelperInited");
            
            Mat webCamTextureMat = webCamTextureToMatHelper.GetMat ();

            texture = new Texture2D (webCamTextureMat.cols (), webCamTextureMat.rows (), TextureFormat.RGBA32, false);
            gameObject.GetComponent<Renderer> ().material.mainTexture = texture;


            gameObject.transform.localScale = new Vector3 (webCamTextureMat.cols (), webCamTextureMat.rows (), 1);
            
            Debug.Log ("Screen.width " + Screen.width + " Screen.height " + Screen.height + " Screen.orientation " + Screen.orientation);


            float width = webCamTextureMat.width ();
            float height = webCamTextureMat.height ();
            
            float imageSizeScale = 1.0f;
            float widthScale = (float)Screen.width / width;
            float heightScale = (float)Screen.height / height;
            if (widthScale < heightScale) {
                Camera.main.orthographicSize = (width * (float)Screen.height / (float)Screen.width) / 2;
                imageSizeScale = (float)Screen.height / (float)Screen.width;
            } else {
                Camera.main.orthographicSize = height / 2;
            }

            
            //set cameraparam
            int max_d = (int)Mathf.Max (width, height);
            double fx = max_d;
            double fy = max_d;
            double cx = width / 2.0f;
            double cy = height / 2.0f;
            camMatrix = new Mat (3, 3, CvType.CV_64FC1);
            camMatrix.put (0, 0, fx);
            camMatrix.put (0, 1, 0);
            camMatrix.put (0, 2, cx);
            camMatrix.put (1, 0, 0);
            camMatrix.put (1, 1, fy);
            camMatrix.put (1, 2, cy);
            camMatrix.put (2, 0, 0);
            camMatrix.put (2, 1, 0);
            camMatrix.put (2, 2, 1.0f);
            Debug.Log ("camMatrix " + camMatrix.dump ());
            
            distCoeffs = new MatOfDouble (0, 0, 0, 0);
            Debug.Log ("distCoeffs " + distCoeffs.dump ());
            
            //calibration camera
            Size imageSize = new Size (width * imageSizeScale, height * imageSizeScale);
            double apertureWidth = 0;
            double apertureHeight = 0;
            double[] fovx = new double[1];
            double[] fovy = new double[1];
            double[] focalLength = new double[1];
            Point principalPoint = new Point (0, 0);
            double[] aspectratio = new double[1];
            
            
            Calib3d.calibrationMatrixValues (camMatrix, imageSize, apertureWidth, apertureHeight, fovx, fovy, focalLength, principalPoint, aspectratio);
            
            Debug.Log ("imageSize " + imageSize.ToString ());
            Debug.Log ("apertureWidth " + apertureWidth);
            Debug.Log ("apertureHeight " + apertureHeight);
            Debug.Log ("fovx " + fovx [0]);
            Debug.Log ("fovy " + fovy [0]);
            Debug.Log ("focalLength " + focalLength [0]);
            Debug.Log ("principalPoint " + principalPoint.ToString ());
            Debug.Log ("aspectratio " + aspectratio [0]);


            //To convert the difference of the FOV value of the OpenCV and Unity. 
            double fovXScale = (2.0 * Mathf.Atan ((float)(imageSize.width / (2.0 * fx)))) / (Mathf.Atan2 ((float)cx, (float)fx) + Mathf.Atan2 ((float)(imageSize.width - cx), (float)fx));
            double fovYScale = (2.0 * Mathf.Atan ((float)(imageSize.height / (2.0 * fy)))) / (Mathf.Atan2 ((float)cy, (float)fy) + Mathf.Atan2 ((float)(imageSize.height - cy), (float)fy));
            
            Debug.Log ("fovXScale " + fovXScale);
            Debug.Log ("fovYScale " + fovYScale);
            
            
            //Adjust Unity Camera FOV https://github.com/opencv/opencv/commit/8ed1945ccd52501f5ab22bdec6aa1f91f1e2cfd4
            if (widthScale < heightScale) {
                ARCamera.fieldOfView = (float)(fovx [0] * fovXScale);
            } else {
                ARCamera.fieldOfView = (float)(fovy [0] * fovYScale);
            }
            ARCamera.fieldOfView = 33.3f;



            MarkerDesign[] markerDesigns = new MarkerDesign[markerSettings.Length];
            for (int i = 0; i < markerDesigns.Length; i++) {
                markerDesigns [i] = markerSettings [i].markerDesign;
            }                           
                                
            markerDetector = new MarkerDetector (camMatrix, distCoeffs, markerDesigns);


                        
            invertYM = Matrix4x4.TRS (Vector3.zero, Quaternion.identity, new Vector3 (1, -1, 1));
            Debug.Log ("invertYM " + invertYM.ToString ());
            
            invertZM = Matrix4x4.TRS (Vector3.zero, Quaternion.identity, new Vector3 (1, 1, -1));
            Debug.Log ("invertZM " + invertZM.ToString ());
                        

            //if WebCamera is frontFaceing,flip Mat.
            if (webCamTextureToMatHelper.GetWebCamDevice ().isFrontFacing) {
                webCamTextureToMatHelper.flipHorizontal = true;
            }
        }
        
        /// <summary>
        /// Raises the web cam texture to mat helper disposed event.
        /// </summary>
        public void OnWebCamTextureToMatHelperDisposed ()
        {
            Debug.Log ("OnWebCamTextureToMatHelperDisposed");
        }

        [System.Serializable]
        public class ARCommands
        {
            public List<string> commands;
        }

        Dictionary<int, string> markerId2command = new Dictionary<int, string>() {
                {28897172, "Go"}, {33353620, "Right"},
                {32632724, "Left"}, {29546072, "Jump"},
                {33085006, "Action"}, {28886742, "G1"},
                {28888820, "G2"}, {33216206, "Main"}
        };
        struct MarkerLocation
        {
            public Point location;
            public int id;
        }

        // Update is called once per frame
        List<MarkerLocation> result = new List<MarkerLocation>();



        int nFramesWaiting = -3;

        // Update is called once per frame
        void Update ()
        {
            // 마커를 찾는 업데이트
            if (webCamTextureToMatHelper.IsPlaying () && webCamTextureToMatHelper.DidUpdateThisFrame ()) {
                
                Mat rgbaMat = webCamTextureToMatHelper.GetMat ();

                if (nFramesWaiting++ <= 0)
                {
                    Utils.matToTexture2D(rgbaMat, texture, webCamTextureToMatHelper.GetBufferColors());
                    return;
                }
                if (nFramesWaiting % 5 != 0) return;

                markerDetector.processFrame (rgbaMat, 1);

                foreach (MarkerSettings settings in markerSettings) {
                    settings.setAllARGameObjectsDisable ();
                }


                List<Marker> findMarkers = markerDetector.getFindMarkers();
                for (int i = 0; i < findMarkers.Count; i++)
                {
                    Marker marker = findMarkers[i];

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
                                ARGameObject.SetActive(true);
                            }
                        }
                    }
                }

                // 마커를 찾았을때 처리
                if (result.Count < findMarkers.Count)
                {

                    List<MarkerLocation> markersLocation = new List<MarkerLocation>();
                    int totalHeights = 0;
                    for (int i = 0; i < findMarkers.Count; i++)
                    {
                        // 마커를 받아서
                        Marker marker = findMarkers[i];

                        // 마커의 정보들을 받는다
                        transformationM = marker.transformation;
                        Point[] points = marker.points.toArray();
                        markersLocation.Add(new MarkerLocation
                        {
                            // 로케이션에 저장해준다.
                            location =
                            new Point((points[0].x + points[1].x + points[2].x + points[3].x) / 4,
                                        (points[0].y + points[1].y + points[2].y + points[3].y) / 4),
                            id = marker.id
                        });

                        //print("marker id = " + marker.id);
                        if ( (points[3].y < points[0].y) || (points[2].y < points[1].y))
                        {
                            print("inversed : " + markerId2command[marker.id]);
                        }
                        
                        totalHeights += ( Mathf.Abs((int)points[3].y - (int)points[0].y) + Mathf.Abs((int)points[2].y - (int)points[1].y) ) / 2;
                    }
                    
                    foreach (var item in markersLocation)
                    {
                        print(markerId2command[item.id] + "( " + item.location.x + ", " + item.location.y + ")");
                    }
                    int avgHeight = (totalHeights / findMarkers.Count) / 2;
                    print("averageHeight: " + avgHeight);
                    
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

                Utils.matToTexture2D (rgbaMat, texture, webCamTextureToMatHelper.GetBufferColors ());
            }
            
        }
        
        /// <summary>
        /// Raises the disable event.
        /// </summary>
        void OnDisable ()
        {
            recordCommands();
            webCamTextureToMatHelper.Dispose ();
            print("disable");
        }
        
        /// <summary>
        /// Raises the back button event.
        /// </summary>
        public void OnBackButton ()
        {
#if UNITY_5_3 || UNITY_5_3_OR_NEWER
            SceneManager.LoadScene ("ar_3dbot");
#else
            //Application.LoadLevel("ar_3dbot");

#endif
            webCamHelper.returnToGameMode();
 
        }
        
        /// <summary>
        /// Raises the play button event.
        /// </summary>
        public void OnPlayButton ()
        {
            // 플레이하기전에 결과를 비워준다. // 변경 : 게임화면으로 돌아와서 화면에 뿌려준다음 지우는것으로 변경
            nFramesWaiting = -3;
            result.Clear();
            webCamTextureToMatHelper.Play ();
            Debug.Log("play");
        }


        private void recordCommands()
        {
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
        }
        
        /// <summary>
        /// Raises the pause button event.
        /// </summary>
        public void OnPauseButton ()
        {
            recordCommands();
            webCamTextureToMatHelper.Pause ();


            foreach (MarkerSettings settings in markerSettings)
            {
                settings.setAllARGameObjectsDisable();
            }

            //// 모두 뿌려준다음 지운다.
            //result.Clear();
            Debug.Log("pause");
        }
        
        /// <summary>
        /// Raises the stop button event.
        /// </summary>
        public void OnStopButton ()
        {
            recordCommands();
            webCamTextureToMatHelper.Stop ();
            Debug.Log("stop");
        }
        
        /// <summary>
        /// Raises the change camera button event.
        /// </summary>
        public void OnChangeCameraButton ()
        {
            webCamTextureToMatHelper.Initialize (null, webCamTextureToMatHelper.requestedWidth, webCamTextureToMatHelper.requestedHeight, !webCamTextureToMatHelper.requestedIsFrontFacing);
        }

    }
    
}
