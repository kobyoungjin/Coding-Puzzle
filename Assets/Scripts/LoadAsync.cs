using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadAsync : MonoBehaviour {

    public string _NextLoadLevel = "";
    public Slider _LoadingBar;

    void Start()
    {
        NextLoadLevel();
    }

    public void NextLoadLevel()
    {
        StartCoroutine(IE_NextLoadLevel());
    }

    IEnumerator IE_NextLoadLevel()
    {
        AsyncOperation async = SceneManager.LoadSceneAsync(_NextLoadLevel); //Application.LoadLevelAsync(_NextLoadLevel);

        while (async.isDone == false)
        {
            //_LoadingBar.active = true;
            _LoadingBar.value = async.progress;

            Debug.Log(async.progress);
            yield return true;
        }
        //1.0 != asynce.progress 아닐 수도 있기에 1.0으로 고정 
        _LoadingBar.value = 1.0f;

    }
}
