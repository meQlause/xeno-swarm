"""Which effect, marking and sound each attack uses. Boss lists follow the order of the moves in Boss.asset."""


def look(strike_sound, **values):
    return {"strikeSound": strike_sound, **values}


FILL = {"Disc": "Danger_Fill_Disc", "Lane": "Danger_Fill_Strip", "Dash": "Danger_Fill_Strip", "Cone": "Danger_Fill_Strip"}

ALIEN_LOOKS = {
    "Strike_Crawler": look("ClawSwipe", contactSeconds=0.17, gather="Strike_Claw_Gather", gatherForward=0.45, gatherHeight=0.4,
                           strike="Strike_Claw_Hit", strikeForward=0.35, strikeHeight=0.6),
    "Strike_Spitter": look("AcidSpit", contactSeconds=0.3, windUpSound="AcidCharge", gather="Strike_Acid_Gather", gatherForward=0.75,
                           gatherHeight=1.05, strike="Strike_Acid_Shot", strikeForward=0.85, strikeHeight=1),
    "Strike_Burrower": look("Eruption", windUpSound="GroundCrack", gather="Strike_Burrow_Gather", gatherHeight=0,
                            strike="Strike_Burrow_Erupt"),
    "Strike_Sporeling": look("SporeBurst", contactSeconds=0.17, windUpSound="SporeHiss", gather="Strike_Spore_Gather", gatherHeight=1.1,
                             strike="Strike_Spore_Burst"),
    "Strike_Carapace": look("ShellSlam", contactSeconds=0.23, windUpSound="ShellGrind", gather="Strike_Shell_Gather", gatherForward=0.9,
                            gatherHeight=0.1, strike="Strike_Shell_Slam", strikeForward=1.3),
    "Strike_Stalker": look("StalkerSlash", contactSeconds=0.3, windUpSound="StalkerHiss", gather="Strike_Stalker_Gather", gatherForward=0.5,
                           gatherHeight=1.1, wake="Strike_Stalker_Wake", strike="Strike_Stalker_Slash", strikeForward=0.3,
                           strikeHeight=0.9),
    "Strike_Hollow": look("HollowGrasp", contactSeconds=0.9, windUpSound="HollowWail", gather="Strike_Hollow_Gather", gatherForward=0.3,
                          gatherHeight=1.6, strike="Strike_Hollow_Grasp", strikeForward=0.9, strikeHeight=1),
    "Strike_Mimic": look("MimicBite", contactSeconds=0.17, windUpSound="FleshTear", gather="Strike_Mimic_Gather", gatherForward=0.3,
                         gatherHeight=1.3, wake="Strike_Mimic_Wake", strike="Strike_Mimic_Bite", strikeForward=0.7,
                         strikeHeight=1),
}
ALIEN_ORDER = ["Strike_Crawler", "Strike_Spitter", "Strike_Burrower", "Strike_Sporeling", "Strike_Carapace",
               "Strike_Stalker", "Strike_Hollow", "Strike_Mimic"]

TITAN = {"gather": "Strike_Titan_Gather", "gatherHeight": 1.5}
MYCO = {"gather": "Strike_Myco_Gather", "gatherHeight": 2.6}
DUNE = {"gather": "Strike_Dune_Gather", "gatherHeight": 0.2}
WARDEN = {"gather": "Strike_Warden_Gather", "gatherForward": 1.2, "gatherHeight": 3}
MEMORY = {"gather": "Strike_Memory_Gather", "gatherHeight": 2.4}
HEART = {"gather": "Strike_Heart_Gather", "gatherHeight": 3}

