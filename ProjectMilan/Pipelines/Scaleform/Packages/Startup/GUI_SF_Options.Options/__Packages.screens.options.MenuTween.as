// MILAN CHANGE - 12/18/2026 - Mgamerz
// Faster page transitions
class screens.options.MenuTween extends MovieClip
{
   var clips;
   var dispatchEvent;
   var menuTweenAnimateAlpha;
   var onEnterFrame;
   var tweenManager;
   var queue;
   var START_POS = 300;
   var END_POS = 0;
   var DECAY = 4;
   var ANIMATE_OFFSET = 1;
   // MILAN CHANGE - 12/18/2026 - Mgamerz
   var ROWS_PER_STEP = 1;
   var FADE_OUT_FRAMES = 6;
   var FADE_IN_FRAMES = 6;
   var IN_DISTANCE = 150;
   var SNAP_DISTANCE = 2;
   // END MILAN CHANGE
   var animateIndex = 0;
   var tweenCounter = -1;
   function MenuTween()
   {
      super();
      mx.events.EventDispatcher.initialize(this);
      this.init();
   }
   function init()
   {
      this.clips = [];
      this.queue = [];
   }
   // MILAN CHANGE - 12/18/2026 - Mgamerz
   // Queues on-screen rows only now
   // Original queued all rows which made keybinds take forever
   function buildQueue(p_direction)
   {
      this.queue = [];
      var _loc3_ = 0;
      var _loc2_;
      var _loc4_;
      while(_loc3_ < this.clips.length)
      {
         _loc2_ = this.clips[_loc3_];
         if(p_direction == "in")
         {
            _loc4_ = _loc2_.menuTweenAnimateAlpha != false;
         }
         else
         {
            _loc4_ = _loc2_.menuTweenAnimateAlpha != false || _loc2_._alpha > 0;
         }
         if(_loc4_)
         {
            this.queue.push(_loc2_);
         }
         else
         {
            if(p_direction == "in")
            {
               _loc2_._x = this.END_POS;
            }
            else
            {
               _loc2_._x = this.START_POS;
               _loc2_._alpha = 0;
            }
            _loc2_.inTween = false;
         }
         _loc3_ = _loc3_ + 1;
      }
   }
   function startTween(p_direction)
   {
      if(this.queue.length == 0)
      {
         delete this.tweenManager.onEnterFrame;
         if(p_direction == "in")
         {
            this.dispatchEvent({type:"onMenuInEnd"});
         }
         else
         {
            this.dispatchEvent({type:"onMenuOutEnd"});
         }
         return undefined;
      }
      var _loc3_ = 0;
      while(_loc3_ < this.ROWS_PER_STEP)
      {
         switch(p_direction)
         {
            case "in":
               this.tweenIn(this.queue[this.animateIndex]);
               this.animateIndex = this.animateIndex + 1;
               if(this.animateIndex > this.queue.length - 1)
               {
                  delete this.tweenManager.onEnterFrame;
                  return undefined;
               }
               break;
            case "out":
               this.tweenOut(this.queue[this.animateIndex]);
               this.tweenOut(this.queue[this.queue.length - (this.animateIndex + 1)]);
               this.animateIndex = this.animateIndex + 1;
               if(this.animateIndex > this.queue.length / 2)
               {
                  delete this.tweenManager.onEnterFrame;
                  return undefined;
               }
         }
         _loc3_ = _loc3_ + 1;
      }
      this.tweenCounter = this.tweenCounter + 1;
   }
   function animateIn()
   {
      this.tweenInStart();
      this.tweenCounter = 0;
      this.animateIndex = 0;
      var _loc2_ = 0;
      while(_loc2_ < this.clips.length)
      {
         this.clips[_loc2_].inTween = true;
         _loc2_ = _loc2_ + 1;
      }
      // MILAN CHANGE - 12/18/2026 - Mgamerz
      this.buildQueue("in");
      _loc2_ = 0;
      while(_loc2_ < this.queue.length)
      {
         this.queue[_loc2_]._x = this.END_POS + this.IN_DISTANCE;
         _loc2_ = _loc2_ + 1;
      }
      // END MILAN CHANGE
      var _this = this;
      this.tweenManager = this.createEmptyMovieClip("tweenManager",1);
      this.tweenManager.onEnterFrame = function()
      {
         _this.startTween("in");
      };
   }
   function animateOut()
   {
      this.tweenOutStart();
      this.animateIndex = 0;
      this.tweenCounter = 0;
      var _loc2_ = 0;
      while(_loc2_ < this.clips.length)
      {
         this.clips[_loc2_].inTween = true;
         _loc2_ = _loc2_ + 1;
      }
      // MILAN CHANGE - 12/18/2026 - Mgamerz
      this.buildQueue("out");
      var _this = this;
      this.tweenManager.onEnterFrame = function()
      {
         _this.startTween("out");
      };
   }
   // MILAN CHANGE - 12/18/2026 - Mgamerz
   // Set color transform during tween so they fade out properly
   function SetFade(p_clip, p_fade)
   {
      p_clip._alpha = p_clip.mtAlpha0 * p_fade;
      var _loc2_ = new flash.geom.Transform(p_clip);
      var _loc3_ = _loc2_.colorTransform;
      _loc3_.alphaMultiplier = p_clip.mtCxAlpha0 * p_fade;
      _loc2_.colorTransform = _loc3_;
   }
   // END MILAN CHANGE
   function tweenIn(p_clip)
   {
      var _this = this;
      // MILAN CHANGE - 12/18/2026 - Mgamerz
      // Linear fade in
      p_clip.mtFrame = 0;
      p_clip.onEnterFrame = function()
      {
         this.mtFrame = this.mtFrame + 1;
         var _loc2_ = _this.END_POS - this._x;
         this._x += _loc2_ / _this.DECAY;
         if(this.menuTweenAnimateAlpha)
         {
            this._alpha = Math.min(100,100 * this.mtFrame / _this.FADE_IN_FRAMES);
         }
         if(Math.abs(_loc2_) < _this.SNAP_DISTANCE)
         {
            this._x = _this.END_POS;
            if(this.menuTweenAnimateAlpha)
            {
               this._alpha = 100;
            }
            delete this.onEnterFrame;
            _this.clipTweenInEnd(this);
         }
      };
   }
   function tweenOut(p_clip)
   {
      var _this = this;
      // MILAN CHANGE - 12/18/2026 - Mgamerz
      // Every queued row fades linearly, including scroll-edge rows
      if(p_clip.mtOutStarted != true)
      {
         p_clip.mtOutStarted = true;
         p_clip.mtFrame = 0;
         p_clip.mtAlpha0 = p_clip._alpha;
         p_clip.mtCxAlpha0 = new flash.geom.Transform(p_clip).colorTransform.alphaMultiplier;
      }
      p_clip.onEnterFrame = function()
      {
         this.mtFrame = this.mtFrame + 1;
         this._x += (_this.START_POS - this._x) / _this.DECAY;
         var _loc2_ = 1 - this.mtFrame / _this.FADE_OUT_FRAMES;
         if(_loc2_ <= 0)
         {
            _this.SetFade(this,0);
            delete this.onEnterFrame;
            _this.clipTweenOutEnd(this);
         }
         else
         {
            _this.SetFade(this,_loc2_);
         }
      };
      // END MILAN CHANGE
   }
   function tweenInStart()
   {
      this.dispatchEvent({type:"onMenuInStart"});
   }
   function clipTweenInEnd(mc)
   {
      if(mc == undefined)
      {
         return undefined;
      }
      mc.inTween = false;
      if(this.stillTweening() == false)
      {
         this.dispatchEvent({type:"onMenuInEnd"});
      }
   }
   function tweenOutStart()
   {
      this.dispatchEvent({type:"onMenuOutStart"});
   }
   function clipTweenOutEnd(mc)
   {
      if(mc == undefined)
      {
         return undefined;
      }
      mc.inTween = false;
      if(this.stillTweening() == false)
      {
         this.dispatchEvent({type:"onMenuOutEnd"});
      }
   }
   function stillTweening()
   {
      var _loc2_ = 0;
      while(_loc2_ < this.clips.length)
      {
         if(this.clips[_loc2_].inTween == true)
         {
            return true;
         }
         _loc2_ = _loc2_ + 1;
      }
      return false;
   }
   function onMenuInStartHandler()
   {
   }
   function onMenuInEndHandler()
   {
   }
   function onMenuOutStartHandler()
   {
   }
   function onMenuOutEndHandler()
   {
   }
   function registerClip(p_clip)
   {
      this.clips.push(p_clip);
   }
}
