using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Effect : MonoBehaviour {

    //public float xxxx = 1f;
    //void Start () {

    //    ParticleSystem[] ArrayEmitter = GetComponentsInChildren<ParticleSystem>();
    //    foreach (ParticleSystem AEmitter in ArrayEmitter)
    //    {
    //        AEmitter.transform.localScale *= xxxx;
    //    }
    //}

    private ParticleSystem ps;
    public float sliderValue = 1.0F;
    public float parentSliderValue = 1.0F;
    public ParticleSystemScalingMode scaleMode;

    void Start()
    {
        ps = GetComponent<ParticleSystem>();
        ps.transform.localScale = new Vector3(sliderValue, sliderValue, sliderValue);
        if (ps.transform.parent != null)
            ps.transform.parent.localScale = new Vector3(parentSliderValue, parentSliderValue, parentSliderValue);

        var main = ps.main;
        main.scalingMode = scaleMode;

    }
    
}
