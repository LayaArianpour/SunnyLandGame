using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

//به صورت سریالایز باشد
[System.Serializable]
public class AudioSound
{
    // نام صدا
    public string name;

    //فایل صوتی
    public AudioClip clip;

    // میزان بلندی صدا
    [Range(0f,5f)]
    public float volume;

    // میزان گام صدا
    [Range(.1f,3f)]
    public float pitch;

    //تکرار صدا
    public bool loop;

    //عدم نمایش منبع صوتی در Inspector
    [HideInInspector]
    public AudioSource source;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
