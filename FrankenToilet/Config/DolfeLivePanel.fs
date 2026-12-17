namespace FrankenToilet.Config

type DolfeLivePanel(parentPanel) as panel =
    inherit Panel(parentPanel, "DolfeLive")

    member val EnableSin = Bool(panel, "Enable Sin (Grace)", true)