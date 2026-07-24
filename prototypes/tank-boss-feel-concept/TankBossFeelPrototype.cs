// PROTOTYPE - NOT FOR PRODUCTION
// Question: Is agile-arcade tank combat (drive/aim/shoot/dodge + juice) vs a
//           single telegraphed boss intrinsically satisfying enough to retry?
// Date: 2026-07-15
//
// Self-bootstrapping: attach this ONE script to a single empty GameObject in a
// Unity 2D scene and press Play. It builds the arena, tank, boss, beam, HUD,
// projectiles and particles entirely in code — no manual scene setup, no assets.
// Uses the legacy Input Manager (default in Unity 2022.3, no package needed).
// Tweak every number in the TUNING region below — feel is the point.

using UnityEngine;
using System.Collections.Generic;

public class TankBossFeelPrototype : MonoBehaviour
{
    // ───────────────────────── TUNING (tweak freely) ─────────────────────────
    [Header("Player")]
    public float moveSpeed = 9f;
    public float accel = 60f;            // velocity smoothing (higher = snappier)
    public float fireRate = 0.11f;       // seconds between shots
    public float projectileSpeed = 17f;
    public float projectileLife = 1.2f;
    public float projectileDamage = 6f;
    public int playerMaxHP = 3;
    public float playerInvuln = 1.0f;    // i-frames after a hit
    public float muzzleOffset = 0.7f;
    public float recoil = 0.25f;        // knockback on shoot (feel)

    [Header("Boss")]
    public float bossMaxHP = 1000f;
    public float bossSpeed = 2.2f;      // slow drift toward player
    public float attackCooldown = 2.0f;
    public float telegraphTime = 0.85f;  // warning line before the beam
    public float beamActiveTime = 0.35f;// beam is live/damaging
    public float beamRange = 30f;
    public float beamHalfWidth = 0.35f; // hit width

    [Header("Boss — bullet hell (弹幕)")]
    public float bulletDuration = 1.4f;  // how long a bullet burst lasts
    public float bulletInterval = 0.16f;// time between rings
    public int   bulletCount = 12;       // projectiles per ring
    public float bulletSpeed = 5f;      // slow, dodgeable
    public float bulletLife = 2.6f;
    public float bulletSpiralStep = 14f;// degrees rotated per ring (→ spiral)

    [Header("Boss — curving bullets (转圈弹幕, 转圈扩散)")]
    public float curvingDuration = 2.0f;  // how long a curving burst lasts
    public float curvingInterval = 0.25f;// time between curving rings
    public int   curvingCount = 8;        // projectiles per ring
    public float curvingSpeed = 4f;       // slower so the curve is visible
    public float curvingLife = 30f;       // high — they die by leaving the arena, not by timer
    public float curvingAngVel = 80f;     // deg/s — how sharply they curve (→ circular path)
    public float curvingGrow = 0.7f;      // speed growth/s — >0 = expanding spiral (扩散) until off-arena
    public float curvingSpiralStep = 25f;// degrees rotated per ring

    [Header("Player shield (right-click)")]
    public float shieldDuration = 1.2f; // 0.3–3s range; tune freely
    public float shieldCooldown = 3f;

    [Header("Juice")]
    public float shakeOnBossHit = 0.12f;
    public float shakeOnPlayerHit = 0.35f;
    public float shakeOnBeamFire = 0.18f;
    public float shakeDecay = 6f;
    public float hitStopDuration = 0.05f; // real-time freeze on boss hit
    public float hitStopCooldown = 0.3f;  // min seconds between hit-stops (prevents rapid-fire freeze-spam)
    public int sparkCount = 6;

    [Header("Arena")]
    public float arenaHalf = 16f;        // square arena half-size (bigger = more room to dodge)

    [Header("Camera (dynamic zoom — fits player + boss)")]
    public bool dynamicZoom = true;
    public float cameraMinSize = 7f;    // max zoom-in (close)
    public float cameraMaxSize = 18f;   // max zoom-out (far apart)
    public float cameraMargin = 3.5f;   // extra space around the fit
    public float cameraPosLerp = 4f;    // position smoothing
    public float cameraSizeLerp = 3f;   // zoom smoothing

