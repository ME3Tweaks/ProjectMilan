class screens.MPPromotion.MPPromotion extends com.SFXScreen
{
    var ControllerButtons;
    var Image;
    var LoadingClip;
    var MakeDelegate;
    var PCContinueButton;
    var PCReinforcementsButton;
    var PCMOTDButton;
    var PromoTextMC;
    var Title;
    var m_bFullNotesVisible = true;
    var m_bMOTDVisible = false;
    var m_bUsingGamepad = false;
    static var c_BUTTON_GAP = 3;
    static var c_BUTTON_INSETS = [20,9.5,6];
    static var c_BUTTON_WIDTHS = [178,169,178];
    static var c_STICK_SCROLL_PIXELS = 12;
    function MPPromotion()
    {
        super();
    }
    function onLoad()
    {
        super.onLoad();
        this.Image._visible = false;
        this.LoadingClip._visible = false;
        this.PromoTextMC.PlatformLayout = _global.SFX.Platform;
        this.Title.textAutoSize = "shrink";
        this.InitializeButtons();
        flash.external.ExternalInterface.call("OnScreenReady");
    }
    function InitializeButtons()
    {
        this.PCContinueButton = _root.PCContinueButton;
        this.PCReinforcementsButton = _root.PCReinforcementsButton;
        this.PCMOTDButton = _root.PCMOTDButton;
        this.ControllerButtons = _root.ControllerButtons;
        this.PCContinueButton.addEventListener("SFXButton_onRelease",mx.utils.Delegate.create(this,this.OnClose));
        this.PCReinforcementsButton.addEventListener("SFXButton_onRelease",mx.utils.Delegate.create(this,this.OnFullNotes));
        this.PCMOTDButton.addEventListener("SFXButton_onRelease",mx.utils.Delegate.create(this,this.OnToggleMOTD));
        this.ControllerButtons.addEventListener("onButtonA",this.MakeDelegate(this.OnClose));
        this.ControllerButtons.addEventListener("onButtonY",this.MakeDelegate(this.OnFullNotes));
        this.ControllerButtons.addEventListener("onButtonX",this.MakeDelegate(this.OnToggleMOTD));
        this.ControllerButtons.addEventListener("onInvalidInput",this.MakeDelegate(this.OnInvalidInput));
        this.ControllerButtons.addEventListener("ConsoleButtonGroupLoaded",function()
        {
            _root.ControllerButtons.FitLeft();
        }
        );
        this.m_bUsingGamepad = Boolean(flash.external.ExternalInterface.call("IsUsingGamepad"));
    }
    function SetLabels(sFullNotes, sMOTD, sClose)
    {
        this.PCReinforcementsButton.SetText(sFullNotes);
        this.PCMOTDButton.SetText(sMOTD);
        this.PCContinueButton.SetText(sClose);
        this.ControllerButtons.ControlY.SetText(sFullNotes);
        this.ControllerButtons.ControlX.SetText(sMOTD);
        this.ControllerButtons.ControlA.SetText(sClose);
    }
    function SetContent(sTitle, sBody)
    {
        this.Title.text = sTitle;
        this.PromoTextMC.text = sBody;
    }
    function SetButtonsVisible(bFullNotes, bMOTD)
    {
        this.m_bFullNotesVisible = bFullNotes;
        this.m_bMOTDVisible = bMOTD;
        this.RefreshButtonHelp(this.m_bUsingGamepad);
    }
    function RefreshButtonHelp(usingGamepad)
    {
        this.m_bUsingGamepad = usingGamepad;
        if(!usingGamepad)
        {
            this.ControllerButtons._visible = false;
            this.ShowPCButton(this.PCReinforcementsButton,this.m_bFullNotesVisible);
            this.PCMOTDButton.SetVisible(true);
            this.PCMOTDButton.SetEnabled(this.m_bMOTDVisible);
            this.ShowPCButton(this.PCContinueButton,true);
            this.LayoutPCButtons();
        }
        else
        {
            this.ShowPCButton(this.PCReinforcementsButton,false);
            this.ShowPCButton(this.PCMOTDButton,false);
            this.ShowPCButton(this.PCContinueButton,false);
            this.ControllerButtons._visible = true;
            this.ControllerButtons.ControlB.Active = false;
            this.ControllerButtons.ControlB.Hidden = true;
            this.ControllerButtons.ControlY.Active = this.m_bFullNotesVisible;
            this.ControllerButtons.ControlY.Hidden = !this.m_bFullNotesVisible;
            this.ControllerButtons.ControlX.Active = this.m_bMOTDVisible;
            this.ControllerButtons.ControlX.Hidden = false;
            this.ControllerButtons.FitLeft();
        }
    }
    function ShowPCButton(mcButton, bShow)
    {
        mcButton.SetEnabled(bShow);
        mcButton.SetVisible(bShow);
    }
    function LayoutPCButtons()
    {
        var aInsets = screens.MPPromotion.MPPromotion.c_BUTTON_INSETS;
        var aWidths = screens.MPPromotion.MPPromotion.c_BUTTON_WIDTHS;
        var nX = this.PCReinforcementsButton._x + aInsets[0];
        var aButtons = [this.PCReinforcementsButton,this.PCMOTDButton,this.PCContinueButton];
        var i = 0;
        while(i < aButtons.length)
        {
            if(aButtons[i]._visible)
            {
                aButtons[i]._x = nX - aInsets[i];
                nX += aWidths[i] + screens.MPPromotion.MPPromotion.c_BUTTON_GAP;
            }
            i++;
        }
    }
    function ScrollBody(fValue)
    {
        var nRange = this.PromoTextMC.scrollContentHeight - this.PromoTextMC.scrollWindowHeight;
        var nPct;
        if(nRange <= 0 || this.PromoTextMC.scrollBar == undefined)
        {
            return undefined;
        }
        nPct = this.PromoTextMC.scrollBar.getCurrentPercent() * 0.01 + fValue * screens.MPPromotion.MPPromotion.c_STICK_SCROLL_PIXELS / nRange;
        nPct = Math.max(0,Math.min(1,nPct));
        this.PromoTextMC.moveContentTo(nPct);
    }
    function SetLoadingClipVisible(bVisible)
    {
        this.LoadingClip._visible = bVisible;
    }
    function SetImageVisible(bVisible)
    {
        this.Image._visible = bVisible;
    }
    function OnClose()
    {
        flash.external.ExternalInterface.call("CloseNotes");
    }
    function OnFullNotes()
    {
        if(this.m_bFullNotesVisible)
        {
            flash.external.ExternalInterface.call("OnFullNotes");
        }
    }
    function OnToggleMOTD()
    {
        if(this.m_bMOTDVisible)
        {
            flash.external.ExternalInterface.call("OnToggleMOTD");
        }
    }
    function OnInvalidInput()
    {
        _global.SFX.PlayGUIError();
    }
}
