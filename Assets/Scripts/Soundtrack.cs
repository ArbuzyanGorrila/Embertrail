using UnityEngine;

public sealed class Soundtrack : MonoBehaviour
{
    public AudioSource music,effects;
    public AudioClip victory;
    public AudioClip[] samples;
    public void Init(){
        AudioListener.volume=PlayerPrefs.GetFloat("Volume",.65f);
        music.Play();
    }
    public void Volume(float v){
        AudioListener.volume=v;PlayerPrefs.SetFloat("Volume",v);
    }
    public void Play(int i){effects.PlayOneShot(samples[i],i==1?.55f:.82f);}
    public void End(bool win){
        music.Stop();
        if(win){music.clip=victory;music.Play();}
        else Play(7);
    }
}