    // ───────────────────────── STATE ─────────────────────────
    Camera cam;
    Sprite whiteSprite;
    Transform player, boss, beam, hpBarFill, hpBarBg, shieldVis;
    SpriteRenderer playerRend, bossRend, beamRend;
    Vector3 camCenter;
    float camSize;
    Vector2 playerVel, beamDir;
    float playerHP, invulnTimer, fireCooldown, bossHP, bossFlash;
    float bTimer, shake, hitStopTimer, hitStopCdTimer;
    float shieldTimer, shieldCooldownTimer, bFireTimer, spiralAngle, curvingSpiralAngle;
    bool hitStop, won, lost;
    int attackIndex = 0;
    float winTimer, lostTimer;

    enum BState { Idle, Telegraph, Fire, Bullets, BulletsCurving }
    BState bState = BState.Idle;

    List<Proj> projs = new List<Proj>();
    List<Spark> sparks = new List<Spark>();

    // Object pool — reuses SpriteRenderer quads so we don't new/Destroy every shot
    // (that per-shot allocation was the stutter). All bullets/sparks share whiteSprite.
    List<Transform> pool = new List<Transform>();
    Stack<int> free = new Stack<int>();
    const int PoolSize = 500;

    class Proj  { public Transform t; public Vector2 v; public float life; public bool hostile; public float dmg; public float angVel; public float grow; public int poolIdx; }
    class Spark { public Transform t; public Vector2 v; public float life, max; public SpriteRenderer r; public int poolIdx; }

    // ───────────────────────── BUILD ─────────────────────────
    void Awake() { BuildScene(); ResetMatch(); }

    void BuildScene()
    {
        cam = Camera.main;
        if (cam == null) { var g = new GameObject("Main Camera"); cam = g.AddComponent<Camera>(); g.tag = "MainCamera"; }
        cam.orthographic = true;
        cam.orthographicSize = arenaHalf + 1f;
        cam.transform.position = new Vector3(0, 0, -10);
        cam.backgroundColor = new Color(0.06f, 0.07f, 0.09f);

        whiteSprite = MakeWhiteSprite();
        InitPool(PoolSize);

        MakeSpriteObj("Floor", new Vector3(0, 0, 5), new Vector2(arenaHalf * 2, arenaHalf * 2), new Color(0.12f, 0.13f, 0.16f));
        float w = 0.3f;
        MakeSpriteObj("WallT", new Vector3(0, arenaHalf + w / 2, 4), new Vector2(arenaHalf * 2 + w * 2, w), new Color(0.25f, 0.27f, 0.32f));
        MakeSpriteObj("WallB", new Vector3(0, -arenaHalf - w / 2, 4), new Vector2(arenaHalf * 2 + w * 2, w), new Color(0.25f, 0.27f, 0.32f));
        MakeSpriteObj("WallL", new Vector3(-arenaHalf - w / 2, 0, 4), new Vector2(w, arenaHalf * 2), new Color(0.25f, 0.27f, 0.32f));
        MakeSpriteObj("WallR", new Vector3(arenaHalf + w / 2, 0, 4), new Vector2(w, arenaHalf * 2), new Color(0.25f, 0.27f, 0.32f));

        // Player tank (green) + barrel child
        var playerGo = MakeSpriteObj("Player", new Vector3(-4, 0, 0), new Vector2(1.1f, 1.1f), new Color(0.3f, 0.8f, 0.35f));
        player = playerGo.transform;
        playerRend = playerGo.GetComponent<SpriteRenderer>();
        var barrel = MakeSpriteObj("Barrel", new Vector3(0.55f, 0, -0.1f), new Vector2(0.8f, 0.22f), new Color(0.2f, 0.6f, 0.25f));
        barrel.transform.SetParent(player, false);

        // Boss (red, bigger)
        var bossGo = MakeSpriteObj("Boss", new Vector3(4, 0, 0), new Vector2(2.2f, 2.2f), new Color(0.85f, 0.2f, 0.25f));
        boss = bossGo.transform;
        bossRend = bossGo.GetComponent<SpriteRenderer>();

        // Beam (hidden until telegraph)
        var beamGo = MakeSpriteObj("Beam", new Vector3(0, 0, -0.05f), new Vector2(beamRange, beamHalfWidth * 2), new Color(1f, 0.3f, 0.2f, 0.25f));
        beam = beamGo.transform;
        beamRend = beamGo.GetComponent<SpriteRenderer>();
        beam.gameObject.SetActive(false);

        // Boss HP bar (top of screen — repositioned each frame to track the camera)
        hpBarBg = MakeSpriteObj("HPBg", new Vector3(0, arenaHalf + 0.6f, 0), new Vector2(8f, 0.5f), new Color(0.15f, 0.15f, 0.15f)).transform;
        hpBarFill = MakeSpriteObj("HPFill", new Vector3(-4f + 0.04f, arenaHalf + 0.6f, -0.1f), new Vector2(7.92f, 0.42f), new Color(0.9f, 0.25f, 0.2f)).transform;

        camCenter = Vector3.zero;
        camSize = cam.orthographicSize;

        // Player shield visual — circular energy bubble (hidden until triggered)
        var shieldGo = new GameObject("Shield");
        shieldGo.transform.position = new Vector3(0, 0, -0.15f);
        var shieldSr = shieldGo.AddComponent<SpriteRenderer>();
        shieldSr.sprite = MakeCircleSprite(64, 30f, 23f);
        shieldSr.color = new Color(0.3f, 0.8f, 1f, 0.55f);
        shieldSr.sortingOrder = 2;
        shieldGo.transform.localScale = new Vector3(2.0f, 2.0f, 1f);
        shieldVis = shieldGo.transform;
        shieldVis.gameObject.SetActive(false);
    }

