// MILAN CHANGE - 11/28/2026 - Mgamerz
// Reduce error message spam
public static final function int GetPurchasableItemID(string className)
{
    local int idx;

    idx = default.MPPlayerVariableMappings.Find('className', className);
    if (idx < 0)
    {
        return -1;
    }
    return default.MPPlayerVariableMappings[idx].Id;
}
