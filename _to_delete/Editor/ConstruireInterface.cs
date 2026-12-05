using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Outil d'ÉDITEUR (ne fait pas partie du jeu) :
// Menu "Revolution > Construire l'interface" -> crée toute l'interface dans la scène "interface".
// On peut le relancer autant de fois qu'on veut : il remplace l'ancienne version.
public static class ConstruireInterface
{
    const string JEU = "Assets/#Project/Sprites/jeu/";
    const string SCENE = "Assets/Scenes/interface.unity";

    static readonly Color FOND = new Color32(44, 48, 66, 255);
    static readonly Color PANNEAU = new Color32(70, 78, 105, 255);
    static readonly Color ROUGE = new Color32(218, 84, 99, 255);
    static readonly Color VERT = new Color32(110, 200, 120, 255);

    [MenuItem("Revolution/Construire l'interface")]
    public static void Construire()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene(SCENE);

        GameObject ancien = GameObject.Find("UI_Jeu");
        if (ancien != null) Object.DestroyImmediate(ancien);

        // ---------- Canvas ----------
        GameObject canvasGO = new GameObject("UI_Jeu", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        Transform canvas = canvasGO.transform;

        // Fond qui prend tout l'écran
        Image fond = Img("Fond", canvas, null, Vector2.zero, Vector2.zero, FOND);
        fond.rectTransform.anchorMin = Vector2.zero;
        fond.rectTransform.anchorMax = Vector2.one;

        // ---------- Boss ----------
        GameObject boss = new GameObject("Boss", typeof(RectTransform));
        boss.transform.SetParent(canvas, false);
        boss.GetComponent<RectTransform>().anchoredPosition = new Vector2(-200, 250);
        boss.transform.localScale = Vector3.one * 2.25f;
        ImgNative("Corps", boss.transform, Perso("red_body_squircle"), Vector2.zero);
        Image normal = ImgNative("VisageNormal", boss.transform, Perso("face_g"), Vector2.zero);
        Image touche = ImgNative("VisageTouche", boss.transform, Perso("face_k"), Vector2.zero);
        touche.gameObject.SetActive(false);
        BossVisual bossVisual = boss.AddComponent<BossVisual>();
        bossVisual.visageNormal = normal.gameObject;
        bossVisual.visageTouche = touche.gameObject;

        HealthBar vieBoss = Barre("VieBoss", canvas, new Vector2(560, 360), "BOSS");

        // ---------- Cadran ----------
        Img("PanneauCadran", canvas, Jeu("panneau"), new Vector2(-200, -230), new Vector2(560, 480), PANNEAU);
        GameObject cadranGO = new GameObject("Cadran", typeof(RectTransform));
        cadranGO.transform.SetParent(canvas, false);
        cadranGO.GetComponent<RectTransform>().anchoredPosition = new Vector2(-200, -230);
        Vector2 tailleCadran = new Vector2(400, 400);
        Img("Fond", cadranGO.transform, Jeu("dial_fond"), Vector2.zero, tailleCadran, Color.white);
        Img("Zone", cadranGO.transform, Jeu("dial_zone"), Vector2.zero, tailleCadran, Color.white);
        Image aiguille = Img("Aiguille", cadranGO.transform, Jeu("dial_aiguille"), Vector2.zero, tailleCadran, Color.white);
        Image fleche = Img("Fleche", cadranGO.transform, Jeu("fleche"), Vector2.zero, new Vector2(150, 150), Color.white);
        Dial dial = cadranGO.AddComponent<Dial>();
        dial.aiguille = aiguille.rectTransform;
        dial.fleche = fleche.rectTransform;

        // ---------- Joueur ----------
        GameObject joueur = new GameObject("Joueur", typeof(RectTransform));
        joueur.transform.SetParent(canvas, false);
        joueur.GetComponent<RectTransform>().anchoredPosition = new Vector2(560, -150);
        joueur.transform.localScale = Vector3.one * 1.6f;
        ImgNative("Corps", joueur.transform, Perso("blue_body_circle"), Vector2.zero);
        PlayerVisual pv = joueur.AddComponent<PlayerVisual>();
        pv.neutre  = Expression(joueur.transform, "Neutre",  "face_a", "blue_hand_closed", "",        Color.white);
        pv.perfect = Expression(joueur.transform, "Perfect", "face_l", "hand_yellow_rock", "PERFECT", new Color32(255, 205, 80, 255));
        pv.super   = Expression(joueur.transform, "Super",   "face_c", "green_hand_thumb", "SUPER",   VERT);
        pv.good    = Expression(joueur.transform, "Good",    "face_d", "blue_hand_peace",  "GOOD",    new Color32(115, 142, 233, 255));
        pv.failed  = Expression(joueur.transform, "Failed",  "face_j", "red_hand_open",    "FAILED",  ROUGE);
        pv.neutre.SetActive(true);

        HealthBar vieJoueur = Barre("VieJoueur", canvas, new Vector2(560, -400), "JOUEUR");

        // ---------- Démo clavier ----------
        DemoGraphismes demo = canvasGO.AddComponent<DemoGraphismes>();
        demo.joueur = pv; demo.boss = bossVisual; demo.cadran = dial;
        demo.vieBoss = vieBoss; demo.vieJoueur = vieJoueur;

        EditorSceneManager.MarkSceneDirty(canvasGO.scene);
        EditorSceneManager.SaveScene(canvasGO.scene);
        Selection.activeGameObject = canvasGO;
        Debug.Log("Interface construite ! Appuie sur Play puis P / S / G / F et les flèches.");
    }

