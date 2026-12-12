using UnityEngine;
using UnityEngine.SceneManagement;

public class CircuitMenuController : MonoBehaviour
{
    private GUIStyle panel, title, info, button;
    private Texture2D panelTex, accentTex;
    private bool ready;

    private Material Mat(Color c)
    {
        Shader s = Shader.Find("Universal Render Pipeline/Lit");
        if (s == null) s = Shader.Find("Standard");
        Material m = new Material(s);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        if (m.HasProperty("_EmissionColor")) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c * 1.3f); }
        return m;
    }

    private void Awake()
    {
        Time.timeScale = 1f;
        Application.targetFrameRate = 60;
        GameObject c = new GameObject("Menu Camera");
        Camera cam = c.AddComponent<Camera>();
        c.tag = "MainCamera";
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.025f, 0.035f, 0.075f);
        cam.orthographic = false;
        cam.fieldOfView = 42;
        c.transform.position = new Vector3(0, 7, -18);
        c.transform.LookAt(new Vector3(4, 0.5f, 1));
        c.AddComponent<AudioListener>();

        GameObject l = new GameObject("Menu Light");
        Light light = l.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.25f;
        l.transform.rotation = Quaternion.Euler(48, -28, 0);

        Material deckMat = Mat(new Color(0.08f, 0.12f, 0.22f));
        Material cyan = Mat(new Color(0.12f, 0.85f, 1f));
        Material pink = Mat(new Color(1f, 0.22f, 0.55f));
        Material lime = Mat(new Color(0.65f, 1f, 0.2f));

        GameObject deck = GameObject.CreatePrimitive(PrimitiveType.Cube);
        deck.name = "Neon Display Deck";
        deck.transform.position = new Vector3(4, -0.7f, 1);
        deck.transform.localScale = new Vector3(9, 0.5f, 7);
        deck.GetComponent<Renderer>().sharedMaterial = deckMat;
        Destroy(deck.GetComponent<Collider>());

        AddOrb("Cyan Display Orb", new Vector3(2.7f, 1.1f, 1.5f), 1.05f, cyan);
        AddOrb("Pink Display Orb", new Vector3(6.2f, 1.2f, 2.2f), 0.85f, pink);
        AddCube("Floating Lime Cube", new Vector3(4.7f, 2.7f, 0.5f), lime);
    }

    private void AddOrb(string n, Vector3 p, float size, Material m)
    {
        GameObject o = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        o.name = n; o.transform.position = p; o.transform.localScale = Vector3.one * size;
        o.GetComponent<Renderer>().sharedMaterial = m; Destroy(o.GetComponent<Collider>());
    }

    private void AddCube(string n, Vector3 p, Material m)
    {
        GameObject o = GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.name = n; o.transform.position = p; o.transform.localScale = Vector3.one * 0.9f;
        o.GetComponent<Renderer>().sharedMaterial = m; Destroy(o.GetComponent<Collider>());
    }

    private Texture2D Tex(Color c)
    {
        Texture2D t = new Texture2D(2, 2); t.SetPixels(new[] { c, c, c, c }); t.Apply();
        t.hideFlags = HideFlags.HideAndDontSave; return t;
    }

    private void UI()
    {
        if (ready) return;
        panelTex = Tex(new Color(0.035f, 0.055f, 0.12f, 0.97f));
        accentTex = Tex(new Color(0.12f, 0.85f, 1f));
        panel = new GUIStyle(GUI.skin.box); panel.normal.background = panelTex;
        panel.border = new RectOffset(16, 16, 16, 16);
        title = new GUIStyle(GUI.skin.label); title.fontSize = 40; title.fontStyle = FontStyle.Bold;
        title.normal.textColor = Color.white; title.wordWrap = true;
        info = new GUIStyle(GUI.skin.label); info.fontSize = 15; info.wordWrap = true;
        info.normal.textColor = new Color(0.7f, 0.8f, 0.92f);
        button = new GUIStyle(GUI.skin.button); button.fontSize = 18; button.fontStyle = FontStyle.Bold;
        button.normal.background = Tex(new Color(0.12f, 0.78f, 0.92f));
        button.hover.background = Tex(new Color(0.35f, 0.9f, 1f));
        button.normal.textColor = new Color(0.02f, 0.06f, 0.1f);
        ready = true;
    }

    private void OnGUI()
    {
        UI();
        float s = Mathf.Clamp(Screen.height / 850f, 0.72f, 1.2f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1));
        float w = Screen.width / s, h = Screen.height / s;
        GUI.DrawTexture(new Rect(0, 0, w, 5), accentTex);
        Rect r = new Rect(35, (h - 360) * 0.5f, Mathf.Min(430, w - 60), 360);
        GUI.Box(r, GUIContent.none, panel);
        GUI.Label(new Rect(r.x + 28, r.y + 28, r.width - 56, 100), "CYBER\nCIRCUIT 3D", title);
        GUI.Label(new Rect(r.x + 28, r.y + 140, r.width - 56, 58),
            "Dodge neon pulse orbs and rotating laser bars. Reach the exit gate to win.", info);
        if (GUI.Button(new Rect(r.x + 28, r.y + 220, r.width - 56, 52), "PLAY", button))
        { Time.timeScale = 1; SceneManager.LoadScene("CircuitStage"); GUIUtility.ExitGUI(); }
        if (GUI.Button(new Rect(r.x + 28, r.y + 288, r.width - 56, 42), "EXIT", button))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
            GUIUtility.ExitGUI();
        }
        GUI.matrix = Matrix4x4.identity;
    }
}
