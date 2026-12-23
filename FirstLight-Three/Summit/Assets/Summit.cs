using UnityEngine;
using System.Collections.Generic;
using System.IO;
public class Summit : MonoBehaviour
{
    Material ink;
    Camera cam;
    Rigidbody2D body;
    BoxCollider2D box;
    Transform lift;
    float view, clock, grace, buffer, face = 1, step, blink, dir;
    bool play, win, paused, ground, test;
    int checkpoint, deaths;
    Vector2 spawn = new Vector2(1, 0.46f);
    List<Rect> floors = new List<Rect>();
    List<Collider2D> solids = new List<Collider2D>();
    List<Vector2> spikes = new List<Vector2>();
    List<Vector2> stars = new List<Vector2>();
    HashSet<int> taken = new HashSet<int>();
    AudioSource audioOut;
    AudioClip chime;
    Vector2 P
    {
        get {
            return body.position;
        }
    }
    void Tone(float pitch)
    {
        audioOut.pitch = pitch;
        audioOut.PlayOneShot(chime, .23f);
    }
    void Tile(float x, float y, float w, bool moving = false)
    {
        var go = new GameObject("Snow shelf");
        go.transform.position = new Vector3(x + w / 2, y - (moving ? .2f : 5), 0);
        var c = go.AddComponent<BoxCollider2D>();
        c.size = new Vector2(w, moving ? .4f : 10);
        solids.Add(c);
        floors.Add(new Rect(x, y, w, 0));
        if (moving)
            lift = go.transform;
    }
    void Start()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5;
        cam.backgroundColor = C("122443");
        cam.clearFlags = CameraClearFlags.SolidColor;
        ink = new Material(Resources.Load<Shader>("Ink"));
        ink.SetInt("_Cull", 0);
        ink.SetInt("_ZWrite", 0);
        audioOut = gameObject.AddComponent<AudioSource>();
        chime = AudioClip.Create("Ice", 8000, 1, 44100, false);
        float[] a = new float[8000];
        for (int i = 0; i < a.Length; i++)
            a[i] = Mathf.Sin(i * .08f) * Mathf.Exp(-i / 1640f);
        chime.SetData(a, 0);
        var h = new GameObject("Scout");
        body = h.AddComponent<Rigidbody2D>();
        body.freezeRotation = true;
        body.gravityScale = 2.44f;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        box = h.AddComponent<BoxCollider2D>();
        box.size = new Vector2(.54f, .9f);
        box.sharedMaterial = new PhysicsMaterial2D { friction = 0, bounciness = 0 };
        body.position = spawn;
        bench = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-measure") >= 0;
        probe = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-probe") >= 0;
        test = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-summitTest") >= 0;
        probe &= test;
        if (test && !bench)
        {
            Time.captureFramerate = 50;
        }
        Extra();
        view = 5;
    }
    void Spike(float x, float y)
    {
        spikes.Add(new Vector2(x, y));
    }

    Rigidbody2D carrier;
    int shelf = -1;
    float lastJump = -1;
    float liftY = .9f, lead = 2.3f, land, hop, flash, hintLeft, lastSample;
    float[] ice = { -1, -1 };
    int[] iceID = { 11, 15 };
    string hint = "";
    bool held, shortable, muted, reduced, queuedTap;
    AudioSource music;
    void Soundscape()
    {
        music = gameObject.AddComponent<AudioSource>();
        music.loop = true;
        music.volume = .31f;
        const int hz = 24000, beat = 14400;
        float[] mix = new float[beat * 32];
        int[] bass = { 50, 46, 53, 48 };
        int[] notes = { 74, 81, 77, 76, 72, 69, 65, 69, 70, 77, 74, 72, 65, 69, 70, 72,
                        77, 81, 84, 81, 77, 72, 69, 72, 76, 79, 74, 72, 67, 72, 64, 69 };
        for (int i = 0; i < 32; i++)
        {
            if (i % 8 == 0)
            {
                Pluck(mix, i * beat, bass[i / 8], 4.8, .13, 1.55);
                Pluck(mix, i * beat, bass[i / 8] + 7, 4.8, .067, 1.45);
            }
            if (i % 8 != 7)
                Pluck(mix, i * beat, notes[i], 2.4, i % 2 == 0 ? .126 : .055, .59);
        }
        var song = AudioClip.Create("Alpine bells", mix.Length, 1, hz, false);
        song.SetData(mix, 0);
        music.clip = song;
        music.Play();
    }
    static void Pluck(float[] mix, int offset, int note, double duration, double gain, double fade)
    {
        double w = 6.283185307 * 440 * System.Math.Pow(2, (note - 69) / 12.0);
        for (int n = 0; n < duration * 24000; n++)
        {
            double t = n / 24000.0;
            double env =
                System.Math.Min(1, t * 35) * System.Math.Min(1, (duration - t) * 5) * System.Math.Exp(-t / fade);
            mix[(offset + n) % mix.Length] +=
                (float)(env * gain * (System.Math.Sin(w * t) + .16 * System.Math.Sin(w * t * 2.002)));
        }
    }
    Vector2 hero;
    float finish, endY;
    float[] pads, jumps; readonly float[] originalPads = { 64.2f, 90f };
    readonly float[] originalJumps = { 4.3f,   8.60f,  12.92f, 17.23f, 21.89f, 26.27f, 30.6f,  35.16f, 40.1f,  44.67f,
                               49.06f, 53.54f, 57.78f, 71.15f, 75.79f, 80.28f, 84.78f, 97.12f, 101.6f, 105.98f };
    struct Dust
    {
        public Vector2 p, v;
        public float age;
        public string color;
    }
    Dust[] dust = new Dust[96];
    int tail;
    void Burst(Vector2 p, string color, int count)
    {
        if (reduced)
            return;
        for (int i = 0; i < count; i++)
        {
            float a = (i + clock) * 2.4f;
            dust[tail++ % 96] =
                new Dust { p = p, v = new Vector2(Mathf.Cos(a) * 1.65f, Mathf.Sin(a) * 1.61f + 1.5f), age = .39f,
                           color = color };
        }
    }
    void Note(string t)
    {
        hint = t;
        hintLeft = 1.6f;
    }
    void Extra()
    {
        LoadRoute(0);
        Soundscape();
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        Time.fixedDeltaTime = .01f;
        Time.maximumDeltaTime = .1f;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = test ? 240 : 120;
    }
    int stage;
    readonly string[] names = { "NORTH RIDGE", "EMBER PASS", "GLASS TIDE" };
    string BestKey => "FirstLight3." + stage;
    List<Vector2> flags = new List<Vector2>();
    List<int> launch = new List<int>();
    void LoadRoute(int n)
    {
        foreach(var c in solids){ c.enabled=false; Destroy(c.gameObject); }
        solids.Clear(); floors.Clear(); spikes.Clear(); stars.Clear(); taken.Clear();
        launch.Clear(); flags.Clear(); carrier=null; lift=null;
        stage=n; spawn=new Vector2(1,.46f);
        checkpoint=deaths=0; clock=flash=0; win=paused=false;
        System.Array.Clear(dust,0,dust.Length);
        if(n==0){
        Tile(-5, 0, 11);
        Tile(7.6f, .45f, 5.35f);
        Tile(14.3f, 1.2f, 4.3f);
        Tile(19.9f, .4f, 7);
        Tile(28, 1.15f, 3.2f);
        Tile(36.7f, 1.3f, 4.4f);
        Tile(42.6f, .65f, 6.75f);
        Tile(50.6f, .15f, 4.4f);
        Tile(56.6f, 1, 9);
        Tile(32.2f, .9f, 3.4f, true);
        Spike(10, .45f);
        Spike(23.75f, .4f);
        Spike(23, .4f);
        Spike(45.6f, .65f);
        Spike(46.4f, .65f);
        Spike(59, 1);
        stars.AddRange(new Vector2[] { new Vector2(6.8f, 1.9f), new Vector2(16, 2.5f), new Vector2(23, 2.4f),
                                       new Vector2(33.5f, 2.7f), new Vector2(45.5f, 2.7f),
                                       new Vector2(55.8f, 2.2f) });
        Tile(68, 2.8f, 4.2f);
        Tile(73.8f, 2.3f, 3);
        Tile(78.45f, 1.9f, 7);
        Tile(87, .45f, 4.35f);
        Tile(94, 2.2f, 4.3f);
        Tile(99.7f, 1.85f, 2.85f);
        Tile(104, 1.1f, 10);
        Spike(82, 1.9f);
        Spike(82.77f, 1.9f);
        Spike(107.5f, 1.1f);
        Spike(108.25f, 1.1f);
        stars.AddRange(new Vector2[] { new Vector2(66.95f, 4.24f), new Vector2(73.6f, 4.24f),
                                       new Vector2(82, 3.5f), new Vector2(92.55f, 3.7f), new Vector2(99.4f, 3.76f),
                                       new Vector2(108, 2.77f) });
        carrier = lift.gameObject.AddComponent<Rigidbody2D>();
        carrier.bodyType = RigidbodyType2D.Kinematic;
        carrier.interpolation = RigidbodyInterpolation2D.Interpolate;

            pads=originalPads; jumps=originalJumps; launch.AddRange(new[]{8,13});
            iceID=new[]{11,15}; finish=110.5f; endY=1.1f;
            flags.AddRange(new[]{new Vector2(25.15f,.4f),new Vector2(37.6f,1.3f),new Vector2(61.35f,1),new Vector2(88,.45f)});
        } else BuildPass(n);
        ice=new float[iceID.Length]; ResetRun();
        if(music) music.pitch=n==0?1:n==1?1.12f:.92f;
        Debug.Log("ROUTE "+names[n]+" crystals="+stars.Count);
    }
    // Each letter describes the next crossing. C is a safe rest between runs.
    void BuildPass(int n)
    {
        string route=n==1?"BBJSBCJBBSCBJBJ":"IJIICSIIBCIJIISCIBJ";
        var fragile=new List<int>(); var springs=new List<float>(); var taps=new List<float>();
        float x=4,y=0, left=-5;
        int beat=0;
        foreach(char ch in route){
            if(ch=='C'){ flags.Add(new Vector2(x+.8f,y)); x+=4.3f; continue; }
            bool boost=ch=='B', trap=ch=='S', crack=ch=='I';
            float next=boost?6.0f:4.2f;
            float high=trap?y:Mathf.Clamp(y+(boost?.75f:beat%3==0?.45f:-.55f),-.45f,1.45f);
            if(trap){Spike(x+1.88f,y);Spike(x+2.56f,y);}
            else{
                if(crack){
                    // Keep flag landings and spike approaches solid.
                    if(x-left>2.5f){Tile(left,y,x-left-1.23f);left=x-1.23f;}
                    fragile.Add(floors.Count);
                }
                if(boost){launch.Add(floors.Count);springs.Add(x+.57f);}
                Tile(left,y,x-left+(boost?1.45f:1.12f));
                left=x+next-(boost?1.28f:1.17f);
            }
            if(!boost)taps.Add(x);
            stars.Add(new Vector2(x+next*.5f,y+(boost?4.06f:2.17f)));
            x+=next; y=high; beat++;
        }
        Tile(left,y,x-left+8);
        finish=x+4; endY=y; pads=springs.ToArray(); jumps=taps.ToArray(); iceID=fragile.ToArray();
    }
    void Save(int n, float x, float y)
    {
        if (checkpoint >= n || !ground || P.x < x - .22f || P.y < y + .34f)
            return;
        checkpoint = n;
        spawn = new Vector2(x, y + .47f);
        Tone(1.32f);
        Burst(new Vector2(x, y + 1.5f), "ffca70", 18);
        Note("CHECKPOINT   " + n + "  /  " + flags.Count);
    }
    void ResetRun()
    {
        lastJump = -1;
        body.position = spawn;
        body.velocity = Vector2.zero;
        blink = .28f;
        grace = buffer = 0;
        queuedTap = false;
        ground = false;
        shortable = false;
        face = 1;
        dir = 0;
        lead = 2.3f;
        view = Mathf.Clamp(spawn.x + lead, 5, finish-2.5f);
        hero = spawn; shelf=-1;
        hintLeft = 0;
        land = hop = 0;
        for (int i = 0; i < ice.Length; i++)
        {
            ice[i] = -1;
            solids[iceID[i]].enabled = true;
        }
    }
    void Update()
    {
        if (test && QA())
            return;
        if (Input.GetKeyDown(KeyCode.M))
        {
            muted = !muted;
            audioOut.mute = music.mute = muted;
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            reduced = !reduced;
            Note(reduced ? "REDUCED MOTION" : "FULL MOTION");
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (play && !win)
                paused = !paused;
            else if (!test)
                Application.Quit();
        }
        if(paused && Input.GetMouseButtonDown(0) && new Rect(96,304,260,49).Contains(new Vector2(Input.mousePosition.x*1280/Screen.width,720-Input.mousePosition.y*720/Screen.height))) paused=false;
        if ((paused || win) && Input.GetKeyDown(KeyCode.Q))
        {
            win = paused = play = false; LoadRoute(0);
            spawn = new Vector2(1, .46f);
            ResetRun();
            clock = 0;
            checkpoint = deaths = 0;
            taken.Clear();
        }
        Time.timeScale = paused ? 0 : 1;
        if (paused)
            return;
        float dt = Time.deltaTime;
        land = Mathf.Max(0, land - dt);
        hop = Mathf.Max(0, hop - dt);
        flash -= dt;
        hintLeft -= dt;
        for (int i = 0; i < dust.Length; i++)
            if (dust[i].age > 0)
            {
                dust[i].age -= dt;
                dust[i].v.y -= dt * 8;
                dust[i].p += dust[i].v * dt;
            }
        if (!play || win)
        {
            for(int n=0;n<3;n++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+n))){LoadRoute(n);play=true;return;}
            if(win && Input.GetKeyDown(KeyCode.R)){LoadRoute(stage);play=true;return;}
            Vector2 mouse=new Vector2(Input.mousePosition.x*1280/Screen.width,720-Input.mousePosition.y*720/Screen.height);
            bool click=Input.GetMouseButtonDown(0);
            if(click && !win && mouse.y>=251 && mouse.y<=295 && mouse.x>=95 && mouse.x<564){
                LoadRoute((int)((mouse.x-95)/157));play=true;return;
            }
            if(win && click && new Rect(361,304,110,49).Contains(mouse)){LoadRoute(stage);play=true;return;}
            if(win && click && new Rect(471,304,110,49).Contains(mouse)){LoadRoute(0);play=false;return;}
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) ||
                click && new Rect(96,304,260,49).Contains(mouse) || test && (!play || win && stage<2 && winFrame>10))
            {
                spawn = new Vector2(1, .46f);
                if(win){ LoadRoute((stage+1)%3); winFrame=0; }
                play = true;
                win = false;
                clock = 0;
                checkpoint = deaths = 0;
                taken.Clear();
                ResetRun();
            }
            return;
        }
        clock += dt;
        blink -= dt;
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetRun();
            return;
        }
        dir = (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D) ? 1 : 0) -
              (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A) ? 1 : 0);
        held = Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            buffer = .145f;
            queuedTap = false;
        }
        if (test && !probe)
        {
            dir = 1;
            held = true;
            foreach (float j in jumps)
                if (P.x >= j && P.x < j + .16f && lastJump != j)
                {
                    lastJump = j;
                    buffer = .135f;
                    queuedTap = false;
                }
        }
        if (!held && buffer > 0)
            queuedTap = true;
        if (probe)
        {
            ProbeInput();
            if (!held && buffer > 0)
                queuedTap = true;
        }
        if (dir != 0)
            face = dir;
        if (ground)
            step += dt * body.velocity.x * 2.8f;
        if (P.y < -3.3f)
        {
            Die();
            return;
        }
        foreach (var s in spikes)
            if (Mathf.Abs(s.x - P.x) < .565f && P.y < s.y + .86f && P.y > s.y - .1f)
            {
                Die();
                return;
            }
        for (int i = 0; i < stars.Count; i++)
            if ((P - stars[i]).sqrMagnitude < .93f * .93f && taken.Add(i))
            {
                Tone(1.5f + .07f * (taken.Count % 4));
                Burst(stars[i], "ffcf69", 16);
                flash = .3f;
            }
        for(int i=0;i<flags.Count;i++) Save(i+1,flags[i].x,flags[i].y);
        if (P.x >= finish && ground && shelf == floors.Count-1 && body.velocity.y <= .2f)
        {
            hero=P; win = true;
            body.velocity = Vector2.zero;
            Tone(2);
            Burst(P + Vector2.up, "ffe498", 48);
            if (!test)
            {
                var best = PlayerPrefs.GetFloat(BestKey, 99999);
                if (clock < best)
                    PlayerPrefs.SetFloat(BestKey, clock);
                PlayerPrefs.SetInt(BestKey+".gems",Mathf.Max(taken.Count,PlayerPrefs.GetInt(BestKey+".gems",0)));
                PlayerPrefs.Save();
            }
            Debug.Log("SUMMIT WIN " + clock + " falls=" + deaths + " gems=" + taken.Count);
        }
    }
    void LateUpdate()
    {
        hero = body.transform.position;
        if (!play || paused)
            return;
        float dt = Time.deltaTime;
        lead = Mathf.Lerp(lead, reduced ? 1.5f : face * 2.24f, 1 - Mathf.Exp(-3 * dt));
        float desired = Mathf.Clamp(hero.x + lead, 5, finish-2.5f);
        view = Mathf.Abs(view - desired) > 9 ? desired : Mathf.Lerp(view, desired, 1 - Mathf.Exp(-9 * dt));
    }
    void Die()
    {
        if (blink > 0)
            return;
        Debug.Log("Fall " + P + " checkpoint=" + checkpoint);
        deaths++;
        Tone(.46f);
        ResetRun();
        Note("BACK AT FLAG   "+checkpoint);
    }
    void FixedUpdate()
    {
        if (!play || win || paused) {body.velocity=Vector2.zero; body.position=hero; return;}
        float dt = Time.fixedDeltaTime;
        for (int i = 0; i < ice.Length; i++)
            if (ice[i] >= 0)
            {
                ice[i] += dt;
                if (ice[i] >= 1.17f)
                    solids[iceID[i]].enabled = false;
                if (ice[i] > 3.3f)
                {
                    ice[i] = -1;
                    solids[iceID[i]].enabled = true;
                }
            }
        if(stage==0){
        liftY = .9f + .43f * Mathf.Sin(Time.fixedTime * 1.9f);
        carrier.MovePosition(new Vector2(33.9f, liftY - .2f));
        floors[9] = new Rect(32.2f, carrier.position.y + .2f, 3.4f, 0);
        }
        bool was = ground;
        ground = false;
        shelf = -1;
        for (int i = 0; i < floors.Count; i++)
        {
            var r = floors[i];
            if (solids[i].enabled && P.x > r.x - .245f && P.x < r.xMax + .245f &&
                Mathf.Abs(P.y - .45f - r.y) < .06f && body.velocity.y < (i == 9 ? 1.05f : .35f))
            {
                ground = true;
                shelf = i;
                break;
            }
        }
        if (ground && !was)
        {
            land = .105f;
            Burst(P + Vector2.down * .41f, "bcf6ff", 6);
        }
        for (int i = 0; i < ice.Length; i++)
            if (shelf == iceID[i] && ice[i] < 0)
            {
                ice[i] = 0;
                Tone(.68f);
                if(hintLeft<=0)Note("THIN ICE   /   KEEP MOVING");
            }
        grace = ground ? .105f : grace - dt;
        Vector2 v = body.velocity;
        v.x = Mathf.MoveTowards(v.x, dir * 5.45f, dt * (ground ? 47f : 34f));
        if(P.x>finish+2 && v.x>0)v.x=0;
        if (P.x < .4f && v.x < 0)
            v.x = 0;
        int springIndex=launch.IndexOf(shelf);
        bool spring=ground && springIndex>=0 && Mathf.Abs(P.x-pads[springIndex])<.62f;
        if (spring || buffer > 0 && grace > 0)
        {
            v.y = spring ? 13.3f : queuedTap ? 5.9f : 9.33f;
            queuedTap = false;
            shortable = !spring;
            buffer = grace = 0;
            hop = .13f;
            ground = false;
            Tone(spring ? 1.95f : .86f);
            Burst(P + Vector2.down * .37f, spring ? "52ffe3" : "e4ecff", spring ? 20 : 5);
        }
        if (!held && shortable && v.y > 5.9f)
        {
            v.y = 5.9f;
            shortable = false;
        }
        buffer -= dt;
        body.velocity = v;

    }

    bool bench, probe;
    float startAt;
    bool done;
    List<float> ms = new List<float>(4000);
    int winFrame;
    bool QA()
    {
        int f = Time.frameCount;
        if(f==1)
        {
            startAt = Time.realtimeSinceStartup;
            lastSample = startAt;
        }
        float now = Time.realtimeSinceStartup;
        if (f > 70 && !done)
            ms.Add(1000 * (now - lastSample));
        lastSample = now;
        if (!bench && !probe && (f == 5 || f == 200 || f==1150 || f==1440 || f==1990 || f==2300 || f == 680 || f == 755 || f == 905 || win && winFrame == 0))
            ScreenCapture.CaptureScreenshot(Application.dataPath + "/../../check" + (win ? 9000+stage : f) + ".png");
        if (win)
            winFrame++;
        if (probe && f == 505)
        {
            Debug.Log("PROBES complete");
            Application.Quit();
            return true;
        }
        if (!done && (winFrame > 10 && stage==2 || f > (bench ? 9000 : 3500)))
        {
            done = true;
            ms.Sort();
            Debug.Log("BENCH wall " + (now - startAt) + " samples " + ms.Count + " median " + ms[ms.Count / 2] +
                      " p95 " + ms[(int)(ms.Count * .95f)] + " max " + ms[ms.Count - 1]);
            Application.Quit();
        }
        return f < 12;
    }
    void ProbeInput()
    {
        int f = Time.frameCount;
        dir = 0;
        held = true;
        if (f == 18 || f == 68 || f == 118 || f == 168)
        {
            body.position = new Vector2(2, .465f);
            body.velocity = Vector2.zero;
            grace = 0;
            buffer = .145f;
            held = f != 68;
        }
        if (f == 19 || f == 69)
            Debug.Log("PROBE lift " + f + " " + body.velocity.y);
        if (f == 38 || f == 81)
            Debug.Log("PROBE height " + f + " " + P.y);
        if (f == 110 || f == 155)
        {
            body.position = new Vector2(3, .57f);
            body.velocity = Vector2.down * 5.4f;
            buffer = .14f;
            held = f == 110;
        }
        if (f == 112 || f == 157)
            Debug.Log("PROBE buffer " + f + " " + body.velocity.y);
        if (f == 173)
        {
            body.position = new Vector2(25.15f, .865f);
            body.velocity = Vector2.zero;
        }
        if (f == 182 || f == 209 || f == 234)
        {
            body.position = new Vector2(27.3f, -3.6f);
        }
        if (f == 190 || f == 218 || f == 245 || f == 365 || f == 402)
            Debug.Log("PROBE respawn " + P + " saved=" + checkpoint + " deaths=" + deaths);
        if (f == 194)
        {
            body.position = new Vector2(37.6f, 1.765f);
            body.velocity = Vector2.zero;
        }
        if (f == 220)
        {
            body.position = new Vector2(61.35f, 1.465f);
            body.velocity = Vector2.zero;
        }
        if (f == 252)
        {
            body.position = new Vector2(75f, 2.765f);
            body.velocity = Vector2.zero;
        }
        if (f == 372)
        {
            body.position = new Vector2(88, .915f);
            body.velocity = Vector2.zero;
        }
        if (f == 392)
        {
            body.position = new Vector2(91.9f, -3.6f);
        }
        if (f == 425 || f == 460)
        {
            body.position = new Vector2(6.26f, .465f);
            body.velocity = Vector2.zero;
            grace = f == 425 ? .015f : .005f;
            buffer = .14f;
        }
        if (f == 426 || f == 461)
            Debug.Log("PROBE grace " + f + " " + body.velocity.y);
        if (f == 478)
        {
            body.position = new Vector2(107.5f, 1.56f);
            body.velocity = Vector2.zero;
        }
        if (f == 482)
            Debug.Log("PROBE spike " + P + " saved=" + checkpoint + " deaths=" + deaths);
        if (f == 315)
            Debug.Log("PROBE broken=" + !solids[11].enabled);
        if (f == 365)
            Debug.Log("PROBE restored=" + solids[11].enabled);
    }

    void Decor()
    {
        for(int z=0; z<pads.Length; z++){
            float x=pads[z], y=floors[launch[z]].y;
            R(x - .67f, y, 1.34f, .1f, "2deaca");
            for (int i = 0; i < 2; i++)
            {
                float b = y + .18f + i * .21f + .05f * Mathf.Sin(clock * 7);
                T(x - .31f, b, x, b + .2f, x + .31f, b, "77ffe3");
                T(x - .31f, b, x, b + .1f, x + .31f, b, "15475e");
            }
        }
        for (int i = 0; i < dust.Length; i++)
            if (dust[i].age > 0)
            {
                var p = dust[i];
                O(p.p.x, p.p.y, p.age * .14f, p.color, 5);
            }
    }
    void Aurora()
    {
        if (reduced)
            return;
        for (int j = 0; j < 2; j++)
            for (int i = 0; i < 66; i++)
            {
                float x = view - 16 + i * .5f;
                float h =
                    4.73f + .64f * Mathf.Sin(x * .44f + clock * .21f) + .27f * Mathf.Sin(x * .85f) + j * .52f;
                float k = 4.73f + .64f * Mathf.Sin((x + .5f) * .44f + clock * .21f) +
                          .27f * Mathf.Sin((x + .5f) * .85f) + j * .52f;
                for (int q = 0; q < 7; q++)
                {
                    float lo = q * .14f;
                    GL.Color(Color.Lerp(C("22315a"), C(j == 0 ? "42d4bc" : "8982e8"),
                                        (.54f - q * .076f) * (stage==2?1:Mathf.SmoothStep(0, 1, (view - 49) / 17))));
                    V(x, h + lo);
                    V(x + .5f, k + lo);
                    V(x, h + lo + .15f);
                    V(x + .5f, k + lo);
                    V(x + .5f, k + lo + .15f);
                    V(x, h + lo + .15f);
                }
            }
    }

    Dictionary<string, Color> colors = new Dictionary<string, Color>();
    Color C(string hex)
    {
        Color c;
        if (!colors.TryGetValue(hex, out c))
        {
            ColorUtility.TryParseHtmlString("#" + hex, out c);
            colors[hex] = c;
        }
        return c;
    }
    void V(float x, float y)
    {
        GL.Vertex3(x, y, 0);
    }
    void T(float x, float y, float X, float Y, float u, float v, string c)
    {
        GL.Color(C(c));
        V(x, y);
        V(X, Y);
        V(u, v);
    }
    void R(float x, float y, float w, float h, string c)
    {
        T(x, y, x + w, y, x, y + h, c);
        T(x + w, y, x + w, y + h, x, y + h, c);
    }
    void O(float x, float y, float r, string c, int n = 20)
    {
        for (int i = 0; i < n; i++)
        {
            float t = i * 6.283185f / n, k = (i + 1) * 6.283185f / n;
            T(x, y, x + Mathf.Cos(t) * r, y + Mathf.Sin(t) * r, x + Mathf.Cos(k) * r, y + Mathf.Sin(k) * r, c);
        }
    }
    void Pine(float x, float y, float s, string c)
    {
        R(x - .045f * s, y, s * .09f, s * .8f, c);
        for (int j = 0; j < 3; j++)
        {
            float b = y + s * (.18f + j * .33f), w = s * (.52f - j * .095f);
            T(x - w, b, x + w, b, x, b + s * .99f, c);
        }
    }
    void Flag(float x, float y, bool on)
    {
        Glow(x,y+1.77f,.65f,on?"ffbf42":"84fff2",.62f);
        O(x,y+1.77f,.08f,on?"ffca52":"eaffff");
        R(x, y, .055f, 1.7f, "fff2ce");
        T(x, y + 1.7f, x + .89f, y + 1.48f + Mathf.Sin(clock * 3) * .08f, x, y + 1.21f, on ? "ffb65f" : "8aa8bc");
    }
    void Glow(float x,float y,float size,string tint,float alpha){
        Color c=C(tint),edge=c; edge.a=0; c.a=alpha;
        for(int j=0;j<32;j++){
            float a=j*Mathf.PI/16,b=(j+1)*Mathf.PI/16;
            GL.Color(c);V(x,y); GL.Color(edge);V(x+size*Mathf.Cos(a),y+size*Mathf.Sin(a));V(x+size*Mathf.Cos(b),y+size*Mathf.Sin(b));
        }
    }
    void Landmarks(float half){
        for(int i=-1;i<14;i++){
            float x=view*.48f+i*7.15f+3.7f;
            if(Mathf.Abs(x-view)>half+4) continue;
            float h=1.19f+.43f*Mathf.Sin(i*7.8f);
            string wall=stage==1?"502842":"19304a";
            if(stage==1){
                T(x-.53f,-1.4f,x+.53f,-1.4f,x,h+1.6f,wall);
                R(x-.28f,-1.3f,.56f,1.6f,wall);
                R(x-.075f,.34f,.15f,.25f,"ffbd67");Glow(x,.47f,.4f,"ffb446",.29f);
                for(int k=0;k<4;k++){
                    float a=k*Mathf.PI/2+(reduced?0:clock*.67f)+i;
                    Vector2 u=new Vector2(Mathf.Cos(a),Mathf.Sin(a)),v=new Vector2(-u.y,u.x);
                    T(x,h+1,x+u.x*1.44f,h+1+u.y*1.44f,x+u.x*1.25f+v.x*.3f,h+1+u.y*1.25f+v.y*.3f,"542944");
                }
                O(x,h+1,.095f,"ffbe74");
            } else if(stage==2){
                for(int j=0;j<4;j++){
                    float a=x+j*.46f,top=h+1.7f*Mathf.Abs(Mathf.Sin(i+j*2));
                    T(a-.5f,-1,a+.15f,top,a+.31f,-1,"26597a");
                    T(a+.15f,top,a+.31f,-1,a+.64f,-1,"4389a0");
                    T(a+.15f,top,a+.05f,top-.55f,a+.21f,top-.39f,"94e5e6");
                }
            }else{
                R(x-.83f,-1.4f,1.66f,h+1.4f,wall);
                R(x+.48f,h,.18f,.72f,wall);
                T(x-1.07f,h,x,h+.73f,x+1.07f,h,wall);
                T(x-1.1f,h,x,h+.78f,x-.68f,h+.14f,"f7daca");
                for(int j=-1;j<2;j++){R(x+j*.47f-.09f,h-.45f,.18f,.26f,"ffb25b");Glow(x+j*.47f,h-.32f,.48f,"ff952e",.34f);}
            }
        }
    }
    void OnPostRender()
    {
        if (!ink)
            return;
        ink.SetPass(0);
        GL.PushMatrix();
        float half = 5 * cam.aspect;
        GL.LoadPixelMatrix(view - half, view + half, -3.3f, 6.7f);
        GL.Begin(GL.TRIANGLES);
        for (int i = 0; i < 90; i++)
        {
            float f = i / 90f;
            GL.Color(Color.Lerp(C(stage==1?"ffdf91":stage==2?"61d4de":"ffa775"), C(stage==1?"70254c":stage==2?"071437":"192854"), Mathf.SmoothStep(0, 1, f * 1.38f)));
            float b = f * 10 - 3.3f;
            V(view - half, b);
            V(view + half, b);
            V(view - half, b + .12f);
            V(view + half, b);
            V(view + half, b + .12f);
            V(view - half, b + .12f);
        }
        if (stage==2 || stage==0 && view > 50)
            Aurora();
        for (int i = 0; i < 83; i++)
        {
            float x = view - half + Mathf.Repeat(i * 9.382f - view * .035f, half * 2);
            O(x, 3.1f + Mathf.Repeat(i * 8.391f, 3.55f), .015f + .009f * Mathf.Sin(clock + i), "fff1c9", 5);
        }
        float sun=view+4-view*.036f;
        string light=stage==2?"c4ffff":"ffe1ae";
        Glow(sun,4.78f,2.65f,light,.34f);
        O(sun,4.78f,stage==1?1.24f:.85f,light,72);
        if(stage==2) O(sun+.26f,5.02f,.73f,"15284e",64);
        for(int k=0;k<12;k++){
            float x=view-half-2+Mathf.Repeat(k*10.17f-view*.09f+(reduced?0:clock*.042f),half*2+4);
            float y=2.6f+Mathf.Repeat(k*1.71f,2.36f);
            string mist=stage==1?"f5ae83":stage==2?"608ea4":"ac8aa3";
            T(x-2,y,x+1.6f,y,x+.6f,y+.038f,mist);
            T(x-.8f,y+.07f,x+1,y+.07f,x+.22f,y+.14f,mist);
        }
        for (int i = -6; i < 24; i++)
        {
            float x = i * 3.8f + view * .75f, y = 3.2f + Mathf.Sin(i * 11) * 1.32f;
            T(x - 5, -1, x, y, x + 4, -1, (stage==1?"ba5870":stage==2?"345778":"74638a"));
            T(x, y, x + 4, -1, x + .68f, -1, (stage==1?"793e61":stage==2?"203656":"4b5178"));
            T(x, y, x - 1.33f, y - (y + 1) * .266f, x + .16f, y - 1, (stage==1?"ffdb9c":stage==2?"a1e5ed":"ffd5ba"));
            T(x, y, x + .16f, y - 1, x + 1.25f, y - (y + 1) * .3125f, (stage==1?"f48669":stage==2?"589cb9":"b99eb0"));
        }
        Landmarks(half);
        for (int j = 0; j < 2; j++)
        {
            string c = j == 0 ? (stage==1?"603552":stage==2?"174057":"37486c") : (stage==1?"442743":stage==2?"102846":"233959");
            float k = .61f - j * .25f;
            R(view - half, -4, half * 2, 3.68f - j * .63f, c);
            for (int i = -18; i < 155; i++)
            {
                float x = view * k + i * .66f;
                if (Mathf.Abs(view - x) < half + 2)
                    Pine(x, -.5f - j * .64f, .93f + Mathf.Sin(i * 36.4f) * .37f, c);
            }
        }

        for (int fi = 0; fi < floors.Count; fi++)
        {
            var r = floors[fi];
            float x = r.x, y = stage==0 && fi == 9 ? lift.position.y + .2f : r.y, w = r.width;
            if (x > view + half || x + w < view - half)
                continue;
            if (System.Array.IndexOf(iceID,fi)>=0)
            {
                float age = ice[System.Array.IndexOf(iceID,fi)];
                if (age >= 1.17f)
                    continue;
                R(x, y - .28f, w, .28f, "64bde3");
                R(x, y - .08f, w, .09f, age > .59f ? "ff9c63" : "edfaff");
                for (int a = 0; a < 5; a++)
                {
                    float z = x + .24f + a * .51f;
                    T(z, y, z + .09f, y, z + .17f, y - .26f, "286190");
                    T(z + .12f, y - .17f, z + .3f, y - .08f, z + .14f, y - .21f, "286190");
                }
                if (age >= 0)
                    R(x, y + .04f, w * (1 - age / 1.17f), .048f, "ffb35f");
                continue;
            }
            R(x, y - (stage==0 && fi==9 ? .38f : 6), w, stage==0 && fi==9 ? .38f : 6, (stage==1?"26192f":stage==2?"0b1d38":"12223b"));
            if(stage!=0 || fi!=9){
                for(int z=0;z<w-.6f;z++){
                    float a=x+.1f+z, depth=.6f+Mathf.Abs(Mathf.Sin(a*1.88f))*2.6f;
                    string shadow=stage==1?"361e38":stage==2?"102746":"182b46";
                    T(a,y-.27f,a+.46f,y-.27f,a+.08f,y-depth,shadow);
                    T(a+.46f,y-.27f,a+.56f,y-.27f,a+.08f,y-depth,stage==1?"452541":"1b3553");
                    if(z%2==0) R(a+.19f,y-.47f,.045f,.045f,"73a1b3");
                }
            }
            R(x, y - .31f, w, .23f, (stage==1?"bb6852":stage==2?"277398":"6191aa"));
            R(x, y - .13f, w, .15f, (stage==1?"ffe2a9":stage==2?"c9fffa":"e0fafb"));
            for (int i = 0; i < w - .36f; i++)
            {
                float a = x + i;
                T(a, y - .23f, a + .36f, y - .23f, a + .1f, y - .48f - .23f * Mathf.Sin(i * 3.55f + x), "82bed1");
            }
            if (stage!=0 || fi != 9)
            {
                for (int a = 0; a < w - .65f; a++)
                {
                    float lon = x + .12f + a;
                    float low = y - .45f - (Mathf.Sin(lon * 11) + 1.1f) * .76f;
                    T(lon, y - .31f, lon + .65f, y - .31f, lon + .13f, low, stage==1?"502846":"192e49");
                    T(lon + .13f, low, lon + .65f, y - .31f, lon + .79f, y - .31f, stage==1?"391f37":"132742");
                }
            }
            if (w > 5 && fi != 16)
            {
                Pine(x + .46f, y, 1.36f, "183853");
                Pine(x + 1.2f, y, .86f, "21516a");
            }
        }
        foreach (var s in spikes)
            for (int j = -1; j <= 1; j++)
            {
                float a = s.x + j * .29f;
                T(a - .16f, s.y, a + .16f, s.y, a, s.y + .49f, "ff6955");
                T(a - .16f, s.y, a, s.y + .49f, a, s.y + .08f, "ffba78");
            }
        for (int i = 0; i < stars.Count; i++)
            if (!taken.Contains(i))
            {
                float x = stars[i].x, y = stars[i].y + .08f * Mathf.Sin(clock * 3 + i);
                Glow(x,y,.62f,"ffcc5b",.38f);
                T(x - .19f, y, x + .19f, y, x, y + .31f, "fff2b7");
                Glow(x,y,.62f,"ffcc5b",.38f);
                T(x - .19f, y, x + .19f, y, x, y - .31f, "ffb641");
                O(x, y, .08f, "ffffff");
            }
        for(int i=0;i<flags.Count;i++) Flag(flags[i].x,flags[i].y,checkpoint>i);
        float offset=finish-110.5f, rise=endY-1.1f;
        R(offset+110.21f, rise+1.1f, .12f, 2.48f, "c78b63");
        R(offset+111.48f, rise+1.1f, .12f, 2.48f, "c78b63");
        R(offset+110.04f, rise+3.44f, 1.7f, .18f, "ffc069");
        R(offset+110, rise+3.6f, 1.78f, .09f, "f7ffff");
        for (int i = 0; i < 6; i++)
        {
            float x = offset+110.28f + i * .21f;
            T(x, rise+3.42f, x + .19f, rise+3.42f, x + .095f, rise+3.12f, i % 2 == 0 ? "ef6647" : "ffd982");
        }
        Flag(offset+110.89f, rise+3.62f, true);
        R(offset+110, rise+1.1f, 1, .12f, "ffc869");
        Decor();
        float px = hero.x, py = hero.y;
        foreach (var r in floors)
        {
            if (px < r.x || px > r.xMax || py < r.y || !solids[floors.IndexOf(r)].enabled)
                continue;
            float width = .32f / (1 + .33f * (py - r.y));
            R(px - width, r.y + .008f, width * 2, .032f, "486282");
            break;
        }
        if(!reduced && hop>0)Glow(px,py-.36f,hop*4.8f,"98e8ff",hop*2.7f);
        if (!ground && !reduced && Mathf.Abs(body.velocity.x) > 2)
            for (int k = 1; k <= 3; k++)
                R(px - face * (.39f + .14f * k), py + .045f * k, .072f, .028f, "ffbb77");
        float squash = reduced ? 0 : land * .85f - hop * .26f;
        float d = ground ? Mathf.Sin(step) * .11f : .1f;
        R(px - .19f + d, py - .45f, .15f, .23f, "0b1527");
        R(px + .05f - d, py - .45f, .15f, .23f, "0b1527");
        T(px - face * .07f, py + .11f, px - face * .84f, py + .19f + .09f * Mathf.Sin(clock * 7), px - face * .52f,
          py - .07f, "ff5f39");
        R(px - .23f, py - .29f, .46f, .4f - squash, "ef6742");
        R(px - .23f, py - .28f, .46f, .07f, "ffc368");
        py -= squash;
        R(px-.29f*face-.06f,py-.22f,.12f,.31f,"75364a");
        R(px-.29f*face-.06f,py+.04f,.12f,.065f,"e9a052");
        O(px, py + .22f, .31f, "f7f1dd");
        O(px + .093f * face, py + .2f, .19f, "132239");
        O(px+.04f*face,py+.28f,.054f,"395575");
        O(px + .17f * face, py + .22f, .041f, "9bf8ff");
        R(px - .25f, py - .02f, .5f, .09f, "ffb147");
        if (!reduced)
            for (int i = 0; i < 90; i++)
            {
                float x = view - half + Mathf.Repeat(i * 13.37f + Mathf.Sin(i*31.47f)*5 - view * .8f - clock * .19f, half * 2);
                float y = -3.3f + Mathf.Repeat(i * 17.26f + Mathf.Cos(i*8.32f)*3 - clock * (.31f + i % 5 * .07f), 10);
                if(stage==1) {y=3.4f-y; T(x,y,x+.08f,y+.04f,x+.035f,y-.018f,"ffcd76");}
                else O(x, y, .012f + .006f * (i % 3), "deefff", 5);
            }
        GL.End();
        GL.PopMatrix();
    }

    GUIStyle textStyle;
    void Label(string t, int x, int y, int w, int h, int sz, string col,
               TextAnchor anchor = TextAnchor.MiddleCenter)
    {
        if (textStyle == null)
            textStyle = new GUIStyle(GUI.skin.label);
        var s = textStyle;
        s.fontSize = sz;
        s.fontStyle = FontStyle.Bold;
        s.alignment = anchor;
        s.normal.textColor = C(col);
        GUI.Label(new Rect(x, y, w, h), t, s);
    }
    void Panel(float x, float y, float w, float h, string c = "0b182d", float a = .91f)
    {
        var color = C(c);
        color.a = a;
        GUI.color = color;
        GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint)
            return;
        GUI.matrix = Matrix4x4.Scale(new Vector3(Screen.width / 1280f, Screen.height / 720f, 1));
        if (!play || win || paused)
        {
            if(!play || win) {
                Panel(926,31,310,137,"09182e",.87f);
                int sum=0;
                for(int i=0;i<3;i++){
                    string key="FirstLight3."+i;
                    int count=PlayerPrefs.GetInt(key+".gems",0);sum+=count;
                    string record=PlayerPrefs.HasKey(key)?PlayerPrefs.GetFloat(key).ToString("0.00")+" s":"--";
                    Label(names[i],944,72+i*28,137,28,14,"c9deef",TextAnchor.MiddleLeft);
                    Label(count+" / "+(i==0?12:i==1?13:16),1081,72+i*28,58,28,14,"ffcf86");
                    Label(record,1140,72+i*28,77,28,14,"edf9ff",TextAnchor.MiddleRight);
                }
                Label("PERSONAL BEST",944,40,162,30,15,"ffcf86",TextAnchor.MiddleLeft);
                Label(sum+" / 41",1120,40,97,30,16,"ffcf86",TextAnchor.MiddleRight);
            }
            Panel(70,86,540,303,"09112b",.28f);
            Panel(62, 77, 540, 303);
            Panel(62, 77, 5, 303, "ffb964", 1);
            Label(("0"+(stage+1)+"    /    "+names[stage]), 96, 98, 480, 40, 18, "ffbe78",
                  TextAnchor.MiddleLeft);
            Label(win      ? (stage==2?"JOURNEY COMPLETE":"SUMMIT REACHED")
                  : paused ? "PAUSED"
                           : "FIRST LIGHT",
                  92, 134, 500, 88, win ? (stage==2?41:46) : 65, "ffffff", TextAnchor.MiddleLeft);
            Label(win      ? ("Crystals  " + taken.Count + " / "+stars.Count+"      Falls  " + deaths + "       " +
                         clock.ToString("0.00") + " s")
                  : paused ? "Q   Return to camp     /     Esc   Resume"
                           : "Three passes. One trail to sunrise.",
                  96, 216, 483, 39, 22, "c4e1ef", TextAnchor.MiddleLeft);
            string best = win && taken.Count == stars.Count ? "Perfect ascent    /    All crystals collected"
                          : win                    ? "Replay to find the remaining crystals."
                              : "1   North Ridge      2   Ember Pass      3   Glass Tide";
            if(!play){
                for(int i=0;i<3;i++){
                    int x=95+i*157;
                    bool over=new Rect(x,251,151,43).Contains(new Vector2(Input.mousePosition.x*1280/Screen.width,720-Input.mousePosition.y*720/Screen.height));
                    Panel(x,254,151,36,over?"426584":"192f49",1);
                    Label((i+1)+"   "+names[i],x,254,151,36,14,over?"ffffff":"bcdeec");
                }
            } else Label(paused ? ("M   Sound " + (muted ? "off" : "on") + "        F   Motion " +
                            (reduced ? "reduced" : "full"))
                         : best,
                  96, 255, 485, 32, 17, "9fbadb", TextAnchor.MiddleLeft);
            if(win){Label("R   Replay",361,304,110,49,16,"ffd591");Label("Q   Camp",471,304,110,49,16,"ffd591");}
            Panel(96, 304, 260, 49, "ffc47f", 1);
            Label(paused ? "ESC     Resume"
                  : win  ? (stage==2?"ENTER     New journey":"ENTER     Next pass")
                         : "ENTER     Start ascent",
                  96, 304, 260, 49, 20, "132239");
        }
        else
        {
            Panel(32, 26, 330, 54);
            Label("CRYSTALS  " + taken.Count + " / "+stars.Count+"      FALLS  " + deaths, 32, 26, 330, 54, 18,
                  flash > 0 ? "ffd370" : "fbf3dc");
            Panel(951, 26, 296, 54);
            for(int i=0;i<3;i++)Panel(595+i*33,38,26,5,i<=stage?"ffca7c":"54607d",1);
            Label("PASS  0"+(stage+1),540,45,200,25,15,"fff1cc");
            float p = Mathf.Clamp01(P.x / finish);
            Label(names[stage] + "     " + Mathf.FloorToInt(p * 100) + "%     " +
                      clock.ToString("0.0") + " s",
                  951, 26, 296, 54, 18, "ffffff");
            Panel(951, 76, p * 296, 4, "55e9d1", 1);
            string tip = hintLeft > 0              ? hint
                         : stage>0 ? (P.x<6 ? (stage==1?"RUN OVER MINT PADS TO CHAIN LAUNCHES":"ICE BREAKS AFTER LANDING   /   KEEP MOVING"):"")
                         : P.x > 59 && P.x < 64.8f ? "MINT PADS   /   RUN ACROSS TO LAUNCH"
                         : P.x > 68 && P.x < 74    ? "CRACKED ICE   /   JUMP BEFORE IT BREAKS"
                                                   : "";
            if (tip != "")
            {
                Panel(405, 620, 470, 43);
                Label(tip, 405, 620, 470, 43, 17, "82f5dd");
            }
        }
        if (!play || paused || stage==0 && P.x < 6 && !win && hintLeft <= 0)
        {
            Panel(199, 633, 882, 52);
            Label("A  D   Move            SPACE   Jump            R   Respawn            ESC   Pause            " +
                  "M   Sound",
                  199, 633, 882, 52, 18, "e2f4ff");
        }
    }
}