    // ---------- Petites fonctions d'aide ----------

    // Une expression = un objet qui contient le visage, les 2 mains et le texte
    static GameObject Expression(Transform parent, string nom, string visage, string mains, string mot, Color couleur)
    {
        GameObject go = new GameObject(nom, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        ImgNative("Visage", go.transform, Perso(visage), Vector2.zero);
        ImgNative("MainGauche", go.transform, Perso(mains), new Vector2(-105, 30)).transform.localScale = new Vector3(-1, 1, 1);
        ImgNative("MainDroite", go.transform, Perso(mains), new Vector2(105, 30));
        Text t = Texte("Texte", go.transform, new Vector2(0, 150), 56);
        t.text = mot;
        t.color = couleur;
        go.SetActive(false);
        return go;
    }

    static Sprite Perso(string nom) { return Charger(JEU + nom + ".png"); }
    static Sprite Jeu(string nom) { return Charger(JEU + nom + ".png"); }

    static Sprite Charger(string chemin)
    {
        // Chaque image = UN seul sprite entier (pas découpé en morceaux)
        TextureImporter import = (TextureImporter)AssetImporter.GetAtPath(chemin);
        if (import != null && import.spriteImportMode != SpriteImportMode.Single)
        {
            import.spriteImportMode = SpriteImportMode.Single;
            import.SaveAndReimport();
        }
        Sprite s = AssetDatabase.LoadAllAssetsAtPath(chemin).OfType<Sprite>().FirstOrDefault();
        if (s == null) Debug.LogError("Sprite introuvable : " + chemin);
        return s;
    }

    static Image Img(string nom, Transform parent, Sprite sprite, Vector2 pos, Vector2 taille, Color couleur)
    {
        GameObject go = new GameObject(nom, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.color = couleur;
        img.raycastTarget = false;
        img.rectTransform.anchoredPosition = pos;
        img.rectTransform.sizeDelta = taille;
        return img;
    }

    static Image ImgNative(string nom, Transform parent, Sprite sprite, Vector2 pos)
    {
        Image img = Img(nom, parent, sprite, pos, Vector2.zero, Color.white);
        img.SetNativeSize();
        return img;
    }

    static Text Texte(string nom, Transform parent, Vector2 pos, int taille)
    {
        GameObject go = new GameObject(nom, typeof(RectTransform), typeof(Text), typeof(Outline));
        go.transform.SetParent(parent, false);
        Text t = go.GetComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = taille;
        t.fontStyle = FontStyle.Bold;
        t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.raycastTarget = false;
        t.text = "";
        go.GetComponent<Outline>().effectColor = new Color32(30, 33, 48, 255);
        go.GetComponent<Outline>().effectDistance = new Vector2(4, -4);
        t.rectTransform.anchoredPosition = pos;
        t.rectTransform.sizeDelta = new Vector2(600, 120);
        return t;
    }

    static HealthBar Barre(string nom, Transform parent, Vector2 pos, string titre)
    {
        Image fondRouge = Img(nom, parent, Jeu("barre"), pos, new Vector2(620, 44), ROUGE);
        Image vert = Img("Remplissage", fondRouge.transform, Jeu("barre"), Vector2.zero, new Vector2(620, 44), VERT);
        vert.type = Image.Type.Filled;
        vert.fillMethod = Image.FillMethod.Horizontal;
        vert.fillOrigin = (int)Image.OriginHorizontal.Left;
        vert.fillAmount = 1;

        Text label = Texte("Titre", fondRouge.transform, new Vector2(-310 + 80, 50), 32);
        label.text = titre;
        label.color = Color.white;
        label.GetComponent<Outline>().effectDistance = new Vector2(2, -2);

        HealthBar hb = fondRouge.gameObject.AddComponent<HealthBar>();
        hb.remplissage = vert;
        return hb;
    }
}
