// MILAN CHANGE - 12/05/2026 - Mgamerz
// Clamp boost to bottom out at 0 instead of allowing negative
public final exec function bool ProlongLife()
{
    if (WasInstaKilled() == FALSE && Outer.Pawn.IsTimerActive('PermaDeath'))
    {
        if (ProlongLifeBoost > 0.0 && Outer.Pawn.GetRemainingTimeForTimer('PermaDeath') + ProlongLifeBoost < StartBoostTime)
        {
            Outer.Pawn.SetTimer(Outer.Pawn.GetRemainingTimeForTimer('PermaDeath') + ProlongLifeBoost, FALSE, 'PermaDeath', );
            ProlongLifeBoost -= ProlongLifeDecay;
        }
        Outer.HintSystem.HintEvent('ProlongLife');
    }
    return TRUE;
}
