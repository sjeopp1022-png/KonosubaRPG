using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

public class BattleManager : MonoBehaviour
{
    public Sprite battleBackground;
    public Sprite[] allySprites = new Sprite[4];
    public Sprite enemySprite;
    public Font customFont;
    public int[] allyMaxHP = {120,150,100,250};
    public int[] allyAttack = {30,20,35,25};
    public int enemyMaxHP = 1000, enemyAttack = 40;
    readonly string[] names = {"카즈마","아쿠아","메구밍","다크니스"};
    readonly string[] attacks = {"저격","크리에이트 워터","강타","베기"};
    readonly string[] skills = {"스틸","화조풍월","폭렬 마법","디코이"};
    readonly string[] descriptions = {"적 공격력 30% 감소 (2턴)","전체 HP 20% 회복 / 공격력 20% 증가 (2턴)","광역 피해 500% + 사용마다 100% 증가 / 2턴 행동 불가","받는 피해 50% 감소 / 도발 (2턴)"};
    readonly Color[] colors = {new Color(.45f,.85f,.4f),new Color(.35f,.75f,1),new Color(1,.35f,.35f),new Color(1,.8f,.3f)};
    int[] hp = new int[4], cd = new int[4];
    int enemyHP, current, round=1, weaken, boost, guard, rest, explosions;
    bool busy, ended, selecting, chosenSkill;
    Font font;
    RectTransform root;
    Text log, roundText, enemyText, skillText, attackText, detail;
    Text[] stats = new Text[4];
    Image[] bars = new Image[4], portraits = new Image[4], borders = new Image[4];
    Image enemyBar;
    Button attackButton, skillButton, enemyButton, cancelButton;
    Color black = new Color(.025f,.025f,.035f,.96f);

