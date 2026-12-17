namespace FrankenToilet.Config

type TriggeredIdiotPanel(parentPanel) as panel =
    inherit Panel(parentPanel, "TriggeredIdiot")

    member val MovementBar = Bool(panel,  "Enable Movement Bar",   true)
    member val StyleBar    = Bool(panel,  "Enable Style Bar",      true)
    member val TntMult     = Float(panel, "TNT Amount Multiplier", 1.0f)