namespace FrankenToilet.Config

type FlazhikPanel(parentPanel) as panel =
    inherit Panel(parentPanel, "Flazhik")

    member val EnableSanAndreas = Bool(panel, "GTA SanAndreas", true)