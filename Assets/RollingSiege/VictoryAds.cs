using System;
using System.Threading;
using GoogleMobileAds.Api;
using GoogleMobileAds.Ump.Api;
using UnityEngine;

namespace RollingSiege
{
    public sealed partial class RoadBattle
    {
        readonly VictoryAds victoryAds=new VictoryAds();
        internal bool CanWatchVictoryAd=>Run.VictoryBonus>0 && !Run.BonusClaimed && victoryAds.Ready;

        internal void WatchVictoryAd()
        {
            if(!CanWatchVictoryAd) return;
            var winner=Run;
            victoryAds.Show(()=>{
                if(!this || Run!=winner || !winner.ClaimVictoryBonus()) return;
                Save();
                hud.Refresh();
            });
            hud.Refresh();
        }
    }

    // Android release builds must explicitly opt in. All other builds use demo units.
    sealed class VictoryAds
    {
#if UNITY_ANDROID && !UNITY_EDITOR && !DEVELOPMENT_BUILD && ADMOB_LIVE_ADS
        const string Unit="ca-app-pub-8762959223087619/2850588566";
#elif UNITY_IOS
        const string Unit="ca-app-pub-3940256099942544/1712485313";
#else
        const string Unit="ca-app-pub-3940256099942544/5224354917";
#endif
        SynchronizationContext main;
        RewardedAd loaded,showing;
        bool initialized,requested,loading,disposed;
        float expires;
        const string Last="RollingSiege.ads.last", Count="RollingSiege.ads.count";
        static int ViewsToday(DateTimeOffset now)
        {
            if(!long.TryParse(PlayerPrefs.GetString(Last),out var seconds)) return 0;
            var last=DateTimeOffset.FromUnixTimeSeconds(seconds);
            if((now-last).TotalMinutes<3) return 5;
            return now.Date==last.Date?PlayerPrefs.GetInt(Count):0;
        }

        public bool Ready=>loaded!=null && Time.realtimeSinceStartup<expires && loaded.CanShowAd() && ViewsToday(DateTimeOffset.UtcNow)<5;

        public void Initialize()
        {
#if UNITY_ANDROID || UNITY_IOS || UNITY_EDITOR
            if(Application.isBatchMode) return;
            main=SynchronizationContext.Current;
            if(Application.isEditor) { InitializeSdk(); return; }
            ConsentInformation.Update(new ConsentRequestParameters(),error=>main.Post(_=>{
                if(disposed || error!=null) return;
                ConsentForm.LoadAndShowConsentFormIfRequired(formError=>main.Post(__=>{
                    if(!disposed && formError==null && ConsentInformation.CanRequestAds()) InitializeSdk();
                },null));
            },null));
#endif
        }

        void InitializeSdk()
        {
            MobileAds.Initialize(status=>main.Post(_=>{
                if(disposed || status==null) return;
                initialized=true;
                if(requested) Preload();
            },null));
        }

        public void Preload()
        {
            requested=true;
            if(!initialized || disposed || loading || Ready) return;
            loaded?.Destroy();
            loaded=null;
            loading=true;
            RewardedAd.Load(Unit,new AdRequest(),(ad,error)=>main.Post(_=>{
                loading=false;
                if(disposed || error!=null || ad==null)
                {
                    ad?.Destroy();
                    return;
                }
                loaded=ad;
                expires=Time.realtimeSinceStartup+55*60;
            },null));
        }

        public void Show(Action earned)
        {
            if(!Ready) return;
            var ad=showing=loaded;
            loaded=null;
            void Release()
            {
                if(showing!=ad) return;
                showing=null;
                ad.Destroy();
            }
            ad.OnAdFullScreenContentOpened+=()=>main.Post(_=>{
                var now=DateTimeOffset.UtcNow;
                PlayerPrefs.SetInt(Count,ViewsToday(now)+1);
                PlayerPrefs.SetString(Last,now.ToUnixTimeSeconds().ToString());
                PlayerPrefs.Save();
            },null);
            ad.OnAdFullScreenContentClosed+=()=>main.Post(_=>Release(),null);
            ad.OnAdFullScreenContentFailed+=error=>main.Post(_=>Release(),null);
            ad.Show(reward=>main.Post(_=>{ if(!disposed) earned(); },null));
        }

        public void Dispose()
        {
            disposed=true;
            loaded?.Destroy();
            showing?.Destroy();
            loaded=showing=null;
        }
    }
}
