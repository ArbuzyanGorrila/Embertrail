using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public sealed class Game : MonoBehaviour
{
    public static Game I {get;private set;}
    public enum ScreenState { Title, Options, Run, Pause, Win, Lost, Loading }
    public ScreenState State {get;private set;}
    public bool Active=>State==ScreenState.Run;
    public int stage,required;
    public int gems {get;private set;}
    public int score {get;private set;}
    static int bank;
    public Fox fox;
    public Contact gate;
    public Soundtrack sound;
    public Overlay ui;
    public Follow view;
    public string controlHint;
    float elapsed,hintUntil,flash;
    void Awake(){
        I=this;
        Time.timeScale=1;
        Application.targetFrameRate=120;
        if(stage<2)bank=0;
        score=bank;
        State=stage==0?ScreenState.Title:ScreenState.Run;
        sound.Init();
        ui.Bind();
        ui.Show(State);
        if(stage>0)Hint(controlHint,5);
    }
    void OnDestroy(){Time.timeScale=1;}
    void Update(){
        if(State==ScreenState.Loading)return;
        if(Input.GetKeyDown(KeyCode.Escape)){
            if(Active)Choose(ScreenState.Pause);
            else if(State==ScreenState.Pause)Choose(ScreenState.Run);
            else if(State==ScreenState.Options)Choose(ScreenState.Title);
        }
        if(Active){
            elapsed+=Time.deltaTime;
            ui.Draw(this,elapsed<hintUntil);
            flash=Mathf.MoveTowards(flash,0,Time.deltaTime*1.2f);
            ui.red.color=new Color(1,.12f,.08f,flash);
            if(gems<required && elapsed>=hintUntil && fox.transform.position.x>gate.transform.position.x-4)
                Missing();
        }
        ui.Navigate(State);
    }
    public void HitFlash(){view.Shake();flash=.26f;}
    public void Sfx(int index){sound.Play(index);}
    public void Score(int value,int effect){score+=value;Sfx(effect);ui.Pulse();}
    public void Collect(bool key){
        Score(key?100:10,key?2:1);
        if(!key)return;
        if(++gems==1 && stage==1)Hint("Кристалл открывает путь домой.   Собери все четыре!",3);
        if(gems==required){
            gate.door.sprite=gate.opened;
            Hint("Все кристаллы собраны!  К дому  >",3);
        }
    }
    void Hint(string s,float seconds){ui.note.text=s;hintUntil=elapsed+seconds;}
    void Missing(){
        float nearest=float.MaxValue;float direction=0;
        foreach(var item in FindObjectsOfType<Contact>()){
            if(item.kind!=Contact.Kind.Crystal)continue;
            float dx=item.transform.position.x-fox.transform.position.x;
            if(Mathf.Abs(dx)<nearest){nearest=Mathf.Abs(dx);direction=dx;}
        }
        Hint((direction<0?"<  ":"")+"Осталось кристаллов  "+(required-gems)+(direction>=0?"  >":""),1.8f);
    }
    public void Exit(){
        if(gems<required){if(elapsed>=hintUntil)Missing();return;}
        if(stage==1){bank=score;Travel(2);}
        else Finish(true);
    }
    public void Finish(bool win){
        ui.total.text="СЧЁТ   "+score.ToString("00000");
        ui.Draw(this,false);
        Choose(win?ScreenState.Win:ScreenState.Lost);
        sound.End(win);
    }
    public void Choose(ScreenState s){
        Sfx(6);
        State=s;
        Time.timeScale=(s==ScreenState.Pause||s==ScreenState.Win||s==ScreenState.Lost)?0:1;
        sound.music.volume=s==ScreenState.Pause?.12f:.34f;
        ui.Show(s);
    }
    public void Travel(int scene){
        if(State==ScreenState.Loading)return;
        Sfx(6);State=ScreenState.Loading;
        StartCoroutine(Transition(scene));
    }
    IEnumerator Transition(int scene){
        Time.timeScale=0;
        for(float t=0;t<1;t+=Time.unscaledDeltaTime*3.8f){
            ui.curtain.color=new Color(.06f,.05f,.16f,t);
            sound.music.volume=.34f*(1-t);
            yield return null;
        }
        ui.curtain.color=new Color(.06f,.05f,.16f,1);
        SceneManager.LoadScene(scene);
    }
}
