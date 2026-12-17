namespace FrankenToilet.Config

type DoomahRealPanel(parentPanel) as panel =
    inherit Panel(parentPanel, "DoomahReal")
    
    member val EnableCameraTilt        = Bool(panel, "Enable Camera Tilt", true)
    member val EnableWhatsAppGabe      = Bool(panel, "Enable WhatsApp Gabe", true)
    member val EnableLastFilthStanding = Bool(panel, "Buff last enemy in an arena", true)

    member val EvilScaryHeader         = Header(panel, "Evil Scary Settings")
    member val EnableEvilScary         = Bool(panel,   "Enable Evil Scary", true)
    member val EvilScaryStartCounter   = Int(panel,    "Spawn Evil Scary after X level loads", 3)