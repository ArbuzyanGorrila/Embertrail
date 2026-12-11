using UnityEngine;

public sealed class Follow : MonoBehaviour
{
    public Fox target;
    public Transform sky,hills;
    public float end;
    public Camera lens;
    Vector2 motion;
    Vector2 center;
    float shake;
    public void Shake(){shake=.16f;}
    void Awake(){center=transform.position;}
    void LateUpdate(){
        float ratio=(float)Screen.width/Screen.height;
        float wide=ratio/(16f/9);
        lens.rect=wide>1?new Rect(.5f-.5f/wide,0,1/wide,1):new Rect(0,.5f-.5f*wide,1,wide);
        if(!target)return;
        Vector3 p=target.transform.position;
        var goal=new Vector2(Mathf.Clamp(p.x+target.body.velocity.x*.16f,12,end-12),Mathf.Clamp(p.y+2.15f,2.75f,5.6f));
        center=Vector2.SmoothDamp(center,goal,ref motion,.18f);
        shake=Mathf.Max(0,shake-Time.deltaTime);
        Vector2 pos=center+new Vector2(Mathf.Sin(Time.time*94),Mathf.Cos(Time.time*72))*shake;
        transform.position=new Vector3(pos.x,pos.y,-10);
        sky.position=new Vector3(pos.x,pos.y,0);
        hills.position=new Vector3((pos.x-12)*.68f,(pos.y-3)*.45f,0);
    }
}