BOSS_LOOKS = {
    "Titan_Stomp": look("TitanStomp", contactSeconds=0.43, **TITAN, windUpSound="GroundCrack", strike="Strike_Titan_Stomp", marking="Titan_Disc",
                        spacing=1.7, sweepSeconds=0.1),
    "Titan_Spit": look("TitanSpit", **TITAN, strike="Strike_Titan_Spit", strikeForward=3.2, strikeHeight=1.7),
    "Titan_Brood": look("BroodCall", **TITAN, strike="Strike_Brood_Call"),
    "Myco_Roots": look("RootSpear", contactSeconds=0.7, **MYCO, windUpSound="RootCreak", tell="Strike_Root_Tell", strike="Strike_Root_Spear",
                       marking="Myco_Lane", spacing=1.9, sweepSeconds=0.24),
    "Myco_Wave": look("SporeWave", contactSeconds=0.3, **MYCO, windUpSound="SporeHiss", strike="Strike_Spore_Wave", marking="Myco_Ring",
                      spacing=1.5),
    "Myco_Brood": look("BroodCall", contactSeconds=0.95, **MYCO, windUpSound="SporeHiss", strike="Strike_Spore_Call"),
    "Myco_Rain": look("SporeBurst", contactSeconds=0.4, **MYCO, windUpSound="SporeHiss", tell="Strike_Spore_Rain_Tell",
                      strike="Strike_Spore_Rain", marking="Myco_Disc", spacing=1.9, sweepSeconds=0.12, leavesCloud=True),
    "Dune_Surge": look("SandBlast", contactSeconds=0.95, **DUNE, windUpSound="SandRumble", tell="Strike_Dune_Tell", wake="Strike_Dune_Wake",
                       marking="Dune_Lane", spacing=2.4),
    "Dune_Slam": look("SandBlast", contactSeconds=0.37, **DUNE, windUpSound="SandRumble", tell="Strike_Dune_Tell", strike="Strike_Dune_Slam",
                      marking="Dune_Disc", spacing=1.7, sweepSeconds=0.12),
    "Dune_Volley": look("GlassShot", contactSeconds=0.72, **DUNE, strike="Strike_Glass_Volley", strikeForward=5, strikeHeight=2.2),
    "Dune_Wave": look("SandWave", contactSeconds=0.6, **DUNE, windUpSound="SandRumble", strike="Strike_Sand_Wave", marking="Dune_Ring",
                      spacing=1.5),
    "Dune_Rain": look("GlassRain", contactSeconds=1.0, **DUNE, windUpSound="GlassShot", tell="Strike_Glass_Rain_Tell",
                      strike="Strike_Glass_Rain", marking="Glass_Disc", spacing=1.5, sweepSeconds=0.14),
    "Dune_Brood": look("BroodCall", contactSeconds=1.0, **DUNE, windUpSound="SandRumble", strike="Strike_Sand_Call", strikeForward=3),
    "Warden_Claw": look("ChitinSwing", contactSeconds=0.57, **WARDEN, windUpSound="WardenGrowl", strike="Strike_Warden_Sweep",
                        flourish="Strike_Warden_Claw", marking="Warden_Cone", spacing=2.3, sweepSeconds=0.12),
    "Warden_Spines": look("BoneVolley", contactSeconds=0.8, **WARDEN, windUpSound="WardenGrowl", tell="Strike_Root_Tell",
                          strike="Strike_Bone_Volley", marking="Warden_Lane", spacing=1.9, sweepSeconds=0.24),
    "Warden_Slam": look("ChitinSlam", contactSeconds=0.58, **WARDEN, windUpSound="WardenGrowl", tell="Strike_Root_Tell",
                        strike="Strike_Chitin_Slam", marking="Warden_Disc", spacing=1.8, sweepSeconds=0.12),
    "Warden_Rocks": look("ChitinSlam", contactSeconds=0.58, **WARDEN, windUpSound="GroundCrack", tell="Strike_Rock_Fall_Tell",
                         strike="Strike_Chitin_Slam", marking="Warden_Disc", spacing=2, sweepSeconds=0.12),
    "Warden_Charge": look("ChitinSwing", contactSeconds=1.35, **WARDEN, windUpSound="WardenGrowl", wake="Strike_Warden_Wake",
                          marking="Warden_Dash", spacing=2.4),
    "Warden_Brood": look("BroodCall", contactSeconds=0.9, **WARDEN, windUpSound="WardenGrowl", strike="Strike_Brood_Call"),
    "Memory_Lash": look("HairLash", contactSeconds=0.3, **MEMORY, windUpSound="Whisper", strike="Strike_Hair_Lash",
                        flourish="Strike_Hair_Whip", marking="Memory_Lane", spacing=2, sweepSeconds=0.16),
    "Memory_Grab": look("GhostGrab", contactSeconds=0.3, **MEMORY, windUpSound="HollowWail", strike="Strike_Ghost_Grab", marking="Memory_Cone",
                        spacing=1.3, sweepSeconds=0.16),
    "Memory_Whisper": look("Whisper", contactSeconds=0.4, **MEMORY, strike="Strike_Whisper_Wave", marking="Memory_Ring", spacing=1.5),
    "Memory_Step": look("MemoryFade", contactSeconds=0.77, **MEMORY, windUpSound="MemoryFade", strike="Strike_Memory_Step", marking="Memory_Disc",
                        spacing=1.6, sweepSeconds=0),
    "Memory_Brood": look("BroodCall", contactSeconds=1.2, **MEMORY, windUpSound="Whisper", strike="Strike_Memory_Brood"),
    "Memory_Fall": look("MemoryFall", contactSeconds=0.6, **MEMORY, windUpSound="Whisper", tell="Strike_Memory_Fall_Tell",
                        strike="Strike_Memory_Fall", marking="Memory_Disc", spacing=1.6, sweepSeconds=0.12),
    "Heart_Slam": look("FleshSlam", contactSeconds=0.57, **HEART, windUpSound="Heartbeat", tell="Strike_Flesh_Tell", strike="Strike_Flesh_Slam",
                       marking="Heart_Lane", spacing=1.8, sweepSeconds=0.18),
    "Heart_Volley": look("BloodSpit", contactSeconds=0.6, **HEART, windUpSound="Heartbeat", strike="Strike_Blood_Volley", strikeHeight=2.6),
    "Heart_Lash": look("VeinLash", contactSeconds=0.47, **HEART, windUpSound="RootCreak", tell="Strike_Flesh_Tell", strike="Strike_Vein_Lash",
                       flourish="Strike_Vein_Whip", marking="Heart_Lane", spacing=2.2, sweepSeconds=0.26),
    "Heart_Beat": look("Heartbeat", contactSeconds=0.4, **HEART, windUpSound="Heartbeat", strike="Strike_Heart_Wave", marking="Heart_Ring",
                       spacing=1.5),
    "Heart_Brood": look("BroodCall", contactSeconds=1.13, **HEART, windUpSound="Heartbeat", strike="Strike_Heart_Call"),
}

