namespace FrankenToilet;

using FrankenToilet.Config;
using PluginConfig.API;

public static class ConfigManager
{
    public static PluginConfigurator? config;

    public static AlmaPanel           Alma           = null!;
    public static BananaStudioPanel   BananaStudio   = null!;
    public static BlaixenUPanel       BlaixenU       = null!;
    public static BobTheCornPanel     BobTheCorn     = null!;
    public static BryanPanel          Bryan          = null!;
    public static DolfeLivePanel      DolfeLive      = null!;
    public static DoomahRealPanel     Doomah         = null!;
    public static DuvizPanel          Duviz          = null!;
    public static EarthlingPanel      Earthling      = null!;
    public static FlazhikPanel        Flazhik        = null!;
    public static GreycsontPanel      Greycsont      = null!;
    public static LakeullPanel        Lakeull        = null!;
    public static MercyPanel          Mercy          = null!;
    public static PlonkPanel          Plonk          = null!;
    public static TriggeredIdiotPanel TriggeredIdiot = null!;
    public static SomeBillyPanel      SomeBilly      = null!;

    public static void Initialize()
    {
        if (config != null)
            return;

        config = PluginConfigurator.Create(MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_GUID);
        config.rootPanel.guid = MyPluginInfo.PLUGIN_GUID;

                Alma = new(config.rootPanel);
        BananaStudio = new(config.rootPanel);
            BlaixenU = new(config.rootPanel);
          BobTheCorn = new(config.rootPanel);
               Bryan = new(config.rootPanel);
           DolfeLive = new(config.rootPanel);
              Doomah = new(config.rootPanel);
               Duviz = new(config.rootPanel);
           Earthling = new(config.rootPanel);
             Flazhik = new(config.rootPanel);
           Greycsont = new(config.rootPanel);
             Lakeull = new(config.rootPanel);
			   Mercy = new(config.rootPanel);
               Plonk = new(config.rootPanel);
      TriggeredIdiot = new(config.rootPanel);
           SomeBilly = new(config.rootPanel);
    }
}