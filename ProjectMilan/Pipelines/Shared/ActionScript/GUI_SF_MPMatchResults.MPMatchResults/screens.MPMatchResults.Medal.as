class screens.MPMatchResults.Medal extends com.bioware.masseffect.controls.buttonClasses.SFXButton
{
    var MedalImage;
    var _width;
    var _x;
    var dispatchEvent;
    var m_MedalDescription;
    var m_MedalImageReference;
    var m_bHasLoaded = false;
    // MILAN CHANGE - 12/18/2026 - Mgamerz
    var m_bHoverFromCode = false;
    // END MILAN CHANGE
    function Medal()
    {
        super();
    }
    function onLoad()
    {
        this.m_bHasLoaded = true;
        this.MedalImage.Async = true;
        if(this.m_MedalImageReference != undefined)
        {
            this.MedalImage.ResourceString = this.m_MedalImageReference;
        }
    }
    function SetMedalData(ImageReference, MedalDescription)
    {
        this.m_MedalImageReference = ImageReference;
        this.m_MedalDescription = MedalDescription;
        if(this.m_bHasLoaded)
        {
            this.MedalImage.ResourceString = this.m_MedalImageReference;
        }
    }
    function GetMedalDescription()
    {
        return this.m_MedalDescription;
    }
    function GetMedalCenter()
    {
        return this._x + this._width / 2;
    }
    function SetHovered(bHovered)
    {
        // MILAN CHANGE - 12/18/2026 - Mgamerz
        this.m_bHoverFromCode = true;
        if(bHovered)
        {
            this.onRollOver();
        }
        else
        {
            this.onRollOut();
        }
        this.m_bHoverFromCode = false;
        // END MILAN CHANGE
    }
    function onRollOver()
    {
        // MILAN CHANGE - 12/18/2026 - Mgamerz
        if(!this.m_bHoverFromCode && _root.screen.IsMouseHoverBlocked())
        {
            return undefined;
        }
        // END MILAN CHANGE
        super.onRollOver();
        this.dispatchEvent({type:"MedalRollOver",data:this});
    }
    function onRollOut()
    {
        // MILAN CHANGE - 12/18/2026 - Mgamerz
        if(!this.m_bHoverFromCode && _root.screen.IsMouseHoverBlocked())
        {
            return undefined;
        }
        // END MILAN CHANGE
        super.onRollOut();
        this.dispatchEvent({type:"MedalRollOut",data:this});
    }
    function onPress()
    {
    }
    function onRelease()
    {
    }
}
