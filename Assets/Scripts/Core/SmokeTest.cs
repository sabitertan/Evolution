using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Evo
{
    /// <summary>
    /// Automated play test. The computer plays through the real game code and picks its own evolutions.
    ///   Evolution.exe -smoke [-smokeOut DIR] [-smokeSeconds N] [-smokeSpeed X] [-smokeForm ID] [-smokePath id,id,...]
    ///   -smokeForm starts at that form, -smokePath prefers these species whenever there is a choice.
    ///   -smokeTour K/N takes a picture of every Nth form, starting with number K (so N copies can share the work).
    ///   -smokeUi opens every screen, clicks through it and takes pictures.
    /// Uses its own save key. Exits with 0 if there were no errors.
    /// </summary>
    public class SmokeTest : MonoBehaviour
    {
        string outDir = ".", form, tour, firstError = "", lastForm = "";
        float duration = 60f, speed = 3f, start, nextBeat, nextShot = 4f, formSince;
        readonly List<string> path = new List<string>();
        int errors, shot;
        bool busy, ui;
        GameManager gm;

        void Start()
        {
            var args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                string next = i + 1 < args.Length ? args[i + 1] : "";
                switch (args[i])
                {
                    case "-smokeOut": outDir = Path.GetFullPath(next); break;
                    case "-smokeSeconds": duration = Parse(next); break;
                    case "-smokeSpeed": speed = Parse(next); break;
                    case "-smokeForm": form = next; break;
                    case "-smokePath": path.AddRange(next.Split(',')); break;
                    case "-smokeTour": tour = next; break;
                    case "-smokeUi": ui = true; break;
                }
            }
            if (Application.platform != RuntimePlatform.WebGLPlayer) Directory.CreateDirectory(outDir);
            Application.logMessageReceived += OnLog;
            gm = GetComponent<GameManager>();
            start = Time.realtimeSinceStartup;
            CheckData();
            if (tour != null) { busy = true; StartCoroutine(Tour()); return; }
            if (ui) { busy = true; StartCoroutine(Ui()); return; }
            gm.autopilot = true;
            Time.timeScale = speed;
            gm.StartFrom(Forms.Get(form) ?? Forms.Get(Forms.First));
        }

        static float Parse(string s) => float.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float v) ? v : 0f;

        /// <summary>Every branch leads somewhere, every form can be reached and every recipe can be collected.</summary>
        void CheckData()
        {
            var reached = new HashSet<string>();
            var open = new Stack<string>();
            open.Push(Forms.First);
            while (open.Count > 0)
            {
                string id = open.Pop();
                if (!reached.Add(id)) continue;
                var f = Forms.Get(id);
                if (f == null) { Debug.LogError("Unknown form " + id); continue; }
                foreach (var n in f.next) open.Push(n);
                if (f.Micro) foreach (var n in f.needs) if (Items.Get(n.item) == null) Debug.LogError(id + " needs unknown item " + n.item);
            }
            foreach (var f in Forms.All) if (!reached.Contains(f.id)) Debug.LogError("No path leads to " + f.id);
            Write("[SMOKE] tree checked: " + reached.Count + " forms");
        }

        void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++;
            if (firstError.Length == 0) firstError = msg + "\n" + stack;
        }

        void Write(string line)
        {
            Debug.Log(line);
            if (Application.platform == RuntimePlatform.WebGLPlayer) return;
            try { File.AppendAllText(Path.Combine(outDir, "smoke_log.txt"), line + "\n"); } catch (IOException) { }
        }

        void Shot(string name)
        {
            if (Application.platform != RuntimePlatform.WebGLPlayer) ScreenCapture.CaptureScreenshot(Path.Combine(outDir, name + ".png"));
        }

        void Check(bool ok, string what)
        {
            if (ok) Write("[SMOKE] ok: " + what);
            else Debug.LogError("Check failed: " + what);
        }

        void Update()
        {
            if (busy) return;
            float t = Time.realtimeSinceStartup - start;
            if (gm.Form.id != lastForm)
            {
                if (lastForm.Length > 0) Write($"[SMOKE] {lastForm} took {Time.time - formSince:0} game seconds");
                lastForm = gm.Form.id;
                formSince = Time.time;
                nextShot = Mathf.Min(nextShot, t + 1.8f);
            }
            if (gm.Save.points > 0) gm.SpendPoint(Random.Range(1, 4));
            if (gm.Phase == Phase.Playing && gm.Ready && !gm.Form.Micro)
            {
                if (gm.Form.Apex) { Shot("apex_" + gm.Form.id); Finish(t); return; }
                gm.Choose();
                string pick = gm.Form.next[Random.Range(0, gm.Form.next.Length)];
                foreach (var n in gm.Form.next) if (path.Contains(n)) pick = n;
                gm.Evolve(Forms.Get(pick));
            }
            if (t >= nextBeat)
            {
                nextBeat += 5f;
                Write($"[SMOKE] t={t:0} {Status()} deaths={gm.Deaths} kills={gm.Kills} organisms={World.Organisms.Count} items={World.Morsels.Count} errors={errors} fps={1f / Mathf.Max(0.0001f, Time.unscaledDeltaTime):0}");
            }
            if (t >= nextShot)
            {
                nextShot = t + 8f;
                Shot("play_" + shot++.ToString("00") + "_" + gm.Form.id);
            }
            if (t >= duration) Finish(t);
        }

        string Status()
        {
            if (gm.Cluster != null) return $"{gm.Form.id} {gm.Cluster.Progress * 100f:0}% pieces={gm.Cluster.Pieces}";
            var a = gm.Animal;
            return a == null ? gm.Form.id : $"{gm.Form.id} growth={a.growth:0}/{gm.Form.goal} hp={a.hp:0}/{a.MaxHp:0}";
        }

        IEnumerator Tour()
        {
            var kn = tour.Split('/');
            int k = (int)Parse(kn[0]), n = Mathf.Max(1, (int)Parse(kn[1]));
            gm.autopilot = true;
            for (int i = k; i < Forms.All.Count; i += n)
            {
                var f = Forms.All[i];
                gm.StartFrom(f);
                gm.Hud.Banner(f);
                yield return new WaitForSeconds(2.2f);
                Shot("form_" + i.ToString("00") + "_" + f.id);
                yield return new WaitForSeconds(0.2f);
                Check(World.Organisms.Count > 5 && World.Morsels.Count > 40, f.id + " has company and food");
            }
            Finish(Time.realtimeSinceStartup - start);
        }

        IEnumerator Ui()
        {
            var wait = new WaitForSecondsRealtime(0.7f);
            yield return wait;
            Shot("ui_menu");
            yield return wait;
            Check(gm.Phase == Phase.Menu, "starts in the menu");
            gm.Play();
            yield return wait;
            Check(gm.Phase == Phase.Playing && gm.Form.id == "atom", "plays as an atom");

            // The recipe completes the form without any click.
            foreach (var need in gm.Form.needs) for (int i = 0; i < need.count; i++) gm.Cluster.Add(Items.Get(need.item), Random.onUnitSphere * 2f);
            yield return new WaitForSecondsRealtime(2.5f);
            Check(gm.Form.id == "molecule", "a finished recipe evolves");
            Shot("ui_evolved");
            yield return wait;

            // Being absorbed keeps two thirds.
            for (int i = 0; i < 4; i++) gm.Cluster.Add(Items.Get("water"), Random.onUnitSphere * 2f);
            yield return null;
            yield return null;
            int before = gm.Cluster.Pieces;
            World.Kill(World.Player, null);
            yield return wait;
            Check(gm.Phase == Phase.Dead, "the player can die");
            Shot("ui_death");
            yield return new WaitForSecondsRealtime(2.5f);
            Check(gm.Phase == Phase.Playing && !World.Player.dead && gm.Cluster.Pieces >= before * 2 / 3, "comes back with two thirds of " + before + " pieces");

            foreach (var f in Forms.All) if (!f.Apex && !gm.Save.found.Contains(f.id) && f.tier != 14) gm.Save.found.Add(f.id);
            gm.StartFrom(Forms.Get("jawless"));
            gm.Grow(999f);
            yield return wait;
            Check(gm.Save.points == 3, "three trait points per species");
            Shot("ui_points");
            yield return wait;
            float hp = gm.Animal.MaxHp;
            gm.SpendPoint(3);
            Check(gm.Animal.MaxHp > hp && gm.Save.points == 2, "bones add health");
            yield return KinCheck("jawless", false);
            yield return KinCheck("worm", true);
            gm.Choose();
            yield return wait;
            Check(gm.Phase == Phase.Choosing, "opens the choice");
            Shot("ui_choice");
            yield return wait;
            gm.Evolve(Forms.Get("lobefin"));
            gm.Grow(999f);
            gm.Choose();
            gm.Evolve(Forms.Get("amphibian"));
            yield return wait;
            Check(World.Realm == Realm.Land, "the amphibian walks on land");

            gm.Hud.ToggleTree();
            yield return wait;
            Check(gm.Hud.Covered, "the tree opens");
            Shot("ui_tree");
            yield return wait;
            gm.Hud.Back();
            Check(!gm.Hud.Covered, "the tree closes");

            // Save and load give the same state.
            gm.StartFrom(Forms.Get("trex"));
            gm.Grow(40f);
            gm.Store();
            var loaded = SaveData.Load();
            Check(loaded.form == "trex" && Mathf.Abs(loaded.growth - gm.Animal.growth) < 0.01f && loaded.found.Contains("jawless"), "progress is saved");
            gm.Grow(999f);
            yield return wait;
            Check(gm.Save.mastered.Contains("trex") && gm.Hud.Covered, "a fully grown apex species is celebrated");
            Shot("ui_apex");
            yield return wait;
            gm.Hud.Back();
            gm.ToMenu();
            yield return wait;
            Shot("ui_menu2");
            yield return wait;
            Finish(Time.realtimeSinceStartup - start);
        }

        /// <summary>The player can bite and eat other species, but not its own.</summary>
        IEnumerator KinCheck(string id, bool edible)
        {
            var me = gm.Animal;
            var o = Animal.Spawn(Forms.Get(id), me.Mouth, false);
            o.safeFor = 0f;
            float full = o.hp;
            for (float t = 0f; t < 1.5f && o.hp >= full; t += Time.deltaTime)
            {
                o.Pos = me.Mouth;
                me.TryBite(o);
                yield return null;
            }
            Check(o.hp < full == edible, id + (edible ? " can" : " cannot") + " be bitten by " + me.form.id);
            World.Kill(o, null);
            int left = 0, wanted = 0;
            foreach (var m in World.Morsels) if (m.from == o.form) { left++; if (me.Wants(m)) wanted++; }
            Check(left > 0 && wanted == (edible ? left : 0), id + " remains" + (edible ? " can" : " cannot") + " be eaten by " + me.form.id);
        }

        void Finish(float t)
        {
            busy = true;
            Write($"[SMOKE] done after {t:0.0}s at {Status()} deaths={gm.Deaths} kills={gm.Kills} errors={errors}");
            if (firstError.Length > 0) Write("[SMOKE] first error: " + firstError);
            Time.timeScale = 1f;
            Invoke(nameof(QuitNow), 0.6f);
        }

        void QuitNow() => Application.Quit(errors == 0 ? 0 : 1);
    }
}
