namespace FrankenToilet.Config

type MercyPanel(parentPanel) as panel =
    inherit Panel(parentPanel, "Mercy")

    member val SugoiPopup          = Bool(panel, "Enable Sugoi Popup",           true)
    member val PiercerMods         = Bool(panel, "Enable Default Piercer Mods",  true)
    member val PartyMode           = Bool(panel, "Enable Party Mode",            true)
    member val QuickTimeChallenges = Bool(panel, "Enable Quick Time Challenges", true)
    member val GameplayTips        = Bool(panel, "Enable Gameplay Tips",         true)
    member val LevelingSystem      = Bool(panel, "Enable Leveling System",       true)
    member val CursorUnlock        = Bool(panel, "Enable Cursor Unlock",         true)
    member val NewFeatureAlert     = Bool(panel, "New Feature Alert",            true)