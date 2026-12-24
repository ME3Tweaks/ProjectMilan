class screens.MPMatchResults.MPMatchResults extends com.SFXScreen
{
    var PlayerBarClips;
    var PlayerBar1;
    var PlayerBar2;
    var PlayerBar3;
    var PlayerBar4;
    var PC_ContinueButton;
    var ControllerButtons;
    var ScreenHeader;
    var SquadMedals;
    var MatchHeader;
    var SquadTotalText;
    var SquadXP;
    var SquadCredits;
    var SquadBonusXP;
    var CreditsIcon;
    var XPIcon;
    var Intro;
    var IntroBackground;
    var m_IntroEventList;
    var TotalXPBar;
    var srContinue = "NOLOC:Continue";
    var srSkip = "NOLOC:Skip";
    var srShowGamerCard = "NOLOC:Show Gamercard";
    var srSquadTotal = "NOLOC:Squad Total";
    var srMissionSuccessful = "NOLOC:MISSION SUCCESSFUL";
    var srMissionFailed = "NOLOC:MISSION FAILED";
    static var FOCUSED_FIELD_PLAYER_BARS = 0;
    static var FOCUSED_FIELD_SQUAD_MEDALS = 1;
    static var GAW_GREEN_THRESHOLD = 75;
    var m_CurrentFocusedField = screens.MPMatchResults.MPMatchResults.FOCUSED_FIELD_PLAYER_BARS;
    var m_CurrentFocusedPlayerBarIndex = 0;
    var m_LocalPlayerBarIndex = -1;
    var m_bProcessingIntroEvents = false;
	var bUsingGamepad;
	var bIgnoreMouseHover;
    static var INTRO_BACKGROUND_FADEOUT_FRAME = "fadeOut";
    // MILAN CHANGE - 12/18/2026 - Mgamerz
    // Handle expandable player list
    static var VISIBLE_PLAYER_BARS = 4;
    static var PLAYER_BAR_SCROLL_DECAY = 3;
    static var INITIAL_SCROLL_DELAY_MS = 180;
    var PlayerBarHolder;
    var PlayerBarMask;
    var ScrollUpArrow;
    var ScrollDownArrow;
    var m_PlayerBarRowHeight = 0;
    var m_PlayerBarListTop = 0;
    var m_TopPlayerBarIndex = 0;
    var m_InitialScrollDelay;
    // END MILAN CHANGE
    function MPMatchResults()
    {
        super();
        this.PlayerBarClips = new Array();
        this.PlayerBarClips.push(this.PlayerBar1);
        this.PlayerBarClips.push(this.PlayerBar2);
        this.PlayerBarClips.push(this.PlayerBar3);
        this.PlayerBarClips.push(this.PlayerBar4);
    }
    function onLoad()
    {
        super.onLoad();
        this.InitializeLocalizedStrings();
        this.SetupHeader();
    }
    function InitializeLocalizedStrings()
    {
        this.srContinue = "$" + _global.SFX.GetIniString("srContinue");
        this.srSquadTotal = "$" + _global.SFX.GetIniString("srSquadTotal");
        this.srMissionSuccessful = "$" + _global.SFX.GetIniString("srMissionSuccessful");
        this.srMissionFailed = "$" + _global.SFX.GetIniString("srMissionFailed");
        this.srShowGamerCard = "$" + _global.SFX.GetIniString("srShowGamerCard");
        this.srSkip = "$" + _global.SFX.GetIniString("srSkip");
    }
	// MILAN CHANGE DropTheSquid 1/8/2024
	// adding a mouse listener so we can better distinguish mouse/keyboard input modes
	function SetupMouse()
	{
		var mouseListener = new Object();
		mouseListener.onMouseMove = function () {
			// MILAN CHANGE - 12/18/2026 - Mgamerz
			if(_root.screen.bIgnoreMouseHover)
			{
				_root.screen.bIgnoreMouseHover = false;
				_root.screen.SyncHoverToMouse();
			}
			// END MILAN CHANGE
		};
		mouseListener.onMouseWheel = function(delta, scrollTarget) {
			// this counts as a mouse action and we want things to react to the mouse over them
			_root.screen.bIgnoreMouseHover = false;
			// MILAN CHANGE - 12/18/2026 - Mgamerz
			if(delta != 0)
			{
				_root.screen.CancelInitialScroll();
				_root.screen.ScrollPlayerBarsTo(_root.screen.m_TopPlayerBarIndex + (delta > 0 ? -1 : 1),false);
			}
			// END MILAN CHANGE
		}
		Mouse.addListener(mouseListener);
	}
	// added this new method which takes all the button visibility code from RefreshButtons
	// and makes it reusable (not just run once at init) so we can switch dynamically
    function RefreshButtonHelp(usingGamepad)
    {
		this.bUsingGamepad = usingGamepad;
		if(!usingGamepad)
        {
			this.ControllerButtons._visible = false;
            this.PC_ContinueButton.SetVisible(true);
            this.PC_ContinueButton.SetEnabled(true);
        }
        else
        {
			this.PC_ContinueButton.SetVisible(false);
            this.PC_ContinueButton.SetEnabled(false);
            this.ControllerButtons._visible = true;
        }
    }
	// END MILAN
    function SetupButtons()
    {
        this.PC_ContinueButton = _root.PC_ContinueButton;
        this.ControllerButtons = _root.mcConsoleButtons;
        
		this.PC_ContinueButton.SetText(this.srContinue);
		this.PC_ContinueButton.addEventListener("SFXButton_onRelease",mx.utils.Delegate.create(this,this.OnPCContinueButtonRelease));
	
		this.ControllerButtons.addEventListener("onButtonA",mx.utils.Delegate.create(this,this.OnConsoleAButton));
		this.ControllerButtons.addEventListener("onDPadLeft",mx.utils.Delegate.create(this,this.OnDPadLeft));
		this.ControllerButtons.addEventListener("onDPadRight",mx.utils.Delegate.create(this,this.OnDPadRight));
		this.ControllerButtons.addEventListener("onDPadUp",mx.utils.Delegate.create(this,this.OnDPadUp));
		this.ControllerButtons.addEventListener("onDPadDown",mx.utils.Delegate.create(this,this.OnDPadDown));
		this.ControllerButtons.addEventListener("onInvalidInput",mx.utils.Delegate.create(this,this.OnInvalidInput));
		this.ControllerButtons.ControlA.SetText(this.srContinue);
		
		this.ControllerButtons.ControlY.Active = false;
		this.ControllerButtons.ControlY.SetVisible(false);
		
		this.ControllerButtons.ControlX.Active = false;
		this.ControllerButtons.ControlX.Hidden = true;
		this.ControllerButtons.ControlB.Active = false;
		this.ControllerButtons.ControlB.Hidden = true;
		this.ControllerButtons.FitLeft();
        
		this.RefreshButtonHelp(flash.external.ExternalInterface.call("IsUsingGamepad"));
    }
    function SetupHeader()
    {
        var _loc2_ = Boolean(flash.external.ExternalInterface.call("GetMissionResult"));
        this.ScreenHeader.text = !_loc2_ ? this.srMissionFailed : this.srMissionSuccessful;
    }
    // MILAN CHANGE - 12/18/2026 - Mgamerz
    function BuildPlayerBars(nCount)
    {
        var template = this.PlayerBar1;
        this.m_PlayerBarRowHeight = this.PlayerBar2._y - this.PlayerBar1._y;
        this.m_PlayerBarListTop = template._y;
        var i = 0;
        while(i < this.PlayerBarClips.length)
        {
            this.PlayerBarClips[i]._visible = false;
            i = i + 1;
        }
        this.PlayerBarHolder = this.createEmptyMovieClip("PlayerBarHolder",template.getDepth() + 1);
        this.PlayerBarHolder._x = template._x;
        this.PlayerBarHolder._y = this.m_PlayerBarListTop;
        this.PlayerBarClips = new Array();
        i = 0;
        var bar;
        while(i < nCount)
        {
            bar = this.PlayerBarHolder.attachMovie("PlayerBar","PlayerBar" + i,nCount - i);
            bar._y = i * this.m_PlayerBarRowHeight;
            this.PlayerBarClips.push(bar);
            i = i + 1;
        }
        var bounds = template.getBounds(template);
        var top = this.m_PlayerBarListTop + bounds.yMin;
        var bottom = this.m_PlayerBarListTop + (screens.MPMatchResults.MPMatchResults.VISIBLE_PLAYER_BARS - 1) * this.m_PlayerBarRowHeight + bounds.yMax;
        this.PlayerBarMask = this.createEmptyMovieClip("PlayerBarMask",template.getDepth() + 2);
        this.PlayerBarMask.beginFill(0xFFFFFF,100);
        this.PlayerBarMask.moveTo(-2000,top);
        this.PlayerBarMask.lineTo(4000,top);
        this.PlayerBarMask.lineTo(4000,bottom);
        this.PlayerBarMask.lineTo(-2000,bottom);
        this.PlayerBarMask.lineTo(-2000,top);
        this.PlayerBarMask.endFill();
        this.PlayerBarHolder.setMask(this.PlayerBarMask);
        var arrowX = template._x + 990;
        this.ScrollUpArrow = this.CreateScrollArrow("ScrollUpArrow",template.getDepth() + 3,true,arrowX,top - 2);
        this.ScrollDownArrow = this.CreateScrollArrow("ScrollDownArrow",template.getDepth() + 4,false,arrowX,this.m_PlayerBarListTop + screens.MPMatchResults.MPMatchResults.VISIBLE_PLAYER_BARS * this.m_PlayerBarRowHeight + 4);
    }
    function CreateScrollArrow(sName, nDepth, bUp, nX, nY)
    {
        // The lobby's player-list arrow (MilanScrollArrow, copied from MPNewLobby's MilanPlayerScrollArrow), set up the way the lobby does
        var arrow = this.attachMovie("MilanScrollArrow",sName,nDepth);
        var screen = this;
        arrow._rotation = bUp ? -90 : 90;
        arrow.contents._x = 0;
        arrow.contents._y = 0;
        arrow.contents._xscale = 35;
        arrow.contents._yscale = 25;
        this.ShowScrollArrowStickIcon(arrow,false);
        arrow.contents.gotoAndStop(39);
        var bounds = arrow.getBounds(this);
        arrow.contents.play();
        arrow._x = nX;
        arrow._y = bUp ? nY - bounds.yMax : nY - bounds.yMin;
        arrow.m_ScrollAvailable = false;
        arrow._visible = false;
        arrow.onRollOver = function()
        {
            if(!_root.screen.bUsingGamepad)
            {
                this.contents.button.gotoAndPlay("press");
            }
        };
        arrow.onRollOut = function()
        {
            this.contents.button.gotoAndPlay("normal");
        };
        arrow.onRelease = arrow.onRollOut;
        arrow.onReleaseOutside = arrow.onRollOut;
        arrow.onPress = function()
        {
            this.contents.button.gotoAndPlay("rollover");
            screen.CancelInitialScroll();
            screen.ScrollPlayerBarsTo(screen.m_TopPlayerBarIndex + (bUp ? -1 : 1),false);
        };
        return arrow;
    }
    function ShowScrollArrowStickIcon(arrow, bShow)
    {
        arrow.contents.Darken._visible = bShow;
        arrow.contents.icon._visible = bShow;
    }
    function UpdateScrollArrows()
    {
        var maxTop = Math.max(0,this.PlayerBarClips.length - screens.MPMatchResults.MPMatchResults.VISIBLE_PLAYER_BARS);
        this.ScrollUpArrow.m_ScrollAvailable = this.m_TopPlayerBarIndex > 0;
        this.ScrollDownArrow.m_ScrollAvailable = this.m_TopPlayerBarIndex < maxTop;
        this.ScrollUpArrow._visible = this.ScrollUpArrow.m_ScrollAvailable || this.ScrollUpArrow.m_ScrollFlashStart != undefined;
        this.ScrollDownArrow._visible = this.ScrollDownArrow.m_ScrollAvailable || this.ScrollDownArrow.m_ScrollFlashStart != undefined;
        this.ShowScrollArrowStickIcon(this.ScrollUpArrow,false);
        this.ShowScrollArrowStickIcon(this.ScrollDownArrow,false);
    }
    function FlashScrollArrow(nDelta)
    {
        var arrow = nDelta < 0 ? this.ScrollUpArrow : this.ScrollDownArrow;
        if(arrow == undefined)
        {
            return undefined;
        }
        if(arrow.m_ScrollColor == undefined)
        {
            arrow.m_ScrollColor = new Color(arrow);
            arrow.m_NormalScrollColor = arrow.m_ScrollColor.getTransform();
        }
        arrow.m_ScrollFlashStart = getTimer();
        // Hold the pulse at its fully visible frame while the tint fades
        arrow.contents.gotoAndStop(39);
        arrow._visible = true;
        var screen = this;
        arrow.onEnterFrame = function()
        {
            screen.UpdateScrollArrowFeedback(this);
        };
        this.UpdateScrollArrowFeedback(arrow);
    }
    function UpdateScrollArrowFeedback(arrow)
    {
        if(arrow == undefined || arrow.m_ScrollFlashStart == undefined)
        {
            return undefined;
        }
        var elapsed = getTimer() - arrow.m_ScrollFlashStart;
        var normal = arrow.m_NormalScrollColor;
        if(elapsed >= 600)
        {
            arrow.m_ScrollColor.setTransform(normal);
            delete arrow.m_ScrollFlashStart;
            delete arrow.onEnterFrame;
            arrow.contents.play();
            arrow._visible = arrow.m_ScrollAvailable;
            return undefined;
        }
        var amount = 1 - Math.max(0,elapsed - 120) / 480;
        arrow.m_ScrollColor.setTransform({ra:normal.ra * (1 - amount),ga:normal.ga * (1 - amount),ba:normal.ba * (1 - amount),rb:normal.rb * (1 - amount) + 255 * amount,gb:normal.gb * (1 - amount) + 180 * amount,bb:normal.bb * (1 - amount) + 64 * amount,aa:normal.aa,ab:normal.ab});
    }
    function StartInitialScroll()
    {
        this.CancelInitialScroll();
        var count = this.PlayerBarClips.length;
        var local = this.m_LocalPlayerBarIndex;
        if(local < 0 || count <= screens.MPMatchResults.MPMatchResults.VISIBLE_PLAYER_BARS)
        {
            return undefined;
        }
        var localSlot = local < count / 2 ? 1 : 2;
        var target = com.Utilities.Clamp(local - localSlot,0,count - screens.MPMatchResults.MPMatchResults.VISIBLE_PLAYER_BARS);
        if(target <= 0)
        {
            return undefined;
        }
        var self = this;
        this.m_InitialScrollDelay = setInterval(function()
        {
            self.CancelInitialScroll();
            self.ScrollPlayerBarsTo(target,false);
        },screens.MPMatchResults.MPMatchResults.INITIAL_SCROLL_DELAY_MS);
    }
    function CancelInitialScroll()
    {
        if(this.m_InitialScrollDelay != undefined)
        {
            clearInterval(this.m_InitialScrollDelay);
            this.m_InitialScrollDelay = undefined;
        }
    }
    function ScrollPlayerBarsTo(nTopIndex, bSnap)
    {
        var maxTop = Math.max(0,this.PlayerBarClips.length - screens.MPMatchResults.MPMatchResults.VISIBLE_PLAYER_BARS);
        var previousTop = this.m_TopPlayerBarIndex;
        this.m_TopPlayerBarIndex = com.Utilities.Clamp(nTopIndex,0,maxTop);
        delete this.PlayerBarHolder.onEnterFrame;
        this.UpdateScrollArrows();
        if(!bSnap && this.m_TopPlayerBarIndex != previousTop)
        {
            this.FlashScrollArrow(this.m_TopPlayerBarIndex - previousTop);
        }
        if(bSnap)
        {
            this.PlayerBarHolder._y = this.m_PlayerBarListTop - this.m_TopPlayerBarIndex * this.m_PlayerBarRowHeight;
            this.UpdatePlayerBarFade();
        }
        else
        {
            this.PlayerBarHolder.onEnterFrame = mx.utils.Delegate.create(this,this.MovePlayerBars);
        }
    }
    function EnsurePlayerBarVisible(nIndex, bSnap)
    {
        if(nIndex < this.m_TopPlayerBarIndex)
        {
            this.ScrollPlayerBarsTo(nIndex,bSnap);
        }
        else if(nIndex >= this.m_TopPlayerBarIndex + screens.MPMatchResults.MPMatchResults.VISIBLE_PLAYER_BARS)
        {
            this.ScrollPlayerBarsTo(nIndex - screens.MPMatchResults.MPMatchResults.VISIBLE_PLAYER_BARS + 1,bSnap);
        }
    }
    function MovePlayerBars()
    {
        var target = this.m_PlayerBarListTop - this.m_TopPlayerBarIndex * this.m_PlayerBarRowHeight;
        this.PlayerBarHolder._y += (target - this.PlayerBarHolder._y) / screens.MPMatchResults.MPMatchResults.PLAYER_BAR_SCROLL_DECAY;
        if(Math.abs(target - this.PlayerBarHolder._y) < 1)
        {
            this.PlayerBarHolder._y = target;
            delete this.PlayerBarHolder.onEnterFrame;
            this.UpdatePlayerBarFade();
            this.SyncHoverToMouse();
        }
        this.UpdatePlayerBarFade();
    }
    function IsMouseHoverBlocked()
    {
        return this.bIgnoreMouseHover == true || this.PlayerBarHolder.onEnterFrame != undefined;
    }
    function SyncHoverToMouse()
    {
        if(this.IsMouseHoverBlocked())
        {
            return undefined;
        }
        var x = _root._xmouse;
        var y = _root._ymouse;
        var i = 0;
        var j;
        var bar;
        var medalBar;
        var medal;
        while(i < this.PlayerBarClips.length)
        {
            bar = this.PlayerBarClips[i];
            if(bar._visible && bar._alpha > 50)
            {
                medalBar = bar.PlayerMedals;
                j = 0;
                while(j < medalBar.MedalClipArray.length)
                {
                    medal = medalBar.MedalClipArray[j];
                    if(medal._visible && medal.hitTest(x,y,false))
                    {
                        if(medalBar.CurrentHoveredMedal != medal)
                        {
                            medalBar.CurrentHoveredMedal.SetHovered(false);
                            medal.onRollOver();
                        }
                        return undefined;
                    }
                    j = j + 1;
                }
                if(bar.PlayerBarHitArea.hitTest(x,y,true))
                {
                    if(!bar.GetHovered())
                    {
                        bar.OnHitAreaRollOver();
                    }
                    return undefined;
                }
            }
            i = i + 1;
        }
    }
    function UpdatePlayerBarFade()
    {
        var areaTop = this.m_PlayerBarListTop;
        var areaBottom = areaTop + screens.MPMatchResults.MPMatchResults.VISIBLE_PLAYER_BARS * this.m_PlayerBarRowHeight;
        var fadeHeight = this.m_PlayerBarRowHeight * 0.75;
        var i = 0;
        var bar;
        var rowTop;
        var alpha;
        while(i < this.PlayerBarClips.length)
        {
            bar = this.PlayerBarClips[i];
            rowTop = this.PlayerBarHolder._y + bar._y;
            alpha = 100;
            if(rowTop < areaTop)
            {
                alpha = 100 - Math.round((areaTop - rowTop) / fadeHeight * 100);
            }
            else if(rowTop + this.m_PlayerBarRowHeight > areaBottom)
            {
                alpha = 100 - Math.round((rowTop + this.m_PlayerBarRowHeight - areaBottom) / fadeHeight * 100);
            }
            alpha = com.Utilities.Clamp(alpha,0,100);
            bar._alpha = alpha;
            bar._visible = alpha > 0;
            bar.hitTestDisable = alpha <= 50;
            i = i + 1;
        }
    }
    // END MILAN CHANGE
    function InitializeScreen()
    {
        // MILAN CHANGE - 12/18/2026 - Mgamerz
        // One bar per player instead of the hardcoded four
        this.bIgnoreMouseHover = true;
        var players = com.SFXScreen.ObjectToArray(flash.external.ExternalInterface.call("GetPlayerData"));
        this.BuildPlayerBars(players.length);
        this.PlayerBarHolder._visible = false;
        this.PlayerBarHolder.onEnterFrame = mx.utils.Delegate.create(this,function()
        {
            delete this.PlayerBarHolder.onEnterFrame;
            this.PlayerBarHolder._visible = true;
            this.FinishInitializeScreen(players);
        });
    }
    function FinishInitializeScreen(_loc4_)
    {
        // END MILAN CHANGE
        var _loc3_ = 0;
        while(_loc3_ < this.PlayerBarClips.length)
        {
            this.PlayerBarClips[_loc3_].SetPlayerData(_loc4_[_loc3_].PlayerDataIdx,_loc4_[_loc3_].PlayerName,_loc4_[_loc3_].ClassData,_loc4_[_loc3_].ClassIconRef,com.SFXScreen.ObjectToArray(_loc4_[_loc3_].Medals),_loc4_[_loc3_].TotalMatchXP,_loc4_[_loc3_].MatchXPPercentage,_loc4_[_loc3_].bExtracted);
            this.PlayerBarClips[_loc3_].addEventListener("hoverOver",this.MakeDelegate(this.OnPlayerBarHovered));
            if(_loc4_[_loc3_].bIsLocal)
            {
                this.m_CurrentFocusedPlayerBarIndex = _loc3_;
                this.m_LocalPlayerBarIndex = _loc3_;
            }
            // MILAN CHANGE - 12/18/2026 - Mgamerz
            this.PlayerBarClips[_loc3_].SetLocalPlayer(_loc4_[_loc3_].bIsLocal == true);
            // END MILAN CHANGE
            _loc3_ = _loc3_ + 1;
        }
        // MILAN CHANGE - 12/18/2026 - Mgamerz
        this.ScrollPlayerBarsTo(0,true);
        // END MILAN CHANGE
        var _loc6_ = com.SFXScreen.ObjectToArray(flash.external.ExternalInterface.call("GetSquadMedals"));
        var _loc14_ = this.SquadMedals._x;
        this.SquadMedals.SetMedalData(_loc6_);
        this.SquadMedals._x = _loc14_ - this.SquadMedals._width / 2;
        this.SetupTotalXPBar();
        var _loc15_ = String(flash.external.ExternalInterface.call("GetMatchMap"));
        var _loc11_ = String(flash.external.ExternalInterface.call("GetMatchEnemy"));
        var _loc12_ = String(flash.external.ExternalInterface.call("GetMatchChallenge"));
        var _loc7_ = String(flash.external.ExternalInterface.call("GetMatchWave"));
        var _loc8_ = Number(flash.external.ExternalInterface.call("GetMatchTime"));
        var _loc13_ = com.Utilities.FormatTimeStringMinutesSeconds(_loc8_);
        this.MatchHeader.SetMatchData(_loc15_,_loc11_,_loc12_,_loc7_,_loc13_);
        this.SquadTotalText.text = this.srSquadTotal;
        var _loc10_ = flash.external.ExternalInterface.call("GetSquadTotalXP");
        this.SquadXP.text = String(flash.external.ExternalInterface.call("GetPlusFormattedValue",_loc10_));
        var _loc9_ = flash.external.ExternalInterface.call("GetSquadTotalCredits");
        this.SquadCredits.text = String(flash.external.ExternalInterface.call("GetPlusFormattedValue",_loc9_));
        var _loc5_ = flash.external.ExternalInterface.call("GetSquadBonusXP");
        if(_loc5_ > 0)
        {
            this.SquadBonusXP.text = "(" + String(flash.external.ExternalInterface.call("GetPlusFormattedValue",_loc5_)) + ")";
        }
        else
        {
            this.SquadBonusXP._visible = false;
            this.CreditsIcon._x = this.SquadXP._x + this.SquadXP._width;
            this.SquadCredits._x = this.CreditsIcon._x + this.CreditsIcon._width;
        }
        // MILAN CHANGE - 12/18/2026 - Mgamerz
        this.LayoutSquadTotals();
        // END MILAN CHANGE
		// TODO will need to do something about this. 
        if(_global.SFX.Platform != com.XPlatform.PC)
        {
            this.PlayerBarClips[this.m_CurrentFocusedPlayerBarIndex].SetHovered(true);
            this.PlayerBarClips[this.m_CurrentFocusedPlayerBarIndex].SetHoveredMedalIndex(0);
        }
        this.SetupButtons();
        this.SetupIntroEvents();
		// MILAN CHANGE DropTheSquid 1/8/2024
		// actually call the new method
		this.SetupMouse();
		// END MILAN
    }
    // MILAN CHANGE - 12/18/2026 - Mgamerz
    // Fix large values of XP/Credits being cut off due to clip being too small
    function LayoutSquadTotals()
    {
        var rightLimit = this.SquadCredits._x + this.SquadCredits._width;
        var iconToCredits = this.SquadCredits._x - (this.CreditsIcon._x + this.CreditsIcon._width);
        var gap = 4;
        var row = [this.SquadXP];
        if(this.SquadBonusXP._visible)
        {
            row.push(this.SquadBonusXP);
        }
        row.push(this.CreditsIcon);
        row.push(this.SquadCredits);
        var i = 0;
        var item;
        var prev;
        var minX;
        while(i < row.length)
        {
            item = row[i];
            if(item instanceof TextField && item.textWidth + 4 > item._width)
            {
                item._width = item.textWidth + 4;
            }
            if(i > 0)
            {
                prev = row[i - 1];
                minX = prev._x + prev._width + (prev == this.CreditsIcon ? iconToCredits : gap);
                if(item._x < minX)
                {
                    item._x = minX;
                }
            }
            i = i + 1;
        }
        var overflow = this.SquadCredits._x + this.SquadCredits._width - rightLimit;
        if(overflow > 0)
        {
            var all = [this.SquadTotalText,this.XPIcon,this.SquadXP,this.SquadBonusXP,this.CreditsIcon,this.SquadCredits];
            i = 0;
            while(i < all.length)
            {
                all[i]._x -= overflow;
                i = i + 1;
            }
        }
    }
    // END MILAN CHANGE
    function SetupIntroEvents()
    {
        this.Intro = _root.EventIntro;
        this.IntroBackground = _root.IntroBackground;
        this.Intro.addEventListener("IntroEventFinished",this.MakeDelegate(this.ProcessIntroEvents));
        this.m_IntroEventList = new Array();
        var _loc6_ = Boolean(flash.external.ExternalInterface.call("HasOverallRatingsIncrease"));
        if(_loc6_)
        {
            var _loc8_ = String(flash.external.ExternalInterface.call("GetOverallRatingsString"));
            this.m_IntroEventList.push({ModeID:screens.MPMatchResults.IntroEvents.EVENT_MODE_GALAXY_BONUS,Text:_loc8_,SoundTag:"MPMatchResultsEventGAWGlobal"});
        }
        var _loc9_ = Number(flash.external.ExternalInterface.call("GetGAWMapID"));
        var _loc10_ = Number(flash.external.ExternalInterface.call("GetGAWMapRating"));
        var _loc14_ = Number(flash.external.ExternalInterface.call("GetGAWMapRatingIncrease"));
        if(_loc14_ > 0)
        {
            var _loc13_ = String(flash.external.ExternalInterface.call("GetGAWMapString"));
            this.m_IntroEventList.push({ModeID:screens.MPMatchResults.IntroEvents.EVENT_MODE_GALAXY,Text:_loc13_,SoundTag:"MPMatchResultsEventGAWMap",OptionalParameter1:_loc9_,OptionalParameter2:_loc10_});
        }
        var _loc12_ = Boolean(flash.external.ExternalInterface.call("LeveledUp"));
        if(_loc12_)
        {
            var _loc11_ = String(flash.external.ExternalInterface.call("GetLeveledUpString"));
            this.m_IntroEventList.push({ModeID:screens.MPMatchResults.IntroEvents.EVENT_MODE_LEVELUP,Text:_loc11_,SoundTag:"MPMatchResultsEventLevelUp"});
        }
        var _loc4_ = Number(flash.external.ExternalInterface.call("GetSquadTotalCredits"));
        if(_loc4_ > 0)
        {
            var _loc5_ = String(flash.external.ExternalInterface.call("GetPlusFormattedValue",_loc4_));
            this.m_IntroEventList.push({ModeID:screens.MPMatchResults.IntroEvents.EVENT_MODE_CREDITS,Text:_loc5_,SoundTag:"MPMatchResultsEventCredits"});
        }
        var _loc3_ = Number(flash.external.ExternalInterface.call("GetSquadTotalXP"));
        if(_loc3_ > 0)
        {
            var _loc7_ = String(flash.external.ExternalInterface.call("GetPlusFormattedValue",_loc3_));
            this.m_IntroEventList.push({ModeID:screens.MPMatchResults.IntroEvents.EVENT_MODE_XP,Text:_loc7_,SoundTag:"MPMatchResultsEventXP"});
        }
        this.m_bProcessingIntroEvents = true;
        if(this.m_IntroEventList.length == 0)
        {
            this.IntroBackground._visible = false;
        }
        this.ProcessIntroEvents();
        this.RefreshContinueButton();
    }
    function ProcessIntroEvents()
    {
        if(this.m_IntroEventList.length > 0)
        {
            this.Intro.SetEventData(this.m_IntroEventList[this.m_IntroEventList.length - 1].ModeID,this.m_IntroEventList[this.m_IntroEventList.length - 1].Text,this.m_IntroEventList[this.m_IntroEventList.length - 1].OptionalParameter1,this.m_IntroEventList[this.m_IntroEventList.length - 1].OptionalParameter2);
            _global.SFX.PlayGUISound(this.m_IntroEventList[this.m_IntroEventList.length - 1].SoundTag);
            this.m_IntroEventList.pop();
            this.Intro.Start();
        }
        else
        {
            this.m_bProcessingIntroEvents = false;
            this.IntroBackground.gotoAndPlay(screens.MPMatchResults.MPMatchResults.INTRO_BACKGROUND_FADEOUT_FRAME);
            this.StartBarAnimations();
        }
        this.RefreshContinueButton();
    }
    function RefreshContinueButton()
    {
		// MILAN CHANGE DropTheSquid 1/8/2024
		// always run both of these instead of having it be based on platform
		this.PC_ContinueButton.SetText(!this.m_bProcessingIntroEvents ? this.srContinue : this.srSkip);
		this.ControllerButtons.ControlA.SetText(!this.m_bProcessingIntroEvents ? this.srContinue : this.srSkip);
		// END MILAN
    }
    function StartBarAnimations()
    {
        var _loc2_ = 0;
        while(_loc2_ < this.PlayerBarClips.length)
        {
            // MILAN CHANGE - 12/18/2026 - Mgamerz
            this.PlayerBarClips[_loc2_].StartXPBarAnimation();
            // END MILAN CHANGE
            _loc2_ = _loc2_ + 1;
        }
        this.TotalXPBar.StartBarAnimation();
        // MILAN CHANGE - 12/18/2026 - Mgamerz
        this.StartInitialScroll();
        // END MILAN CHANGE
    }
    function OnPlayerBarHovered(p_event)
    {
        var _loc2_ = 0;
        while(_loc2_ < this.PlayerBarClips.length)
        {
            if(this.PlayerBarClips[_loc2_] != p_event.data && this.PlayerBarClips[_loc2_].GetHovered())
            {
                this.PlayerBarClips[_loc2_].SetHovered(false);
            }
            // MILAN CHANGE - 12/18/2026 - Mgamerz
            if(this.PlayerBarClips[_loc2_] == p_event.data && this.m_CurrentFocusedPlayerBarIndex != _loc2_)
            {
                if(this.m_CurrentFocusedField == screens.MPMatchResults.MPMatchResults.FOCUSED_FIELD_SQUAD_MEDALS)
                {
                    this.SquadMedals.ClearHoveredMedal();
                    this.m_CurrentFocusedField = screens.MPMatchResults.MPMatchResults.FOCUSED_FIELD_PLAYER_BARS;
                }
                this.PlayerBarClips[this.m_CurrentFocusedPlayerBarIndex].ClearHoveredMedal();
                this.m_CurrentFocusedPlayerBarIndex = _loc2_;
            }
            // END MILAN CHANGE
            _loc2_ = _loc2_ + 1;
        }
    }
    function SetupTotalXPBar()
    {
        this.TotalXPBar = _root.TotalXPBar;
        this.TotalXPBar.addEventListener("onLevelUp",this.MakeDelegate(this.OnRewardBarLevelUp));
        var _loc3_ = Number(flash.external.ExternalInterface.call("GetOriginalExperience"));
        var _loc4_ = Number(flash.external.ExternalInterface.call("GetFinalExperience"));
        var _loc5_ = Number(flash.external.ExternalInterface.call("GetLevelFromXP",_loc3_));
        this.TotalXPBar.SetBarData(_loc3_,_loc4_);
        this.TotalXPBar.SetupRewardBar();
    }
    function OnPCContinueButtonRelease()
    {
        this.OnContinue();
    }
    function OnConsoleAButton()
    {
        this.OnContinue();
    }
    function OnConsoleYButton()
    {
        flash.external.ExternalInterface.call("ShowGamerCard",this.PlayerBarClips[this.m_CurrentFocusedPlayerBarIndex].PlayerDataIdx);
    }
    function OnContinue()
    {
        if(this.m_bProcessingIntroEvents)
        {
            this.Intro.StopEvent();
            this.m_bProcessingIntroEvents = false;
            this.IntroBackground.gotoAndPlay(screens.MPMatchResults.MPMatchResults.INTRO_BACKGROUND_FADEOUT_FRAME);
            this.StartBarAnimations();
        }
        else
        {
            flash.external.ExternalInterface.call("OnContinue");
        }
        this.RefreshContinueButton();
    }
    function OnInvalidInput()
    {
        _global.SFX.PlayGUIError();
    }
    // MILAN CHANGE - 12/18/2026 - Mgamerz
    function SetFocusedPlayerBar(nIndex, nMedalIndex)
    {
        this.m_CurrentFocusedPlayerBarIndex = nIndex;
        this.EnsurePlayerBarVisible(nIndex,false);
        this.PlayerBarClips[nIndex].SetHovered(true);
        this.PlayerBarClips[nIndex].SetHoveredMedalIndex(nMedalIndex);
        _global.SFX.PlayGUISound("MPMatchResultsBarSelect");
    }
    function OnKeyboardNavigate()
    {
        this.bIgnoreMouseHover = true;
        this.CancelInitialScroll();
    }
    function OnDPadUp()
    {
        this.OnKeyboardNavigate();
        var _loc3_;
        var _loc4_;
        if(this.m_CurrentFocusedField == screens.MPMatchResults.MPMatchResults.FOCUSED_FIELD_PLAYER_BARS)
        {
            if(this.m_CurrentFocusedPlayerBarIndex == 0)
            {
                _global.SFX.PlayGUIError();
                return undefined;
            }
            _loc3_ = this.m_CurrentFocusedPlayerBarIndex - 1;
            this.PlayerBarClips[this.m_CurrentFocusedPlayerBarIndex].SetHovered(false);
            _loc4_ = this.PlayerBarClips[this.m_CurrentFocusedPlayerBarIndex].GetHoveredMedalIndex();
            this.PlayerBarClips[this.m_CurrentFocusedPlayerBarIndex].ClearHoveredMedal();
            this.SetFocusedPlayerBar(_loc3_,_loc4_);
        }
        else
        {
            this.SquadMedals.ClearHoveredMedal();
            this.m_CurrentFocusedField = screens.MPMatchResults.MPMatchResults.FOCUSED_FIELD_PLAYER_BARS;
            if(this.PlayerBarClips.length > 0)
            {
                this.SetFocusedPlayerBar(this.PlayerBarClips.length - 1,0);
            }
        }
    }
    function OnDPadDown()
    {
        this.OnKeyboardNavigate();
        if(this.m_CurrentFocusedField == screens.MPMatchResults.MPMatchResults.FOCUSED_FIELD_PLAYER_BARS)
        {
            var _loc3_ = this.m_CurrentFocusedPlayerBarIndex + 1;
            var _loc4_;
            if(_loc3_ < this.PlayerBarClips.length)
            {
                this.PlayerBarClips[this.m_CurrentFocusedPlayerBarIndex].SetHovered(false);
                _loc4_ = this.PlayerBarClips[this.m_CurrentFocusedPlayerBarIndex].GetHoveredMedalIndex();
                this.PlayerBarClips[this.m_CurrentFocusedPlayerBarIndex].ClearHoveredMedal();
                this.SetFocusedPlayerBar(_loc3_,_loc4_);
            }
            else if(this.SquadMedals.GetNumMedals() > 0)
            {
                this.PlayerBarClips[this.m_CurrentFocusedPlayerBarIndex].SetHovered(false);
                this.PlayerBarClips[this.m_CurrentFocusedPlayerBarIndex].ClearHoveredMedal();
                this.m_CurrentFocusedField = screens.MPMatchResults.MPMatchResults.FOCUSED_FIELD_SQUAD_MEDALS;
                this.SquadMedals.SetHoveredMedalIndex(0);
                _global.SFX.PlayGUISound("MPMatchResultsBarSelect");
            }
            else
            {
                _global.SFX.PlayGUIError();
            }
        }
        else
        {
            _global.SFX.PlayGUIError();
        }
    }
    // END MILAN CHANGE
    function OnDPadLeft()
    {
        // MILAN CHANGE - 12/18/2026 - Mgamerz
        this.OnKeyboardNavigate();
        // END MILAN CHANGE
        if(this.m_CurrentFocusedField == screens.MPMatchResults.MPMatchResults.FOCUSED_FIELD_PLAYER_BARS)
        {
            this.PlayerBarClips[this.m_CurrentFocusedPlayerBarIndex].MoveHoveredMedalLeft();
        }
        else
        {
            this.SquadMedals.MoveHoverLeft();
        }
    }
    function OnDPadRight()
    {
        // MILAN CHANGE - 12/18/2026 - Mgamerz
        this.OnKeyboardNavigate();
        // END MILAN CHANGE
        if(this.m_CurrentFocusedField == screens.MPMatchResults.MPMatchResults.FOCUSED_FIELD_PLAYER_BARS)
        {
            this.PlayerBarClips[this.m_CurrentFocusedPlayerBarIndex].MoveHoveredMedalRight();
        }
        else
        {
            this.SquadMedals.MoveHoverRight();
        }
    }
    function onKeyDown()
    {
        switch(Key.getCode())
        {
            case com.XInput.DPadUp:
                this.OnDPadUp();
                break;
            case com.XInput.DPadDown:
                this.OnDPadDown();
                break;
            case com.XInput.DPadLeft:
                this.OnDPadLeft();
                break;
            case com.XInput.DPadRight:
                this.OnDPadRight();
                break;
            default:
                _global.SFX.PlayGUIError();
        }
    }
    function OnRewardBarLevelUp(p_event)
    {
        var _loc2_ = p_event._Data;
        var _loc3_ = String(flash.external.ExternalInterface.call("GetLocalPlayerClassData",_loc2_));
        this.PlayerBarClips[this.m_LocalPlayerBarIndex].SetPlayerClassData(_loc3_);
    }
}
