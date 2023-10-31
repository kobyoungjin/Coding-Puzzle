using UnityEngine;
using System.Collections;
using System;
using System.Diagnostics;
using System.IO;


public class LogSave : MonoBehaviour
{
    //-------------------------------------------------------------------------------------------------------------------------
    //GameObject selectedRobot = GameObject.Find("Object").transform.FindChild("SelectedRobot").gameObject;
    string LogFile = "log" + DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss") + ".txt"; //path
    public bool EchoToConsole = true;
    public bool AddTimeStamp = true;

    //-------------------------------------------------------------------------------------------------------------------------
    private StreamWriter OutputStream;

    //-------------------------------------------------------------------------------------------------------------------------
    static LogSave Singleton = null;

    //-------------------------------------------------------------------------------------------------------------------------
    public static LogSave Instance
    {
        get { return Singleton; }
    }
    //-------------------------------------------------------------------------------------------------------------------------
    void Awake()
    {
        //LogFile = "log" + selectedRobot.transform.GetChild(0).name + DateTime.Now + ".txt"; //게임이 켜지자마자 파일명이 결정됨... 창고에서 선택되지 않은 상태여서 파일 이름에 로봇명이 들어가지 못하는 문제
        
        if (Singleton != null)
        {
            UnityEngine.Debug.LogError("Multiple Dbg Singletons exist!");
            return;
        }

        Singleton = this;

#if !FINAL
        // Open the log file to append the new log to it.
        OutputStream = new StreamWriter(Application.persistentDataPath + LogFile, false);
#endif
    }

    //-------------------------------------------------------------------------------------------------------------------------
    void OnDestory()
    {
#if !FINAL
        if (OutputStream != null)
        {
            OutputStream.Close();
            OutputStream = null;
        }
#endif
    }

    //-------------------------------------------------------------------------------------------------------------------------
    private void Write(string message)
    {
#if !FINAL
        if (AddTimeStamp)
        {
            DateTime now = DateTime.Now;
            message = string.Format("[{0:H:mm:ss}] {1}", now, message);
        }

        if (OutputStream != null)
        {
            OutputStream.WriteLine(message);
            OutputStream.Flush();
        }

        if (EchoToConsole)
        {
            UnityEngine.Debug.Log(message);
        }
#endif
    }

    //-------------------------------------------------------------------------------------------------------------------------
    //[Conditional("DEBUG"), Conditional("PROFILE")]
    public static void Trace(string Message)
    {
#if !FINAL
        if (LogSave.Instance != null)
            LogSave.Instance.Write(Message);
        else
            // Fallback if the debugging system hasn't been initialized yet.
            UnityEngine.Debug.Log(Message);
#endif
    }
}