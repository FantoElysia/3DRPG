using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class StoryUnit
{
    public int storyID;//剧情ID（0,....）
    private TimelineAsset ta;

    private StoryUnit nextStory;

    public StoryUnit(int id,TimelineAsset ta)
    {
        storyID = id;
        this.ta = ta;
    }

    public void InitStoryUnit()
    {
        
    }
    
    public void HandleStory()
    {
        if (GameManager.Instance.GetCurrentMainStoryIndex()==storyID)
        {
            //Debug.Log("当前播放的剧情ID：" + storyID.ToString());
            GameManager.Instance.PlayMainStory(ta);
        }
    }



    public void SetNextStory(StoryUnit su)
    {
        nextStory = su;
    }

    
}
