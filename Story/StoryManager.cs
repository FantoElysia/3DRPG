using System;
using System.Collections.Generic;
using UnityEngine;


public class StoryManager
{
    private Queue<StoryUnit> storyList = new Queue<StoryUnit>();

    /// <summary>
    /// 添加剧情处理节点
    /// </summary>
    /// <param name="su"></param>
    public void AddStoryUnit(StoryUnit su)
    {
        su.InitStoryUnit();
        storyList.Enqueue(su);
    }
     
    /// <summary>
    /// 处理剧情逻辑
    /// </summary>
    public void HandleStories()
    {
        for (int i = 0; i < storyList.Count; i++)
        {
            if (storyList.Peek().storyID == GameManager.Instance.GetCurrentMainStoryIndex())
            {
                //如果当前主线剧情索引等于队首元素剧情索引，直接出队播放剧情
                storyList.Dequeue().HandleStory();
                break;
            }
            else if (storyList.Peek().storyID < GameManager.Instance.GetCurrentMainStoryIndex())
            {
                //如果队首剧情索引小于当前主线剧情索引，表示当前需要播放的剧情对应元素在队首后，
                //则队首无用，直接出列并判断下一元素
                storyList.Dequeue();
                continue;
            }
            else
            {
                //当前剧情索引小于队首元素剧情索引，表示当前需要播放的剧情不在队列中
                Debug.LogWarning("未找到当前主线剧情ID，当前剧情索引小于剧情库中最小索引");
                break;
            }
        }

    }
    /// <summary>
    /// 初始化剧情管理器
    /// </summary>
    public void Init()
    {
        Queue<StoryUnit> tempQueue = new Queue<StoryUnit>(storyList);
        while (tempQueue.Count>0)
        {
            tempQueue.Dequeue().InitStoryUnit();
        }
        while (storyList.Count>0)
        {
            //判断队首的剧情元素ID是否等于当前剧情ID
            if (storyList.Peek().storyID<GameManager.Instance.GetCurrentMainStoryIndex())
            {
                //队首元素小于当前所需要播放的剧情索引，队首出列不进行操作，
                //确保队首元素为当前所需播放或准备播放的剧情
                storyList.Dequeue();
            }
            else
            {
                break;
            }
        }
        
    }

    

}
