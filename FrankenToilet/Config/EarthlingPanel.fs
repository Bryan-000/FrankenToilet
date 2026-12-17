namespace FrankenToilet.Config

type EarthlingPanel(parentPanel) as panel =
    inherit Panel(parentPanel, "Earthling")
    
    member val BookChenifier   = Bool(panel, "Book chenifier (replaces its text)", true)
    member val EnableBlueFilth = Bool(panel, "Enable blue filth",                  true)
    member val EnableDontPlay  = Bool(panel, "Change play button to don't play",   true)
    member val HandDrawnIcons  = Bool(panel, "Hand drawn weapon icons",            true)
    member val NoRocketsForYou = Bool(panel, "Blow up rockets when you ride them", true)
    member val SpawnFishOnKill = Bool(panel, "Spawn fish on killing an enemy",     true)
    member val SwapFistsIHateU = Bool(panel, "Swap fists/arm colors and binds",    true)