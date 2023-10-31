using UnityEngine;
using System.Collections;

public class Utility : Singleton<Utility> {

    public GameObject findChild(string parent, string path)
    {
        return internalFindChild(parent, path);
    }

    public void delayAction(float time, UnityEngine.Events.UnityAction action)
    {
        StartCoroutine(internalDelayAction(time, action));
    }

    IEnumerator internalDelayAction(float time, UnityEngine.Events.UnityAction action)
    {
        if (action == null) yield break;

        yield return new WaitForSeconds(time);

        action();
    }

    GameObject internalFindChild(string parent, string path)
    {
        if (parent == null)
        {
            Debug.LogError("error, null reference");
            return null;
        }
        if (path == null)
            return GameObject.Find(parent);

        var retValue = GameObject.Find(parent);

        if (!retValue)
        {
            Debug.LogError("error, null reference: " + parent);
            return null;
        }
        retValue = retValue.transform.Find(path).gameObject;


        if (!retValue)
        {
            Debug.Log(parent);
            Debug.LogError("error, null reference: " + path);
            return null;
        }

        return retValue;
    }      
    
}
