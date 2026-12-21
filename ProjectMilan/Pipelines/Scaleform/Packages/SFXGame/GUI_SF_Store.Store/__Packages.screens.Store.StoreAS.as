class screens.Store.StoreAS extends com.bioware.masseffect.views.HistoryScreen
{
   var AButtonText;
   var BButtonText;
   var PCButtonA;
   var PCButtonB;
   var PCButtonX;
   var StoreConsoleButtons;
   var YButtonText;
   var costTitleStr;
   var creditsAvailable;
   var creditsTitleStr;
   var gotoAndPlay;
   var itemCost;
   var m_ChoiceImageLoader;
   var m_nCreditsAvailable;
   var masterTitle;
   var scrollBarTextField;
   var storeHeader;
   var storeInventory;
   var storeItemBox;
   var subTitle;
   var bConsoleControlsReady = false;
   var mouseListener = new Object();
   var bUsingGamepad = false;
   var numItems = 0;
   var listCount = 0;
   var defaultSelection = 0;
   var STATBOX_OPEN = 1;
   var STATBOX_STATS = 9;
   var STATBOX_INFO = 10;
   var STATBOX_OPENSTATS = 11;
   var STATBOX_OPENINFO = 18;
   var STATBOX_MAX = 25;
   var _statboxState = screens.Store.StoreAS.prototype.STATBOX_OPEN;
   var statboxDefaultState = screens.Store.StoreAS.prototype.STATBOX_INFO;
   var statboxTransitioning = true;
   var DelayLoadObjects = new Array();
   var DelayLoadObjectsPending = new Array();
   var DelayLoadObjectsActive = 0;
   // MILAN CHANGE - 12/19/2026 - Mgamerz
   var bMilanHoverFrozen = false;
   var nMilanFrozenMouseX = 0;
   var nMilanFrozenMouseY = 0;
   // END MILAN CHANGE
   function StoreAS()
   {
      super();
   }
   function onLoad()
   {
      super.onLoad();
      this.creditsTitleStr = "$" + _global.SFX.GetIniString("srCreditsTitle");
      this.costTitleStr = "$" + _global.SFX.GetIniString("srCostTitle");
      if(this.StoreConsoleButtons.IsLoaded() != true)
      {
         this.AddDelayLoadObject(this.StoreConsoleButtons,"ConsoleButtonGroupLoaded");
      }
      if(this.storeInventory.StoreVListHolder.IsLoaded() != true)
      {
         this.AddDelayLoadObject(this.storeInventory.StoreVListHolder,"StoreVListLoaded");
      }
      _root.onEnterFrame = mx.utils.Delegate.create(_root.StoreStage,this.DelayLoadEnterFrame);
      this.storeItemBox.gotoAndPlay(this.STATBOX_OPEN);
   }
   function DelayLoadEnterFrame()
   {
      var _loc4_;
      var _loc3_ = _root.StoreStage.DelayLoadObjectsPending.length - 1;
      while(_loc3_ > -1)
      {
         _loc4_ = _root.StoreStage.DelayLoadObjects[this.DelayLoadObjectsPending[_loc3_]];
         if(_loc4_.DelayObject.IsLoaded() == true)
         {
            _root.StoreStage.DelayLoadObjectsPending.splice(_loc3_,1);
         }
         else if(_loc4_.DelayObject.addEventListener != undefined)
         {
            _root.StoreStage.DelayLoadObjectsActive++;
            _root.StoreStage.DelayLoadObjectsPending.splice(_loc3_,1);
            _loc4_.DelayObject.addEventListener(_loc4_.DelayLoadEvent,mx.utils.Delegate.create(_root.StoreStage,_root.StoreStage.onDelayObjectLoaded));
         }
         _loc3_ = _loc3_ - 1;
      }
      if(_root.StoreStage.DelayLoadObjectsPending.length < 1)
      {
         delete _root.onEnterFrame;
         if(_root.StoreStage.DelayLoadObjectsActive < 1)
         {
            _root.StoreStage.onDelayLoadComplete();
         }
      }
   }
   function AddDelayLoadObject(RequiredDelayObject, DelayObjectOnLoadEvent)
   {
      this.DelayLoadObjectsPending.push(this.DelayLoadObjects.length);
      this.DelayLoadObjects.push({DelayObject:RequiredDelayObject,DelayLoadEvent:DelayObjectOnLoadEvent});
   }
   function onDelayObjectLoaded()
   {
      this.DelayLoadObjectsActive = this.DelayLoadObjectsActive - 1;
      if(this.DelayLoadObjectsActive < 1 && this.DelayLoadObjectsPending.length < 1)
      {
         this.onDelayLoadComplete();
      }
   }
   function onDelayLoadComplete()
   {
      this.m_ChoiceImageLoader = this.storeItemBox.StoreItemImage.screenShotLoader;
      this.m_ChoiceImageLoader.LoadDelay = 300;
      this.m_ChoiceImageLoader.FadeIn = false;
      this.m_ChoiceImageLoader.FadeOut = false;
      this.bConsoleControlsReady = false;
      this.initConsoleControls();
      this.storeInventory.StoreVListHolder.setupScrollBar(this.storeInventory.listScrollbar);
      this.storeInventory.StoreVListHolder.arrowUp._visible = false;
      this.storeInventory.StoreVListHolder.arrowDown._visible = false;
      this.storeInventory.StoreVListHolder.SetNumVisibleElements(13);
      this.mouseListener.onMouseWheel = function(delta)
      {
         this.storeInventory.StoreVListHolder.MoveScrollBar(delta);
      };
      // MILAN CHANGE - 12/19/2026 - Mgamerz
      this.mouseListener.onMouseMove = mx.utils.Delegate.create(this,this.onMilanMouseMove);
      // END MILAN CHANGE
      Mouse.addListener(this.mouseListener);
      this.storeItemBox.Info.PlatformLayout = _global.SFX.Platform;
      this.SetPlatformLayout();
      this.storeItemBox.StoreVListHolder.SetPlatformLayout(_global.SFX.Platform);
      this.killStatboxTransition();
      this.storeItemBox.StoreItemImage.LoadElement._visible = false;
      flash.external.ExternalInterface.call("ExPostLoad");
   }
   function InitializationFinished()
   {
      this.storeHeader.ResourceString = String(flash.external.ExternalInterface.call("GetStoreHeaderImageRef"));
      this.gotoAndPlay("normal");
   }
   function get statboxState()
   {
      return this._statboxState;
   }
   function set statboxState(p_State)
   {
      this._statboxState = p_State;
      var _loc2_ = this.storeInventory.StoreVListHolder.selectedItem;
      this.SetStatboxTitle(_loc2_.data.choiceName);
      if(this._statboxState == this.STATBOX_STATS)
      {
         this.SetStatboxStats("",_loc2_);
         this.SetStatboxInfo("");
      }
      else if(this._statboxState == this.STATBOX_INFO)
      {
         this.SetStatboxInfo(_loc2_.data.choiceDescription);
         this.SetStatboxStats("",_loc2_);
      }
   }
   function SetPlatformLayout()
   {
      if(_global.SFX.Platform == com.XPlatform.PC)
      {
         this.PCButtonA.addEventListener("SFXButton_onRelease",mx.utils.Delegate.create(this,this.onBuy));
         this.PCButtonB.addEventListener("SFXButton_onRelease",mx.utils.Delegate.create(this,this.onExit));
         this.PCButtonX.addEventListener("SFXButton_onRelease",mx.utils.Delegate.create(this,this.onMoreInfo));
         this.storeInventory.StoreVListHolder.arrowUp.addEventListener("onRelease",mx.utils.Delegate.create(this,this.onCursorUp));
         this.storeInventory.StoreVListHolder.arrowDown.addEventListener("onRelease",mx.utils.Delegate.create(this,this.onCursorDown));
      }
      this.storeInventory.StoreVListHolder.scrollbarVisibleOverideValue = false;
      if(_global.SFX.Platform == com.XPlatform.PC && !this.bUsingGamepad)
      {
         this.StoreConsoleButtons._visible = false;
         this.scrollBarTextField._visible = false;
         this.storeInventory.listScrollbar._visible = true;
         this.storeInventory.StoreVListHolder.scrollbarVisibleOveride = false;
         this.PCButtonA._visible = true;
         this.PCButtonB._visible = true;
         this.PCButtonX._visible = true;
      }
      else
      {
         this.StoreConsoleButtons._visible = true;
         this.scrollBarTextField._visible = false;
         this.storeInventory.listScrollbar._visible = false;
         this.storeInventory.StoreVListHolder.scrollbarVisibleOveride = true;
         this.PCButtonA._visible = false;
         this.PCButtonB._visible = false;
         this.PCButtonX._visible = false;
      }
   }
   function initConsoleControls()
   {
      if(!this.bConsoleControlsReady)
      {
         this.StoreConsoleButtons.ControlA.Hidden = false;
         this.StoreConsoleButtons.ControlB.Hidden = false;
         this.StoreConsoleButtons.ControlX.Hidden = true;
         this.StoreConsoleButtons.ControlY.Hidden = false;
         this.StoreConsoleButtons.FitLeft();
         this.StoreConsoleButtons.addEventListener("onButtonA",mx.utils.Delegate.create(this,this.onBuy));
         this.StoreConsoleButtons.addEventListener("onButtonB",mx.utils.Delegate.create(this,this.onExit));
         this.StoreConsoleButtons.addEventListener("onButtonX",_root.StoreStage.onInvalidInput);
         this.StoreConsoleButtons.addEventListener("onButtonY",mx.utils.Delegate.create(this,this.onMoreInfo));
         this.StoreConsoleButtons.addEventListener("onDPadUp",mx.utils.Delegate.create(this,this.onCursorUp));
         this.StoreConsoleButtons.addEventListener("onDPadDown",mx.utils.Delegate.create(this,this.onCursorDown));
         this.StoreConsoleButtons.addEventListener("onDPadLeft",_root.StoreStage.onInvalidInput);
         this.StoreConsoleButtons.addEventListener("onDPadRight",_root.StoreStage.onInvalidInput);
         this.StoreConsoleButtons.addEventListener("onTriggerRight",_root.StoreStage.onInvalidInput);
         this.StoreConsoleButtons.addEventListener("onTriggerLeft",_root.StoreStage.onInvalidInput);
         this.StoreConsoleButtons.addEventListener("onShoulderLeft",_root.StoreStage.onInvalidInput);
         this.StoreConsoleButtons.addEventListener("onShoulderRight",_root.StoreStage.onInvalidInput);
         this.StoreConsoleButtons.addEventListener("onButtonBack",_root.StoreStage.onInvalidInput);
         this.StoreConsoleButtons.addEventListener("onButtonStart",_root.StoreStage.onExit);
         this.StoreConsoleButtons.addEventListener("onThumbstickRight",_root.StoreStage.onInvalidInput);
         this.StoreConsoleButtons.addEventListener("onThumbstickLeft",_root.StoreStage.onInvalidInput);
         this.StoreConsoleButtons.addEventListener("onInvalidInput",_root.StoreStage.onInvalidInput);
         this.storeInventory.StoreVListHolder.addEventListener("onChange",mx.utils.Delegate.create(this,this.updateChoiceView));
         this.storeInventory.StoreVListHolder.addEventListener("VListItem_DoAction",mx.utils.Delegate.create(this,this.onButtonA));
         this.bConsoleControlsReady = true;
      }
   }
   function SetTitles(sTitle, sSubTitle, sAText, sBText, sYText, nCreditsAvailable)
   {
      this.masterTitle.html = true;
      this.masterTitle.htmlText = sTitle;
      this.subTitle.html = true;
      this.subTitle.htmlText = sSubTitle;
      this.m_nCreditsAvailable = nCreditsAvailable;
      this.creditsAvailable.itemCost.text = nCreditsAvailable.toString();
      this.creditsAvailable.costTxt.text = this.creditsTitleStr;
      this.itemCost.costTxt.text = this.costTitleStr;
      this.AButtonText = sAText;
      this.BButtonText = sBText;
      this.YButtonText = sYText;
      this.PCButtonA.textMC.textBox.text = this.AButtonText;
      this.PCButtonB.textMC.textBox.text = this.BButtonText;
      this.PCButtonX.textMC.textBox.text = this.YButtonText;
      if(this.bConsoleControlsReady == true)
      {
         if(sAText == "")
         {
            this.StoreConsoleButtons.ControlA.Hidden = true;
         }
         else
         {
            this.StoreConsoleButtons.ControlA.text = sAText;
            this.StoreConsoleButtons.ControlA.Hidden = false;
         }
         if(sBText == "")
         {
            this.StoreConsoleButtons.ControlB.Hidden = true;
         }
         else
         {
            this.StoreConsoleButtons.ControlB.text = sBText;
            this.StoreConsoleButtons.ControlB.Hidden = false;
         }
      }
   }
   function DisplayImageForChoice(p_ChoiceImageTitle, p_sImageSource)
   {
      this.storeItemBox.titleTxt.text = p_ChoiceImageTitle;
      this.m_ChoiceImageLoader.ImageResource = p_sImageSource;
   }
   function SetStatboxTitle(sTitle)
   {
      this.storeItemBox.ItemTitleBar.masterTitle.text = sTitle != undefined ? sTitle : "";
   }
   function SetStatboxInfo(sDescription)
   {
      this.storeItemBox.Info.text = sDescription != undefined ? sDescription : "";
   }
   function SetStatboxStats(sCompareDesc, StatsHold)
   {
      this.storeItemBox.Stats.compareText.text = sCompareDesc != undefined ? sCompareDesc : "";
      if(StatsHold == undefined || StatsHold.data.statsAvailable != true)
      {
         this.storeItemBox.Stats.bar1.powerName.text = "";
         this.storeItemBox.Stats.bar1.bar.gotoAndStop(1);
         this.storeItemBox.Stats.bar1.bar.bonus.gotoAndStop(1);
         this.storeItemBox.Stats.bar1.compairBar.gotoAndStop(1);
         this.storeItemBox.Stats.bar2.powerName.text = "";
         this.storeItemBox.Stats.bar2.bar.gotoAndStop(1);
         this.storeItemBox.Stats.bar2.bar.bonus.gotoAndStop(1);
         this.storeItemBox.Stats.bar2.compairBar.gotoAndStop(1);
         this.storeItemBox.Stats.bar3.powerName.text = "";
         this.storeItemBox.Stats.bar3.bar.gotoAndStop(1);
         this.storeItemBox.Stats.bar3.bar.bonus.gotoAndStop(1);
         this.storeItemBox.Stats.bar3.compairBar.gotoAndStop(1);
         this.storeItemBox.Stats.bar4.powerName.text = "";
         this.storeItemBox.Stats.bar4.bar.gotoAndStop(1);
         this.storeItemBox.Stats.bar4.bar.bonus.gotoAndStop(1);
         this.storeItemBox.Stats.bar4.compairBar.gotoAndStop(1);
         this.storeItemBox.Stats.bar5.powerName.text = "";
         this.storeItemBox.Stats.bar5.bar.gotoAndStop(1);
         this.storeItemBox.Stats.bar5.bar.bonus.gotoAndStop(1);
         this.storeItemBox.Stats.bar5.compairBar.gotoAndStop(1);
      }
      else
      {
         this.storeItemBox.Stats.bar1.powerName.text = StatsHold.data.stat1Name;
         this.storeItemBox.Stats.bar1.bar.gotoAndStop(StatsHold.data.stat1Base);
         this.storeItemBox.Stats.bar1.bar.bonus.gotoAndStop(StatsHold.data.stat1Bonus);
         this.storeItemBox.Stats.bar1.compairBar.gotoAndStop(StatsHold.data.stat1Comp);
         this.storeItemBox.Stats.bar2.powerName.text = StatsHold.data.stat2Name;
         this.storeItemBox.Stats.bar2.bar.gotoAndStop(StatsHold.data.stat2Base);
         this.storeItemBox.Stats.bar2.bar.bonus.gotoAndStop(StatsHold.data.stat2Bonus);
         this.storeItemBox.Stats.bar2.compairBar.gotoAndStop(StatsHold.data.stat2Comp);
         this.storeItemBox.Stats.bar3.powerName.text = StatsHold.data.stat3Name;
         this.storeItemBox.Stats.bar3.bar.gotoAndStop(StatsHold.data.stat3Base);
         this.storeItemBox.Stats.bar3.bar.bonus.gotoAndStop(StatsHold.data.stat3Bonus);
         this.storeItemBox.Stats.bar3.compairBar.gotoAndStop(StatsHold.data.stat3Comp);
         this.storeItemBox.Stats.bar4.powerName.text = StatsHold.data.stat4Name;
         this.storeItemBox.Stats.bar4.bar.gotoAndStop(StatsHold.data.stat4Base);
         this.storeItemBox.Stats.bar4.bar.bonus.gotoAndStop(StatsHold.data.stat4Bonus);
         this.storeItemBox.Stats.bar4.compairBar.gotoAndStop(StatsHold.data.stat4Comp);
         this.storeItemBox.Stats.bar5.powerName.text = StatsHold.data.stat5Name;
         this.storeItemBox.Stats.bar5.bar.gotoAndStop(StatsHold.data.stat5Base);
         this.storeItemBox.Stats.bar5.bar.bonus.gotoAndStop(StatsHold.data.stat5Bonus);
         this.storeItemBox.Stats.bar5.compairBar.gotoAndStop(StatsHold.data.stat5Comp);
      }
   }
   function SetInitialListSize(p_numItems)
   {
      // MILAN CHANGE - 12/19/2026 - Mgamerz
      this.FreezeMouseHover();
      // END MILAN CHANGE
      this.resetListState();
      this.listCount = 0;
      this.numItems = p_numItems;
      this.defaultSelection = 0;
   }
   function addChoiceEntry(p_index, p_ChoiceName, p_ChoiceTitle, p_ChoiceImageTitle, p_ChoiceDescription, p_ChoiceOptionalPanelItemValue, p_ChoiceColor, p_ChoiceResource, p_ActionText, p_ImagePath, p_DefaultSelection, p_Disabled, p_DisplayType, p_Stat1Name, p_Stat1Base, p_Stat1Bonus, p_Stat1Comp, p_Stat2Name, p_Stat2Base, p_Stat2Bonus, p_Stat2Comp, p_Stat3Name, p_Stat3Base, p_Stat3Bonus, p_Stat3Comp, p_Stat4Name, p_Stat4Base, p_Stat4Bonus, p_Stat4Comp, p_Stat5Name, p_Stat5Base, p_Stat5Bonus, p_Stat5Comp)
   {
      p_ActionText = p_ActionText != "" ? p_ActionText : this.AButtonText;
      var _loc2_ = null;
      _loc2_ = this.storeInventory.StoreVListHolder.addEntry(p_index,p_ChoiceName,p_ChoiceTitle,p_ChoiceImageTitle,p_ChoiceDescription,p_ChoiceOptionalPanelItemValue,p_ChoiceColor,p_ChoiceResource,p_ActionText,p_ImagePath,p_DefaultSelection,p_Disabled || p_ChoiceOptionalPanelItemValue > this.m_nCreditsAvailable,p_DisplayType,p_Stat1Name != undefined && p_Stat1Name != "",p_Stat1Name,p_Stat1Base,p_Stat1Bonus,p_Stat1Comp,p_Stat2Name,p_Stat2Base,p_Stat2Bonus,p_Stat2Comp,p_Stat3Name,p_Stat3Base,p_Stat3Bonus,p_Stat3Comp,p_Stat4Name,p_Stat4Base,p_Stat4Bonus,p_Stat4Comp,p_Stat5Name,p_Stat5Base,p_Stat5Bonus,p_Stat5Comp);
      this.listCount = this.listCount + 1;
      if(_loc2_ != null)
      {
         if(p_DefaultSelection != false)
         {
            this.defaultSelection = this.listCount - 1;
         }
         if(this.listCount == this.numItems)
         {
            this.updateListArrows();
            this.storeInventory.StoreVListHolder.selectedIndex = this.defaultSelection;
            if(this.statboxState == this.STATBOX_OPEN)
            {
               this.storeItemBox.gotoAndPlay(this.STATBOX_OPEN);
            }
         }
      }
   }
   function refreshChoiceEntry(p_index, p_ChoiceName, p_ChoiceTitle, p_ChoiceImageTitle, p_ChoiceDescription, p_ChoiceOptionalPanelItemValue, p_ChoiceColor, p_ChoiceResource, p_ActionText, p_ImagePath, p_DefaultSelection, p_Disabled, p_DisplayType, p_Stat1Name, p_Stat1Base, p_Stat1Bonus, p_Stat1Comp, p_Stat2Name, p_Stat2Base, p_Stat2Bonus, p_Stat2Comp, p_Stat3Name, p_Stat3Base, p_Stat3Bonus, p_Stat3Comp, p_Stat4Name, p_Stat4Base, p_Stat4Bonus, p_Stat4Comp, p_Stat5Name, p_Stat5Base, p_Stat5Bonus, p_Stat5Comp)
   {
      p_ActionText = p_ActionText != "" ? p_ActionText : this.AButtonText;
      var _loc2_ = screens.Store.StoreVListItem(this.storeInventory.StoreVListHolder.getListItem(p_index));
      var _loc6_;
      if(_loc2_ != null)
      {
         _loc6_ = {index:p_index,choiceName:p_ChoiceName,choiceTitle:p_ChoiceTitle,choiceImageTitle:p_ChoiceImageTitle,choiceDescription:p_ChoiceDescription,choiceOptionalPanelItemValue:p_ChoiceOptionalPanelItemValue,choiceColor:p_ChoiceColor,choiceResource:p_ChoiceResource,choiceAction:p_ActionText,choiceImage:p_ImagePath,DefaultSelection:p_DefaultSelection,Disabled:p_Disabled,DisplayType:p_DisplayType,statsAvailable:p_Stat1Name != undefined && p_Stat1Name != "",stat1Name:p_Stat1Name,stat1Name:p_Stat1Base,stat1Name:p_Stat1Bonus,stat1Name:p_Stat1Comp,stat2Name:p_Stat2Name,stat2Name:p_Stat2Base,stat2Name:p_Stat2Bonus,stat2Name:p_Stat2Comp,stat3Name:p_Stat3Name,stat3Name:p_Stat3Base,stat3Name:p_Stat3Bonus,stat3Name:p_Stat3Comp,stat4Name:p_Stat4Name,stat4Name:p_Stat4Base,stat4Name:p_Stat4Bonus,stat4Name:p_Stat4Comp,stat5Name:p_Stat5Name,stat5Name:p_Stat5Base,stat5Name:p_Stat5Bonus,stat5Name:p_Stat5Comp};
         _loc2_.data = _loc6_;
         if(this.storeInventory.StoreVListHolder.selectedIndex == p_index)
         {
            _loc2_.active = false;
            _loc2_.active = true;
         }
      }
   }
   function resetListState()
   {
      this.listCount = this.numItems = 0;
      this.PCButtonA._visible = false;
      this.StoreConsoleButtons.ControlA.Hidden = true;
      this.storeInventory.StoreVListHolder.killMenu();
   }
   function updateListArrows()
   {
      this.storeInventory.arrowUp._visible = this.storeInventory.StoreVListHolder.HasItemsOffTop();
      this.storeInventory.arrowDown._visible = this.storeInventory.StoreVListHolder.HasItemsOffBottom();
   }
   function onButtonA(p_event)
   {
      this.onBuy(p_event);
   }
   function onButtonB(p_event)
   {
      this.onExit(p_event);
   }
   function onButtonX(p_event)
   {
   }
   function onButtonY(p_event)
   {
      this.onMoreInfo(p_event);
   }
   function onCursorUp(p_event)
   {
      if(this.storeInventory.StoreVListHolder.selectedIndex > 0)
      {
         // MILAN CHANGE - 12/19/2026 - Mgamerz
         this.FreezeMouseHover();
         // END MILAN CHANGE
         this.killStatboxTransition();
         this.storeInventory.StoreVListHolder.selectedIndex--;
         this.updateListArrows();
         com.SFXScreen.PlayGUISound("StoreSelectItem");
      }
   }
   function onCursorDown(p_event)
   {
      if(this.storeInventory.StoreVListHolder.selectedIndex < this.storeInventory.StoreVListHolder.GetListCount() - 1)
      {
         // MILAN CHANGE - 12/19/2026 - Mgamerz
         this.FreezeMouseHover();
         // END MILAN CHANGE
         this.killStatboxTransition();
         this.storeInventory.StoreVListHolder.selectedIndex++;
         this.updateListArrows();
         com.SFXScreen.PlayGUISound("StoreSelectItem");
      }
   }
   function onBuy(p_event)
   {
      flash.external.ExternalInterface.call("ExBuy",this.storeInventory.StoreVListHolder.selectedIndex);
   }
   function onExit(p_event)
   {
      flash.external.ExternalInterface.call("ExExitStore");
   }
   // MILAN CHANGE - 12/19/2026 - Mgamerz
   // Disables mouse hover effects until the mouse moves again
   function FreezeMouseHover()
   {
      this.bMilanHoverFrozen = true;
      this.nMilanFrozenMouseX = _root._xmouse;
      this.nMilanFrozenMouseY = _root._ymouse;
   }
   function IsMouseHoverFrozen()
   {
      if(this.bMilanHoverFrozen && (_root._xmouse != this.nMilanFrozenMouseX || _root._ymouse != this.nMilanFrozenMouseY))
      {
         this.bMilanHoverFrozen = false;
      }
      return this.bMilanHoverFrozen;
   }
   function onMilanMouseMove()
   {
      var _loc4_;
      var _loc3_;
      var _loc2_;
      if(!this.bMilanHoverFrozen || this.IsMouseHoverFrozen())
      {
         return undefined;
      }
      _loc4_ = this.storeInventory.StoreVListHolder;
      _loc3_ = 0;
      while(_loc3_ < _loc4_.GetListCount())
      {
         _loc2_ = _loc4_.getListItem(_loc3_);
         if(_loc2_ != undefined && _loc2_.enabled != false && _loc2_._alpha > 0 && _loc2_.hitTest(_root._xmouse,_root._ymouse,true))
         {
            if(_loc4_.selectedIndex != _loc3_)
            {
               _loc2_.onRollOver();
            }
            return undefined;
         }
         _loc3_ = _loc3_ + 1;
      }
   }
   // END MILAN CHANGE
   function onMoreInfo()
   {
      if(_root.StoreStage.statboxTransitioning == true)
      {
         return undefined;
      }
      if(_root.StoreStage.statboxState == _root.StoreStage.STATBOX_INFO)
      {
         _root.StoreStage.statboxState = _root.StoreStage.STATBOX_OPENSTATS;
      }
      else
      {
         _root.StoreStage.statboxState = _root.StoreStage.STATBOX_OPENINFO;
      }
      _root.StoreStage.statboxTransitioning = true;
      _root.StoreStage.storeItemBox.gotoAndPlay(_root.StoreStage.statboxState);
      com.SFXScreen.PlayGUISound("StoreToggleInfo");
   }
   function onStatboxTransitionComplete(desiredState)
   {
      if(desiredState == this.STATBOX_INFO || desiredState == this.STATBOX_STATS)
      {
         this.storeItemBox.gotoAndStop(desiredState);
      }
      else
      {
         this.storeItemBox.gotoAndStop(this.statboxDefaultState);
      }
      this.statboxTransitioning = false;
   }
   function killStatboxTransition()
   {
      if(this.statboxTransitioning == false)
      {
         return undefined;
      }
      switch(this.statboxState)
      {
         case this.STATBOX_OPENINFO:
            this.onStatboxTransitionComplete(this.STATBOX_INFO);
            return;
         case this.STATBOX_OPENSTATS:
            this.onStatboxTransitionComplete(this.STATBOX_STATS);
            return;
         default:
            this.onStatboxTransitionComplete(-1);
            return;
      }
   }
   function updateChoiceView(p_event)
   {
      this.DisplayImageForChoice(p_event.data.choiceImageTitle,p_event.data.choiceImage);
      var _loc3_ = screens.Store.StoreVListItem(this.storeInventory.StoreVListHolder.getListItem(p_event.data.index));
      this.itemCost.itemCost.text = p_event.data.choiceOptionalPanelItemValue;
      this.m_ChoiceImageLoader.ResourceString = p_event.data.choiceImage;
      this.updateChoiceViewPlatformControls(p_event);
      this.updateCreditCostText(p_event);
      if(this.statboxState != this.STATBOX_STATS && this.statboxState != this.STATBOX_INFO)
      {
         this.killStatboxTransition();
      }
      this.SetStatboxTitle(p_event.data.choiceName);
      if(this.statboxState == this.STATBOX_STATS)
      {
         this.SetStatboxStats("",p_event);
         this.SetStatboxInfo("");
      }
      else if(this.statboxState == this.STATBOX_INFO)
      {
         this.SetStatboxInfo(p_event.data.choiceDescription);
         this.SetStatboxStats("",p_event);
      }
      this.updateListArrows();
   }
   function updateCreditCostText(p_event)
   {
      this.itemCost._visible = p_event.data.DisplayType == screens.Store.StoreVListItem.DISPLAY_TYPE_NORMAL;
   }
   function updateChoiceViewPlatformControls(p_event)
   {
      if(_global.SFX.Platform == com.XPlatform.PC && !this.bUsingGamepad)
      {
         this.PCButtonA._visible = !p_event.data.Disabled;
         this.PCButtonA.enabled = !p_event.data.Disabled;
         // MILAN CHANGE - 12/20/2026 - Mgamerz
         this.StoreConsoleButtons.ControlA.Hidden = p_event.data.Disabled == true;
         // END MILAN CHANGE
         if(!p_event.data.Disabled)
         {
            if(p_event.data.choiceAction == "" || p_event.data.choiceAction == undefined)
            {
               if(this.AButtonText == "" || this.AButtonText == undefined)
               {
                  this.PCButtonA._visible = false;
               }
               else
               {
                  this.PCButtonA._visible = true;
                  this.PCButtonA.textMC.textBox.text = this.AButtonText;
               }
            }
            else
            {
               this.PCButtonA._visible = true;
               this.PCButtonA.textMC.textBox.text = p_event.data.choiceAction;
            }
         }
         if(p_event.data.statsAvailable == true)
         {
            this.PCButtonX._visible = true;
            this.PCButtonX.textMC.textBox.text = this.YButtonText;
         }
         else
         {
            if(this.statboxState != this.STATBOX_INFO)
            {
               this.onStatboxTransitionComplete(this.STATBOX_INFO);
            }
            this.PCButtonX._visible = false;
         }
      }
      else
      {
         this.StoreConsoleButtons.ControlA.Hidden = p_event.data.Disabled;
         if(!p_event.data.Disabled)
         {
            if(p_event.data.choiceAction == "" || p_event.data.choiceAction == undefined)
            {
               if(this.AButtonText == "" || this.AButtonText == undefined)
               {
                  this.StoreConsoleButtons.ControlA.text = "";
                  this.StoreConsoleButtons.ControlA.Hidden = true;
               }
               else
               {
                  this.StoreConsoleButtons.ControlA.Hidden = false;
                  this.StoreConsoleButtons.ControlA.text = this.AButtonText;
               }
            }
            else
            {
               this.StoreConsoleButtons.ControlA.Hidden = false;
               this.StoreConsoleButtons.ControlA.text = p_event.data.choiceAction;
            }
         }
         if(p_event.data.statsAvailable == true)
         {
            this.StoreConsoleButtons.ControlY.Hidden = false;
            this.StoreConsoleButtons.ControlY.text = this.YButtonText;
         }
         else
         {
            if(this.statboxState != this.STATBOX_INFO)
            {
               this.onStatboxTransitionComplete(this.STATBOX_INFO);
            }
            this.StoreConsoleButtons.ControlY.Hidden = true;
            this.StoreConsoleButtons.ControlY.text = "";
         }
      }
   }
   function UpdateInventoryValues(sTextPrefix, nValue)
   {
      var _loc2_;
      if(sTextPrefix != "")
      {
         this.storeItemBox.inventoryTxt.text = sTextPrefix + ": " + nValue.toString();
         _loc2_ = this.storeInventory.StoreVListHolder.selectedItem();
         if(_loc2_ != undefined && _loc2_.data != undefined)
         {
            if(_loc2_.data.choiceOptionalPanelItemValue > nValue)
            {
            }
         }
      }
      else
      {
         this.storeItemBox.inventoryTxt.text = "";
      }
   }
   function ScrollInfoText(nScroll)
   {
      this.storeItemBox.Info.scrollByTime(nScroll >= 0 ? com.bioware.masseffect.controls.Marquee.SCROLL_CONTENT_DOWN : com.bioware.masseffect.controls.Marquee.SCROLL_CONTENT_UP,Math.abs(nScroll));
   }
   function StopInfoScroll()
   {
      this.storeItemBox.Info.StopMarquee();
   }
   function RefreshButtonHelp(usingGamepad)
   {
      this.bUsingGamepad = usingGamepad;
      this.SetPlatformLayout();
      this.updateChoiceViewPlatformControls();
   }
   function SetSelectionIndex(index)
   {
      if(index > 0 && index < this.storeInventory.StoreVListHolder.GetListCount() - 1)
      {
         this.killStatboxTransition();
         this.storeInventory.StoreVListHolder.selectedIndex = index;
         this.updateListArrows();
         com.SFXScreen.PlayGUISound("StoreSelectItem");
      }
   }
}
