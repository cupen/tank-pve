// PROTOTYPE - NOT FOR PRODUCTION
// Question: Is 2-PLAYER local co-op tank action across a big open-zone overworld —
//           two INDEPENDENT tanks driving, shooting patrols, dodging, journeying
//           together to the dungeon — a satisfying "travel-and-fight" co-op feel?
// Date: 2026-07-31 (rev4: 2P independent partner + polish)
//
// Self-bootstrapping: attach to one empty GameObject → Play.
// P1: WASD + mouse aim + LMB shoot + RMB shield.  P2: arrows + aim-follows-move + RShift shoot + RCtrl shield.
// Reuses validated tank feel + pool/sparks/hit-stop/shake from tank-boss-feel.

using UnityEngine;
using System.Collections.Generic;

public class OverworldExplorationPrototype : MonoBehaviour
{
    // ─────────── TUNING ───────────
    [Header("Player (validated tank feel — do not change)")]
    public float moveSpeed = 9f;
    public float accel = 60f;
    public float fireRate = 0.11f;
    public float projectileSpeed = 17f;
    public float projectileLife = 1.2f;
    public float projectileDamage = 1f;
    public float muzzleOffset = 0.7f;
    public float recoil = 0.25f;
    public float tankHalf = 0.55f;
    public int playerMaxHP = 5;
    public float playerInvuln = 1.0f;
    public float shieldDuration = 1.2f;
    public float shieldCooldown = 3f;
    public float downedReviveTime = 2f;     // HP 0 → 2s down → revive at 1 HP (no permadeath)

    [Header("World (big — journey feel)")]
    public float worldHalfX = 100f;
    public float worldHalfY = 60f;
    public float camMin = 10f;
    public float camMax = 18f;
    public float camMargin = 3.5f;
    public float camPosLerp = 5f;
    public float camSizeLerp = 3f;

    [Header("Layout")]
    public Vector3 p1Spawn = new Vector3(-90f, -3f, 0f);
    public Vector3 p2Spawn = new Vector3(-90f, 3f, 0f);
    public Vector3 dungeonPos = new Vector3(90f, 0f, 0f);
    public float sessionMaxTime = 240f;

    [Header("Obstacles / Enemies / POIs")]
    public int obstacleCount = 80;
    public int enemyCount = 18;
    public float enemyHP = 3f;
    public float enemySpeed = 2.2f;
    public float enemyShootInterval = 2.5f;
    public float enemyBulletSpeed = 5f;
    public float enemyBulletLife = 2.6f;
    public float enemyHalf = 0.6f;
    public float enemyChaseRange = 28f;
    public float enemyShootRange = 32f;

    [Header("Juice")]
    public float shakeOnEnemyHit = 0.12f;
    public float shakeOnEnemyKill = 0.25f;
    public float shakeOnTankHit = 0.3f;
    public float shakeDecay = 6f;
    public float hitStopDuration = 0.04f;
    public float hitStopCooldown = 0.2f;
    public int sparkCount = 6;

    [Header("Opening")]
    public float introDuration = 3f;
    public float introCamOrtho = 30f;

    // ─────────── STATE ───────────
    Camera cam;
    Sprite whiteSprite;
    Vector3 camCenter;
    float camSize;

    class Tank
    {
        public Transform t, barrel, shieldVis, hpBar;
        public SpriteRenderer r;
        public Vector2 vel, aim;
        public float hp, invuln, fireCd, shieldTimer, shieldCdTimer, downTimer, flashTimer;
        public bool isP1;
        public Color baseColor;
        public bool downed;
    }
    Tank p1, p2;

    class POI { public Transform t; public Transform beacon; public Color color; public string label; public bool visited; public bool heal; }
    List<POI> pois = new List<POI>();
    int detoursMade;

    class Obstacle { public Transform t; public Vector2 half; }
    List<Obstacle> obstacles = new List<Obstacle>();

    class Enemy { public Transform t; public float hp; public float shootTimer; public SpriteRenderer r; public bool dead; public Vector2 wander; public float wanderTimer; public float flashTimer; }
    List<Enemy> enemies = new List<Enemy>();
    int enemiesKilled;

    List<Proj> projs = new List<Proj>();
    List<Spark> sparks = new List<Spark>();
    List<Transform> pool = new List<Transform>();
    Stack<int> free = new Stack<int>();
    const int PoolSize = 500;
    class Proj { public Transform t; public Vector2 v; public float life; public bool hostile; public float dmg; public int poolIdx; }
    class Spark { public Transform t; public Vector2 v; public float life, max; public SpriteRenderer r; public int poolIdx; }

    float elapsed;
    bool finished;
    float restartTimer;
    bool died;
    float introTimer;
    bool intro;
    float shake, hitStopTimer, hitStopCdTimer;
    bool hitStop;

    // ─────────── BUILD ───────────
    void Awake() { BuildScene(); ResetRun(); StartIntro(); }

