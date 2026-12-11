using UnityEngine;
using UnityEditor;
using System.Linq;

public static partial class Forge
{
    static string groundTint;
    static void Land(int x,int end,int y,bool bridge=false){
        var g=Make((bridge?"Bridge ":"Bluff ")+x,terrain,x,y);Tag(g,"Ground");
        int width=end-x,depth=bridge?1:y+7;
        var b=Box(g,width,depth,-depth*.5f,false);b.offset+=Vector2.right*width*.5f;
        if(bridge){
            for(int i=0;i<width;i+=2)Art("platform-long",g.transform,i+1,-.5f,1);
            return;
        }
        for(int i=0;i<width;i++){
            bool l=i==0,r=i==width-1;
            for(int j=0;j<depth;j++){
                int id=j==0?(l?27:r?31:29):l?77:r?81:Random.value<.16f?(Random.value<.5f?181:183):79;
                Art("Tile"+id,g.transform,i+.5f,-j-.5f,0,1,groundTint);
            }
            if(!l&&!r&&Random.value<.27f)Art(Random.value<.5f?"Tile177":"Tile179",g.transform,i+.5f,.5f,-2,1,groundTint);
        }
    }
    static void Prop(string name,float x,float y,float size=1,bool reverse=false){
        var sprite=sprites[name];
        var a=Art(name,details,x,y+sprite.bounds.size.y*size*.5f,-6,size,groundTint);
        a.flipX=reverse;
    }
    static void PatrolAt(float lo,float hi,float y,bool fly=false){
        var a=Put(fly?"Eagle":"Opossum",(lo+hi)/2,y).GetComponent<Patrol>();
        a.left=Make("West "+lo,actors,lo,y).transform;
        a.right=Make("East "+hi,actors,hi,y).transform;
        PrefabUtility.RecordPrefabInstancePropertyModifications(a);
    }
    static void Spikes(int x,int y,int n){
        for(int i=0;i<n;i++)Put("Thorns",x+i+.5f,y);
    }
    static void Fruit(float x,float y,int n=1,float step=1.25f){
        for(int i=0;i<n;i++)Put("cherry",x+i*step,y);
    }
    static void Crystal(float x,float y){Put("gem",x,y+1.05f);game.required++;}
    static void Arch(float x,float y){
        Fruit(x-1.4f,y+2.1f);Fruit(x,y+2.7f);Fruit(x+1.4f,y+2.1f);
    }
    // Platforms can be reached from below or by carrying a jump over the preceding trap.
    static void HighPath(float x,float y,int width,bool key=false){
        var g=Make("High trail "+x,terrain,x,y);Tag(g,"Ground");
        var floor=Box(g,width,.18f,-.09f,false);
        floor.offset+=Vector2.right*width*.5f;
        floor.usedByEffector=true;
        var oneWay=g.AddComponent<PlatformEffector2D>();
        oneWay.useOneWay=true;oneWay.surfaceArc=145;
        for(int i=0;i<width;i+=2)Art("platform-long",g.transform,i+1,-.5f,1,1,groundTint);
        if(key){Crystal(x+width*.5f,y);Fruit(x+1,y+1,2);Fruit(x+width-2,y+1,2);}
        else Fruit(x+.65f,y+1,width,1);
    }
    static void Coast(){
        game.controlHint="A / D   движение     SPACE   прыжок     SHIFT   рывок     ESC   пауза";
        Land(0,16,0);Land(18,30,1);Land(32,40,2);
        Land(42,58,0);Land(60,66,1,true);Land(68,76,3);
        Land(78,92,1);Land(94,109,0);
        Prop("tree",1.8f,0);Prop("bush",.9f,0);Prop("sign",7,0);
        Prop("shrooms",11,0);Prop("rock",14.8f,0);
        Fruit(5,1,3);Crystal(12,0);Arch(17,0);
        Prop("bush",19,1);Prop("tree",27,1,.88f,true);
        PatrolAt(23,27.7f,1);HighPath(23,3.65f,4);Crystal(35,2);
        Prop("sign",39,2);Prop("rock",33,2);
        Prop("bush",44,0);Prop("tree",54,0);
        Spikes(47,0,2);Arch(48,0);PatrolAt(54,56.9f,0);HighPath(52,2.65f,4);
        Fruit(58.9f,2.8f);Crystal(63,1);
        Prop("shrooms",70,3);Prop("bush",74,3);
        Fruit(70,4,4);
        Prop("tree",81,1);Prop("rock",90,1);
        PatrolAt(82.5f,85,1);HighPath(81,3.65f,4);Spikes(87,1,2);Arch(88,1);
        Crystal(97,0);Fruit(99,1,3);Prop("sign",102,0);Prop("bush",107.8f,0);
        Exit(105,0,109);
    }
    static void Dusk(){
        game.controlHint="Собери пять кристаллов.   ЛКМ или SHIFT   рывок в воздухе";
        Land(0,11,0);Land(14,22,2);Land(25,31,4,true);
        Land(34,47,2);Land(50,56,0);Land(59,65,2,true);
        Land(68,80,3);Land(83,89,1,true);Land(92,108,0);
        Land(111,117,2,true);Land(120,127,4);Land(130,144,2);
        Prop("tree",1,0);Prop("shrooms",5,0);Prop("sign",9.5f,0);
        Fruit(5,1,3);Prop("rock",20,2);Crystal(18,2);
        PatrolAt(27,31,6.7f,true);Fruit(26,5,4);
        Prop("tree",37,2,.8f);Prop("bush",46,2);
        PatrolAt(36,39.8f,2);HighPath(35,4.65f,4);Spikes(41,2,3);Arch(42.5f,2);
        Crystal(53,0);Prop("shrooms",51,0);
        PatrolAt(58,64,3,true);Fruit(60,3,4);
        Prop("tree",77,3,.84f,true);Prop("rock",69,3);
        Spikes(72,3,2);Arch(73,3);Crystal(77,3);
        PatrolAt(84,88,3.6f,true);Fruit(84,2,4);
        Prop("bush",93,0);Prop("tree",102,0);Prop("shrooms",106,0);
        Spikes(96,0,2);Arch(97,0);PatrolAt(102,106,0);HighPath(99,2.55f,8,true);
        Fruit(112,3,4);PatrolAt(122,127,6.65f,true);
        Crystal(123,4);Prop("sign",126,4);
        PatrolAt(134,137,2);Prop("tree",132,2,.85f);
        Fruit(135,3,3);Prop("bush",143,2);Exit(140,2,144);
    }
    static void Exit(int x,int y,int end){
        game.gate=Put("Lodge",x,y).GetComponent<Contact>();
        game.fox=Put("Fox",3,.06f).GetComponent<Fox>();game.view.target=game.fox;
        game.view.end=end;
        foreach(int edge in new[]{-1,end+1}){
            var wall=Make("Boundary",terrain,edge);Tag(wall,"Ground");Box(wall,2,35,4,false);
        }
    }
    static void Cover(){
        Land(0,12,0);Land(12,25,1);
        Prop("tree",22,1,1.55f,true);Prop("bush",22,1,1.45f);Prop("bush",12.7f,1);
        Prop("shrooms",14,1,1.6f);Prop("rock",23,1,1.4f);Prop("tree",1,0,1.4f);
        var a=Art("player-idle-1",actors,17.25f,3.52f,12,2.55f);a.flipX=true;
        a.gameObject.AddComponent<Animator>().runtimeAnimatorController=Load<RuntimeAnimatorController>("Assets/Animations/Fox.controller");
        var gem=Art("gem-1",actors,14.7f,5.6f,14,1.9f);
        gem.gameObject.AddComponent<Animator>().runtimeAnimatorController=Load<RuntimeAnimatorController>("Assets/Animations/gem.controller");
    }
    static void Landscape(int stage){
        Random.InitState(231+stage);bool night=stage==2;
        groundTint=night?"CFADFF":"FFFFFF";
        game.view.sky=Art("back",null,12,3,-40,1.015f,night?"FF6BAE":"FFFFFF").transform;
        var hills=game.view.hills=Make("Parallax islands").transform;
        for(int j=0;j<10;j++){
            float size=Random.Range(.72f,1.08f);
            Art("middle",hills,-1+j*8,Random.Range(3.6f,6.3f)-11.5f*size,-35,size,night?"AC8BBF":"BFF9FF");
        }
        for(int j=0;j<8;j++){
            float size=Random.Range(.8f,1.35f);
            Art("middle",hills,j*10+3,Random.Range(1.3f,4.1f)-11.5f*size,-30,size,night?"9277D5":"91B5CF");
        }
        if(stage==0)Cover();else if(stage==1)Coast();else Dusk();
    }
}

