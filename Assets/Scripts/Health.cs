using UnityEngine;

public sealed class Health : MonoBehaviour
{
    public SpriteRenderer art;
    public int Hearts {get;private set;}=3;
    float until;
    public bool Protected => Time.time<until;
    public bool Take()
    {
        if(!Game.I.Active||Protected)return false;
        until=Time.time+1;Hearts--;
        Game.I.Sfx(3);
        Game.I.HitFlash();
        if(Hearts==0) Game.I.Finish(false);
        return true;
    }
    void LateUpdate(){
        art.color=Protected && ((int)((until-Time.time)*16)%2==1)
          ? new Color(1,.55f,.5f,.33f):Color.white;
    }
}
