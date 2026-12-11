#if UNITY_EDITOR
using UnityEngine;

// Editor-only traversal test. Uses normal movement, gravity and triggers.
[DefaultExecutionOrder(-100)]
public sealed class Replay : MonoBehaviour
{
    public static bool Active;
    static readonly float[][] takeoffs={
        new float[0],
        new float[]{14.6f,28.8f,38.1f,45.15f,56.8f,65.1f,74.2f,85.15f,90.5f},
        new float[]{10.25f,21.25f,29.7f,38.75f,46.28f,55.25f,64.2f,70.2f,78.8f,87.9f,94.95f,106.9f,116.25f,125.8f}
    };
    int stage,step,hp,keys;
    public static void Begin(){
        if(Active || !Game.I || Game.I.stage!=0)return;
        var go=new GameObject("Traversal test");
        DontDestroyOnLoad(go);go.AddComponent<Replay>();
        Active=true;
        Game.I.ui.play.onClick.Invoke();
    }
    void Update(){
        if(!Game.I)return;
        if(Game.I.State==Game.ScreenState.Lost || Game.I.State==Game.ScreenState.Win){
            Debug.Log("Replay result "+Game.I.State+" score "+Game.I.score);
            Active=false;Destroy(gameObject);
        }
    }
    void FixedUpdate(){
        var g=Game.I;
        if(!g || !g.Active)return;
        var fox=g.fox;var p=fox.body.position;
        if(stage!=g.stage){
            stage=g.stage;step=0;keys=0;hp=3;
            Debug.Log("Replay stage "+stage+" score "+g.score);
        }
        if(keys!=g.gems || hp!=fox.health.Hearts){
            keys=g.gems; hp=fox.health.Hearts;
            Debug.Log("Replay "+stage+" x="+p.x+" keys="+keys+" hearts="+hp+" score="+g.score);
        }
        var marks=takeoffs[stage];
        bool jump=step<marks.Length && p.x>=marks[step] && fox.grounded && !fox.dashing;
        if(jump)step++;
        bool dash=false;
        if(fox.grounded && !jump && fox.Charge>=1 && (step>=marks.Length || marks[step]-p.x>2.4f)){
            var enemy=Physics2D.OverlapBox(p+new Vector2(1.1f,.65f),new Vector2(1.7f,1.05f),0,1<<10);
            dash=enemy;
        }
        fox.Drive(1,jump,dash);
    }
}
#endif


