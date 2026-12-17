namespace FrankenToilet.Config

type BlaixenUPanel(parentPanel) as panel =
    inherit Panel(parentPanel, "BlaixenU")

    member val EnablePopups       = Bool(panel, "Enable popups on screen", true)
    member val MaxPopups          = Int(panel,  "Max popups",             5)
    member val PopupsMinSpawnTime = Int(panel,  "Popups min spawn time", 15)
    member val PopupsMaxSpawnTime = Int(panel,  "Popups max spawn time", 60)

