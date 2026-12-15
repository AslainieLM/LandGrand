using System.Collections.Generic; // Gives IList for the pickup spots (D-087)
using System.Linq; // Gives Select and Distinct
using LandGrand.Play; // Gives access to AnimalHerd
using LandGrand.Rules; // Reads the animal placements
using UnityEngine; // Uses sprites and positions
using K = PixelSceneKit; // Short name for the shared scene helpers
using M = global::MainMenuBuilder; // Short name for the shared drawing helpers

public static partial class LevelBuilder // The animal part of the level builder (D-082)
{ // Opens the builder
    const string AnimalArtScript = "Tools/Art/make_animals_art.py --install"; // Draws the animal pictures
    const string AnimalAudioScript = "Tools/Audio/make_animals_audio.py"; // Makes the animal calls
    static readonly (AnimalKind kind, AnimalPose pose, string file, int count, float seconds)[] AnimalPictures = // Every pose and its picture files
    { // Opens the list
        (AnimalKind.Deer, AnimalPose.Walk, "deer_walk", 3, 0.18f), // Walks
        (AnimalKind.Deer, AnimalPose.Nap, "deer_nap", 2, 0.5f), // Sleeps
        (AnimalKind.Deer, AnimalPose.Graze, "deer_graze", 2, 0.4f), // Eats with its head down (D-087)
        (AnimalKind.Deer, AnimalPose.LookUp, "deer_lookup", 1, 1f), // Looks at the explorer (D-087)
        (AnimalKind.Deer, AnimalPose.Run, "deer_run", 2, 0.1f), // Flees (D-087)
        (AnimalKind.Deer, AnimalPose.Rest, "deer_lookup", 1, 1f), // Waits after fleeing, still watching (D-087)
        (AnimalKind.WildPig, AnimalPose.Wait, "pig_wait", 1, 1f), // Stands
        (AnimalKind.WildPig, AnimalPose.Rest, "pig_wait", 1, 1f), // Rests after a run
        (AnimalKind.WildPig, AnimalPose.Warn, "pig_warn", 2, 0.1f), // Paws the ground
        (AnimalKind.WildPig, AnimalPose.Run, "pig_run", 2, 0.1f), // Runs
        (AnimalKind.WildPig, AnimalPose.Nap, "pig_nap", 2, 0.5f), // Sleeps
        (AnimalKind.WildPig, AnimalPose.Graze, "pig_graze", 2, 0.3f), // Roots in the ground with its snout (D-087)
        (AnimalKind.WildPig, AnimalPose.LookUp, "pig_lookup", 1, 1f), // Lifts its head at the explorer (D-087)
        (AnimalKind.Kite, AnimalPose.Circle, "kite_circle", 3, 0.15f), // Circles
        (AnimalKind.Kite, AnimalPose.Dive, "kite_dive", 1, 1f), // Dives
        (AnimalKind.Kite, AnimalPose.Perch, "kite_perch", 2, 0.6f), // Sits on a hidden pickup and turns its head (D-087)
        (AnimalKind.Bat, AnimalPose.Circle, "bat_fly", 3, 0.12f), // Flaps around its small loop (D-087)
        (AnimalKind.Wildebeest, AnimalPose.Walk, "wildebeest_walk", 3, 0.15f), // Walks (D-087)
        (AnimalKind.Wildebeest, AnimalPose.Graze, "wildebeest_graze", 2, 0.4f), // Eats with its head down
        (AnimalKind.Wildebeest, AnimalPose.LookUp, "wildebeest_lookup", 1, 1f), // Looks at the explorer
        (AnimalKind.Wildebeest, AnimalPose.Run, "wildebeest_walk", 3, 0.07f), // Flees: the walk, faster
        (AnimalKind.Wildebeest, AnimalPose.Rest, "wildebeest_lookup", 1, 1f), // Waits after fleeing, still watching
        (AnimalKind.Wildebeest, AnimalPose.Nap, "wildebeest_nap", 2, 0.5f), // Sleeps
        (AnimalKind.Cattle, AnimalPose.Walk, "cattle_walk", 3, 0.15f), // Walks (D-087)
        (AnimalKind.Cattle, AnimalPose.Graze, "cattle_graze", 2, 0.4f), // Eats with its head down
        (AnimalKind.Cattle, AnimalPose.LookUp, "cattle_lookup", 1, 1f), // Looks at the explorer
        (AnimalKind.Cattle, AnimalPose.Run, "cattle_walk", 3, 0.07f), // Flees: the walk, faster
        (AnimalKind.Cattle, AnimalPose.Rest, "cattle_lookup", 1, 1f), // Waits after fleeing, still watching
        (AnimalKind.Cattle, AnimalPose.Nap, "cattle_nap", 2, 0.5f), // Sleeps
        (AnimalKind.Horse, AnimalPose.Walk, "horse_walk", 3, 0.15f), // Walks (D-087)
        (AnimalKind.Horse, AnimalPose.Graze, "horse_graze", 2, 0.4f), // Eats with its head down
        (AnimalKind.Horse, AnimalPose.LookUp, "horse_lookup", 1, 1f), // Looks at the explorer
        (AnimalKind.Horse, AnimalPose.Run, "horse_walk", 3, 0.07f), // Flees: the walk, faster
        (AnimalKind.Horse, AnimalPose.Rest, "horse_lookup", 1, 1f), // Waits after fleeing, still watching
        (AnimalKind.Horse, AnimalPose.Nap, "horse_nap", 2, 0.5f), // Sleeps
        (AnimalKind.Llama, AnimalPose.Walk, "llama_walk", 3, 0.15f), // Walks (D-087)
        (AnimalKind.Llama, AnimalPose.Graze, "llama_graze", 2, 0.4f), // Eats with its head down
        (AnimalKind.Llama, AnimalPose.LookUp, "llama_lookup", 1, 1f), // Looks at the explorer
        (AnimalKind.Llama, AnimalPose.Run, "llama_walk", 3, 0.07f), // Flees: the walk, faster
        (AnimalKind.Llama, AnimalPose.Rest, "llama_lookup", 1, 1f), // Waits after fleeing, still watching
        (AnimalKind.Llama, AnimalPose.Nap, "llama_nap", 2, 0.5f), // Sleeps
        (AnimalKind.Gelada, AnimalPose.Walk, "gelada_walk", 3, 0.15f), // Walks (D-087)
        (AnimalKind.Gelada, AnimalPose.Graze, "gelada_graze", 2, 0.4f), // Eats with its head down
        (AnimalKind.Gelada, AnimalPose.LookUp, "gelada_lookup", 1, 1f), // Looks at the explorer
        (AnimalKind.Gelada, AnimalPose.Run, "gelada_walk", 3, 0.07f), // Flees: the walk, faster
        (AnimalKind.Gelada, AnimalPose.Rest, "gelada_lookup", 1, 1f), // Waits after fleeing, still watching
        (AnimalKind.Gelada, AnimalPose.Nap, "gelada_nap", 2, 0.5f), // Sleeps
        (AnimalKind.Yak, AnimalPose.Walk, "yak_walk", 3, 0.15f), // Walks (D-087)
        (AnimalKind.Yak, AnimalPose.Graze, "yak_graze", 2, 0.4f), // Eats with its head down
        (AnimalKind.Yak, AnimalPose.LookUp, "yak_lookup", 1, 1f), // Looks at the explorer
        (AnimalKind.Yak, AnimalPose.Run, "yak_walk", 3, 0.07f), // Flees: the walk, faster
        (AnimalKind.Yak, AnimalPose.Rest, "yak_lookup", 1, 1f), // Waits after fleeing, still watching
        (AnimalKind.Yak, AnimalPose.Nap, "yak_nap", 2, 0.5f), // Sleeps
        (AnimalKind.Ibex, AnimalPose.Walk, "ibex_walk", 3, 0.18f), // Walks (D-087)
        (AnimalKind.Ibex, AnimalPose.Graze, "ibex_graze", 2, 0.4f), // Eats with its head down
        (AnimalKind.Ibex, AnimalPose.LookUp, "ibex_lookup", 1, 1f), // Looks at the explorer
        (AnimalKind.Ibex, AnimalPose.Run, "ibex_run", 2, 0.1f), // Flees
        (AnimalKind.Ibex, AnimalPose.Rest, "ibex_lookup", 1, 1f), // Waits after fleeing, still watching
        (AnimalKind.Ibex, AnimalPose.Nap, "ibex_nap", 2, 0.5f), // Sleeps
        (AnimalKind.Macaque, AnimalPose.Walk, "macaque_walk", 3, 0.18f), // Walks (D-087)
        (AnimalKind.Macaque, AnimalPose.Graze, "macaque_graze", 2, 0.4f), // Eats with its head down
        (AnimalKind.Macaque, AnimalPose.LookUp, "macaque_lookup", 1, 1f), // Looks at the explorer
        (AnimalKind.Macaque, AnimalPose.Run, "macaque_run", 2, 0.1f), // Flees
        (AnimalKind.Macaque, AnimalPose.Rest, "macaque_lookup", 1, 1f), // Waits after fleeing, still watching
        (AnimalKind.Macaque, AnimalPose.Nap, "macaque_nap", 2, 0.5f), // Sleeps
        (AnimalKind.BlueMonkey, AnimalPose.Walk, "blue_monkey_walk", 3, 0.18f), // Walks (D-087)
        (AnimalKind.BlueMonkey, AnimalPose.Graze, "blue_monkey_graze", 2, 0.4f), // Eats with its head down
        (AnimalKind.BlueMonkey, AnimalPose.LookUp, "blue_monkey_lookup", 1, 1f), // Looks at the explorer
        (AnimalKind.BlueMonkey, AnimalPose.Run, "blue_monkey_run", 2, 0.1f), // Flees
        (AnimalKind.BlueMonkey, AnimalPose.Rest, "blue_monkey_lookup", 1, 1f), // Waits after fleeing, still watching
        (AnimalKind.BlueMonkey, AnimalPose.Nap, "blue_monkey_nap", 2, 0.5f), // Sleeps
        (AnimalKind.Nene, AnimalPose.Walk, "nene_walk", 3, 0.18f), // Walks (D-087)
        (AnimalKind.Nene, AnimalPose.Graze, "nene_graze", 2, 0.4f), // Eats with its head down
        (AnimalKind.Nene, AnimalPose.LookUp, "nene_lookup", 1, 1f), // Looks at the explorer
        (AnimalKind.Nene, AnimalPose.Run, "nene_run", 2, 0.1f), // Flees
        (AnimalKind.Nene, AnimalPose.Rest, "nene_lookup", 1, 1f), // Waits after fleeing, still watching
        (AnimalKind.Nene, AnimalPose.Nap, "nene_nap", 2, 0.5f), // Sleeps
        (AnimalKind.Monitor, AnimalPose.Wait, "monitor_wait", 1, 1f), // Lies still (D-087)
        (AnimalKind.Monitor, AnimalPose.Rest, "monitor_wait", 1, 1f), // Rests after a run
        (AnimalKind.Monitor, AnimalPose.Warn, "monitor_warn", 2, 0.12f), // Lifts its head and flicks its tongue
        (AnimalKind.Monitor, AnimalPose.Run, "monitor_run", 2, 0.1f), // Runs
        (AnimalKind.Monitor, AnimalPose.Nap, "monitor_nap", 2, 0.5f), // Sleeps
        (AnimalKind.Monitor, AnimalPose.Graze, "monitor_graze", 2, 0.3f), // Tastes the ground with its tongue
        (AnimalKind.Monitor, AnimalPose.LookUp, "monitor_lookup", 1, 1f), // Lifts its head at the explorer
        (AnimalKind.LuzonHornbill, AnimalPose.Circle, "luzon_hornbill_circle", 3, 0.15f), // Circles (D-087)
        (AnimalKind.LuzonHornbill, AnimalPose.Dive, "luzon_hornbill_dive", 1, 1f), // Dives
        (AnimalKind.LuzonHornbill, AnimalPose.Perch, "luzon_hornbill_perch", 2, 0.6f), // Sits on a hidden pickup
        (AnimalKind.MindanaoHornbill, AnimalPose.Circle, "mindanao_hornbill_circle", 3, 0.15f), // Circles (D-087)
        (AnimalKind.MindanaoHornbill, AnimalPose.Dive, "mindanao_hornbill_dive", 1, 1f), // Dives
        (AnimalKind.MindanaoHornbill, AnimalPose.Perch, "mindanao_hornbill_perch", 2, 0.6f), // Sits on a hidden pickup
        (AnimalKind.Chough, AnimalPose.Circle, "chough_circle", 3, 0.15f), // Circles (D-087)
        (AnimalKind.Chough, AnimalPose.Dive, "chough_dive", 1, 1f), // Dives
        (AnimalKind.Chough, AnimalPose.Perch, "chough_perch", 2, 0.6f), // Sits on a hidden pickup
        (AnimalKind.Raven, AnimalPose.Circle, "raven_circle", 3, 0.15f), // Circles (D-087)
        (AnimalKind.Raven, AnimalPose.Dive, "raven_dive", 1, 1f), // Dives
        (AnimalKind.Raven, AnimalPose.Perch, "raven_perch", 2, 0.6f), // Sits on a hidden pickup
        (AnimalKind.Hawk, AnimalPose.Circle, "hawk_circle", 3, 0.15f), // Circles (D-087)
        (AnimalKind.Hawk, AnimalPose.Dive, "hawk_dive", 1, 1f), // Dives
        (AnimalKind.Hawk, AnimalPose.Perch, "hawk_perch", 2, 0.6f), // Sits on a hidden pickup
        (AnimalKind.PhilippineEagle, AnimalPose.Circle, "ph_eagle_circle", 3, 0.15f), // Circles (D-087)
        (AnimalKind.PhilippineEagle, AnimalPose.Dive, "ph_eagle_dive", 1, 1f), // Dives
        (AnimalKind.PhilippineEagle, AnimalPose.Perch, "ph_eagle_perch", 2, 0.6f), // Sits on a hidden pickup
        (AnimalKind.GhostCrab, AnimalPose.Walk, "ghost_crab_walk", 3, 0.12f), // Walks (D-087, Hills)
        (AnimalKind.GhostCrab, AnimalPose.Graze, "ghost_crab_graze", 2, 0.4f), // Eats or feeds at the ground
        (AnimalKind.GhostCrab, AnimalPose.LookUp, "ghost_crab_lookup", 1, 1f), // Looks at the explorer
        (AnimalKind.GhostCrab, AnimalPose.Run, "ghost_crab_run", 2, 0.1f), // Flees
        (AnimalKind.GhostCrab, AnimalPose.Rest, "ghost_crab_lookup", 1, 1f), // Waits after fleeing, still watching
        (AnimalKind.GhostCrab, AnimalPose.Nap, "ghost_crab_nap", 2, 0.5f), // Sleeps
        (AnimalKind.WaterMonitor, AnimalPose.Wait, "water_monitor_wait", 1, 1f), // Stands still (D-087, Hills)
        (AnimalKind.WaterMonitor, AnimalPose.Rest, "water_monitor_wait", 1, 1f), // Rests after a run
        (AnimalKind.WaterMonitor, AnimalPose.Warn, "water_monitor_warn", 2, 0.12f), // Lifts its head and flicks its tongue
        (AnimalKind.WaterMonitor, AnimalPose.Run, "water_monitor_run", 2, 0.1f), // Runs
        (AnimalKind.WaterMonitor, AnimalPose.Nap, "water_monitor_nap", 2, 0.5f), // Sleeps
        (AnimalKind.WaterMonitor, AnimalPose.Graze, "water_monitor_graze", 2, 0.3f), // Feeds at the ground
        (AnimalKind.WaterMonitor, AnimalPose.LookUp, "water_monitor_lookup", 1, 1f), // Lifts its head at the explorer
        (AnimalKind.NativeChicken, AnimalPose.Walk, "chicken_walk", 3, 0.18f), // Walks (D-087, Hills)
        (AnimalKind.NativeChicken, AnimalPose.Graze, "chicken_graze", 2, 0.4f), // Eats or feeds at the ground
        (AnimalKind.NativeChicken, AnimalPose.LookUp, "chicken_lookup", 1, 1f), // Looks at the explorer
        (AnimalKind.NativeChicken, AnimalPose.Run, "chicken_run", 2, 0.1f), // Flees
        (AnimalKind.NativeChicken, AnimalPose.Rest, "chicken_lookup", 1, 1f), // Waits after fleeing, still watching
        (AnimalKind.NativeChicken, AnimalPose.Nap, "chicken_nap", 2, 0.5f), // Sleeps
        (AnimalKind.Civet, AnimalPose.Walk, "civet_walk", 3, 0.18f), // Walks (D-087, Hills)
        (AnimalKind.Civet, AnimalPose.Graze, "civet_graze", 2, 0.4f), // Eats or feeds at the ground
        (AnimalKind.Civet, AnimalPose.LookUp, "civet_lookup", 1, 1f), // Looks at the explorer
        (AnimalKind.Civet, AnimalPose.Run, "civet_run", 2, 0.1f), // Flees
        (AnimalKind.Civet, AnimalPose.Rest, "civet_lookup", 1, 1f), // Waits after fleeing, still watching
        (AnimalKind.Civet, AnimalPose.Nap, "civet_nap", 2, 0.5f), // Sleeps
        (AnimalKind.SerpentEagle, AnimalPose.Circle, "serpent_eagle_circle", 3, 0.15f), // Circles (D-087, Hills)
        (AnimalKind.SerpentEagle, AnimalPose.Dive, "serpent_eagle_dive", 1, 1f), // Dives
        (AnimalKind.SerpentEagle, AnimalPose.Perch, "serpent_eagle_perch", 2, 0.6f), // Sits on a hidden pickup
        (AnimalKind.Goat, AnimalPose.Wait, "goat_wait", 1, 1f), // Stands still (D-087, Hills)
        (AnimalKind.Goat, AnimalPose.Rest, "goat_wait", 1, 1f), // Rests after a run
        (AnimalKind.Goat, AnimalPose.Warn, "goat_warn", 2, 0.12f), // Lowers its horns and paws the ground
        (AnimalKind.Goat, AnimalPose.Run, "goat_run", 2, 0.1f), // Runs
        (AnimalKind.Goat, AnimalPose.Nap, "goat_nap", 2, 0.5f), // Sleeps
        (AnimalKind.Goat, AnimalPose.Graze, "goat_graze", 2, 0.3f), // Feeds at the ground
        (AnimalKind.Goat, AnimalPose.LookUp, "goat_lookup", 1, 1f), // Lifts its head at the explorer
        (AnimalKind.WaterBuffalo, AnimalPose.Walk, "water_buffalo_walk", 3, 0.15f), // Walks, like the old herds (D-087, Hills)
        (AnimalKind.WaterBuffalo, AnimalPose.Graze, "water_buffalo_graze", 2, 0.4f), // Eats with its head down
        (AnimalKind.WaterBuffalo, AnimalPose.LookUp, "water_buffalo_lookup", 1, 1f), // Looks at the explorer
        (AnimalKind.WaterBuffalo, AnimalPose.Run, "water_buffalo_walk", 3, 0.07f), // Flees: the walk, faster
        (AnimalKind.WaterBuffalo, AnimalPose.Rest, "water_buffalo_lookup", 1, 1f), // Waits after fleeing, still watching
        (AnimalKind.WaterBuffalo, AnimalPose.Nap, "water_buffalo_nap", 2, 0.5f), // Sleeps
        (AnimalKind.Sheep, AnimalPose.Walk, "sheep_walk", 3, 0.18f), // Walks (D-087, Hills)
        (AnimalKind.Sheep, AnimalPose.Graze, "sheep_graze", 2, 0.4f), // Eats or feeds at the ground
        (AnimalKind.Sheep, AnimalPose.LookUp, "sheep_lookup", 1, 1f), // Looks at the explorer
        (AnimalKind.Sheep, AnimalPose.Run, "sheep_run", 2, 0.1f), // Flees
        (AnimalKind.Sheep, AnimalPose.Rest, "sheep_lookup", 1, 1f), // Waits after fleeing, still watching
        (AnimalKind.Sheep, AnimalPose.Nap, "sheep_nap", 2, 0.5f), // Sleeps
        (AnimalKind.HerringGull, AnimalPose.Circle, "herring_gull_circle", 3, 0.15f), // Circles (D-087, Hills)
        (AnimalKind.HerringGull, AnimalPose.Dive, "herring_gull_dive", 1, 1f), // Dives
        (AnimalKind.HerringGull, AnimalPose.Perch, "herring_gull_perch", 2, 0.6f), // Sits on a hidden pickup
        (AnimalKind.Cat, AnimalPose.Walk, "cat_walk", 3, 0.18f), // Walks (D-087, Hills)
        (AnimalKind.Cat, AnimalPose.Graze, "cat_graze", 2, 0.4f), // Eats or feeds at the ground
        (AnimalKind.Cat, AnimalPose.LookUp, "cat_lookup", 1, 1f), // Looks at the explorer
        (AnimalKind.Cat, AnimalPose.Run, "cat_run", 2, 0.1f), // Flees
        (AnimalKind.Cat, AnimalPose.Rest, "cat_lookup", 1, 1f), // Waits after fleeing, still watching
        (AnimalKind.Cat, AnimalPose.Nap, "cat_nap", 2, 0.5f), // Sleeps
        (AnimalKind.YellowLeggedGull, AnimalPose.Circle, "yl_gull_circle", 3, 0.15f), // Circles (D-087, Hills)
        (AnimalKind.YellowLeggedGull, AnimalPose.Dive, "yl_gull_dive", 1, 1f), // Dives
        (AnimalKind.YellowLeggedGull, AnimalPose.Perch, "yl_gull_perch", 2, 0.6f), // Sits on a hidden pickup
        (AnimalKind.Cormorant, AnimalPose.Circle, "cormorant_circle", 3, 0.15f), // Circles (D-087, Hills)
        (AnimalKind.Cormorant, AnimalPose.Dive, "cormorant_dive", 1, 1f), // Dives
        (AnimalKind.Cormorant, AnimalPose.Perch, "cormorant_perch", 2, 0.6f), // Sits on a hidden pickup
    }; // Ends the list
    static readonly (AnimalKind kind, string file, string script)[] AnimalCalls = // The call of each kind and the script that makes it
    { // Opens the list
        (AnimalKind.Deer, "sfx_deer.wav", AnimalAudioScript), // Deer call
        (AnimalKind.WildPig, "sfx_wild_pig.wav", AnimalAudioScript), // Pig grunt
        (AnimalKind.Kite, "sfx_kite.wav", AnimalAudioScript), // Kite cry
        (AnimalKind.Bat, "sfx_bat_flap.wav", HillsNormalAudioScript), // The old soft wings (D-087)
        (AnimalKind.Wildebeest, "sfx_herd_hooves.wav", PlainsHardAudioScript), // The old soft hooves
        (AnimalKind.Cattle, "sfx_herd_hooves.wav", PlainsHardAudioScript), // The old soft hooves
        (AnimalKind.Horse, "sfx_herd_hooves.wav", PlainsHardAudioScript), // The old soft hooves
        (AnimalKind.Llama, "sfx_llama.wav", "Tools/Audio/make_plateaus_normal_audio.py"), // The old llama hum
        (AnimalKind.Gelada, "sfx_gelada.wav", "Tools/Audio/make_plateaus_hard_audio.py"), // The old gelada chatter
        (AnimalKind.Yak, "sfx_herd_hooves.wav", PlainsHardAudioScript), // The old soft hooves
        (AnimalKind.Ibex, "sfx_ibex.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087)
        (AnimalKind.Macaque, "sfx_macaque.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087)
        (AnimalKind.BlueMonkey, "sfx_blue_monkey.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087)
        (AnimalKind.Monitor, "sfx_monitor.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087)
        (AnimalKind.Nene, "sfx_nene.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087)
        (AnimalKind.LuzonHornbill, "sfx_luzon_hornbill.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087)
        (AnimalKind.MindanaoHornbill, "sfx_mindanao_hornbill.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087)
        (AnimalKind.Chough, "sfx_chough.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087)
        (AnimalKind.Raven, "sfx_raven.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087)
        (AnimalKind.Hawk, "sfx_hawk.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087)
        (AnimalKind.PhilippineEagle, "sfx_ph_eagle.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087)
        (AnimalKind.GhostCrab, "sfx_ghost_crab.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087, Hills)
        (AnimalKind.WaterMonitor, "sfx_water_monitor.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087, Hills)
        (AnimalKind.NativeChicken, "sfx_chicken.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087, Hills)
        (AnimalKind.Civet, "sfx_civet.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087, Hills)
        (AnimalKind.SerpentEagle, "sfx_serpent_eagle.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087, Hills)
        (AnimalKind.Goat, "sfx_goat.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087, Hills)
        (AnimalKind.WaterBuffalo, "sfx_herd_hooves.wav", PlainsHardAudioScript), // The old soft hooves, as for the herds (D-087, Hills)
        (AnimalKind.Sheep, "sfx_sheep.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087, Hills)
        (AnimalKind.HerringGull, "sfx_herring_gull.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087, Hills)
        (AnimalKind.Cat, "sfx_cat.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087, Hills)
        (AnimalKind.YellowLeggedGull, "sfx_yl_gull.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087, Hills)
        (AnimalKind.Cormorant, "sfx_cormorant.wav", AnimalAudioScript), // Body-type call with its species pitch (D-087, Hills)
    }; // Ends the list

    static Sprite AnimalSprite(string name) => K.Sprite(SpriteFolder + "Animals/", name, AnimalArtScript); // Loads one animal picture

    static void BuildAnimals(LevelLayout layout, LevelGeometry geometry, LevelController controller, IList<PickupSpot> spots) // Adds the animals when the layout has some
    { // Opens the part builder
        if (layout.Animals.Count == 0) return; // Most trails have none
        var herd = controller.gameObject.AddComponent<AnimalHerd>(); // One part keeps them all
        var kinds = layout.Animals.Select(a => a.Kind).Distinct().ToArray(); // Only the kinds in this level
        herd.pictures = AnimalPictures.Where(p => kinds.Contains(p.kind)).Select(p => new AnimalHerd.PosePictures { kind = p.kind, pose = p.pose, frameSeconds = p.seconds, frames = Enumerable.Range(0, p.count).Select(i => AnimalSprite($"{p.file}_{i:00}")).ToArray() }).ToArray(); // Loads their poses
        herd.voices = AnimalCalls.Where(c => kinds.Contains(c.kind)).Select(c => new AnimalHerd.Voice { kind = c.kind, call = ThemeSound(c.file, c.script) }).ToArray(); // Loads their calls
        herd.bounceSound = ThemeSound("sfx_straw_bounce.wav", "Tools/Audio/make_plains_audio.py"); // Shares the soft straw bounce
        herd.views = layout.Animals.Select(a => BuildAnimal(a, geometry.transform)).ToArray(); // Draws each animal
        herd.shadows = layout.Animals.Select(a => a.Move == AnimalMove.Swooper ? BuildDiveShadow(a, geometry.transform) : null).ToArray(); // Only flying animals have a dive shadow
        herd.perchSpots = layout.Animals.Select(a => a.Perch.HasValue ? spots.First(s => s.feet == new Vector2(a.Perch.Value.X, a.Perch.Value.Y)) : null).ToArray(); // Each bird finds the hidden pickup it lands on (D-087)
    } // Ends the part builder

    static void CoverHiddenPickup(PickupSpot spot) // Lays leaves over a hidden pickup (D-087)
    { // Opens the cover
        spot.cover = M.Renderer("Leaf Cover", AnimalSprite("leaf_cover_00"), 13, spot.transform); // Just in front of the pickup picture
        spot.cover.transform.position = LevelGeometry.ToWorld(spot.feet.x, spot.feet.y + spot.cover.sprite.rect.height / 2f); // Sits on the pickup's bottom edge
    } // Ends the cover

    static SpriteRenderer BuildAnimal(Animal animal, Transform parent) // Draws one animal at its starting place
    { // Opens the animal
        var start = new AnimalRun(animal); // The rule gives the first pose and place
        var picture = AnimalPictures.First(p => p.kind == animal.Kind && p.pose == start.Pose); // Its first picture
        var art = M.Renderer("Animal " + animal.Kind, AnimalSprite(picture.file + "_00"), 19, parent); // Just behind the explorer
        float lift = start.Flies ? 0f : art.sprite.rect.height / 2f; // Ground animals stand on their feet; flying ones are drawn by their middle
        art.transform.position = LevelGeometry.ToWorld(Mathf.Round(start.X), Mathf.Round(start.Y) + lift); // On a whole pixel
        art.flipX = start.Facing > 0; // The pictures face left
        return art; // The herd moves it
    } // Ends the animal

    static SpriteRenderer BuildDiveShadow(Animal animal, Transform parent) // Draws the hidden shadow that warns of a dive
    { // Opens the shadow
        var art = M.Renderer("Dive Shadow", AnimalSprite("kite_shadow_00"), 8, parent); // Over the ground, behind the explorer
        art.transform.position = LevelGeometry.ToWorld(Mathf.Round(new AnimalRun(animal).ShadowX), 0f); // Under the lowest point of the dive
        art.color = new Color(1f, 1f, 1f, 0.55f); // See-through
        art.enabled = false; // Hidden until the warning
        return art; // The herd shows it
    } // Ends the shadow
} // Ends the builder
