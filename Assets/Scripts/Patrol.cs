using UnityEngine;

public sealed class Patrol : MonoBehaviour
{
    public Transform left,right;
    public SpriteRenderer art;
    public Rigidbody2D body;
    public float speed;
    public bool flying;
    public GameObject puff;
    int direction=-1;
    void FixedUpdate(){
        Vector2 p=body.position;
        float step=speed*Time.fixedDeltaTime;
        if(p.x<=left.position.x)direction=1;
        if(p.x>=right.position.x)direction=-1;
        if(!flying && !Physics2D.Raycast(p+new Vector2(direction*.78f,.3f),Vector2.down,.65f,1<<8))
            direction=-direction;
        p.x=Mathf.Clamp(p.x+direction*step,left.position.x,right.position.x);
        if(flying)p.y=left.position.y+Mathf.Sin(Time.time*3f)*.55f;
        body.MovePosition(p);art.flipX=direction>0;
    }
    void OnTriggerEnter2D(Collider2D c)=>Touch(c);
    void OnTriggerStay2D(Collider2D c)=>Touch(c);
    void Touch(Collider2D c){
        if(!c.TryGetComponent<Fox>(out var fox)||!Game.I.Active||!enabled)return;
        if(fox.dashing){
            enabled=false;
            Instantiate(puff,art.transform.position,Quaternion.identity);
            Game.I.Score(50,5);Destroy(gameObject);
        }else fox.Hit(body.position.x);
    }
}
