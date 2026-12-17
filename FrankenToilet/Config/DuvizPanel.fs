namespace FrankenToilet.Config

type DuvizPanel(parentPanel) as panel =
    inherit Panel(parentPanel, "Duviz")
    
    member val LevelEditsHeader = Header(panel, "-- Level Edits settings --")
    member val EnableLevelEdits = Bool(panel,   "Enable level edits", true)
    member val LevelEdits       = LevelEditsPanel(panel)

    member val EventsHeader = Header(panel, "-- Events settings --")
    member val EnableEvents = Bool(panel,   "Enable events", true)
    member val Events       = EventsPanel(panel)

    member val RevolverZoomGoBrrrrr = Bool(panel, "Revolver zoom go brrrrr",   true)
    member val SisyphusStealsUrGuns = Bool(panel, "Sisyphus steals your guns", true)
    member val NoMoreHookpoints     = Bool(panel, "No more hookpoints",        true)
    member val EnableSmashHP        = Bool(panel, "Enable Smash bros like HP", true)
    member val WaterDamagesU        = Bool(panel, "Water damages you",         true)
    member val BuffLeviathan        = Bool(panel, "Buff Leviathan",            true)
    member val EnableJesus          = Bool(panel, "Enable Jesus on death",      true)

and LevelEditsPanel(parentPanel) as panel =
    inherit Panel(parentPanel, "Level Edits")
    
    member val Enable1_4WideV2     = Bool(panel, "Enable 1-4 Wide V2",     true)
    member val Enable2_1Transgener = Bool(panel, "Enable 2-1 transsky",    true)
    member val Enable1_SMissingTex = Bool(panel, "Remove 1-S textures",    true)
    member val Enable4_4MissingTex = Bool(panel, "Remove 4-4 textures",    true)
    member val Enable5_3Spinnnning = Bool(panel, "Enable Spinning in 5-3", true)
    member val EnableWrathDrainage = Bool(panel, "Drain Wrath?",           true)


and EventsPanel(parentPanel) as panel =
    inherit Panel(parentPanel, "Events")
    
    member val Explode    = Bool(panel, "Explode",                      true)
    member val NotFound   = Bool(panel, "Not found (removes textures)", true)
    member val Minos      = Bool(panel, "Spawns minos prime",           true)
    member val Balls      = Bool(panel, "Spawns bouncy balls",          true)
    member val BlueScreen = Bool(panel, "Blue screen",                  true)
    member val NoWeapons  = Bool(panel, "No weapons",                   true)
    member val ResetHP    = Bool(panel, "Reset percentage (aka HP)",    true)
    member val AddHP      = Bool(panel, "Add percentage (aka heal)",    true)
    member val Spin       = Bool(panel, "Speennn (spins u :3)",         true)
    member val GoAway     = Bool(panel, "Go away (flings u)",           true)
    member val Pause      = Bool(panel, "Pause (pauses the game)",      true)
    member val nOSTAMINA  = Bool(panel, "nO STAMINA",                   true)
    member val Imagine    = Bool(panel, "Imagine (flings u more)",      true)
    member val GodIsAngi  = Bool(panel, "God is angry",                 true)