    void Start(){
        for(int i=0;i<4;i++) hp[i]=MaxHP(i);
        enemyHP=Mathf.Max(1,enemyMaxHP);
        font=customFont;
        if(font==null){try{font=Font.CreateDynamicFontFromOSFont(new string[]{"Malgun Gothic","맑은 고딕","Arial"},32);}catch(System.Exception){}}
        if(font==null) font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Build(); Refresh(); log.text="* 전투 시작! 카즈마의 행동을 선택하세요.";
    }
    int MaxHP(int i){return allyMaxHP!=null && i<allyMaxHP.Length ? Mathf.Max(1,allyMaxHP[i]):100;}
    int Power(int i){int a=allyAttack!=null && i<allyAttack.Length?Mathf.Max(1,allyAttack[i]):20;return Mathf.RoundToInt(a*(boost>0?1.2f:1f));}
    RectTransform Node(string name,Transform parent,float x,float y,float w,float h){
        var go=new GameObject(name,typeof(RectTransform)); var r=go.GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(0,1);r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);return r;
    }
    Image Panel(string name,Transform p,float x,float y,float w,float h,Color c){var r=Node(name,p,x,y,w,h);var im=r.gameObject.AddComponent<Image>();im.color=c;im.raycastTarget=false;return im;}
    Text Label(Transform p,float x,float y,float w,float h,string s,int size,Color c,TextAnchor align=TextAnchor.MiddleLeft){var r=Node("Text",p,x,y,w,h);var t=r.gameObject.AddComponent<Text>();t.font=font;t.fontSize=size;t.color=c;t.alignment=align;t.text=s;t.raycastTarget=false;return t;}
    Image Picture(Transform p,float x,float y,float w,float h,Sprite sprite){var im=Panel("Sprite",p,x,y,w,h,sprite==null?new Color(.2f,.2f,.2f):Color.white);im.sprite=sprite;im.preserveAspect=true;return im;}
    Button MakeButton(Transform p,float x,float y,float w,float h,string s,System.Action action,out Text t){var im=Panel("Button",p,x,y,w,h,Color.white);im.raycastTarget=true;Panel("Inside",im.transform,4,4,w-8,h-8,black);var b=im.gameObject.AddComponent<Button>();b.targetGraphic=im;b.onClick.AddListener(()=>action());t=Label(im.transform,8,0,w-16,h,s,34,Color.white,TextAnchor.MiddleCenter);return b;}
    void Build(){
        var go=new GameObject("BattleCanvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));root=go.GetComponent<RectTransform>();var canvas=go.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(2560,1440);scaler.matchWidthOrHeight=.5f;
        if(FindObjectOfType<EventSystem>()==null){var es=new GameObject("EventSystem",typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
        }
        var bg=Panel("Background",root,0,0,2560,1440,battleBackground==null?Color.black:Color.white);bg.sprite=battleBackground;bg.rectTransform.anchorMin=Vector2.zero;bg.rectTransform.anchorMax=Vector2.one;bg.rectTransform.offsetMin=bg.rectTransform.offsetMax=Vector2.zero;
        roundText=Label(root,0,15,2560,65,"",42,Color.white,TextAnchor.MiddleCenter);
        for(int i=0;i<4;i++){
            portraits[i]=Picture(root,110+(i%2)*450,100+(i/2)*390,400,365,allySprites!=null && i<allySprites.Length?allySprites[i]:null);
            float x=35+i*630; borders[i]=Panel("Party Border",root,x,1120,600,190,Color.white);var inside=Panel("Party",borders[i].transform,5,5,590,180,black);
            Picture(inside.transform,15,15,110,110,allySprites!=null && i<allySprites.Length?allySprites[i]:null);
            Label(inside.transform,145,10,420,60,names[i],40,colors[i]);stats[i]=Label(inside.transform,145,70,430,65,"",30,Color.white);
            Panel("HP Back",inside.transform,20,145,550,24,new Color(.4f,.12f,.12f));bars[i]=Panel("HP",inside.transform,20,145,550,24,Color.green);
        }
        var enemy=Picture(root,1510,110,850,680,enemySprite);enemy.raycastTarget=true;enemyButton=enemy.gameObject.AddComponent<Button>();enemyButton.targetGraphic=enemy;enemyButton.onClick.AddListener(TargetEnemy);
        Panel("Enemy HP Back",root,1570,810,730,24,new Color(.4f,.12f,.12f));enemyBar=Panel("Enemy HP",root,1570,810,730,24,Color.green);enemyText=Label(root,1510,840,850,65,"",34,Color.white,TextAnchor.MiddleCenter);
        var frame=Panel("Message Border",root,35,900,2490,205,Color.white);var box=Panel("Message",frame.transform,5,5,2480,195,black);log=Label(box.transform,25,5,2400,80,"",40,Color.white);detail=Label(box.transform,25,85,2400,85,"",30,Color.white);
        var commands=Panel("Command Border",root,35,1325,2490,95,Color.white);
        var commandArea=Panel("Command Area",commands.transform,5,5,2480,85,black);
        attackButton=MakeButton(commandArea.transform,20,10,790,65,"",()=>Choose(false),out attackText);skillButton=MakeButton(commandArea.transform,845,10,790,65,"",()=>Choose(true),out skillText);Text unused;cancelButton=MakeButton(commandArea.transform,1670,10,790,65,"취소",()=>{selecting=false;log.text="* 행동을 선택하세요.";Refresh();},out unused);
    }
    void Refresh(){
        roundText.text="ROUND "+round.ToString("00");
        for(int i=0;i<4;i++){stats[i].text=hp[i]+" / "+MaxHP(i)+" HP"+(hp[i]==0?"  DOWN":i==2&&rest>0?"  휴식 "+rest:"");bars[i].rectTransform.sizeDelta=new Vector2(550f*hp[i]/MaxHP(i),24);portraits[i].color=hp[i]==0||i==2&&rest>0?Color.gray:Color.white;borders[i].color=!busy&&!ended&&i==current?colors[i]:Color.white;}
        enemyBar.rectTransform.sizeDelta=new Vector2(730f*enemyHP/Mathf.Max(1,enemyMaxHP),24);enemyText.text="ENEMY  "+enemyHP+" / "+enemyMaxHP+(weaken>0?"  ATK DOWN":"");
        int c=Mathf.Clamp(current,0,3);attackText.text=attacks[c];skillText.text=skills[c]+(cd[c]>0?" ("+cd[c]+"턴)":"");detail.text=ended?"":descriptions[c]+"  |  쿨타임 3턴";attackButton.interactable=!busy&&!ended&&!selecting;skillButton.interactable=!busy&&!ended&&!selecting&&cd[c]==0;enemyButton.interactable=selecting&&!busy&&!ended;cancelButton.gameObject.SetActive(selecting);
    }
    void Choose(bool skill){if(busy||ended||selecting||(skill&&cd[current]>0))return;chosenSkill=skill;if(!skill||current==0||current==2){selecting=true;log.text="* 오른쪽 적을 클릭하세요.";Refresh();}else StartCoroutine(Act(skill));}
    void TargetEnemy(){if(selecting&&!busy&&!ended){selecting=false;StartCoroutine(Act(chosenSkill));}}
    IEnumerator Act(bool skill){busy=true;int i=current;int damage=0;string msg=names[i]+"의 "+(skill?skills[i]:attacks[i])+"!";
        if(!skill){if(i==3)msg+=" MISS!";else damage=Power(i);}else{cd[i]=3;switch(i){case 0:weaken=2;msg+=" 적 공격력 감소!";break;case 1:boost=2;for(int j=0;j<4;j++)if(hp[j]>0)hp[j]=Mathf.Min(MaxHP(j),hp[j]+Mathf.RoundToInt(MaxHP(j)*.2f));msg+=" 전체 회복 및 공격력 증가!";break;case 2:damage=Power(i)*(5+explosions++);rest=3;break;case 3:guard=2;msg+=" 방어 강화 및 도발!";break;}}
        enemyHP=Mathf.Max(0,enemyHP-damage);if(damage>0)msg+=" "+damage+" 피해!";log.text="* "+msg;Refresh();yield return new WaitForSeconds(.8f);if(CheckEnd())yield break;current++;yield return Advance();
    }
    IEnumerator Advance(){while(current<4&&(hp[current]==0||(current==2&&rest>0)))current++;if(current>=4){yield return EnemyTurn();yield break;}busy=false;log.text="* "+names[current]+"의 행동을 선택하세요.";Refresh();}
    IEnumerator EnemyTurn(){busy=true;log.text="* 적의 턴!";Refresh();yield return new WaitForSeconds(.6f);var alive=new System.Collections.Generic.List<int>();for(int i=0;i<4;i++)if(hp[i]>0)alive.Add(i);if(alive.Count==0){CheckEnd();yield break;}int target=guard>0&&hp[3]>0?3:alive[Random.Range(0,alive.Count)];int damage=Mathf.Max(1,Mathf.RoundToInt(enemyAttack*(weaken>0?.7f:1f)*(target==3&&guard>0?.5f:1f)));hp[target]=Mathf.Max(0,hp[target]-damage);log.text="* "+names[target]+"에게 "+damage+" 피해!";Refresh();yield return new WaitForSeconds(.8f);if(CheckEnd())yield break;for(int i=0;i<4;i++)cd[i]=Mathf.Max(0,cd[i]-1);weaken=Mathf.Max(0,weaken-1);boost=Mathf.Max(0,boost-1);guard=Mathf.Max(0,guard-1);rest=Mathf.Max(0,rest-1);round++;current=0;yield return Advance();}
    bool CheckEnd(){bool alive=false;foreach(int h in hp)if(h>0)alive=true;if(enemyHP>0&&alive)return false;ended=true;busy=false;selecting=false;log.text=enemyHP==0?"* VICTORY! 전투에서 승리했습니다!":"* DEFEAT! 전투에서 패배했습니다.";Refresh();return true;}
}
