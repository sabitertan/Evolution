# Evolution

**Play in the browser: https://sabitertan.github.io/Evolution/**

A game about growing from a single carbon atom to the top of the food chain, for Unity 6 (6000.7.1f1) and URP.
All models, sounds and worlds are generated from code, so there are no imported assets.

## The game
**Chemistry and cells.** You pull loose parts towards you and bond with them. Rivals are after the same parts, and
bigger ones tear pieces off smaller ones.

Carbon Atom → Molecule → Complex Molecule → Amino Acid → Protein → Protocell → Complex Cell → Cell Colony → Proto-Worm

- Each stage has a recipe, shown at the bottom. When it is complete, you evolve.
- As a protein you close a ring of lipids into a membrane. As a protocell you swallow organelles. As a colony you gather nerve, muscle and bone cells.
- A rival that finishes the recipe first becomes stronger.

**Animals.** You eat to grow, and each species earns three trait points: **nerves** (pull farther, see more, recover breath
faster), **muscles** (speed and bite) and **bones** (health). When the growth bar is full, you choose what to become.

- Sea: jellyfish, squid, sharks, ray-finned fish, dolphins, orcas and whales.
- The lobe-finned fish walks out of the water. On land you can become a dinosaur, a bird, a mammal or a human.
- A wolf can go back to the sea and become a dolphin.
- 34 species, 13 of them at the end of a branch. Every form you find can be started again from the tree of life.

**Rings:** green is prey, red is dangerous, yellow is an even match, white is your own species. Animals never bite or eat their own species;
molecules and cells still compete with their own kind. If you are eaten, you keep about two thirds of your progress.

**Controls:** WASD, arrows, gamepad stick or drag to move. **Space** pulls harder or sprints. **E** evolves, **1 2 3** choose traits,
**Tab** opens the tree of life, **M** mutes, **Esc** goes back.

## Open, play, build
- Open the folder in Unity, open `Assets/Scenes/Main.unity` and press **Play**.
- Menu **Evolution**: *Set Up Project* (safe to repeat), *Build Windows*, *Build WebGL*. Needs Unity 6000.7.1f1.
- `sh build.sh` builds `Builds/Windows/Evolution.exe`. `sh build.sh WebGL` builds for the browser.
- `sh smoke.sh` runs the automated checks: the interface, a picture of every form, and whole lineages played by the computer.
  Pictures and logs go to `Logs/smoke`. Options are listed in `Assets/Scripts/Core/SmokeTest.cs`.

## Publish the browser version
1. Commit and push your changes to `main`.
2. Run `sh publish.sh`. It builds the browser version on this computer, pushes it to the `web` branch and starts the
   *Publish to GitHub Pages* workflow. `--no-build` publishes what is already in `Builds/WebGL`.

Pushing to `main` alone does not change the site. `web` holds only the latest build and is replaced every time, so do not edit it.
Opening the site with `?smoke` at the end lets the computer play (progress is logged in the browser console).

## Where to tune
| What | File |
|---|---|
| Recipes, species, stats, growth needed, who evolves into whom | `Assets/Scripts/Data/Forms.cs` |
| Atoms, organelles and food | `Assets/Scripts/Data/Items.cs` |
| Pulling and tearing apart | `Assets/Scripts/Life/Cluster.cs`, `World.Pull` |
| Animal movement, biting, trait effects | `Assets/Scripts/Life/Animal.cs` |
| Rival behaviour | `Assets/Scripts/Life/Brain.cs` |
| Spawning, scenery, colours of each realm, camera distance (`View`) | `Assets/Scripts/World/World.cs` |
| Animal bodies | `Assets/Scripts/World/Animals.cs` |
| Death, evolving, saving | `Assets/Scripts/Core/GameManager.cs` |

**Adding a species:** add a line in `Forms.cs`, name it in the `next` list of its ancestor, and give it a body in `Animals.cs`.