    void BuildScene()
    {
        cam = Camera.main;
        if (cam == null) { var g = new GameObject("Main Camera"); cam = g.AddComponent<Camera>(); g.tag = "MainCamera"; }
        cam.orthographic = true;
        cam.backgroundColor = new Color(0.05f, 0.07f, 0.06f);
        whiteSprite = MakeWhiteSprite();
        InitPool(PoolSize);

        MakeSpriteObj("Floor", new Vector3(0, 0, 5), new Vector2(worldHalfX * 2, worldHalfY * 2), new Color(0.11f, 0.15f, 0.12f));
        // ground speed-reference dots (scattered faint marks — gives a sense of motion)
        for (int i = 0; i < 220; i++)
        {
            float dx = Random.Range(-worldHalfX, worldHalfX);
            float dy = Random.Range(-worldHalfY, worldHalfY);
            MakeSpriteObj("Dot" + i, new Vector3(dx, dy, 4.5f), new Vector2(0.25f, 0.25f), new Color(0.16f, 0.2f, 0.17f, 0.6f));
        }
        float w = 0.5f;
        MakeSpriteObj("WallN", new Vector3(0, worldHalfY + w / 2, 4), new Vector2(worldHalfX * 2 + w * 2, w), new Color(0.22f, 0.28f, 0.24f));
        MakeSpriteObj("WallS", new Vector3(0, -worldHalfY - w / 2, 4), new Vector2(worldHalfX * 2 + w * 2, w), new Color(0.22f, 0.28f, 0.24f));
        MakeSpriteObj("WallE", new Vector3(worldHalfX + w / 2, 0, 4), new Vector2(w, worldHalfY * 2), new Color(0.22f, 0.28f, 0.24f));
        MakeSpriteObj("WallW", new Vector3(-worldHalfX - w / 2, 0, 4), new Vector2(w, worldHalfY * 2), new Color(0.22f, 0.28f, 0.24f));

        // Two INDEPENDENT tanks
        p1 = MakeTank(p1Spawn, new Color(0.3f, 0.8f, 0.35f), true);
        p2 = MakeTank(p2Spawn, new Color(0.3f, 0.85f, 0.95f), false);

        // POIs
        AddPOI(new Vector3(-60f, 24f, 0f), new Color(1f, 0.85f, 0.2f), "Resource", true);
        AddPOI(new Vector3(-30f, -28f, 0f), new Color(0.8f, 0.4f, 1f), "Event", false);
        AddPOI(new Vector3(-4f, 32f, 0f), new Color(0.3f, 0.7f, 1f), "Camp", true);
        AddPOI(new Vector3(24f, -32f, 0f), new Color(1f, 0.7f, 0.25f), "Cache", false);
        AddPOI(new Vector3(56f, 28f, 0f), new Color(1f, 0.85f, 0.2f), "Resource2", true);
        AddPOI(new Vector3(76f, -24f, 0f), new Color(0.8f, 0.4f, 1f), "Event2", false);

        MakeSpriteObj("Dungeon", new Vector3(dungeonPos.x, dungeonPos.y, 0.1f), new Vector2(3.2f, 3.2f), new Color(0.85f, 0.2f, 0.25f));
        MakeSpriteObj("DungeonBeacon", new Vector3(dungeonPos.x, dungeonPos.y + 12f, -0.05f), new Vector2(0.8f, 18f), new Color(1f, 0.3f, 0.25f, 0.6f));

        BuildObstacles();
        BuildEnemies();
    }

    Tank MakeTank(Vector3 pos, Color color, bool isP1)
    {
        var go = MakeSpriteObj(isP1 ? "P1" : "P2", pos, new Vector2(1.1f, 1.1f), color);
        var tk = new Tank { t = go.transform, r = go.GetComponent<SpriteRenderer>(), isP1 = isP1, baseColor = color, aim = Vector2.right };
        var barrel = MakeSpriteObj("Barrel", new Vector3(0.55f, 0, -0.1f), new Vector2(0.8f, 0.22f), new Color(color.r * 0.7f, color.g * 0.7f, color.b * 0.7f));
        barrel.transform.SetParent(tk.t, false);
        tk.barrel = barrel.transform;
        var sgo = new GameObject(isP1 ? "Shield1" : "Shield2");
        var ssr = sgo.AddComponent<SpriteRenderer>();
        ssr.sprite = MakeCircleSprite(64, 30f, 23f);
        ssr.color = new Color(color.r, color.g, color.b, 0.45f);
        ssr.sortingOrder = 5;
        sgo.transform.localScale = new Vector3(2f, 2f, 1f);
        tk.shieldVis = sgo.transform;
        tk.shieldVis.gameObject.SetActive(false);
        // HP bar above tank
        var hp = MakeSpriteObj(isP1 ? "HP1" : "HP2", pos + new Vector3(0, 1f, -0.2f), new Vector2(1.2f, 0.16f), new Color(0.2f, 0.8f, 0.25f));
        tk.hpBar = hp.transform;
        return tk;
    }

