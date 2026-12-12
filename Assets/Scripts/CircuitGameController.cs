using UnityEngine;
using UnityEngine.SceneManagement;

public class CircuitGameController : MonoBehaviour
{
    private enum GameState { Playing, Paused, Won, Lost }
    private GameState state = GameState.Playing;
    private const float Speed = 3.35f;
    private Rigidbody player;
    private Vector2 input;
    private float elapsed;
    private Transform exitRoot;
    private GUIStyle panel, heading, text, button, hud;
    private Texture2D panelTex, overlayTex;
    private bool ready;

    private Material MakeMat(Color c, bool glow = false)
    {
        Shader s = Shader.Find("Universal Render Pipeline/Lit");
        if (s == null) s = Shader.Find("Standard");
        Material m = new Material(s);
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Color")) m.SetColor("_Color", c);
        if (glow && m.HasProperty("_EmissionColor")) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c * 1.25f); }
        return m;
    }

    private Material floor, tileA, tileB, rail, cyan, pink, lime, purple, orange, white, exitMat;

    private void Start()
    {
        Time.timeScale = 1; Application.targetFrameRate = 60;
        floor = MakeMat(new Color(0.07f, 0.09f, 0.15f));
        tileA = MakeMat(new Color(0.13f, 0.17f, 0.25f));
        tileB = MakeMat(new Color(0.10f, 0.13f, 0.20f));
        rail = MakeMat(new Color(0.25f, 0.30f, 0.40f));
        cyan = MakeMat(new Color(0.12f, 0.85f, 1f), true);
        pink = MakeMat(new Color(1f, 0.22f, 0.57f), true);
        lime = MakeMat(new Color(0.68f, 1f, 0.20f), true);
        purple = MakeMat(new Color(0.54f, 0.32f, 1f), true);
        orange = MakeMat(new Color(1f, 0.52f, 0.16f), true);
        white = MakeMat(new Color(0.92f, 0.96f, 1f), true);
        exitMat = MakeMat(new Color(0.12f, 0.88f, 0.72f), true);
        SetupCamera(); BuildBoard(); CreatePlayer(); CreateOrbs(); CreateSpinners(); CreateSlider(); CreateExit();
    }

    private void SetupCamera()
    {
        GameObject l = new GameObject("Directional Light");
        Light light = l.AddComponent<Light>(); light.type = LightType.Directional; light.intensity = 1.3f;
        light.shadows = LightShadows.Soft; l.transform.rotation = Quaternion.Euler(48, -35, 0);
        RenderSettings.ambientLight = new Color(0.36f, 0.4f, 0.5f);
        GameObject c = new GameObject("Isometric Camera");
        Camera cam = c.AddComponent<Camera>(); c.tag = "MainCamera";
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.025f, 0.035f, 0.07f);
        cam.orthographic = true; cam.orthographicSize = 10.8f;
        c.transform.position = new Vector3(0, 20, -16.5f); c.transform.LookAt(Vector3.zero);
        c.AddComponent<AudioListener>();
    }

    private GameObject Cube(string n, Vector3 p, Vector3 sc, Material m, bool trigger = false, bool hazard = false)
    {
        GameObject o = GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.name = n; o.transform.position = p; o.transform.localScale = sc; o.GetComponent<Renderer>().sharedMaterial = m;
        Collider col = o.GetComponent<Collider>(); if (col != null) col.isTrigger = trigger;
        if (hazard) { CircuitHazard h = o.AddComponent<CircuitHazard>(); h.Init(this); }
        return o;
    }

    private void BuildBoard()
    {
        Cube("Circuit Board", new Vector3(0, -0.32f, 0), new Vector3(16.8f, 0.64f, 16.8f), floor);
        for (int x = -7; x <= 7; x += 2)
        for (int z = -7; z <= 7; z += 2)
            Cube("Individual Neon Tile", new Vector3(x, 0.02f, z), new Vector3(1.82f, 0.04f, 1.82f),
                (((x + z) / 2) % 2 == 0) ? tileA : tileB);
        Cube("West Rail", new Vector3(-8.18f, 0.48f, 0), new Vector3(0.35f, 0.96f, 16.3f), rail);
        Cube("East Rail", new Vector3(8.18f, 0.48f, 0), new Vector3(0.35f, 0.96f, 16.3f), rail);
        Cube("South Rail", new Vector3(0, 0.48f, -8.18f), new Vector3(16.3f, 0.96f, 0.35f), rail);
        Cube("North Rail", new Vector3(0, 0.48f, 8.18f), new Vector3(16.3f, 0.96f, 0.35f), rail);
        Cube("Small Violet Block", new Vector3(-4, 0.38f, -2.8f), new Vector3(1, 0.76f, 1), purple);
        Cube("Small Orange Block", new Vector3(4.6f, 0.38f, 3.5f), new Vector3(1, 0.76f, 1), orange);
        Cube("Small Cyan Block", new Vector3(-4.8f, 0.36f, 4.3f), new Vector3(0.9f, 0.72f, 0.9f), cyan);
        Cube("Start Pad", new Vector3(-6, 0.07f, -6), new Vector3(1.35f, 0.12f, 1.35f), cyan);
    }

    private void CreatePlayer()
    {
        GameObject p = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        p.name = "Player Energy Sphere"; p.tag = "Player";
        p.transform.position = new Vector3(-6, 0.48f, -6); p.transform.localScale = Vector3.one * 0.72f;
        p.GetComponent<Renderer>().sharedMaterial = white;
        player = p.AddComponent<Rigidbody>(); player.useGravity = false; player.linearDamping = 2.2f;
        player.angularDamping = 8; player.interpolation = RigidbodyInterpolation.Interpolate;
        player.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        player.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation;
    }

    private void AddOrb(string n, Vector3 p, float size, Material m)
    {
        GameObject o = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        o.name = n; o.transform.position = p; o.transform.localScale = Vector3.one * size;
        o.GetComponent<Renderer>().sharedMaterial = m;
        Collider c = o.GetComponent<Collider>(); c.isTrigger = true;
        CircuitHazard h = o.AddComponent<CircuitHazard>(); h.Init(this);
        o.AddComponent<CircuitPulse>();
    }

    private void CreateOrbs()
    {
        AddOrb("Pink Orb 01", new Vector3(-2.8f, 0.55f, -5.5f), 0.84f, pink);
        AddOrb("Cyan Orb 02", new Vector3(0.3f, 0.55f, -5.7f), 0.78f, cyan);
        AddOrb("Lime Orb 03", new Vector3(4, 0.55f, -4.2f), 0.84f, lime);
        AddOrb("Orange Orb 04", new Vector3(5.8f, 0.55f, -1), 0.78f, orange);
        AddOrb("Purple Orb 05", new Vector3(-5.3f, 0.55f, 1), 0.8f, purple);
        AddOrb("Pink Orb 06", new Vector3(-2.5f, 0.55f, 3), 0.82f, pink);
        AddOrb("Cyan Orb 07", new Vector3(1.2f, 0.55f, 5.1f), 0.82f, cyan);
    }

    private void Spinner(string n, Vector3 center, float length, float speed, Material mat, Material tips)
    {
        GameObject root = new GameObject(n); root.transform.position = center;
        GameObject core = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        core.transform.SetParent(root.transform, false); core.transform.localScale = new Vector3(0.32f, 0.48f, 0.32f);
        core.GetComponent<Renderer>().sharedMaterial = mat; core.GetComponent<Collider>().enabled = false;
        GameObject bar1 = Cube(n + " Bar A", center + new Vector3(0, 0.12f, 0), new Vector3(length, 0.24f, 0.34f), mat, true, true);
        bar1.transform.SetParent(root.transform, true);
        GameObject bar2 = Cube(n + " Bar B", center + new Vector3(0, 0.12f, 0), new Vector3(0.34f, 0.24f, length), mat, true, true);
        bar2.transform.SetParent(root.transform, true);
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.PI * 0.5f;
            Vector3 off = new Vector3(Mathf.Cos(a), 0.15f, Mathf.Sin(a)) * (length * 0.5f);
            GameObject tip = Cube(n + " Tip " + i, center + off, new Vector3(0.34f, 0.16f, 0.34f), tips, true, true);
            tip.transform.SetParent(root.transform, true);
        }
        CircuitSpinner spin = root.AddComponent<CircuitSpinner>(); spin.Init(speed);
    }

    private void CreateSpinners()
    {
        Spinner("Rotating Laser Hub A", new Vector3(-0.8f, 0.55f, -1.8f), 2.3f, 88, purple, pink);
        Spinner("Rotating Laser Hub B", new Vector3(3.5f, 0.55f, 2.1f), 2.0f, -102, cyan, lime);
    }

    private void CreateSlider()
    {
        GameObject o = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        o.name = "Sliding Energy Capsule"; o.transform.position = new Vector3(-1.6f, 0.62f, 5.8f);
        o.transform.localScale = new Vector3(0.55f, 0.78f, 0.55f); o.GetComponent<Renderer>().sharedMaterial = orange;
        o.GetComponent<Collider>().isTrigger = true;
        CircuitHazard h = o.AddComponent<CircuitHazard>(); h.Init(this);
        CircuitSlider s = o.AddComponent<CircuitSlider>(); s.Init(new Vector3(-1.6f, 0.62f, 5.8f), 1.2f, 2f);
    }

    private void CreateExit()
    {
        exitRoot = new GameObject("Final Exit Gate").transform; exitRoot.position = new Vector3(6, 0.08f, 6);
        GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pad.transform.SetParent(exitRoot, false); pad.transform.localScale = new Vector3(1.35f, 0.08f, 1.35f);
        pad.GetComponent<Renderer>().sharedMaterial = exitMat; Destroy(pad.GetComponent<Collider>());
        GameObject core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        core.transform.SetParent(exitRoot, false); core.transform.localPosition = new Vector3(0, 0.88f, 0);
        core.transform.localScale = Vector3.one * 0.58f; core.GetComponent<Renderer>().sharedMaterial = white;
        Destroy(core.GetComponent<Collider>());
        GameObject t = new GameObject("Exit Trigger"); t.transform.SetParent(exitRoot, false);
        t.transform.localPosition = new Vector3(0, 0.5f, 0);
        BoxCollider bc = t.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(1.8f, 1.5f, 1.8f);
        CircuitGoal goal = t.AddComponent<CircuitGoal>(); goal.Init(this);
    }

    public void HitHazard()
    {
        if (state != GameState.Playing) return;
        state = GameState.Lost; Time.timeScale = 0;
        if (player != null) player.linearVelocity = Vector3.zero;
    }

    public void Win()
    {
        if (state != GameState.Playing) return;
        state = GameState.Won; Time.timeScale = 0;
        if (player != null) player.linearVelocity = Vector3.zero;
    }

    private void Update()
    {
        if (exitRoot != null) exitRoot.Rotate(Vector3.up, 40 * Time.deltaTime);
        if (state == GameState.Playing)
        {
            if (Input.GetKeyDown(KeyCode.Escape)) { state = GameState.Paused; Time.timeScale = 0; return; }
            input = Vector2.zero;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) input.x--;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) input.x++;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) input.y++;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) input.y--;
            if (input.sqrMagnitude > 1) input.Normalize();
            elapsed += Time.deltaTime;
        }
        else if (state == GameState.Paused && Input.GetKeyDown(KeyCode.Escape))
        { state = GameState.Playing; Time.timeScale = 1; }
    }

    private void FixedUpdate()
    {
        if (player == null) return;
        if (state != GameState.Playing) { player.linearVelocity = Vector3.zero; return; }
        Vector3 target = new Vector3(input.x * Speed, 0, input.y * Speed);
        player.linearVelocity = Vector3.Lerp(player.linearVelocity, target, 0.18f);
    }

    private void Restart()
    {
        Time.timeScale = 1; SceneManager.LoadScene("CircuitStage");
    }
    private void Menu()
    {
        Time.timeScale = 1; SceneManager.LoadScene("MainMenu");
    }
    private string Clock()
    {
        int s = Mathf.FloorToInt(elapsed);
        return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
    }

    private Texture2D Tex(Color c)
    {
        Texture2D t = new Texture2D(2, 2); t.SetPixels(new[] { c, c, c, c }); t.Apply();
        t.hideFlags = HideFlags.HideAndDontSave; return t;
    }
    private void MakeUI()
    {
        if (ready) return;
        panelTex = Tex(new Color(0.04f, 0.06f, 0.13f, 0.98f));
        overlayTex = Tex(new Color(0.01f, 0.02f, 0.05f, 0.76f));
        panel = new GUIStyle(GUI.skin.box); panel.normal.background = panelTex;
        heading = new GUIStyle(GUI.skin.label); heading.fontSize = 40; heading.fontStyle = FontStyle.Bold;
        heading.alignment = TextAnchor.MiddleCenter; heading.normal.textColor = new Color(0.15f, 0.88f, 1f);
        text = new GUIStyle(GUI.skin.label); text.fontSize = 16; text.alignment = TextAnchor.MiddleCenter;
        text.wordWrap = true; text.normal.textColor = Color.white;
        button = new GUIStyle(GUI.skin.button); button.fontSize = 16; button.fontStyle = FontStyle.Bold;
        button.fixedHeight = 46; button.normal.background = Tex(new Color(0.12f, 0.78f, 0.92f));
        button.hover.background = Tex(new Color(0.35f, 0.9f, 1f)); button.normal.textColor = new Color(0.02f, 0.06f, 0.1f);
        hud = new GUIStyle(GUI.skin.box); hud.normal.background = Tex(new Color(0.035f, 0.06f, 0.12f, 0.92f));
        ready = true;
    }

    private void OnGUI()
    {
        MakeUI();
        float s = Mathf.Clamp(Screen.height / 850f, 0.72f, 1.2f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1));
        float w = Screen.width / s, h = Screen.height / s;
        if (state == GameState.Playing)
        {
            GUI.Box(new Rect(18, 18, 270, 76), GUIContent.none, hud);
            GUI.Label(new Rect(32, 26, 240, 22), "CYBER CIRCUIT  /  STAGE 01");
            GUI.Label(new Rect(32, 52, 240, 22), "TIME  " + Clock());
            if (GUI.Button(new Rect(w - 292, 20, 126, 42), "RESTART", button)) { Restart(); GUIUtility.ExitGUI(); }
            if (GUI.Button(new Rect(w - 154, 20, 136, 42), "MENU", button)) { Menu(); GUIUtility.ExitGUI(); }
            GUI.Label(new Rect(20, h - 32, 430, 22), "MOVE: WASD / ARROWS    ESC: PAUSE");
        }
        else
        {
            GUI.DrawTexture(new Rect(0, 0, w, h), overlayTex);
            Rect r = new Rect((w - 470) / 2, (h - 300) / 2, 470, 300);
            GUI.Box(r, GUIContent.none, panel);
            string t = state == GameState.Won ? "YOU WIN" : state == GameState.Lost ? "YOU LOSE" : "PAUSED";
            string msg = state == GameState.Won ? "Exit gate reached successfully.\nTime: " + Clock() :
                state == GameState.Lost ? "You touched a pulse orb or rotating laser.\nTry again and time your movement." : "The game is paused.";
            GUI.Label(new Rect(r.x + 20, r.y + 24, r.width - 40, 58), t, heading);
            GUI.Label(new Rect(r.x + 30, r.y + 92, r.width - 60, 58), msg, text);
            string primary = state == GameState.Paused ? "RESUME" : "PLAY AGAIN";
            if (GUI.Button(new Rect(r.x + 100, r.y + 168, r.width - 200, 44), primary, button))
            {
                if (state == GameState.Paused) { state = GameState.Playing; Time.timeScale = 1; }
                else Restart();
                GUIUtility.ExitGUI();
            }
            if (GUI.Button(new Rect(r.x + 100, r.y + 226, r.width - 200, 44), "MAIN MENU", button))
            { Menu(); GUIUtility.ExitGUI(); }
        }
        GUI.matrix = Matrix4x4.identity;
    }
}
