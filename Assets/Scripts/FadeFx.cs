using UnityEngine;

public sealed class FadeFx : MonoBehaviour
{
    public float duration=.4f;
    public SpriteRenderer ghost;
    float age;
    void Update(){
        age+=Time.deltaTime;
        if(ghost)ghost.color=new Color(.45f,1,1,.65f*(1-age/duration));
        if(age>=duration)Destroy(gameObject);
    }
}