    void BuildObstacles()
    {
        float[,] avoid = { { p1Spawn.x, p1Spawn.y, 4f }, { p2Spawn.x, p2Spawn.y, 4f }, { dungeonPos.x, dungeonPos.y, 4f } };
        int tries = 0, placed = 0;
        while (placed < obstacleCount && tries < obstacleCount * 15)
        {
            tries++;
            float sx = Random.Range(-worldHalfX + 2, worldHalfX - 2);
            float sy = Random.Range(-worldHalfY + 2, worldHalfY - 2);
            float sz = Random.Range(1.5f, 4f);
            bool bad = false;
            for (int i = 0; i < avoid.GetLength(0); i++)
                if ((new Vector2(sx - avoid[i, 0], sy - avoid[i, 1])).sqrMagnitude < avoid[i, 2] * avoid[i, 2]) { bad = true; break; }
            if (!bad) foreach (var p in pois)
                if ((new Vector2(sx - p.t.position.x, sy - p.t.position.y)).sqrMagnitude < 16f) { bad = true; break; }
            if (bad) continue;
            var go = MakeSpriteObj("Obs" + placed, new Vector3(sx, sy, 0.2f), new Vector2(sz, sz), new Color(0.32f, 0.3f, 0.28f));
            obstacles.Add(new Obstacle { t = go.transform, half = new Vector2(sz * 0.5f, sz * 0.5f) });
            placed++;
        }
    }

    void BuildEnemies()
    {
        for (int i = 0; i < enemyCount; i++)
        {
            float ex = Random.Range(-70f, 70f);
            float ey = Random.Range(-40f, 40f);
            if ((new Vector2(ex - p1Spawn.x, ey - p1Spawn.y)).sqrMagnitude < 120f) { i--; continue; }
            var go = MakeSpriteObj("Enemy" + i, new Vector3(ex, ey, 0f), new Vector2(1.2f, 1.2f), new Color(0.85f, 0.35f, 0.25f));
            enemies.Add(new Enemy { t = go.transform, hp = enemyHP, shootTimer = Random.Range(0f, enemyShootInterval), r = go.GetComponent<SpriteRenderer>(), wander = Random.insideUnitCircle.normalized, wanderTimer = Random.Range(1f, 3f), flashTimer = 0f });
        }
    }

    void AddPOI(Vector3 pos, Color color, string label, bool heal)
    {
        var go = MakeSpriteObj("POI_" + label, pos, new Vector2(1.3f, 1.3f), color);
        var beacon = MakeSpriteObj("Beacon_" + label, pos + new Vector3(0, 7f, -0.05f), new Vector2(0.4f, 10f), new Color(color.r, color.g, color.b, 0.6f));
        pois.Add(new POI { t = go.transform, beacon = beacon.transform, color = color, label = label, visited = false, heal = heal });
    }