BOSS_MOVES = {
    "Assets/Data/Story/Ch3/Boss.asset": ["Myco_Roots"] * 4 + ["Myco_Wave", "Myco_Brood", "Myco_Brood", "Myco_Rain"],
    "Assets/Data/Story/Ch4/Boss.asset": ["Dune_Surge", "Dune_Slam", "Dune_Slam", "Dune_Volley", "Dune_Wave", "Dune_Rain",
                                         "Dune_Brood", "Dune_Brood"],
    "Assets/Data/Story/Ch5/Boss.asset": ["Warden_Claw", "Warden_Spines", "Warden_Slam", "Warden_Brood", "Warden_Brood",
                                         "Warden_Charge", "Warden_Spines", "Warden_Rocks"],
    "Assets/Data/Story/Ch7/Boss.asset": ["Memory_Lash", "Memory_Lash", "Memory_Grab", "Memory_Whisper"]
    + ["Memory_Step"] * 3 + ["Memory_Brood"] * 3 + ["Memory_Fall"],
    "Assets/Data/Story/Ch8/Boss.asset": ["Heart_Slam", "Heart_Slam", "Heart_Volley", "Heart_Lash", "Heart_Beat"]
    + ["Heart_Brood"] * 4,
}
PROJECTILES = {"Assets/Data/Story/Ch4/Boss.asset": "Glob_Glass", "Assets/Data/Story/Ch8/Boss.asset": "Glob_Blood"}
TITAN_ASSET, TITAN_LOOKS = "Assets/Data/Enemies/BroodTitan.asset", ["Titan_Stomp", "Titan_Spit", "Titan_Brood"]
