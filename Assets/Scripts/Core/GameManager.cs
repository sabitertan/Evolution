using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Evo
{
    public enum Phase { Menu, Playing, Choosing, Dead }

    /// <summary>Runs the game: input, evolving, traits, death and saving.</summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager I { get; private set; }

        public SaveData Save { get; private set; }
        public Phase Phase { get; private set; } = Phase.Menu;
        public Hud Hud { get; private set; }
        public World World { get; private set; }
        public Form Form { get; private set; }

        /// <summary>The automated test lets the computer play.</summary>
        public bool autopilot;
        public int Deaths { get; private set; }
        public int Kills { get; private set; }

        InputAction move, surge;
        float respawnIn, saveIn = 10f, evolveIn, sinceHurt = 99f;
        bool apexShown;

        public Animal Animal => World.Player as Animal;
        public Cluster Cluster => World.Player as Cluster;

        void Awake()
        {
            I = this;
            Application.targetFrameRate = Application.isMobilePlatform ? 60 : -1;
            Save = SaveData.Load();
            Sfx.Init(gameObject);
            Sfx.Muted = Save.muted;
            FX.Init(transform);

            var cam = Camera.main;
            if (cam == null)
            {
                cam = new GameObject("Main Camera") { tag = "MainCamera" }.AddComponent<Camera>();
                cam.gameObject.AddComponent<AudioListener>();
            }
            cam.clearFlags = CameraClearFlags.SolidColor;
            CameraRig.Create(cam);

            move = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w").With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/s").With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/a").With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/d").With("Right", "<Keyboard>/rightArrow");
            move.AddBinding("<Gamepad>/leftStick");
            surge = new InputAction("Surge", InputActionType.Button);
            surge.AddBinding("<Keyboard>/space");
            surge.AddBinding("<Keyboard>/shift");
            surge.AddBinding("<Gamepad>/buttonSouth");
            move.Enable();
            surge.Enable();

            World = World.Create();
            Hud = Hud.Create(this);
            Begin(Forms.Get(Save.form), Save.contents, Save.growth, false);
            Hud.ShowMenu(true);
        }

        void OnDestroy()
        {
            move?.Dispose();
            surge?.Dispose();
        }

        // ------------------------------------------------------------ flow

        void Begin(Form f, List<string> contents, float growth, bool zoom)
        {
            Form = f;
            Save.form = f.id;
            if (!Save.found.Contains(f.id)) Save.found.Add(f.id);
            World.Begin(f, contents, growth);
            if (autopilot) World.Player.brain = new Brain(World.Player, 0.6f);
            evolveIn = 1.1f;
            apexShown = Save.mastered.Contains(f.id) && growth >= f.goal;
            CameraRig.Arrive(zoom);
            Hud.OnForm(f);
        }

        /// <summary>Leaves the menu.</summary>
        public void Play()
        {
            Phase = Phase.Playing;
            Hud.ShowMenu(false);
            Hud.Banner(Form);
            Sfx.Click();
        }

        public void ToMenu()
        {
            Store();
            Phase = Phase.Menu;
            Hud.ShowMenu(true);
        }

        /// <summary>Everything from the first atom again. Species already found stay in the tree.</summary>
        public void NewGame() => StartFrom(Forms.Get(Forms.First));

        /// <summary>Starts at any species that was found before, with the traits a lineage normally has by then.</summary>
        public void StartFrom(Form f)
        {
            int t = f.Micro ? 0 : 1 + Mathf.Max(0, f.tier - 8);
            Save.traits = new Traits { nerves = t, muscles = t, bones = t };
            Save.points = Save.steps = 0;
            Begin(f, null, 0f, true);
            Phase = Phase.Playing;
            Hud.ShowMenu(false);
            Hud.Banner(f);
            Sfx.Evolve();
            Store();
        }

        public bool Ready => World.Player != null && !World.Player.dead && (Cluster != null ? Cluster.Complete : Animal.growth >= Form.goal);

        public void Evolve(Form next)
        {
            // The body plan of the colony becomes the first traits.
            if (Form.id == "colony") Save.traits = new Traits { nerves = 1, muscles = 1, bones = 1 };
            Save.steps = 0;
            Begin(next, null, 0f, true);
            Phase = Phase.Playing;
            Hud.CloseChoice();
            Hud.Flash();
            Hud.Banner(next);
            Sfx.Evolve();
            FX.Burst(World.Player.Pos, new Color(1f, 0.9f, 0.5f), 40, 1.5f);
            Store();
        }

        /// <summary>Opens the choice of the next species.</summary>
        public void Choose()
        {
            if (Phase != Phase.Playing || !Ready || Form.Apex) return;
            Phase = Phase.Choosing;
            Hud.OpenChoice(Form);
            Sfx.Click();
        }

        public void CancelChoice()
        {
            Hud.CloseChoice();
            if (Phase == Phase.Choosing) Phase = Phase.Playing;
        }

        // ------------------------------------------------------------ events from the world

        public void OnPicked(Item item) => Hud.Pop(item.id);

        public void OnHurt()
        {
            if (sinceHurt > 0.3f) Hud.Hurt();
            sinceHurt = 0f;
        }

        public void Grow(float value)
        {
            var a = Animal;
            a.growth = Mathf.Min(Form.goal, a.growth + value);
            while (Save.steps < 3 && a.growth >= Form.goal * (Save.steps + 1) * 0.25f)
            {
                Save.steps++;
                Save.points++;
                Sfx.Point();
                Hud.Toast("Your body adapts. Choose nerves, muscles or bones.");
            }
        }

        public void OnKill(Organism o)
        {
            Kills++;
            Hud.Toast(o is Cluster ? "Absorbed a rival " + o.form.name : "Hunted down: " + o.form.name);
        }

        public void OnPlayerDied(Organism by)
        {
            Deaths++;
            Phase = Phase.Dead;
            respawnIn = 2.4f;
            Sfx.Die();
            CameraRig.Shake(0.8f);
            string who = by == null ? "the world" : by.form.id == Form.id ? "a bigger " + by.form.name : by.form.name;
            Hud.Died((Form.Micro ? "Torn apart by " : "Eaten by ") + who);
        }

        void Respawn()
        {
            // Not back to zero: two thirds of the pieces or of the growth survive.
            int keep = Save.contents.Count * 2 / 3;
            if (Form.Micro) Save.contents.RemoveRange(keep, Save.contents.Count - keep);
            else Save.growth *= 0.65f;
            Begin(Form, Save.contents, Save.growth, false);
            World.Player.safeFor = 5f;
            Phase = Phase.Playing;
        }

        /// <summary>1 nerves, 2 muscles, 3 bones.</summary>
        public void SpendPoint(int which)
        {
            if (Save.points <= 0 || Form.Micro) return;
            Save.points--;
            float before = Animal != null ? Animal.MaxHp : 0f;
            if (which == 1) Save.traits.nerves++;
            else if (which == 2) Save.traits.muscles++;
            else Save.traits.bones++;
            if (Animal != null) Animal.hp += Animal.MaxHp - before;
            Sfx.Point();
        }

        public void ToggleSound()
        {
            Save.muted = Sfx.Muted = !Save.muted;
            Sfx.Apply();
            Store();
        }

        public void Store()
        {
            Snapshot();
            Save.Store();
        }

        void Snapshot()
        {
            if (World.Player == null || World.Player.dead) return;
            if (Cluster != null) { Save.contents = Cluster.Contents(); Save.growth = 0f; }
            else { Save.contents = new List<string>(); Save.growth = Animal.growth; }
        }

        // ------------------------------------------------------------ every frame

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f * Mathf.Max(1f, Time.timeScale));
            Keys();
            bool frozen = Phase == Phase.Choosing || Hud.Covered;
            var p = World.Player;
            if (!frozen && p != null)
            {
                if (Phase == Phase.Menu)
                {
                    p.move = Vector2.zero;
                    p.surge = false;
                    p.safeFor = 1f;
                }
                else if (!autopilot)
                {
                    p.move = Vector2.ClampMagnitude(move.ReadValue<Vector2>() + FloatingJoystick.Value, 1f);
                    p.surge = surge.IsPressed() || Hud.SurgeHeld;
                }
                Snapshot();         // before anything can kill the player
                World.Tick(dt);
            }
            sinceHurt += dt;

            if (Phase == Phase.Dead && (respawnIn -= dt) <= 0f) Respawn();
            else if (Phase == Phase.Playing && Ready && !frozen)
            {
                if (Form.Micro)
                {
                    // Chemistry does not ask. The new form appears once the last piece is in place.
                    if ((evolveIn -= dt) <= 0f) Evolve(Forms.Get(Form.next[0]));
                }
                else if (Form.Apex && !apexShown)
                {
                    apexShown = true;
                    if (!Save.mastered.Contains(Form.id)) Save.mastered.Add(Form.id);
                    Store();
                    Sfx.Evolve();
                    Hud.ShowApex(Form);
                }
            }
            if ((saveIn -= dt) <= 0f)
            {
                saveIn = 10f;
                if (Phase == Phase.Playing) Store();
            }
        }

        void Keys()
        {
            var k = Keyboard.current;
            var g = Gamepad.current;
            if (k != null)
            {
                if (k.tabKey.wasPressedThisFrame || k.tKey.wasPressedThisFrame) Hud.ToggleTree();
                if (k.escapeKey.wasPressedThisFrame) Hud.Back();
                if (k.mKey.wasPressedThisFrame) ToggleSound();
                if (Phase == Phase.Menu && !Hud.Covered && k.enterKey.wasPressedThisFrame) Play();
                else if (Phase == Phase.Playing && !Hud.Covered)
                {
                    if (k.eKey.wasPressedThisFrame) Choose();
                    if (k.digit1Key.wasPressedThisFrame) SpendPoint(1);
                    if (k.digit2Key.wasPressedThisFrame) SpendPoint(2);
                    if (k.digit3Key.wasPressedThisFrame) SpendPoint(3);
                }
                else if (Phase == Phase.Choosing)
                    for (int i = 0; i < Form.next.Length; i++)
                        if (k[Key.Digit1 + i].wasPressedThisFrame) { Evolve(Forms.Get(Form.next[i])); break; }
            }
            if (g != null && g.buttonNorth.wasPressedThisFrame) Choose();
        }

        void OnApplicationPause(bool paused)
        {
            if (paused && Save != null) Store();
        }

        void OnApplicationQuit() => Store();
    }
}
