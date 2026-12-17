namespace FrankenToilet.Config

open PluginConfig.API
open PluginConfig.API.Decorators
open PluginConfig.API.Fields

[<AutoOpen>]
module public Common =
    let private FormatGuid(guid: string) : string =
        guid.ToLower().Replace(" ", "")

    let private FormatName(name: string) : string =
        let nameLength = (float32)name.Length
        let maxLength = 35f

        if nameLength > maxLength then
            let diff = 14f * (maxLength / nameLength)
            $"<size={(int)diff}>{name}"
        else
            name

    type FloatSlider(parentPanel: ConfigPanel, name: string, bounds: float32 * float32, defaultValue: float32, ?roundDecimalPoints: int) =
        inherit FloatSliderField(parentPanel, FormatName name, FormatGuid $"{parentPanel.guid}.{name}", bounds, defaultValue, defaultArg roundDecimalPoints 1)
        static member (~~~) (slider: FloatSlider) = slider.value

    type Float(parentPanel: ConfigPanel, name: string, defaultValue: float32) =
        inherit FloatField(parentPanel, FormatName name, FormatGuid $"{parentPanel.guid}.{name}", defaultValue)
        static member (~~~) (float: Float) = float.value

    type Bool(parentPanel: ConfigPanel, name: string, defaultValue: bool) =
        inherit BoolField(parentPanel, FormatName name, FormatGuid $"{parentPanel.guid}.{name}", defaultValue)
        static member (~~~) (Bool: Bool) = Bool.value

    type Int(parentPanel: ConfigPanel, name: string, defaultValue: int) =
        inherit IntField(parentPanel, FormatName name, FormatGuid $"{parentPanel.guid}.{name}", defaultValue)
        static member (~~~) (Int: Int) = Int.value
        
    type Header = ConfigHeader
    type Panel(parentPanel, name) = inherit ConfigPanel(parentPanel, FormatName name, FormatGuid $"{parentPanel.guid}.{name}")