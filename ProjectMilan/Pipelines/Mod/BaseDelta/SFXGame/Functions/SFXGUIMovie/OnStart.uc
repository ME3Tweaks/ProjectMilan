public event function OnStart()
{
    // MILAN CHANGE DropTheSquid 12/10/2026
    // on aspect ratios wider the 21:9, the blue background behind most menus does not fill the whole screen
    // this detects that and stretches the mesh to fill the screen. at norrower aspect ratios, it has no effect, and it updates immediately when you change the aspect ratio in game

    local float AspectRatio;
    local InterpActor UIWorldBackground;
    local Vector DrawScale;
    local Vector2D viewportSize;
    
    // find the mesh interp actor, if it is loaded
    UIWorldBackground = InterpActor(FindObject("BIOG_UIWorld.TheWorld.PersistentLevel.InterpActor_4", Class'InterpActor'));
    if (UIWorldBackground != None)
    {
        // get the viewport aspect ratio
        GetLP().ViewportClient.GetViewportSize(viewportSize);
        AspectRatio = viewportSize.X / viewportSize.Y;
        // the vanilla drawScale3D
        DrawScale = vect(-1.0, -2.0, 1.0);
        // if wider than 21:9, scale the mesh as needed to fill the whole screen
        if (AspectRatio > 2.4)
        {
            // scale it up as needed for this aspect ratio
            DrawScale.Y = -2.0 * AspectRatio / 2.4;
            UIWorldBackground.SetDrawScale3D(DrawScale);
        }
        else
        {
            // restore to vanilla scale
            UIWorldBackground.SetDrawScale3D(DrawScale);
        }
    }
    // End Milan Change
    if (OpenSound != 'None')
    {
        PlayGuiSound(OpenSound);
    }
    UpdateInputConfigurations();
}