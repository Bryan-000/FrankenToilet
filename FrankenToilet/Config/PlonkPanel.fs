namespace FrankenToilet.Config

open System
open PluginConfig.API.Fields

type PlonkPanel(parentPanel) as panel =
    inherit Panel(parentPanel, "Plonk")

    member val GravitySwapType = EnumField(panel, "Gravity swap type", "Plonk.GravitySwapType", GravitySwapTypes.PlayerOnly)

    member val EnableGravitySwapOnJump       = Bool(panel, "Random gravity swap on jump", false)
    member val EnableRandomGravitySwapOnTime = Bool(panel, "Random gravity swap on time", true)

    member val RandomGravitySwapMaxTime = Float(panel, "Random gravity swap maximum time (in seconds)", 10f)
    member val RandomGravitySwapMinTime = Float(panel, "Random gravity swap minimum time (in seconds)", 1f)

and [<Flags>] GravitySwapTypes =
    | None       = 0b00
    | PlayerOnly = 0b01
    | EnemyOnly  = 0b10
    | Both       = 0b11