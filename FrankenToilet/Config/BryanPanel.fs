namespace FrankenToilet.Config

type BryanPanel(parentPanel) as panel =
    inherit Panel(parentPanel, "Bryan")

    member val EnableBridgeBurnerTransLighting = Bool(panel, "Enable bridge burner trans lighting", true)
    member val EnableCustomSkullDeathScreen    = Bool(panel, "Enable custom skull death screen",    true)
    member val EnableStupidStyles              = Bool(panel, "Enable stupid styles messages",       true)
    member val EnableTF2HeavyParryFlash        = Bool(panel, "Enable TF2 Heavy parry flash",        true)
    member val EnableTF2HeavySkulls            = Bool(panel, "Enable TF2 Heavy skulls",             true)

    member val Replace7_1Flash                    = Bool(panel, "Replace 7-1 flash",                       true)
    member val ReplaceHUDTabName                  = Bool(panel, "Replace HUD tab name",                    true)
    member val ReplaceMauriceModel                = Bool(panel, "Replace Maurice model",                   true)
    member val ReplaceSomethingWickedWithTF2Heavy = Bool(panel, "Replace Something Wicked with TF2 Heavy", true)
    member val ReplaceTextFonts                   = Bool(panel, "Replace text fonts",                      true)
    member val ReplaceUltrakillTitleImages        = Bool(panel, "Replace ULTRAKILL title images",          true)
    member val ReplaceVideos                      = Bool(panel, "Replace videos",                          true)

    member val TextFuckChance               = FloatSlider(panel, "Chance for text to be gay",         (0f, 100f), 25f, 0)
    member val TransFlagOnDeathScreenChance = FloatSlider(panel, "Trans flag on death screen chance", (0f, 100f), 25f, 0)

    member val DuplicateProjHeader      = Header(panel, "Duplicate projectiles Settings")
    member val DuplicateProjectiles     = Bool(panel,   "Duplicate projectiles",       true)
    member val DuplicateProjectilesTime = Float(panel,  "Duplicate projectiles after", 0.5f)
