using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MainMenuController : MonoBehaviour
{
    private Font font;
    private Canvas canvas;
    private GameObject modal;
    private const int RewardDays = 7;

    private void Start()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        EnsureEventSystem();
        BuildMenu();
    }

    private void EnsureEventSystem()
    {
        if (FindObjectOfType<EventSystem>() == null)
        {
            var events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            DontDestroyOnLoad(events);
        }
    }

    private void BuildMenu()
    {
        font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        var canvasObject = new GameObject("LAST-SURVIVAL Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var background = Panel("Battlefield Background", canvas.transform, new Color(0.10f, 0.13f, 0.15f, 1f),
            Vector2.zero, Vector2.one);
        // Procedural skyline provides a usable fallback until final licensed/original art is added.
        AddSkyline(background.transform);

        Panel("Cinematic Shade", canvas.transform, new Color(0f, 0f, 0f, 0.36f), Vector2.zero, Vector2.one);

        Label("LAST-SURVIVAL", canvas.transform, 68, FontStyle.Bold, Color.white,
            new Vector2(.035f,.82f), new Vector2(.48f,.94f), TextAnchor.MiddleLeft);
        Label("SURVIVE  •  BUILD  •  FIGHT", canvas.transform, 22, FontStyle.Bold, new Color(.83f,.86f,.86f),
            new Vector2(.04f,.77f), new Vector2(.46f,.83f), TextAnchor.MiddleLeft);
        Label("BETA 0.1  |  SINGLE PLAYER", canvas.transform, 17, FontStyle.Bold, new Color(1f,.68f,.29f),
            new Vector2(.04f,.045f), new Vector2(.38f,.09f), TextAnchor.MiddleLeft);

        var nav = Panel("Main Navigation", canvas.transform, new Color(.02f,.03f,.035f,.83f),
            new Vector2(.035f,.19f), new Vector2(.245f,.72f));
        string[] labels = { "ИГРАТЬ", "ПЕРСОНАЖ", "ИНВЕНТАРЬ", "МАГАЗИН", "НАСТРОЙКИ" };
        string[] actions = { "PLAY", "CHARACTER", "INVENTORY", "SHOP", "SETTINGS" };
        for (int i=0;i<labels.Length;i++)
            MakeButton(labels[i], nav.transform, new Vector2(.06f,.80f-i*.18f), new Vector2(.94f,.96f-i*.18f), actions[i]);

        var rewards = Panel("Daily Rewards", canvas.transform, new Color(.02f,.03f,.035f,.88f),
            new Vector2(.765f,.19f), new Vector2(.965f,.73f));
        Label("ЕЖЕДНЕВНЫЕ НАГРАДЫ", rewards.transform, 23, FontStyle.Bold, Color.white,
            new Vector2(.04f,.84f), new Vector2(.96f,.98f), TextAnchor.MiddleCenter);
        for (int i=0;i<RewardDays;i++)
        {
            string item = i==6 ? "ДЕНЬ 7  •  РЕДКАЯ КОСМЕТИКА" : $"ДЕНЬ {i+1}  •  КОСМЕТИКА";
            Label(item, rewards.transform, 15, FontStyle.Bold, new Color(.86f,.88f,.88f),
                new Vector2(.07f,.70f-i*.085f), new Vector2(.94f,.79f-i*.085f), TextAnchor.MiddleLeft);
        }
        MakeButton("ЗАБРАТЬ НАГРАДУ", rewards.transform, new Vector2(.08f,.035f), new Vector2(.92f,.15f), "CLAIM");
        Label("OFFLINE BETA", canvas.transform, 16, FontStyle.Bold, new Color(1f,1f,1f,.75f),
            new Vector2(.80f,.92f), new Vector2(.96f,.97f), TextAnchor.MiddleRight);
    }

    private void AddSkyline(Transform parent)
    {
        var ground = Panel("Distant Ground", parent, new Color(.12f,.14f,.14f,1f),
            new Vector2(0f,0f), new Vector2(1f,.31f));
        for (int i=0;i<18;i++)
        {
            float x=i/18f;
            float w=.035f + (i%4)*.009f;
            float h=.24f + ((i*17)%47)/100f;
            Panel("Building "+i, parent, new Color(.075f,.09f,.10f,1f),
                new Vector2(x,.18f), new Vector2(Mathf.Min(1f,x+w), Mathf.Min(.78f,.18f+h)));
        }
        Panel("Smoke Haze", parent, new Color(.40f,.42f,.40f,.12f),
            new Vector2(.22f,.28f), new Vector2(.78f,.67f));
        // Foreground soldier silhouette placeholder, to be replaced with original 3D character art in a later pass.
        Panel("Armored Survivor Silhouette", parent, new Color(.035f,.045f,.048f,1f),
            new Vector2(.43f,.12f), new Vector2(.59f,.79f));
    }

    private GameObject Panel(string name, Transform parent, Color color, Vector2 min, Vector2 max)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent,false);
        var rt=go.GetComponent<RectTransform>();
        rt.anchorMin=min; rt.anchorMax=max; rt.offsetMin=Vector2.zero; rt.offsetMax=Vector2.zero;
        go.GetComponent<Image>().color=color;
        return go;
    }

    private Text Label(string value, Transform parent, int size, FontStyle style, Color color,
        Vector2 min, Vector2 max, TextAnchor align)
    {
        var go=new GameObject(value,typeof(RectTransform),typeof(Text));
        go.transform.SetParent(parent,false);
        var rt=go.GetComponent<RectTransform>();
        rt.anchorMin=min; rt.anchorMax=max; rt.offsetMin=Vector2.zero; rt.offsetMax=Vector2.zero;
        var t=go.GetComponent<Text>();
        t.font=font; t.text=value; t.fontSize=size; t.fontStyle=style; t.color=color; t.alignment=align;
        t.horizontalOverflow=HorizontalWrapMode.Wrap; t.verticalOverflow=VerticalWrapMode.Overflow;
        return t;
    }

    private void MakeButton(string label, Transform parent, Vector2 min, Vector2 max, string action)
    {
        var go=Panel(label,parent,new Color(.12f,.15f,.16f,.96f),min,max);
        var button=go.AddComponent<Button>();
        var colors=button.colors;
        colors.highlightedColor=new Color(.32f,.25f,.16f,1f);
        colors.pressedColor=new Color(.52f,.34f,.16f,1f);
        button.colors=colors;
        button.targetGraphic=go.GetComponent<Image>();
        Label(label,go.transform,22,FontStyle.Bold,Color.white,Vector2.zero,Vector2.one,TextAnchor.MiddleCenter);
        button.onClick.AddListener(()=>HandleAction(action));
    }

    private void HandleAction(string action)
    {
        switch(action)
        {
            case "CLAIM": ClaimDailyReward(); break;
            case "PLAY": ShowModal("ОДИНОЧНАЯ БЕТА","Игровой мир и механики выживания будут добавлены на этапе 2."); break;
            case "CHARACTER": ShowModal("ПЕРСОНАЖ","Настройка внешнего вида и брони появится в следующих обновлениях."); break;
            case "INVENTORY": ShowModal("ИНВЕНТАРЬ","Здесь будут храниться предметы и косметические облики."); break;
            case "SHOP": ShowModal("МАГАЗИН","Только косметика. Игровые преимущества за деньги продаваться не будут."); break;
            case "SETTINGS": ShowModal("НАСТРОЙКИ","Графика, управление и растягивание экрана будут добавлены отдельным этапом."); break;
        }
    }

    private void ClaimDailyReward()
    {
        string today=DateTime.UtcNow.ToString("yyyy-MM-dd");
        string last=PlayerPrefs.GetString("daily_last_claim","");
        if(last==today){ ShowModal("НАГРАДА","Сегодняшняя награда уже получена. Возвращайся завтра."); return; }
        int streak=PlayerPrefs.GetInt("daily_streak",0);
        string yesterday=DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd");
        if(last!=yesterday) streak=0;
        streak=(streak%RewardDays)+1;
        PlayerPrefs.SetInt("daily_streak",streak);
        PlayerPrefs.SetString("daily_last_claim",today);
        PlayerPrefs.Save();
        ShowModal("НАГРАДА ПОЛУЧЕНА",streak==7?"День 7: редкая косметическая демо-награда.":$"День {streak}: косметическая демо-награда.");
    }

    private void ShowModal(string title,string message)
    {
        if(modal!=null) Destroy(modal);
        modal=Panel("Info Modal",canvas.transform,new Color(.015f,.02f,.025f,.97f),new Vector2(.30f,.29f),new Vector2(.70f,.71f));
        Label(title,modal.transform,30,FontStyle.Bold,Color.white,new Vector2(.05f,.62f),new Vector2(.95f,.92f),TextAnchor.MiddleCenter);
        Label(message,modal.transform,20,FontStyle.Normal,new Color(.86f,.88f,.88f),new Vector2(.08f,.25f),new Vector2(.92f,.62f),TextAnchor.MiddleCenter);
        MakeButton("ЗАКРЫТЬ",modal.transform,new Vector2(.34f,.05f),new Vector2(.66f,.22f),"CLOSE");
        var close=modal.transform.Find("ЗАКРЫТЬ").GetComponent<Button>();
        close.onClick.RemoveAllListeners();
        close.onClick.AddListener(()=>Destroy(modal));
    }
}
