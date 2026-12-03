using FFXIVClientStructs.FFXIV.Client.UI.Misc;

namespace UltimateRotation;

/// <summary>
/// Reads the hotbar hint for an action. It does not send keystrokes.
/// </summary>
internal static class HotbarKeys
{
    public static string? Label(uint actionId, uint adjustedId)
    {
        try
        {
            unsafe
            {
                var module = RaptureHotbarModule.Instance();
                if (module == null)
                    return null;

                for (uint bar = 0; bar < 18; bar++)
                {
                    for (uint slotIndex = 0; slotIndex < 16; slotIndex++)
                    {
                        var slot = module->GetSlotById(bar, slotIndex);
                        if (slot == null)
                            continue;

                        if (!Matches(slot, actionId) && !Matches(slot, adjustedId))
                            continue;

                        var key = Clean((*slot).KeybindHintString);
                        var popup = Clean((*slot).PopUpKeybindHintString);
                        if (string.IsNullOrEmpty(key) && string.IsNullOrEmpty(popup))
                            continue;

                        if (string.IsNullOrEmpty(popup) || key.Contains(popup, StringComparison.OrdinalIgnoreCase))
                            return key;

                        if (string.IsNullOrEmpty(key))
                            return popup;

                        return popup + "+" + key;
                    }
                }
            }
        }
        catch
        {
            return null;
        }

        return null;
    }

    private static unsafe bool Matches(RaptureHotbarModule.HotbarSlot* slot, uint actionId)
    {
        if (actionId == 0 || slot->CommandType != RaptureHotbarModule.HotbarSlotType.Action)
            return false;

        return slot->CommandId == actionId
            || slot->ApparentActionId == actionId
            || slot->OriginalApparentActionId == actionId;
    }

    private static string Clean(string? value)
        => string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim();
}
