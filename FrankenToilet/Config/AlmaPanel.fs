namespace FrankenToilet.Config

type AlmaPanel(parentPanel) as panel =
    inherit Panel(parentPanel, "Alma")

    member val LevelJumpscareChance = FloatSlider(panel, "Level jumpscare chance", (0f, 100f), 15f, 0)