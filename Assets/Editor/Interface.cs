using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;

public static partial class Forge
{
    static Overlay ui;
    static RectTransform root;
    static Font tiny,pixel;
    const string Navy="181634",Ink="100F26",Pale="FFF5D4",Gold="FFD458",Mint="63F0CF";
    static RectTransform Rect(string name,Transform parent,float x,float y,float w,float h){
        var g=new GameObject(name,typeof(RectTransform));g.layer=5;
        var r=(RectTransform)g.transform;r.SetParent(parent,false);
        r.sizeDelta=new Vector2(w,h);r.anchoredPosition=new Vector2(x,y);return r;
    }
    static Image Fill(Transform p,float x,float y,float w,float h,string color,string icon=null){
        var im=Rect(icon??"Fill",p,x,y,w,h).gameObject.AddComponent<Image>();
        im.color=C(color);im.raycastTarget=false;
        if(icon!=null){im.sprite=sprites[icon];im.preserveAspect=true;}
        return im;
    }
    static Text Label(Transform p,string text,float x,float y,int size,string color=Pale,bool big=false,float width=800){
        var t=Rect(text,p,x,y,width,size*1.65f).gameObject.AddComponent<Text>();
        t.font=big?pixel:tiny;t.fontSize=size;t.alignment=TextAnchor.MiddleCenter;
        t.text=text;t.color=C(color);t.raycastTarget=false;
        t.horizontalOverflow=HorizontalWrapMode.Overflow;t.verticalOverflow=VerticalWrapMode.Overflow;
        return t;
    }
    static RectTransform Plate(Transform p,string name,float x,float y,float w,float h,string color=Navy){
        var r=Rect(name,p,x,y,w,h);
        Fill(r,0,-4,w-14,h+8,Ink);Fill(r,0,-4,w+8,h-12,Ink);
        Fill(r,0,0,w-14,h,color);Fill(r,0,0,w,h-14,color);
        Fill(r,0,h/2-3,w-16,6,"534D79");return r;
    }
    static Button Action(Transform p,string title,float y,bool primary=false){
        var r=Plate(p,title,0,y,340,64,"382A54");
        var b=r.gameObject.AddComponent<Button>();
        var im=Fill(r,0,1,332,54,"FFFFFF");im.raycastTarget=true;b.targetGraphic=im;
        var cs=b.colors;
        cs.normalColor=C(primary?Gold:"39365C");
        cs.selectedColor=C(primary?"FFED91":"694F91");cs.highlightedColor=cs.selectedColor;
        cs.pressedColor=C(primary?"EB963C":"2F2448");cs.fadeDuration=.075f;b.colors=cs;
        Label(r,title,0,3,38,primary?Navy:Pale,false,325);
        if(primary){Fill(r,-136,1,20,20,"FFFFFF","gem-1");Fill(r,136,1,20,20,"FFFFFF","gem-1");}
        return b;
    }
    static void Word(Transform p,string s,int y,int size,string color){
        foreach(var v in new[]{new Vector2(0,-11),new Vector2(5,-5),new Vector2(-5,-5),new Vector2(0,5),new Vector2(-5,2),new Vector2(5,2)})
            Label(p,s,v.x,y+v.y,size,Ink,true);
        Label(p,s,0,y-6,size,"AC483A",true);
        Label(p,s,0,y,size,color,true);
    }
    static void Title(){
        var main=Rect("Main menu",root,-285,0,590,630);ui.title=main.gameObject;
        Word(main,"ЛИСЬЯ",199,80,Pale);Word(main,"ТРОПА",103,86,Gold);
        ui.play=Action(main,"Играть",-24,true);
        ui.settings=Action(main,"Настройки",-110);
        ui.quit=Action(main,"Выход",-196);
        var box=Plate(root,"Settings",-285,0,515,420);ui.options=box.gameObject;
        Label(box,"НАСТРОЙКИ",0,140,38,Gold,true);
        Label(box,"Громкость",-76,56,36);
        ui.value=Label(box,"65%",147,56,36,Mint);
        var slider=Rect("Volume",box,0,-10,370,56);
        var bg=Fill(slider,0,0,370,22,Ink);bg.raycastTarget=true;
        var fill=Fill(slider,0,0,370,14,Mint);
        fill.rectTransform.anchorMin=new Vector2(0,.5f);fill.rectTransform.anchorMax=new Vector2(1,.5f);
        fill.rectTransform.sizeDelta=new Vector2(0,14);
        var knob=Fill(slider,0,0,22,42,Gold);knob.raycastTarget=true;
        var v=ui.volume=slider.gameObject.AddComponent<Slider>();
        v.fillRect=fill.rectTransform;v.handleRect=knob.rectTransform;v.targetGraphic=knob;
        ui.back=Action(box,"Назад",-123,true);
    }
    static void HUD(int level){
        var h=Rect("HUD",root,0,0,1280,720);ui.hud=h.gameObject;
        ui.red=Fill(h,0,0,1280,720,"FF000000");
        var health=Plate(h,"Health",-503,291,212,84);
        ui.full=sprites["Heart0"];ui.empty=sprites["Heart2"];ui.hearts=new Image[3];
        for(int i=0;i<3;i++)ui.hearts[i]=Fill(health,(i-1)*57,7,44,39,"FFFFFF","Heart0");
        Fill(health,0,-24,160,7,Ink);
        ui.charge=Fill(health,0,-24,160,7,Mint);ui.charge.sprite=AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        ui.charge.type=Image.Type.Filled;ui.charge.fillMethod=Image.FillMethod.Horizontal;
        var score=Plate(h,"Score",495,295,228,70);
        Fill(score,-74,0,42,42,"FFFFFF","cherry-1");
        ui.points=Label(score,"00000",26,0,26,Pale,true,146);
        var k=Plate(h,"Crystals",269,295,178,70);
        Fill(k,-51,0,42,40,"FFFFFF","gem-1");ui.keys=Label(k,"0 / 4",23,1,35,Mint,false,116);
        var area=Plate(h,"Location",-143,295,350,66);
        ui.stageName=Label(area,level==1?"01   Солнечный берег":"02   Лиловые скалы",0,1,30,Pale,false,345);
        var note=Plate(h,"Hint",0,-286,1030,60);ui.notice=note.gameObject;
        ui.note=Label(note,"Подсказка",0,1,29,Pale,false,1010);
        ui.shade=Fill(root,0,0,1280,720,"0D0927B5").gameObject;
        var box=Plate(root,"Pause and results",0,0,566,468);ui.modal=box.gameObject;
        ui.heading=Label(box,"ПАУЗА",0,152,43,Gold,true);
        ui.total=Label(box,"СЧЁТ",0,51,40,Mint);
        ui.resume=Action(box,"Продолжить",52,true);
        ui.restart=Action(box,"Рестарт",-40);
        ui.menu=Action(box,"В меню",-132);
    }
    static void UI(int stage){
        tiny=Load<Font>("Assets/Fonts/Tiny5.ttf");pixel=Load<Font>("Assets/Fonts/PressStart2P.ttf");
        var events=Make("EventSystem");events.AddComponent<EventSystem>();events.AddComponent<StandaloneInputModule>();
        root=Rect("Canvas",null,0,0,1280,720);
        var canvas=root.gameObject.AddComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.pixelPerfect=true;
        var scale=root.gameObject.AddComponent<CanvasScaler>();scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution=new Vector2(1280,720);scale.matchWidthOrHeight=.5f;
        root.gameObject.AddComponent<GraphicRaycaster>();game.ui=ui=root.gameObject.AddComponent<Overlay>();
        if(stage==0)Title();else HUD(stage);
        ui.curtain=Fill(root,0,0,1280,720,"100F2600");
        if(stage==0)ui.options.SetActive(false);
        else {ui.shade.SetActive(false);ui.modal.SetActive(false);}
    }
}
