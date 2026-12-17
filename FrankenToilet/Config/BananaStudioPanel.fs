namespace FrankenToilet.Config

type BananaStudioPanel(parentPanel) as panel =
    inherit Panel(parentPanel, "BananaStudio")

    member val EnableAchievements          = Bool(panel, "Enable minecraft style achievements",      true)
    member val EnablePlayerBuffs           = Bool(panel, "Enable player buffs",                      true)
    member val EnablePlushiesFalling       = Bool(panel, "Enable plushies falling on the main menu", true)
    member val EnableSpecialBossHealthBars = Bool(panel, "Enable special boss health bars",          true)

    member val MinosOverrideChance                = FloatSlider(panel, "Override boss with minos chance",           (0f, 100f), 55f, 0)
    member val ReplaceDoorTexturesWithMemesChance = FloatSlider(panel, "Chance to replace door with meme textures", (0f, 100f), 75f, 0)

    member val EnableAdsOnDeath = Bool(panel, "Enable ads on death", true)
    member val ShowAdsChance = FloatSlider(panel, "Chance of ads being shown", (0f, 100f), 10f, 0)

    member val EvilV1Header = Header(panel,           "Evil V1 Settings")
    member val EnableEVILV1 = Bool(panel,             "Enable evil V1", true)
    member val EvilV1SpawnChance = FloatSlider(panel, "Evil v1 spawn chance (the rest of the chance is used for player buffs)", (0f, 100f), 35f, 0)


    member val ImplosionHeader = Header(panel, "Implosion Settings")
    member val ImplosionRadius = Float(panel,  "Implosion radius", 30f)
    member val EnableImplosionsOnEnemyDeath = Bool(panel, "Enable implosions on enemy death", true)