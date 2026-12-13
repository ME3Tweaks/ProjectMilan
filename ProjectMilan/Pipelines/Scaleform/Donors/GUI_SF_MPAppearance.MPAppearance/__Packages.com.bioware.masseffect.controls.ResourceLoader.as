class com.bioware.masseffect.controls.ResourceLoader extends com.SFXMovieClip
{
   var _Placeholder;
   var _Resource;
   var _TargetHeight;
   var _TargetWidth;
   var _alpha;
   var _height;
   var _width;
   var _xScaleInverse;
   var _yScaleInverse;
   var createEmptyMovieClip;
   var getNextHighestDepth;
   var m_bDeferUnloadForFadeIn;
   var mcResource;
   var mcResourceToUnload;
   var mclLoader;
   var nIntervalID;
   var nRetryIntervalID;
   var m_nLoadStartTime;
   var onEnterFrame;
   static var ASYNC_RETRY_TIMEOUT_MS = 10000;
   static var ALIGN_LEFT = 0;
   static var ALIGN_CENTER = 1;
   static var ALIGN_RIGHT = 2;
   static var ALIGN_TOP = 0;
   static var ALIGN_BOTTOM = 2;
   static var REGISTRATION_TOP_LEFT = 0;
   static var REGISTRATION_CENTER_CENTER = 1;
   var _PreserveAspectRatio = true;
   var _HAlign = com.bioware.masseffect.controls.ResourceLoader.ALIGN_LEFT;
   var _VAlign = com.bioware.masseffect.controls.ResourceLoader.ALIGN_TOP;
   var _RegistrationPoint = com.bioware.masseffect.controls.ResourceLoader.REGISTRATION_CENTER_CENTER;
   var _FadeIn = true;
   var _FadeOut = true;
   var _FadeScalar = 1;
   var m_sSourcePrefix = "img://";
   var _LoadDelay = 0;
   var OnFadeInComplete = undefined;
   var OnFadeOutComplete = undefined;
   var IsLoading = false;
   var m_bLoadAsynchronously = false;
   function ResourceLoader()
   {
      super();
      this.Height = this._height;
      this.Width = this._width;
      this.CalculateInverseScale();
      this.mclLoader = new MovieClipLoader();
      this.mclLoader.addListener(this);
      if(this._Placeholder != undefined)
      {
         this._Placeholder._visible = false;
      }
   }
   function set Async(b)
   {
      this.m_bLoadAsynchronously = b;
   }
   function get Async()
   {
      return this.m_bLoadAsynchronously;
   }
   function set LoadDelay(nMilliseconds)
   {
      this._LoadDelay = nMilliseconds;
   }
   function get LoadDelay()
   {
      return this._LoadDelay;
   }
   function get SourcePrefix()
   {
      return this.m_sSourcePrefix;
   }
   function set SourcePrefix(s)
   {
      this.m_sSourcePrefix = s;
   }
   function set Width(n)
   {
      this._TargetWidth = n;
   }
   function get Width()
   {
      return this._TargetWidth * this._xScaleInverse;
   }
   function set Height(n)
   {
      this._TargetHeight = n;
   }
   function get Height()
   {
      return this._TargetHeight * this._yScaleInverse;
   }
   function set PreserveAspectRatio(b)
   {
      this._PreserveAspectRatio = b;
   }
   function get PreserveAspectRatio()
   {
      return this._PreserveAspectRatio;
   }
   function set HAlign(n)
   {
      this._HAlign = n;
   }
   function get HAlign()
   {
      return this._HAlign;
   }
   function set VAlign(n)
   {
      this._VAlign = n;
   }
   function get VAlign()
   {
      return this._VAlign;
   }
   function set RegistrationPoint(n)
   {
      this._RegistrationPoint = n;
   }
   function get RegistrationPoint()
   {
      return this._RegistrationPoint;
   }
   function set FadeIn(b)
   {
      this._FadeIn = b;
   }
   function get FadeIn()
   {
      return this._FadeIn;
   }
   function set FadeOut(b)
   {
      this._FadeOut = b;
   }
   function get FadeOut()
   {
      return this._FadeOut;
   }
   function set FadeScalar(n)
   {
      this._FadeScalar = n;
   }
   function get FadeScalar()
   {
      return this._FadeScalar;
   }
   function UsePlaceholderSize()
   {
      if(this._Placeholder != undefined)
      {
         this.Width = this._Placeholder._width;
         this.Height = this._Placeholder._height;
         this._xScaleInverse = 1;
         this._yScaleInverse = 1;
      }
   }
   function Clear()
   {
      this.Unload();
   }
   function CancelPending()
   {
      clearInterval(this.nIntervalID);
      this.nIntervalID = 0;
      clearInterval(this.nRetryIntervalID);
      this.nRetryIntervalID = 0;
   }
   function IsCurrent(mc)
   {
      return String(mc) == String(this.mcResource);
   }
   function get ResourceString()
   {
      return this._Resource;
   }
   function set ResourceString(p_resource)
   {
      var _loc4_;
      var _loc2_;
      if(p_resource == "")
      {
         this._Resource = "";
         this.Clear();
         return;
      }
      _loc4_ = this._Resource;
      if(p_resource.indexOf("://") < 0)
      {
         if(this.m_bLoadAsynchronously)
         {
            _loc2_ = this.SourcePrefix + "*" + p_resource;
         }
         else
         {
            _loc2_ = this.SourcePrefix + p_resource;
         }
      }
      else
      {
         _loc2_ = p_resource;
      }
      if(_loc4_ != _loc2_)
      {
         if(this.LoadDelay == 0)
         {
            this.Clear();
         }
         this._Resource = _loc2_;
         if(this.LoadDelay > 0)
         {
            this.CancelPending();
            this.nIntervalID = setInterval(this,"ClearAndLoad",this._LoadDelay);
         }
         else
         {
            this.Load();
         }
      }
      else
      {
         this.dispatchEvent({type:"onLoadComplete",src:this,target:this.mcResource,resource:this._Resource});
      }
   }
   function ClearAndLoad()
   {
      this.Clear();
      this.Load();
   }
   function Load()
   {
      this.CancelPending();
      this.m_nLoadStartTime = getTimer();
      this.mcResource = this.createEmptyMovieClip("mcRes_" + this.getNextHighestDepth().toString(),this.getNextHighestDepth());
      this.mcResource._alpha = 0;
      if(this._Placeholder != undefined)
      {
         this._Placeholder._visible = false;
      }
      this.IsLoading = true;
      this.mclLoader.loadClip(this._Resource,this.mcResource);
   }
   function Unload()
   {
      this.CancelPending();
      this.mcResourceToUnload = this.mcResource;
      this.m_bDeferUnloadForFadeIn = false;
      if(this.FadeOut != false)
      {
         this.doFadeOut(this.mcResourceToUnload);
      }
      else if(this.FadeIn == true && this._alpha < 100)
      {
         this.m_bDeferUnloadForFadeIn = true;
      }
      else
      {
         if(this.OnFadeOutComplete != undefined)
         {
            this.OnFadeOutComplete();
         }
         this.mclLoader.unloadClip(this.mcResourceToUnload);
         delete this.mcResourceToUnload;
      }
   }
   function Failed()
   {
      this.IsLoading = false;
      if(this._Placeholder != undefined)
      {
         this._Placeholder._visible = true;
      }
   }
   function onLoadError(target_mc, a_errorCode, a_httpStatus)
   {
      var _loc2_ = this + ".onLoadError()\nError code: " + a_errorCode + "\nhttpstatus: " + a_httpStatus;
      trace(_loc2_);
      this.Failed();
      this.dispatchEvent({type:"onLoadError",src:this,errorCode:a_errorCode,httpStatus:a_httpStatus});
   }
   function onLoadComplete(target_mc, httpStatus)
   {
      if(!this.IsCurrent(target_mc))
      {
         this.mclLoader.unloadClip(target_mc);
         return undefined;
      }
      this.dispatchEvent({type:"onLoadComplete",src:this,target:target_mc,resource:this._Resource});
      this.IsLoading = false;
      this.mcResource = target_mc;
      if(this.FadeIn == false)
      {
         var _this = this;
         target_mc.onEnterFrame = function()
         {
            if(_this.m_bLoadAsynchronously && target_mc._width == 0 && target_mc._height == 0)
            {
               _this.RetryAsyncLoad(target_mc);
               delete this.onEnterFrame;
               return undefined;
            }
            this._alpha = 100;
            _this.sizeAndPosition(target_mc);
            if(_this.OnFadeInComplete != undefined)
            {
               _this.OnFadeInComplete();
            }
            delete this.onEnterFrame;
         };
      }
      else
      {
         this.doFadeIn(target_mc);
      }
   }
   function RetryAsyncLoad(mc)
   {
      // Retries use their own timer
      if(!this.IsCurrent(mc))
      {
         return undefined;
      }
      clearInterval(this.nRetryIntervalID);
      this.nRetryIntervalID = 0;
      if(getTimer() - this.m_nLoadStartTime > com.bioware.masseffect.controls.ResourceLoader.ASYNC_RETRY_TIMEOUT_MS)
      {
         this.onLoadError(mc,"AsyncTimeout",0);
         return undefined;
      }
      this.IsLoading = true;
      this.nRetryIntervalID = setInterval(this,"Reload",10);
   }
   function Reload()
   {
      clearInterval(this.nRetryIntervalID);
      this.nRetryIntervalID = 0;
      this.IsLoading = true;
      this.mclLoader.loadClip(this._Resource,this.mcResource);
   }
   function onLoadStart(target_mc)
   {
      this.dispatchEvent({type:"onLoadStart",target:target_mc,resource:this._Resource});
   }
   function doFadeOut(mc)
   {
      if(mc != null)
      {
         var _this = this;
         mc.onEnterFrame = function()
         {
            var _loc2_ = (- this._alpha) / 2 * _this.FadeScalar;
            this._alpha -= Math.max(2,_loc2_);
            if(this._alpha < 1)
            {
               if(_this.OnFadeOutComplete != undefined)
               {
                  _this.OnFadeOutComplete();
               }
               this._alpha = 0;
               _this.mclLoader.unloadClip(mc);
               delete mc;
               delete this.onEnterFrame;
            }
         };
      }
   }
   function doFadeIn(mc)
   {
      if(mc != null)
      {
         var _this = this;
         var _bFirstFrame = true;
         mc.onEnterFrame = function()
         {
            if(_this.m_bLoadAsynchronously && mc._width == 0 && mc._height == 0)
            {
               _this.RetryAsyncLoad(mc);
               delete this.onEnterFrame;
               return undefined;
            }
            if(_bFirstFrame)
            {
               _this.sizeAndPosition(mc);
               _bFirstFrame = false;
            }
            var _loc2_ = (100 - this._alpha) / 2 * _this.FadeScalar;
            this._alpha += Math.max(2,_loc2_);
            if(100 - this._alpha < 1)
            {
               this._alpha = 100;
               if(_this.OnFadeInComplete != undefined)
               {
                  _this.OnFadeInComplete();
               }
               if(_this.m_bDeferUnloadForFadeIn != false)
               {
                  if(_this.OnFadeOutComplete != undefined)
                  {
                     _this.OnFadeOutComplete();
                  }
                  _this.mclLoader.unloadClip(_this.mcResourceToUnload);
                  delete _this.mcResourceToUnload;
               }
               delete this.onEnterFrame;
            }
         };
      }
   }
   function sizeAndPosition(mc)
   {
      if(mc == undefined)
      {
         mc = this.mcResource;
      }
      var _loc3_;
      var _loc4_;
      if(this.PreserveAspectRatio == true)
      {
         _loc3_ = mc._width / mc._height;
         _loc4_ = 1 / _loc3_;
         if(this.Width * _loc4_ >= this.Height)
         {
            mc._height = this.Height;
            mc._width = this.Height * _loc3_;
         }
         else if(this.Height * _loc3_ > this.Width)
         {
            mc._width = this.Width;
            mc._height = this.Width * _loc4_;
         }
      }
      else
      {
         mc._width = this.Width;
         mc._height = this.Height;
      }
      if(this.RegistrationPoint == com.bioware.masseffect.controls.ResourceLoader.REGISTRATION_TOP_LEFT)
      {
         switch(this.HAlign)
         {
            case com.bioware.masseffect.controls.ResourceLoader.ALIGN_LEFT:
               mc._x = 0;
               break;
            case com.bioware.masseffect.controls.ResourceLoader.ALIGN_CENTER:
               mc._x = (this.Width - mc._width) * 0.5;
               break;
            case com.bioware.masseffect.controls.ResourceLoader.ALIGN_RIGHT:
               mc._x = this.Width - mc._width;
         }
         switch(this.VAlign)
         {
            case com.bioware.masseffect.controls.ResourceLoader.ALIGN_TOP:
               mc._y = 0;
               break;
            case com.bioware.masseffect.controls.ResourceLoader.ALIGN_CENTER:
               mc._y = (this.Height - mc._height) * 0.5;
               break;
            case com.bioware.masseffect.controls.ResourceLoader.ALIGN_BOTTOM:
               mc._y = this.Height - mc._height;
         }
      }
      else if(this.RegistrationPoint == com.bioware.masseffect.controls.ResourceLoader.REGISTRATION_CENTER_CENTER)
      {
         switch(this.HAlign)
         {
            case com.bioware.masseffect.controls.ResourceLoader.ALIGN_LEFT:
               mc._x = 0;
               break;
            case com.bioware.masseffect.controls.ResourceLoader.ALIGN_CENTER:
               mc._x = (- mc._width) * 0.5;
               break;
            case com.bioware.masseffect.controls.ResourceLoader.ALIGN_RIGHT:
               mc._x = - mc._width;
         }
         switch(this.VAlign)
         {
            case com.bioware.masseffect.controls.ResourceLoader.ALIGN_TOP:
               mc._y = 0;
               break;
            case com.bioware.masseffect.controls.ResourceLoader.ALIGN_CENTER:
               mc._y = (- mc._height) * 0.5;
               break;
            case com.bioware.masseffect.controls.ResourceLoader.ALIGN_BOTTOM:
               mc._y = - mc._height;
            default:
               return;
         }
      }
   }
   function CalculateInverseScale(mc)
   {
      mc = mc != undefined ? mc : this;
      this._xScaleInverse = mc._xscale * 0.01;
      this._yScaleInverse = mc._xscale * 0.01;
   }
}
