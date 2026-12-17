namespace FrankenToilet.Config

type BobTheCornPanel(parentPanel) as panel =
    inherit Panel(parentPanel, "BobTheCorn")

    member val EnableUltraClicker = Bool(panel, "Enable ultra clicker (available in the sandbox)", true)