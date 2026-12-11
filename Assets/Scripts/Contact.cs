using UnityEngine;

public sealed class Contact : MonoBehaviour
{
    public enum Kind { Thorns, Cherry, Crystal, Door }
    public Kind kind;
    public GameObject spark;
    public SpriteRenderer door;
    public Sprite opened;
    bool taken;
    void OnTriggerEnter2D(Collider2D c)=>Touch(c);
    void OnTriggerStay2D(Collider2D c)=>Touch(c);
    void Touch(Collider2D c)
    {
        if(!Game.I.Active||taken||!c.TryGetComponent<Fox>(out var fox))return;
        switch(kind){
            case Kind.Thorns: fox.Hit(transform.position.x);break;
            case Kind.Door: Game.I.Exit();break;
            default:
                taken=true;
                Instantiate(spark,transform.position,Quaternion.identity);
                Game.I.Collect(kind==Kind.Crystal);
                Destroy(gameObject);
                break;
        }
    }
}
