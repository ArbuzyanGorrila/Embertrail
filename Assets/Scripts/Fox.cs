using UnityEngine;

[RequireComponent(typeof(Rigidbody2D),typeof(Health))]
public sealed class Fox : MonoBehaviour
{
    public Animator anim;
    public SpriteRenderer art;
    public GameObject trail;
    public Health health;
    public Rigidbody2D body;
    public bool grounded {get;private set;}
    public bool dashing => dashLeft>0;
    public float Charge => 1-Mathf.Clamp01(cooldown/1.25f);
    float axis, jumpBuffer, grace, dashLeft, cooldown, trailClock, stun;
    int face=1;
    bool requestDash;
    string pose;
    Vector2 safe;
    const int Ground=1<<8;
    void Start(){safe=body.position;}
    public void Drive(float move,bool jump,bool dash)
    {
        axis=move;
        if(jump) jumpBuffer=.12f;
        requestDash|=dash;
    }
    void Update()
    {
        if(!Game.I.Active)return;
#if UNITY_EDITOR
        if(Replay.Active)return;
#endif
        float move=(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)
            -(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0);
        Drive(move,Input.GetKeyDown(KeyCode.Space),Input.GetKeyDown(KeyCode.LeftShift)
            ||Input.GetKeyDown(KeyCode.RightShift)||Input.GetMouseButtonDown(0));
    }
    void FixedUpdate()
    {
        if(!Game.I.Active)return;
        float dt=Time.fixedDeltaTime;
        var p=body.position;
        if(p.y < -5) { Fall();return; }
        var v=body.velocity;
        grounded=v.y<=.1f && Physics2D.OverlapBox(p+Vector2.down*.025f,new Vector2(.72f,.09f),0,Ground);
        if(grounded){
            grace=.075f;
            if(!dashing && !health.Protected && Physics2D.OverlapPoint(p+new Vector2(-.75f,-.12f),Ground)
               && Physics2D.OverlapPoint(p+new Vector2(.75f,-.12f),Ground)
               && !Physics2D.OverlapBox(p+Vector2.up*.5f,new Vector2(2.2f,1),0,1<<11)) safe=p;
        } else grace-=dt;
        cooldown-=dt; dashLeft-=dt; stun-=dt;
        if(!dashing && stun<=0 && axis!=0) face=axis<0?-1:1;
        if(requestDash && cooldown<=0 && stun<=0){
            cooldown=1.25f;dashLeft=.155f;trailClock=0;Game.I.Sfx(4);
        }
        requestDash=false;
        body.gravityScale=dashing?0:3.6f;
        if(dashing){
            v=new Vector2(19*face,0);
            trailClock-=dt;
            if(trailClock<=0){
                trailClock=.032f;
                var ghost=Instantiate(trail,art.transform.position,Quaternion.identity).GetComponent<SpriteRenderer>();
                ghost.sprite=art.sprite;ghost.flipX=face<0;
            }
        }else if(stun<=0){
            v.x=Mathf.MoveTowards(Mathf.Clamp(v.x,-7.6f,7.6f),axis*7.6f,(grounded?63:44)*dt);
            if(jumpBuffer>0 && grace>0){
                v.y=14.8f;grace=0;jumpBuffer=0;grounded=false;Game.I.Sfx(0);
            }
        }
        jumpBuffer-=dt;
        v.y=Mathf.Max(v.y,-22);
        body.velocity=v;
        art.flipX=face<0;
        string next=stun>0?"Hurt":dashing?"Dash":!grounded?(v.y>0?"Jump":"Fall"):Mathf.Abs(v.x)>.2f?"Run":"Idle";
        if(next!=pose){anim.Play(next,0,0);pose=next;}
    }
    public void Hit(float from)
    {
        if(dashing || !health.Take())return;
        stun=.21f;body.velocity=new Vector2(body.position.x<from?-5:5,7);
        anim.Play("Hurt",0,0);pose="Hurt";
    }
    void Fall()
    {
        health.Take();
        dashLeft=0;stun=.18f;
        body.velocity=Vector2.zero;body.position=safe+Vector2.up*.12f;
    }
}
