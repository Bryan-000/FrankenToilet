namespace FrankenToilet.Config

type LakeullPanel(parentPanel) as panel =
    inherit Panel(parentPanel, "Lakeull")
    
    member val ItemCooldown = FloatSlider(panel, "Item cooldown", (0f, 100f), 10f)
    member val EnableItems  = Bool(panel, "Enable items", true)
    member val ItemsPanel   = ItemsPanel(panel)

and ItemsPanel(parentPanel) as panel =
    inherit Panel(parentPanel, "Items")
    
    // member val Bleh = Bool(panel, "Bleh", "lakeullitems.Bleh", true)
    member val KillYourself    = Bool(panel, "Self destruct/kill yourself item", true)
    member val BigFuckAssCoin  = Bool(panel, "Big fucking coin item", true)
    member val EnableIglooItem = Bool(panel, "Enable igloo item", true)
    member val RandomBuffUwU   = Bool(panel, "Random buff item", true)
    member val Gatorade        = Bool(panel, "Gatorade item", true)
    member val OrbitDawg       = Bool(panel, "Orbitular dog (black hole) item", true)
    member val MmmmmmmDonut    = Bool(panel, "Mmmmm... donut", true)