    Sprite MakeWhiteSprite()
    {
        var tex = new Texture2D(8, 8) { filterMode = FilterMode.Point };
        var cols = new Color[64];
        for (int i = 0; i < 64; i++) cols[i] = Color.white;
        tex.SetPixels(cols); tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 8f);
    }

    Sprite MakeCircleSprite(int size, float rOuter, float rInner)
    {
        var tex = new Texture2D(size, size) { filterMode = FilterMode.Bilinear };
        var cols = new Color[size * size];
        float c = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++)
            {
                float dx = x - c, dy = y - c; float d = Mathf.Sqrt(dx * dx + dy * dy); float a = 0f;
                if (d <= rOuter && d >= rInner) a = 1f;
                else if (d > rOuter && d <= rOuter + 1f) a = rOuter + 1f - d;
                else if (d < rInner && d >= rInner - 1f) a = d - (rInner - 1f);
                cols[y * size + x] = new Color(1f, 1f, 1f, a);
            }
        tex.SetPixels(cols); tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    GameObject MakeSpriteObj(string name, Vector3 pos, Vector2 size, Color color)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = whiteSprite;
        sr.color = color;
        sr.sortingOrder = Mathf.RoundToInt(-pos.z * 10f);
        go.transform.localScale = new Vector3(size.x, size.y, 1f);
        return go;
    }

    void InitPool(int n)
    {
        for (int i = 0; i < n; i++) { var go = new GameObject("Pooled"); var sr = go.AddComponent<SpriteRenderer>(); sr.sprite = whiteSprite; go.SetActive(false); pool.Add(go.transform); free.Push(i); }
    }

    Transform SpawnPooled(Vector3 pos, Vector2 size, Color color, out int idx)
    {
        if (free.Count > 0) idx = free.Pop();
        else { var go = new GameObject("Pooled"); var gsr = go.AddComponent<SpriteRenderer>(); gsr.sprite = whiteSprite; idx = pool.Count; pool.Add(go.transform); }
        var t = pool[idx];
        t.gameObject.SetActive(true); t.position = pos; t.localScale = new Vector3(size.x, size.y, 1f);
        var sr = t.GetComponent<SpriteRenderer>(); sr.color = color; sr.sortingOrder = Mathf.RoundToInt(-pos.z * 10f);
        return t;
    }

    void Release(int idx) { if (idx >= 0 && idx < pool.Count && pool[idx] != null) pool[idx].gameObject.SetActive(false); free.Push(idx); }

    void StartIntro()
    {
        intro = true; introTimer = introDuration;
        camCenter = (p1Spawn + dungeonPos) * 0.5f; camSize = introCamOrtho;
        cam.orthographicSize = camSize; cam.transform.position = new Vector3(camCenter.x, camCenter.y, -10f);
    }

    void ResetRun()
    {
        ResetTank(p1, p1Spawn); ResetTank(p2, p2Spawn);
        elapsed = 0f; finished = false; restartTimer = 0f; died = false; detoursMade = 0; enemiesKilled = 0;
        foreach (var p in pois) { p.visited = false; p.t.gameObject.SetActive(true); p.beacon.gameObject.SetActive(true); p.t.localScale = new Vector3(1.3f, 1.3f, 1f); p.beacon.localScale = new Vector3(0.4f, 10f, 1f); }
        foreach (var e in enemies) { e.dead = false; e.hp = enemyHP; e.t.gameObject.SetActive(true); e.t.localScale = new Vector3(1.2f, 1.2f, 1f); e.wander = Random.insideUnitCircle.normalized; e.wanderTimer = Random.Range(1f, 3f); e.shootTimer = Random.Range(0f, enemyShootInterval); e.flashTimer = 0; if (e.r != null) e.r.color = new Color(0.85f, 0.35f, 0.25f); }
        foreach (var p in projs) if (p.t != null) Release(p.poolIdx); projs.Clear();
        foreach (var s in sparks) if (s.t != null) Release(s.poolIdx); sparks.Clear();
        shake = 0; hitStop = false; hitStopTimer = 0; hitStopCdTimer = 0;
    }

    void ResetTank(Tank tk, Vector3 pos)
    {
        tk.vel = Vector2.zero; tk.t.position = pos; tk.t.rotation = Quaternion.identity;
        tk.hp = playerMaxHP; tk.invuln = 0; tk.fireCd = 0; tk.shieldTimer = 0; tk.shieldCdTimer = 0;
        tk.downTimer = 0; tk.downed = false; tk.flashTimer = 0; tk.aim = Vector2.right;
        if (tk.r != null) tk.r.color = tk.baseColor;
        if (tk.shieldVis != null) tk.shieldVis.gameObject.SetActive(false);
    }

    // ─────────── LOOP ───────────
    void Update()
    {
        UpdateHitStop();
        float dt = hitStop ? 0f : Time.deltaTime;

        if (intro) { UpdateIntro(); UpdateCamera(); return; }

        if (finished) { restartTimer -= Time.unscaledDeltaTime; if (restartTimer <= 0) ResetRun(); UpdateCamera(); return; }

        elapsed += Time.deltaTime;
        if (elapsed >= sessionMaxTime) { finished = true; restartTimer = 5f; UpdateCamera(); return; }

        UpdateTank(p1, dt);
        UpdateTank(p2, dt);
        UpdateEnemies(dt);
        UpdateProjectiles(dt);
        UpdateSparks(dt);
        UpdatePOIs();
        UpdateCamera();
    }

    void UpdateIntro()
    {
        introTimer -= Time.unscaledDeltaTime;
        float t = 1f - Mathf.Clamp01(introTimer / introDuration);
        camCenter = Vector3.Lerp((p1Spawn + dungeonPos) * 0.5f, (p1.t.position + p2.t.position) * 0.5f, t);
        camSize = Mathf.Lerp(introCamOrtho, camMin, t);
        if (introTimer <= 0f) intro = false;
    }

    Vector2 MoveInput(Tank tk)
    {
        if (tk.isP1) return new Vector2((Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0), (Input.GetKey(KeyCode.W) ? 1 : 0) - (Input.GetKey(KeyCode.S) ? 1 : 0));
        return new Vector2((Input.GetKey(KeyCode.RightArrow) ? 1 : 0) - (Input.GetKey(KeyCode.LeftArrow) ? 1 : 0), (Input.GetKey(KeyCode.UpArrow) ? 1 : 0) - (Input.GetKey(KeyCode.DownArrow) ? 1 : 0));
    }

    void UpdateTank(Tank tk, float dt)
    {
        // HP bar follows tank
        tk.hpBar.position = tk.t.position + new Vector3(0, 1f, 0);
        tk.hpBar.localScale = new Vector3(1.2f * Mathf.Clamp01(tk.hp / playerMaxHP), 0.16f, 1f);

        if (tk.downed)
        {
            tk.downTimer -= dt;
            tk.r.color = (Mathf.FloorToInt(Time.time * 12f) % 2 == 0) ? new Color(0.3f, 0.3f, 0.3f, 0.5f) : new Color(0.6f, 0.6f, 0.6f, 0.5f);
            if (tk.downTimer <= 0) { tk.downed = false; tk.hp = 1; tk.invuln = 1f; }
            return;
        }

        Vector2 input = MoveInput(tk);
        if (input.sqrMagnitude > 1f) input.Normalize();
        tk.vel = Vector2.MoveTowards(tk.vel, input * moveSpeed, accel * dt);
        Vector3 p = tk.t.position + (Vector3)(tk.vel * dt);
        p.x = Mathf.Clamp(p.x, -worldHalfX, worldHalfX);
        p.y = Mathf.Clamp(p.y, -worldHalfY, worldHalfY);
        tk.t.position = p;
        ResolveObstacles(tk);

        // Aim: P1 = mouse; P2 = move-direction (FC mode, retain-last when stopped)
        if (tk.isP1)
        {
            Vector3 mw = cam.ScreenToWorldPoint(Input.mousePosition); mw.z = 0;
            Vector2 a = ((Vector2)(mw - tk.t.position)).normalized;
            if (a.sqrMagnitude > 0.001f) tk.aim = a;
        }
        else
        {
            if (input.sqrMagnitude > 0.01f) tk.aim = input.normalized;
        }
        tk.t.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(tk.aim.y, tk.aim.x) * Mathf.Rad2Deg);

        // Shoot
        tk.fireCd -= dt;
        bool shoot = tk.isP1 ? Input.GetMouseButton(0) : Input.GetKey(KeyCode.RightShift);
        if (shoot && tk.fireCd <= 0)
        {
            tk.fireCd = fireRate;
            SpawnPlayerProjectile(tk.t.position + (Vector3)(tk.aim * muzzleOffset), tk.aim * projectileSpeed);
            tk.vel -= tk.aim * recoil;
            SpawnSpark(tk.t.position + (Vector3)(tk.aim * muzzleOffset), tk.aim, new Color(1f, 0.85f, 0.3f), 3, 4f, 0.06f);
        }

        // Shield
        tk.shieldCdTimer -= dt;
        bool shieldDown = tk.isP1 ? Input.GetMouseButtonDown(1) : Input.GetKeyDown(KeyCode.RightControl);
        if (shieldDown && tk.shieldCdTimer <= 0 && tk.shieldTimer <= 0) { tk.shieldTimer = shieldDuration; tk.shieldCdTimer = shieldCooldown; }
        if (tk.shieldTimer > 0) { tk.shieldTimer -= dt; tk.shieldVis.position = tk.t.position; tk.shieldVis.gameObject.SetActive(true); }
        else if (tk.shieldVis != null) tk.shieldVis.gameObject.SetActive(false);

        // Invuln / hit-flash flicker
        tk.invuln -= dt;
        tk.flashTimer -= dt;
        if (tk.flashTimer > 0) tk.r.color = Color.white;
        else if (tk.invuln > 0 && Mathf.FloorToInt(tk.invuln * 16f) % 2 == 0) tk.r.color = new Color(1f, 0.4f, 0.4f);
        else tk.r.color = tk.baseColor;
    }

    void ResolveObstacles(Tank tk)
    {
        Vector3 p = tk.t.position;
        for (int i = 0; i < obstacles.Count; i++)
        {
            var o = obstacles[i];
            float dx = p.x - o.t.position.x, dy = p.y - o.t.position.y;
            float ox = (tankHalf + o.half.x) - Mathf.Abs(dx), oy = (tankHalf + o.half.y) - Mathf.Abs(dy);
            if (ox > 0f && oy > 0f) { if (ox < oy) p.x += (dx >= 0f ? 1f : -1f) * ox; else p.y += (dy >= 0f ? 1f : -1f) * oy; }
        }
        p.x = Mathf.Clamp(p.x, -worldHalfX, worldHalfX); p.y = Mathf.Clamp(p.y, -worldHalfY, worldHalfY);
        tk.t.position = p;
    }

    void UpdateEnemies(float dt)
    {
        Vector3 mid = (p1.t.position + p2.t.position) * 0.5f;
        for (int i = 0; i < enemies.Count; i++)
        {
            var e = enemies[i];
            if (e.dead) continue;
            // chase nearest tank
            Vector2 to1 = (Vector2)p1.t.position - (Vector2)e.t.position;
            Vector2 to2 = (Vector2)p2.t.position - (Vector2)e.t.position;
            float d1 = to1.magnitude, d2 = to2.magnitude;
            Vector2 toT; float d;
            if (d1 <= d2) { toT = to1; d = d1; } else { toT = to2; d = d2; }
            Vector2 dir;
            if (d < enemyChaseRange) dir = toT / (d > 0.01f ? d : 1f);
            else { e.wanderTimer -= dt; if (e.wanderTimer <= 0) { e.wander = Random.insideUnitCircle.normalized; e.wanderTimer = Random.Range(1.5f, 4f); } dir = e.wander; }
            Vector3 np = e.t.position + (Vector3)(dir * enemySpeed * dt);
            np.x = Mathf.Clamp(np.x, -worldHalfX, worldHalfX); np.y = Mathf.Clamp(np.y, -worldHalfY, worldHalfY);
            e.t.position = np;

            if (e.flashTimer > 0) { e.flashTimer -= dt; e.r.color = (e.flashTimer > 0) ? Color.white : new Color(0.85f, 0.35f, 0.25f); }

            // contact damage to either tank
            if (!p1.downed && p1.invuln <= 0 && d1 < enemyHalf + tankHalf) HitTank(p1);
            if (!p2.downed && p2.invuln <= 0 && d2 < enemyHalf + tankHalf) HitTank(p2);

            e.shootTimer -= dt;
            if (e.shootTimer <= 0 && d < enemyShootRange) { e.shootTimer = enemyShootInterval; SpawnEnemyProjectile(e.t.position, toT / (d > 0.01f ? d : 1f)); }
        }
    }

    void UpdatePOIs()
    {
        for (int i = 0; i < pois.Count; i++)
        {
            var p = pois[i];
            if (!p.visited)
            {
                bool hit = ((Vector2)(p.t.position - p1.t.position)).sqrMagnitude < 1.5f * 1.5f || ((Vector2)(p.t.position - p2.t.position)).sqrMagnitude < 1.5f * 1.5f;
                if (hit)
                {
                    p.visited = true; detoursMade++; p.beacon.gameObject.SetActive(false); p.t.localScale = new Vector3(0.4f, 0.4f, 1f);
                    if (p.heal) { p1.hp = Mathf.Min(playerMaxHP, p1.hp + 2); p2.hp = Mathf.Min(playerMaxHP, p2.hp + 2); }
                    SpawnSpark(p.t.position, Vector2.up, p.color, 8, 5f, 0.25f);
                }
                else { float s = 0.4f + 0.08f * Mathf.Sin(Time.time * 3f + i); p.beacon.localScale = new Vector3(s, 10f, 1f); }
            }
        }
        bool p1Done = ((Vector2)(dungeonPos - p1.t.position)).sqrMagnitude < 2.5f * 2.5f;
        bool p2Done = ((Vector2)(dungeonPos - p2.t.position)).sqrMagnitude < 2.5f * 2.5f;
        if (p1Done || p2Done) { finished = true; restartTimer = 5f; }
    }

    void UpdateProjectiles(float dt)
    {
        for (int i = projs.Count - 1; i >= 0; i--)
        {
            var p = projs[i];
            p.t.position += (Vector3)(p.v * dt);
            p.life -= dt;
            bool dead = p.life <= 0;

            if (!p.hostile)
            {
                if (!dead) for (int j = 0; j < enemies.Count; j++)
                    {
                        var e = enemies[j];
                        if (e.dead) continue;
                        if (((Vector2)(p.t.position - e.t.position)).sqrMagnitude < (enemyHalf + 0.2f) * (enemyHalf + 0.2f))
                        {
                            dead = true; e.hp -= p.dmg; e.flashTimer = 0.06f; HitStop(); shake = Mathf.Max(shake, shakeOnEnemyHit);
                            SpawnSpark(p.t.position, Vector2.up, new Color(1f, 0.6f, 0.2f), 4, 4f, 0.15f);
                            if (e.hp <= 0) KillEnemy(e);
                            break;
                        }
                    }
            }
            else
            {
                if (!dead) { if (ProjHitsTank(p, p1) || ProjHitsTank(p, p2)) dead = true; }
                if (!dead && (Mathf.Abs(p.t.position.x) > worldHalfX + 5f || Mathf.Abs(p.t.position.y) > worldHalfY + 5f)) dead = true;
            }
            if (dead) { if (p.t != null) Release(p.poolIdx); projs.RemoveAt(i); }
        }
    }

    bool ProjHitsTank(Proj p, Tank tk)
    {
        if (tk.downed) return false;
        if (((Vector2)(p.t.position - tk.t.position)).sqrMagnitude < (tankHalf + 0.15f) * (tankHalf + 0.15f))
        {
            if (tk.shieldTimer > 0) { SpawnSpark(p.t.position, Vector2.up, new Color(tk.baseColor.r, tk.baseColor.g, tk.baseColor.b), 4, 3f, 0.15f); return true; }
            if (tk.invuln <= 0) { HitTank(tk); return true; }
        }
        return false;
    }

    void UpdateSparks(float dt)
    {
        for (int i = sparks.Count - 1; i >= 0; i--)
        {
            var s = sparks[i];
            s.t.position += (Vector3)(s.v * dt); s.v *= (1f - 5f * dt); s.life -= dt;
            float k = Mathf.Max(0f, s.life / s.max); s.t.localScale = Vector3.one * (0.2f * k);
            if (s.r != null) s.r.color = new Color(s.r.color.r, s.r.color.g, s.r.color.b, k);
            if (s.life <= 0) { if (s.t != null) Release(s.poolIdx); sparks.RemoveAt(i); }
        }
    }

    // ─────────── EVENTS ───────────
    void SpawnPlayerProjectile(Vector3 pos, Vector2 vel)
    {
        var t = SpawnPooled(new Vector3(pos.x, pos.y, -0.2f), new Vector2(0.28f, 0.28f), new Color(0.9f, 0.9f, 0.3f), out int idx);
        projs.Add(new Proj { t = t, v = vel, life = projectileLife, hostile = false, dmg = projectileDamage, poolIdx = idx });
    }

    void SpawnEnemyProjectile(Vector3 pos, Vector2 dir)
    {
        var t = SpawnPooled(new Vector3(pos.x, pos.y, -0.2f), new Vector2(0.3f, 0.3f), new Color(1f, 0.45f, 0.2f), out int idx);
        projs.Add(new Proj { t = t, v = dir * enemyBulletSpeed, life = enemyBulletLife, hostile = true, dmg = 1f, poolIdx = idx });
    }

    void SpawnSpark(Vector3 at, Vector2 bias, Color c, int count, float speed, float life)
    {
        for (int i = 0; i < count; i++)
        {
            float ang = Random.Range(0f, Mathf.PI * 2f);
            Vector2 v = (bias.normalized + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang))) * Random.Range(speed * 0.4f, speed);
            var t = SpawnPooled(new Vector3(at.x, at.y, -0.3f), new Vector2(0.2f, 0.2f), c, out int idx);
            sparks.Add(new Spark { t = t, v = v, life = life, max = life, r = t.GetComponent<SpriteRenderer>(), poolIdx = idx });
        }
    }

    void KillEnemy(Enemy e)
    {
        e.dead = true; e.t.gameObject.SetActive(false); enemiesKilled++;
        shake = Mathf.Max(shake, shakeOnEnemyKill);
        SpawnSpark(e.t.position, Vector2.up, new Color(1f, 0.5f, 0.2f), sparkCount + 4, 6f, 0.3f);
    }

    void HitTank(Tank tk)
    {
        if (tk.downed) return;
        tk.hp -= 1; tk.invuln = playerInvuln; tk.flashTimer = 0.08f;
        shake = Mathf.Max(shake, shakeOnTankHit);
        SpawnSpark(tk.t.position, Vector2.up, new Color(1f, 0.3f, 0.3f), sparkCount, 5f, 0.3f);
        if (tk.hp <= 0) { tk.downed = true; tk.downTimer = downedReviveTime; shake = Mathf.Max(shake, 0.4f); }
        if (p1.downed && p2.downed) { died = true; finished = true; restartTimer = 4f; }
    }

    // ─────────── FEEL / CAMERA ───────────
    void HitStop() { if (hitStopCdTimer > 0f) return; hitStop = true; hitStopTimer = hitStopDuration; hitStopCdTimer = hitStopCooldown; }
    void UpdateHitStop() { hitStopCdTimer -= Time.unscaledDeltaTime; if (hitStop) { hitStopTimer -= Time.unscaledDeltaTime; if (hitStopTimer <= 0) hitStop = false; } }

    void UpdateCamera()
    {
        shake = Mathf.MoveTowards(shake, 0f, shakeDecay * Time.unscaledDeltaTime);
        Vector3 shakeOff = (Vector3)Random.insideUnitCircle * shake;

        if (!intro)
        {
            Vector3 mid = (p1.t.position + p2.t.position) * 0.5f;
            float dx = Mathf.Abs(p1.t.position.x - p2.t.position.x);
            float dy = Mathf.Abs(p1.t.position.y - p2.t.position.y);
            float aspect = cam.aspect;
            float sizeFromY = dy * 0.5f + camMargin;
            float sizeFromX = (dx * 0.5f + camMargin) / aspect;
            float targetSize = Mathf.Clamp(Mathf.Max(sizeFromY, sizeFromX, camMin), camMin, camMax);
            float pt = 1f - Mathf.Exp(-camPosLerp * Time.deltaTime);
            float st = 1f - Mathf.Exp(-camSizeLerp * Time.deltaTime);
            camCenter = Vector3.Lerp(camCenter, mid, pt);
            camSize = Mathf.Lerp(camSize, targetSize, st);
        }
        cam.orthographicSize = camSize;
        cam.transform.position = new Vector3(camCenter.x + shakeOff.x, camCenter.y + shakeOff.y, -10f);
    }

    // ─────────── UI ───────────
    void OnGUI()
    {
        var s = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold };
        s.normal.textColor = Color.white;
        float dist = Mathf.Min(Vector2.Distance(p1.t.position, dungeonPos), Vector2.Distance(p2.t.position, dungeonPos));
        GUI.Label(new Rect(20, 20, 1100, 30), $"P1 HP {Mathf.Max(0, p1.hp)}  ·  P2 HP {Mathf.Max(0, p2.hp)}  ·  Kills {enemiesKilled}/{enemies.Count}  ·  Scrap {detoursMade}/{pois.Count}  ·  Dungeon {dist:0}m  ·  {Mathf.Max(0, sessionMaxTime - elapsed):0}s");
        s.fontSize = 18;
        GUI.Label(new Rect(20, 44, 1100, 26), "P1: WASD + mouse + L-click shoot + R-click shield   |   P2: arrows + RShift shoot + RCtrl shield");
        s.fontSize = 15; s.fontStyle = FontStyle.Normal; s.normal.textColor = new Color(0.8f, 0.8f, 0.8f);
        GUI.Label(new Rect(20, 70, 1100, 20), "yellow/blue = +HP  ·  red = dungeon(goal)  ·  reach it together or solo");

        DrawMinimap();
        DrawLowHPVignette();

        if (intro)
        {
            float alpha = Mathf.Clamp01(introTimer / 1.5f);
            var t1 = new GUIStyle(GUI.skin.label) { fontSize = 88, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            t1.normal.textColor = new Color(1f, 0.85f, 0.3f, alpha);
            GUI.Label(new Rect(0, Screen.height / 2 - 80, Screen.width, 100), "TWO-TANK STRIKE", t1);
            var t2 = new GUIStyle(GUI.skin.label) { fontSize = 30, fontStyle = FontStyle.Italic, alignment = TextAnchor.MiddleCenter };
            t2.normal.textColor = new Color(0.85f, 0.85f, 0.85f, alpha);
            GUI.Label(new Rect(0, Screen.height / 2 + 20, Screen.width, 40), "Two tanks  ·  Cross the wastes  ·  Reach the dungeon", t2);
            var t3 = new GUIStyle(GUI.skin.label) { fontSize = 20, alignment = TextAnchor.MiddleCenter };
            t3.normal.textColor = new Color(0.6f, 0.8f, 0.6f, alpha * 0.9f);
            GUI.Label(new Rect(0, Screen.height / 2 + 60, Screen.width, 30), "Drive east — together or alone", t3);
        }

        if (finished && !intro)
        {
            var f = new GUIStyle(GUI.skin.label) { fontSize = 44, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            if (died) { f.normal.textColor = new Color(0.8f, 0.05f, 0.05f); GUI.Label(new Rect(0, Screen.height / 2 - 60, Screen.width, 60), "BOTH DOWNED", f); }
            else { bool timedOut = elapsed >= sessionMaxTime; f.normal.textColor = timedOut ? new Color(1f, 0.5f, 0.2f) : new Color(0.4f, 1f, 0.4f); GUI.Label(new Rect(0, Screen.height / 2 - 60, Screen.width, 60), timedOut ? "TIME UP" : "REACHED DUNGEON", f); }
            f.fontSize = 24; f.normal.textColor = Color.white;
            GUI.Label(new Rect(0, Screen.height / 2 + 10, Screen.width, 40), $"Kills {enemiesKilled}  ·  Scrap {detoursMade}/{pois.Count}  ·  Time {elapsed:0}s  ·  restarting...", f);
        }
    }

    void DrawLowHPVignette()
    {
        float low = 0f;
        if (!p1.downed && p1.hp > 0 && p1.hp <= 2) low = Mathf.Max(low, 1f - (p1.hp / 2f));
        if (!p2.downed && p2.hp > 0 && p2.hp <= 2) low = Mathf.Max(low, 1f - (p2.hp / 2f));
        if (low <= 0f) return;
        Color c = new Color(0.6f, 0.05f, 0.05f, 0.28f * low * (0.7f + 0.3f * Mathf.Sin(Time.time * 6f)));
        GUI.color = c;
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    void DrawMinimap()
    {
        float mmW = 240f, mmH = 144f;
        float mx = Screen.width - mmW - 20f, my = 20f;
        float scaleX = mmW / (worldHalfX * 2f), scaleY = mmH / (worldHalfY * 2f);

        GUI.color = new Color(0, 0, 0, 0.55f);
        GUI.Box(new Rect(mx - 2, my - 2, mmW + 4, mmH + 4), "");
        GUI.color = Color.white;

        foreach (var p in pois) { float px = mx + (p.t.position.x + worldHalfX) * scaleX, py = my + (worldHalfY - p.t.position.y) * scaleY; GUI.color = p.visited ? new Color(p.color.r, p.color.g, p.color.b, 0.25f) : p.color; DrawDot(px, py, 3.5f); }
        foreach (var e in enemies) { if (e.dead) continue; float px = mx + (e.t.position.x + worldHalfX) * scaleX, py = my + (worldHalfY - e.t.position.y) * scaleY; GUI.color = new Color(0.95f, 0.4f, 0.3f); DrawDot(px, py, 2.5f); }
        { float px = mx + (dungeonPos.x + worldHalfX) * scaleX, py = my + (worldHalfY - dungeonPos.y) * scaleY; GUI.color = new Color(1f, 0.25f, 0.2f); DrawDot(px, py, 6f); }
        GUI.color = new Color(0.3f, 0.9f, 0.35f); DrawDot(mx + (p1.t.position.x + worldHalfX) * scaleX, my + (worldHalfY - p1.t.position.y) * scaleY, 4f);
        GUI.color = new Color(0.3f, 0.85f, 0.95f); DrawDot(mx + (p2.t.position.x + worldHalfX) * scaleX, my + (worldHalfY - p2.t.position.y) * scaleY, 4f);
        GUI.color = Color.white;
    }

    void DrawDot(float cx, float cy, float r) { GUI.DrawTexture(new Rect(cx - r, cy - r, r * 2, r * 2), Texture2D.whiteTexture, ScaleMode.StretchToFill, true); }
}
