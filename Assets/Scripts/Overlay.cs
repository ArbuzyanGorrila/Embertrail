using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using S=Game.ScreenState;

public sealed class Overlay : MonoBehaviour
{
    public GameObject title,options,hud,shade,modal,notice;
    public Text points,keys,note,heading,total,value,stageName;
    public Slider volume;
    public Button play,settings,quit,back,resume,restart,menu;
    public Image[] hearts;
    public Image charge,red,curtain;
    public Sprite full,empty;
    float pulse,opening=1;
    public void Bind(){
        if(title){
            play.onClick.AddListener(()=>Game.I.Travel(1));
            settings.onClick.AddListener(()=>Game.I.Choose(S.Options));
            quit.onClick.AddListener(()=>{Game.I.Sfx(6);Invoke(nameof(Quit),.15f);});
            back.onClick.AddListener(()=>Game.I.Choose(S.Title));
            volume.SetValueWithoutNotify(AudioListener.volume);
            value.text=Mathf.RoundToInt(volume.value*100)+"%";
            volume.onValueChanged.AddListener(v=>{
                Game.I.sound.Volume(v);
                value.text=Mathf.RoundToInt(v*100)+"%";
            });
        }else{
            resume.onClick.AddListener(()=>Game.I.Choose(S.Run));
            restart.onClick.AddListener(()=>Game.I.Travel(Game.I.State==S.Win?1:Game.I.stage));
            menu.onClick.AddListener(()=>Game.I.Travel(0));
        }
    }
    void Start(){
        // The event system is available after all Awake callbacks.
        if(title)Show(S.Title);
    }
    void Quit(){
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying=false;
#else
        Application.Quit();
#endif
    }
    public void Show(S s){
        GameObject focus=null;
        if(title){
            title.SetActive(s==S.Title);options.SetActive(s==S.Options);
            focus=s==S.Title?play.gameObject:volume.gameObject;
        }else{
            bool pause=s==S.Pause;
            hud.SetActive(s==S.Run);
            shade.SetActive(s!=S.Run);
            modal.SetActive(s!=S.Run);
            resume.gameObject.SetActive(pause);
            total.gameObject.SetActive(!pause);
            heading.text=pause?"ПАУЗА":s==S.Win?"ПОБЕДА":"ПОРАЖЕНИЕ";
            restart.GetComponentInChildren<Text>().text=s==S.Win?"Сыграть ещё":"Рестарт";
            if(s!=S.Run)focus=(pause?resume:restart).gameObject;
        }
        if(EventSystem.current)EventSystem.current.SetSelectedGameObject(focus);
    }
    public void Navigate(S s){
        if(opening>0){
            opening=Mathf.Max(0,opening-Time.unscaledDeltaTime*3);
            curtain.color=new Color(.06f,.05f,.16f,opening);
        }
        if(s==S.Run)return;
        if(EventSystem.current && !EventSystem.current.currentSelectedGameObject
          && (Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.Return)))
            Show(s);
    }
    public void Pulse(){pulse=.15f;}
    public void Draw(Game g,bool hint){
        for(int i=0;i<3;i++)hearts[i].sprite=i<g.fox.health.Hearts?full:empty;
        points.text=g.score.ToString("00000");
        keys.text=g.gems+" / "+g.required;
        charge.rectTransform.localScale=new Vector3(g.fox.Charge,1,1);
        charge.color=g.fox.Charge>=1?new Color(.35f,1,.83f):new Color(.52f,.55f,.72f);
        pulse=Mathf.Max(0,pulse-Time.deltaTime);
        points.transform.localScale=Vector3.one*(1+pulse*.7f);
        notice.SetActive(hint);
    }
}

