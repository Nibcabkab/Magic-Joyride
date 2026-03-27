using System;
using Unity.Services.LevelPlay;
using UnityEngine;


public class AdsManager : MonoBehaviour
{
    private bool _canPlayAds = false;
    private bool _playedAd = false;
    LevelPlayRewardedAd _rewardAd;

    void Start()
    {
        LevelPlay.SetMetaData("is_test_suite", "enable");
        
        // Register OnInitFailed and OnInitSuccess listeners
        LevelPlay.OnInitSuccess += SdkInitializationCompletedEvent;
        LevelPlay.OnInitFailed += SdkInitializationFailedEvent;
        // SDK init
        LevelPlay.Init("2598e9245");

        LevelPlay.LaunchTestSuite();
    }

    private void SdkInitializationFailedEvent(LevelPlayInitError error)
    {
        Debug.Log(error);
        //throw new NotImplementedException();
    }

    private void SdkInitializationCompletedEvent(LevelPlayConfiguration configuration)
    {
        Debug.Log(configuration);
        //throw new NotImplementedException();
        _canPlayAds = true;
    }

    public bool GetAdPlayed()
    {
        return _playedAd;
    }

    public void PlayRewardAd()
    {
        if (_canPlayAds && !_playedAd)
        {
            Debug.Log("Playing Ad");
            _rewardAd = new LevelPlayRewardedAd("t4bg41dve8jmly5b");

            _rewardAd.OnAdLoaded += RewardedOnAdLoadedEvent;
            _rewardAd.OnAdLoadFailed += RewardedOnAdLoadFailedEvent;
            _rewardAd.OnAdDisplayed += RewardedOnAdDisplayedEvent;
            _rewardAd.OnAdDisplayFailed += RewardedOnAdDisplayFailedEvent;
            _rewardAd.OnAdRewarded += RewardedOnAdRewardedEvent;
            _rewardAd.OnAdClosed += RewardedOnAdClosedEvent;

            _rewardAd.LoadAd();
        }
    }

    void RewardedOnAdLoadedEvent(LevelPlayAdInfo adInfo)
    {
        Debug.Log("Ad loaded");
        _rewardAd.ShowAd();
        _playedAd = true;

        GameManager.GetInstance().ResumeGame();
        GameManager.GetInstance().PauseGame();
    }
    void RewardedOnAdLoadFailedEvent(LevelPlayAdError error) {
        Debug.Log("Failed to load ad");
    }
    void RewardedOnAdDisplayedEvent(LevelPlayAdInfo adInfo) {
        Debug.Log("Ad displayed");
    }
    void RewardedOnAdDisplayFailedEvent(LevelPlayAdInfo adInfo, LevelPlayAdError error) 
    {
        Debug.Log("Failed to display ad");
    }
    void RewardedOnAdRewardedEvent(LevelPlayAdInfo adInfo, LevelPlayReward adReward)
    {
        Debug.Log("Ad watched");
    }
    void RewardedOnAdClosedEvent(LevelPlayAdInfo adInfo) 
    {
        Debug.Log("Ad closed");
    }

    public void ResetAds()
    {
        _playedAd = false;
    }
}