    Sprite MakeWhiteSprite()
    {
        var tex = new Texture2D(8, 8) { filterMode = FilterMode.Point };
        var cols = new Color[64];
        for (int i = 0; i < 64; i++) cols[i] = Color.white;
        tex.SetPixels(cols); tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 8f);
    }

    // Procedural hollow-circle sprite (white ring, alpha outside = 0). Tinted by SpriteRenderer.color.
    Sprite MakeCircleSprite(int size, float rOuter, float rInner)
    {
        var tex = new Texture2D(size, size) { filterMode = FilterMode.Bilinear };
        var cols = new Color[size * size];
        float c = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = x - c, dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = 0f;
                if (d <= rOuter && d >= rInner) a = 1f;                                  // solid ring
                else if (d > rOuter && d <= rOuter + 1f) a = rOuter + 1f - d;            // soft outer edge
                else if (d < rInner && d >= rInner - 1f) a = d - (rInner - 1f);          // soft inner edge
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

    // ───────────────────────── OBJECT POOL ─────────────────────────
    void InitPool(int n)
    {
        for (int i = 0; i < n; i++)
        {
            var go = new GameObject("Pooled");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = whiteSprite;
            go.SetActive(false);
            pool.Add(go.transform);
            free.Push(i);
        }
    }

    Transform SpawnPooled(Vector3 pos, Vector2 size, Color color, out int idx)
    {
        if (free.Count > 0)
        {
            idx = free.Pop();
        }
        else
        {
            // Pool exhausted — grow (rare; safer than stealing a live object)
            var go = new GameObject("Pooled");
            var gsr = go.AddComponent<SpriteRenderer>();
            gsr.sprite = whiteSprite;
            idx = pool.Count;
            pool.Add(go.transform);
        }
        var t = pool[idx];
        t.gameObject.SetActive(true);
        t.position = pos;
        t.localScale = new Vector3(size.x, size.y, 1f);
        var sr = t.GetComponent<SpriteRenderer>();
        sr.color = color;
        sr.sortingOrder = Mathf.RoundToInt(-pos.z * 10f);
        return t;
    }

    void Release(int idx)
    {
        if (idx >= 0 && idx < pool.Count && pool[idx] != null)
            pool[idx].gameObject.SetActive(false);
        free.Push(idx);
    }

    void ResetMatch()
    {
        playerHP = playerMaxHP; invulnTimer = 0; fireCooldown = 0; playerVel = Vector2.zero;
        player.position = new Vector3(-4, 0, 0);
        bossHP = bossMaxHP; boss.position = new Vector3(4, 0, 0);
        bState = BState.Idle; bTimer = attackCooldown;
        attackIndex = 0; bFireTimer = 0; spiralAngle = 0; curvingSpiralAngle = 0;
        beam.gameObject.SetActive(false);
        shieldTimer = 0; shieldCooldownTimer = 0;
        if (shieldVis != null) shieldVis.gameObject.SetActive(false);
        won = false; lost = false; winTimer = 0; lostTimer = 0; bossFlash = 0;
        foreach (var p in projs) if (p.t != null) Release(p.poolIdx);
        projs.Clear();
        foreach (var s in sparks) if (s.t != null) Release(s.poolIdx);
        sparks.Clear();
    }

    // ───────────────────────── LOOP ─────────────────────────
    void Update()
    {
        UpdateHitStop();
        float dt = hitStop ? 0f : Time.deltaTime;

        if (won)   { winTimer  -= Time.unscaledDeltaTime; UpdateCamera(dt); if (winTimer  <= 0) ResetMatch(); return; }
        if (lost)  { lostTimer -= Time.unscaledDeltaTime; UpdateCamera(dt); if (lostTimer <= 0) ResetMatch(); return; }

        UpdatePlayer(dt);
        UpdateBoss(dt);
        UpdateProjectiles(dt);
        UpdateSparks(dt);
        UpdateCamera(dt);
        UpdateHPBar();
    }

    void UpdatePlayer(float dt)
    {
        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (input.sqrMagnitude > 1f) input.Normalize();
        playerVel = Vector2.MoveTowards(playerVel, input * moveSpeed, accel * dt);
        Vector3 p = player.position + (Vector3)(playerVel * dt);
        p.x = Mathf.Clamp(p.x, -arenaHalf, arenaHalf);
        p.y = Mathf.Clamp(p.y, -arenaHalf, arenaHalf);
        player.position = p;

        // Aim toward mouse
        Vector3 mw = cam.ScreenToWorldPoint(Input.mousePosition); mw.z = 0;
        Vector2 aim = ((Vector2)(mw - player.position)).normalized;
        if (aim.sqrMagnitude > 0.001f)
            player.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg);

        // Shoot (hold left mouse)
        fireCooldown -= dt;
        if (Input.GetMouseButton(0) && fireCooldown <= 0)
        {
            fireCooldown = fireRate;
            SpawnProjectile(player.position + (Vector3)(aim * muzzleOffset), aim * projectileSpeed);
            playerVel -= aim * recoil;                       // recoil = part of the feel
            SpawnSpark(player.position + (Vector3)(aim * muzzleOffset), aim, Color.yellow, 3, 4f, 0.06f);
        }

        // Invuln flicker (red while i-frames active)
        invulnTimer -= dt;
        playerRend.color = (invulnTimer > 0 && Mathf.FloorToInt(invulnTimer * 16f) % 2 == 0)
            ? new Color(1f, 0.4f, 0.4f)
            : new Color(0.3f, 0.8f, 0.35f);

        // Shield (right-click) — brief block, stops beam + eats bullets while active
        shieldCooldownTimer -= dt;
        if (Input.GetMouseButtonDown(1) && shieldCooldownTimer <= 0 && shieldTimer <= 0)
        {
            shieldTimer = shieldDuration;
            shieldCooldownTimer = shieldCooldown;
            SpawnSpark(player.position, Vector2.up, new Color(0.3f, 0.8f, 1f), 6, 4f, 0.2f);
        }
        if (shieldTimer > 0)
        {
            shieldTimer -= dt;
            shieldVis.position = player.position;
            shieldVis.gameObject.SetActive(true);
        }
        else if (shieldVis != null)
        {
            shieldVis.gameObject.SetActive(false);
        }
    }

    void UpdateBoss(float dt)
    {
        if (bossHP <= 0) return;
        bTimer -= dt;

        if (bState == BState.Idle)
        {
            Vector2 dir = (player.position - boss.position); dir.Normalize();
            Vector3 bp = boss.position + (Vector3)(dir * bossSpeed * dt);
            bp.x = Mathf.Clamp(bp.x, -arenaHalf, arenaHalf);
            bp.y = Mathf.Clamp(bp.y, -arenaHalf, arenaHalf);
            boss.position = bp;

            if (bTimer <= 0)
            {
                if (attackIndex == 0)
                {
                    beamDir = ((Vector2)(player.position - boss.position)).normalized;
                    beam.gameObject.SetActive(true);
                    beam.position = boss.position + (Vector3)(beamDir * beamRange * 0.5f);
                    beam.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(beamDir.y, beamDir.x) * Mathf.Rad2Deg);
                    beamRend.color = new Color(1f, 0.2f, 0.15f, 0.3f);
                    bState = BState.Telegraph; bTimer = telegraphTime;
                }
                else if (attackIndex == 1)
                {
                    // Bullet-hell burst: rings of projectiles, spiraling (straight)
                    bState = BState.Bullets; bTimer = bulletDuration; bFireTimer = 0f;
                    spiralAngle = Mathf.Atan2((player.position - boss.position).y, (player.position - boss.position).x) * Mathf.Rad2Deg;
                }
                else
                {
                    // Curving bullets: projectiles trace circular arcs (转圈轨迹)
                    bState = BState.BulletsCurving; bTimer = curvingDuration; bFireTimer = 0f;
                    curvingSpiralAngle = Mathf.Atan2((player.position - boss.position).y, (player.position - boss.position).x) * Mathf.Rad2Deg;
                }
                attackIndex = (attackIndex + 1) % 3;
            }
        }
        else if (bState == BState.Telegraph)
        {
            beamRend.color = Color.Lerp(beamRend.color, new Color(1f, 0.25f, 0.15f, 0.55f), dt * 10f);
            if (bTimer <= 0)
            {
                beamRend.color = new Color(1f, 0.85f, 0.25f, 0.85f);
                bState = BState.Fire; bTimer = beamActiveTime;
                shake = Mathf.Max(shake, shakeOnBeamFire);
            }
        }
        else if (bState == BState.Fire)
        {
            if (shieldTimer <= 0 && invulnTimer <= 0)
            {
                Vector2 toP = (Vector2)player.position - (Vector2)boss.position;
                float along = Vector2.Dot(toP, beamDir);
                if (along > 0f && along < beamRange)
                {
                    Vector2 closest = (Vector2)boss.position + beamDir * along;
                    if (((Vector2)player.position - closest).sqrMagnitude < beamHalfWidth * beamHalfWidth)
                        HitPlayer();
                }
            }
            if (bTimer <= 0) { beam.gameObject.SetActive(false); bState = BState.Idle; bTimer = attackCooldown; }
        }
        else if (bState == BState.Bullets)
        {
            bFireTimer -= dt;
            if (bFireTimer <= 0f)
            {
                bFireTimer = bulletInterval;
                FireRing();
            }
            if (bTimer <= 0f) { bState = BState.Idle; bTimer = attackCooldown; }
        }
        else if (bState == BState.BulletsCurving)
        {
            bFireTimer -= dt;
            if (bFireTimer <= 0f)
            {
                bFireTimer = curvingInterval;
                FireCurvingBurst();
            }
            if (bTimer <= 0f) { bState = BState.Idle; bTimer = attackCooldown; }
        }

        // Hit-flash
        bossFlash -= dt;
        bossRend.color = (bossFlash > 0) ? Color.white : new Color(0.85f, 0.2f, 0.25f);
    }

    void UpdateProjectiles(float dt)
    {
        for (int i = projs.Count - 1; i >= 0; i--)
        {
            var p = projs[i];
            if (p.angVel != 0f)
            {
                // Curve the projectile's velocity → circular/arc trajectory (转圈)
                float r = p.angVel * Mathf.Deg2Rad * dt;
                float c = Mathf.Cos(r), si = Mathf.Sin(r);
                p.v = new Vector2(p.v.x * c - p.v.y * si, p.v.x * si + p.v.y * c);
            }
            if (p.grow != 0f)
            {
                // Expand outward → spiral grows until the bullet leaves the arena (扩散)
                p.v *= (1f + p.grow * dt);
            }
            p.t.position += (Vector3)(p.v * dt);
            p.life -= dt;
            bool dead = p.life <= 0;

            if (!p.hostile)
            {
                // Player projectile → hits boss
                if (!dead && bossHP > 0 && ((Vector2)(p.t.position - boss.position)).sqrMagnitude < 1.1f * 1.1f)
                { dead = true; DamageBoss(p.t.position); }
            }
            else
            {
                // Boss projectile → hits player (shield eats it, i-frames let it pass)
                if (!dead && ((Vector2)(p.t.position - player.position)).sqrMagnitude < 0.7f * 0.7f)
                {
                    if (shieldTimer > 0f)
                    {
                        dead = true;
                        SpawnSpark(p.t.position, Vector2.up, new Color(0.3f, 0.8f, 1f), 4, 3f, 0.15f);
                    }
                    else if (invulnTimer <= 0f)
                    {
                        dead = true;
                        HitPlayer();
                    }
                }
                if (!dead && (Mathf.Abs(p.t.position.x) > arenaHalf + 4f || Mathf.Abs(p.t.position.y) > arenaHalf + 4f))
                    dead = true;
            }
            if (dead) { if (p.t != null) Release(p.poolIdx); projs.RemoveAt(i); }
        }
    }

    void UpdateSparks(float dt)
    {
        for (int i = sparks.Count - 1; i >= 0; i--)
        {
            var s = sparks[i];
            s.t.position += (Vector3)(s.v * dt);
            s.v *= (1f - 5f * dt);
            s.life -= dt;
            float k = Mathf.Max(0f, s.life / s.max);
            s.t.localScale = Vector3.one * (0.2f * k);
            if (s.r != null) s.r.color = new Color(s.r.color.r, s.r.color.g, s.r.color.b, k);
            if (s.life <= 0) { if (s.t != null) Release(s.poolIdx); sparks.RemoveAt(i); }
        }
    }

    // ───────────────────────── EVENTS ─────────────────────────
    void SpawnProjectile(Vector3 pos, Vector2 vel)
    {
        var t = SpawnPooled(new Vector3(pos.x, pos.y, -0.2f), new Vector2(0.28f, 0.28f), new Color(0.9f, 0.9f, 0.3f), out int idx);
        projs.Add(new Proj { t = t, v = vel, life = projectileLife, hostile = false, dmg = projectileDamage, poolIdx = idx });
    }

    void FireRing()  // boss bullet-hell: a ring of projectiles, spiraling each burst
    {
        float baseAng = spiralAngle * Mathf.Deg2Rad;
        for (int i = 0; i < bulletCount; i++)
        {
            float a = baseAng + i * (Mathf.PI * 2f / bulletCount);
            Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            var t = SpawnPooled(new Vector3(boss.position.x, boss.position.y, -0.2f), new Vector2(0.3f, 0.3f), new Color(1f, 0.55f, 0.2f), out int idx);
            projs.Add(new Proj { t = t, v = d * bulletSpeed, life = bulletLife, hostile = true, dmg = 1f, poolIdx = idx });
        }
        spiralAngle += bulletSpiralStep;
        shake = Mathf.Max(shake, shakeOnBeamFire * 0.5f);
    }

    void FireCurvingBurst()  // boss: bullets that spiral outward (转圈扩散) — they expand until they leave the arena
    {
        float baseAng = curvingSpiralAngle * Mathf.Deg2Rad;
        for (int i = 0; i < curvingCount; i++)
        {
            float a = baseAng + i * (Mathf.PI * 2f / curvingCount);
            Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            var t = SpawnPooled(new Vector3(boss.position.x, boss.position.y, -0.2f), new Vector2(0.32f, 0.32f), new Color(0.9f, 0.35f, 0.95f), out int idx); // purple — distinct from orange straight bullets
            projs.Add(new Proj { t = t, v = d * curvingSpeed, life = curvingLife, hostile = true, dmg = 1f, angVel = curvingAngVel, grow = curvingGrow, poolIdx = idx });
        }
        curvingSpiralAngle += curvingSpiralStep;
        shake = Mathf.Max(shake, shakeOnBeamFire * 0.5f);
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

    void DamageBoss(Vector3 at)
    {
        bossHP -= projectileDamage;
        bossFlash = 0.05f;
        HitStop();
        shake = Mathf.Max(shake, shakeOnBossHit);
        SpawnSpark(at, Vector2.up, new Color(1f, 0.6f, 0.2f), sparkCount, 6f, 0.25f);
        if (bossHP <= 0) { won = true; winTimer = 2.2f; shake = Mathf.Max(shake, 0.4f); }
    }

    void HitPlayer()
    {
        playerHP -= 1;
        invulnTimer = playerInvuln;
        shake = Mathf.Max(shake, shakeOnPlayerHit);
        SpawnSpark(player.position, Vector2.up, new Color(1f, 0.3f, 0.3f), sparkCount, 5f, 0.3f);
        if (playerHP <= 0) { lost = true; lostTimer = 3.0f; shake = Mathf.Max(shake, 0.4f); }
    }

    // ───────────────────────── FEEL HELPERS ─────────────────────────
    void HitStop()
    {
        if (hitStopCdTimer > 0f) return;   // rate-limit: rapid-fire hits don't retrigger the freeze
        hitStop = true; hitStopTimer = hitStopDuration; hitStopCdTimer = hitStopCooldown;
    }
    void UpdateHitStop()
    {
        hitStopCdTimer -= Time.unscaledDeltaTime;
        if (hitStop)
        {
            hitStopTimer -= Time.unscaledDeltaTime;
            if (hitStopTimer <= 0) hitStop = false;
        }
    }

    void UpdateCamera(float dt)
    {
        // Screen shake (decays in real time, layered on top of framing)
        shake = Mathf.MoveTowards(shake, 0f, shakeDecay * Time.unscaledDeltaTime);
        Vector3 shakeOff = (Vector3)Random.insideUnitCircle * shake;

        Vector3 targetCenter = Vector3.zero;
        float targetSize = arenaHalf + 1f;

        if (dynamicZoom && player != null && boss != null)
        {
            // Frame both player + boss: center on midpoint, zoom to fit their distance.
            targetCenter = (player.position + boss.position) * 0.5f;
            float dx = Mathf.Abs(player.position.x - boss.position.x);
            float dy = Mathf.Abs(player.position.y - boss.position.y);
            float aspect = cam.aspect;
            float sizeFromY = dy * 0.5f + cameraMargin;
            float sizeFromX = (dx * 0.5f + cameraMargin) / aspect;
            targetSize = Mathf.Clamp(Mathf.Max(sizeFromY, sizeFromX), cameraMinSize, cameraMaxSize);

            // Keep the arena filling the frame when possible (don't drift past the walls).
            float halfW = targetSize * aspect;
            float halfH = targetSize;
            targetCenter.x = (halfW < arenaHalf) ? Mathf.Clamp(targetCenter.x, -arenaHalf + halfW, arenaHalf - halfW) : 0f;
            targetCenter.y = (halfH < arenaHalf) ? Mathf.Clamp(targetCenter.y, -arenaHalf + halfH, arenaHalf - halfH) : 0f;
        }

        float posT = 1f - Mathf.Exp(-cameraPosLerp * dt);
        float sizeT = 1f - Mathf.Exp(-cameraSizeLerp * dt);
        camCenter = Vector3.Lerp(camCenter, targetCenter, posT);
        camSize = Mathf.Lerp(camSize, targetSize, sizeT);

        cam.orthographicSize = camSize;
        cam.transform.position = new Vector3(camCenter.x + shakeOff.x, camCenter.y + shakeOff.y, -10f);
    }

    void UpdateHPBar()
    {
        float k = Mathf.Clamp01(bossHP / bossMaxHP);
        float barY = camCenter.y + camSize - 0.6f;   // track top of the current camera view
        hpBarBg.position = new Vector3(camCenter.x, barY, 0f);
        hpBarFill.localScale = new Vector3(7.92f * k, 0.42f, 1f);
        hpBarFill.position = new Vector3(camCenter.x - 4f + (7.92f * k) * 0.5f, barY, -0.1f);
    }

    void OnGUI()
    {
        var s = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold };
        s.normal.textColor = Color.white;
        GUI.Label(new Rect(20, 20, 600, 40), $"HP {Mathf.Max(0, playerHP)}   ·   WASD move · mouse aim · L-click shoot · R-click shield", s);
        if (won)
        {
            s.fontSize = 48; s.normal.textColor = new Color(0.4f, 1f, 0.4f);
            GUI.Label(new Rect(Screen.width / 2 - 110, Screen.height / 2 - 30, 260, 60), "WIN — retrying...", s);
        }
        else if (lost)
        {
            // Darken the screen for drama
            Color dim = new Color(0f, 0f, 0f, 0.55f);
            Texture2D px = Texture2D.whiteTexture;
            GUI.color = dim;
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), px);
            GUI.color = Color.white;

            // YOU DIED! — huge, blood red, centered
            s.fontSize = 120; s.fontStyle = FontStyle.BoldAndItalic;
            s.alignment = TextAnchor.MiddleCenter;
            s.normal.textColor = new Color(0.8f, 0.05f, 0.05f);
            GUI.Label(new Rect(0, Screen.height / 2 - 80, Screen.width, 160), "YOU DIED!", s);
            s.fontSize = 28; s.fontStyle = FontStyle.Italic;
            s.normal.textColor = new Color(0.85f, 0.85f, 0.85f);
            GUI.Label(new Rect(0, Screen.height / 2 + 70, Screen.width, 40), $"retrying in {Mathf.Max(1, Mathf.CeilToInt(lostTimer))}...", s);
        }
    }
}
