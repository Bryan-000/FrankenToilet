namespace FrankenToilet.Config

type SomeBillyPanel(parentPanel) as panel =
    inherit Panel(parentPanel, "SomeBilly")

    member val EnableVoiceNarration         = Bool(panel, "Enable TTS voice narrator/announcer",                    true)
    member val EnableUltrakillStyleConfetti = Bool(panel, "Spawn confetti when you reach the ULTRAKILL style rank", true)
    member val EnableLustPeggle2Gifs        = Bool(panel, "Create floating peggle 2 gifs in lust",                  true)
    member val EnableRandomTextInfo         = Bool(panel, "Show random text info at the top of the screen",         true)