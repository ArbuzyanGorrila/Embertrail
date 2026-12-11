using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Linq;
using System.Collections.Generic;
using System.IO;

public static partial class Forge
{
    static readonly string[] paths={"Assets/Scenes/Title.unity","Assets/Scenes/Coast.unity","Assets/Scenes/Twilight.unity"};
    static Dictionary<string,Sprite> sprites;
    static Dictionary<string,GameObject> prefabs;
    static PhysicsMaterial2D smooth;
    static Game game;
    static Transform terrain,details,actors;
    static T Load<T>(string path) where T:Object =>AssetDatabase.LoadAssetAtPath<T>(path);
    static Color C(string hex){ColorUtility.TryParseHtmlString("#"+hex,out var c);return c;}
    static GameObject Make(string name,Transform parent=null,float x=0,float y=0){
        var g=new GameObject(name);
        g.transform.SetParent(parent,false);g.transform.localPosition=new Vector3(x,y);return g;
    }
    static SpriteRenderer Art(string key,Transform parent,float x,float y,int order=0,float scale=1,string tint="FFFFFF"){
        var r=Make(key,parent,x,y).AddComponent<SpriteRenderer>();
        r.sprite=sprites[key];r.sortingOrder=order;r.color=C(tint);
        r.transform.localScale=Vector3.one*scale;return r;
    }
    static void Tag(GameObject g,string layer){
        g.layer=LayerMask.NameToLayer(layer);g.tag=layer=="Hero"?"Player":layer;
    }
    static BoxCollider2D Box(GameObject g,float width,float height,float y,bool trigger=true){
        var b=g.AddComponent<BoxCollider2D>();b.size=new Vector2(width,height);b.offset=new Vector2(0,y);
        b.isTrigger=trigger;
        if(!trigger)b.sharedMaterial=smooth;
        return b;
    }
    static void Save(GameObject obj){
        prefabs[obj.name]=PrefabUtility.SaveAsPrefabAsset(obj,"Assets/Prefabs/"+obj.name+".prefab");
        Object.DestroyImmediate(obj);
    }
    static GameObject Put(string key,float x,float y,Transform parent=null){
        var g=(GameObject)PrefabUtility.InstantiatePrefab(prefabs[key],parent?parent:actors);
        g.transform.position=new Vector3(x,y);return g;
    }
    static Animator Animate(SpriteRenderer art,string name,params (string state,string source,int start,int count,int fps)[] clips){
        string path="Assets/Animations/"+name+".controller";
        var controller=Load<AnimatorController>(path);
        if(!controller){
            controller=AnimatorController.CreateAnimatorControllerAtPath(path);
            int row=0;
            foreach(var cl in clips){
                var clip=new AnimationClip{name=cl.state,frameRate=cl.fps};
                var keys=Enumerable.Range(0,cl.count+1).Select(i=>new ObjectReferenceKeyframe{
                    time=i/(float)cl.fps,value=sprites[cl.source+"-"+(cl.start+i%cl.count)]
                }).ToArray();
                AnimationUtility.SetObjectReferenceCurve(clip,EditorCurveBinding.PPtrCurve("",typeof(SpriteRenderer),"m_Sprite"),keys);
                var settings=AnimationUtility.GetAnimationClipSettings(clip);
                settings.loopTime=true;AnimationUtility.SetAnimationClipSettings(clip,settings);
                AssetDatabase.CreateAsset(clip,"Assets/Animations/"+name+"_"+cl.state+".anim");
                controller.layers[0].stateMachine.AddState(cl.state,new Vector3(300,60+65*row++)).motion=clip;
            }
        }
        var a=art.gameObject.AddComponent<Animator>();
        a.runtimeAnimatorController=controller;return a;
    }
    static void Prefabs(){
        var trail=Make("Echo");
        var echo=trail.AddComponent<FadeFx>();echo.duration=.18f;
        echo.ghost=trail.AddComponent<SpriteRenderer>();echo.ghost.sortingOrder=14;Save(trail);
        foreach(var name in new[]{"item-feedback","enemy-death"}){
            var g=Make(name);
            var fx=g.AddComponent<FadeFx>();int n=name=="item-feedback"?4:6;fx.duration=n/14f;
            Animate(Art(name+"-1",g.transform,0,0,24),name,("Burst",name,1,n,14));Save(g);
        }
        var f=Make("Fox");Tag(f,"Hero");
        var rb=f.AddComponent<Rigidbody2D>();
        rb.gravityScale=3.6f;rb.freezeRotation=true;rb.interpolation=RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
        var box=Box(f,.84f,1.26f,.63f,false);box.edgeRadius=.015f;
        var fox=f.AddComponent<Fox>();fox.body=rb;fox.health=f.GetComponent<Health>();
        fox.art=fox.health.art=Art("player-idle-1",f.transform,0,1,17);
        fox.anim=Animate(fox.art,"Fox",("Idle","player-idle",1,4,6),("Run","player-run",1,6,13),
            ("Jump","player-jump",1,1,5),("Fall","player-jump",2,1,5),("Hurt","player-hurt",1,2,10),("Dash","player-crouch",1,2,12));
        fox.trail=prefabs["Echo"];Save(f);
        foreach(bool bird in new[]{false,true}){
            var key=bird?"eagle-attack":"opossum";
            var g=Make(bird?"Eagle":"Opossum");Tag(g,"Enemy");
            var p=g.AddComponent<Patrol>();p.flying=bird;p.speed=bird?3.1f:1.85f;
            p.body=g.AddComponent<Rigidbody2D>();p.body.bodyType=RigidbodyType2D.Kinematic;
            p.body.interpolation=RigidbodyInterpolation2D.Interpolate;
            Box(g,1.28f,1.05f,bird?0:.56f);
            p.art=Art(key+"-1",g.transform,0,bird?0:.81f,9);
            Animate(p.art,key,("Patrol",key,1,bird?4:6,10));
            p.puff=prefabs["enemy-death"];Save(g);
        }
        foreach(var k in new[]{"cherry","gem"}){
            bool gem=k=="gem";var g=Make(k);Tag(g,"Pickup");
            Box(g,gem?1.12f:.8f,gem?1.4f:.85f,0);
            var touch=g.AddComponent<Contact>();touch.kind=gem?Contact.Kind.Crystal:Contact.Kind.Cherry;
            touch.spark=prefabs["item-feedback"];
            Animate(Art(k+"-1",g.transform,0,0,10,gem?1.48f:1),k,("Shine",k,1,gem?5:7,8));Save(g);
        }
        var trap=Make("Thorns");Tag(trap,"Trap");Box(trap,.8f,.44f,.22f);
        trap.AddComponent<Contact>();Art("spikes",trap.transform,0,.31f,7,1.08f);Save(trap);
        var door=Make("Lodge");Tag(door,"Gate");Box(door,1.14f,1.9f,.95f);
        Art("house",door.transform,.6f,3.375f,-3);
        var gate=door.AddComponent<Contact>();gate.kind=Contact.Kind.Door;
        gate.door=Art("door",door.transform,0,1.03f,-1);gate.opened=sprites["door-opened"];Save(door);
    }
    public static void Prepare(){
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        sprites=Directory.GetFiles("Assets/Art","*.png").SelectMany(p=>AssetDatabase.LoadAllAssetsAtPath(p.Replace('\\','/')).OfType<Sprite>()).ToDictionary(s=>s.name);
        smooth=Load<PhysicsMaterial2D>("Assets/NoFriction.physicsMaterial2D");
        if(!smooth){
            smooth=new PhysicsMaterial2D("NoFriction"){friction=0,bounciness=0};
            AssetDatabase.CreateAsset(smooth,"Assets/NoFriction.physicsMaterial2D");
        }
        prefabs=new Dictionary<string,GameObject>();
        Prefabs();AssetDatabase.SaveAssets();
    }
    static AudioClip Sound(string file)=>Load<AudioClip>("Assets/Sounds/"+file);
    static void Audio(int level){
        var s=game.sound=game.gameObject.AddComponent<Soundtrack>();
        s.music=s.gameObject.AddComponent<AudioSource>();s.music.loop=true;s.music.volume=.34f;
        s.music.clip=Sound(new[]{"Menu.ogg","Day.ogg","Dusk.ogg"}[level]);s.music.playOnAwake=false;
        s.effects=s.gameObject.AddComponent<AudioSource>();s.effects.playOnAwake=false;
        s.samples="movement_jump3 coin_single1 coin_double1 sounds_damage1 sounds_powerup10 damage_hit3 menu_select2 sounds_negative2".Split(' ').Select(k=>Sound("sfx_"+k+".wav")).ToArray();
        s.victory=Sound("Victory.ogg");
    }
    public static string Scene(int level){
        if(sprites==null)Prepare();
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        game=Make("Embertrail").AddComponent<Game>();game.stage=level;
        Audio(level);
        var cam=Make("Main Camera",null,12,3);
        cam.transform.position+=Vector3.back*10;cam.tag="MainCamera";cam.AddComponent<AudioListener>();
        var lens=cam.AddComponent<Camera>();lens.allowMSAA=false;lens.orthographic=true;lens.orthographicSize=6.75f;
        lens.clearFlags=CameraClearFlags.SolidColor;lens.backgroundColor=C("15102A");
        game.view=cam.AddComponent<Follow>();game.view.lens=lens;
        var light=Make("Sun").AddComponent<Light>();light.type=LightType.Directional;light.transform.rotation=Quaternion.Euler(50,-30,0);
        terrain=Make("Terrain").transform;details=Make("Scenery").transform;actors=Make("Actors").transform;
        Landscape(level);
        UI(level);
        if(!EditorSceneManager.SaveScene(scene,paths[level]))throw new IOException(paths[level]);
        EditorBuildSettings.scenes=paths.Where(File.Exists).Select(p=>new EditorBuildSettingsScene(p,true)).ToArray();
        AssetDatabase.SaveAssets();return scene.path+" | "+game.required+" crystals";
    }
    [MenuItem("Embertrail/Recreate scenes")]
    public static void All(){Prepare();Scene(1);Scene(2);Scene(0);}
}


