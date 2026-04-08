using DG.Tweening;
using UnityEngine;
using UnityEngine.Playables;

public class StoryErea : MonoBehaviour
{
    public int storyID;

    private void Start()
    {
        GameManager.Instance.AddStoryEreaToList(this);
        if (storyID>GameManager.Instance.GetCurrentMainStoryIndex()
            ||GameManager.Instance.GetAssignMainStoryState(storyID)==1)
        {
            gameObject.SetActive(false);
        }
        
    }

    public void UpdateStoryEreaState()
    {
        //print("½øÈë¾çÇéÇøÓò×´Ì¬ÅÐ¶Ï");
        if (storyID==GameManager.Instance.GetCurrentMainStoryIndex()
            &&GameManager.Instance.GetAssignMainStoryState(storyID)!=1)
        {
            //print($"{storyID}ºÅ¾çÇé½âËø");
            gameObject.SetActive(true);
        }
        else
        {
            gameObject.SetActive(false);
        }
        //print("½áÊø¾çÇéÇøÓò×´Ì¬ÅÐ¶Ï");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (GameManager.Instance.currentGameState==GAMESTATE.PAUSE)
        {
            return;
        }
        if (GameManager.Instance.GetCurrentMainStoryIndex()==storyID&&GameManager.Instance.GetCurrentMainStoryState()==0)
        {
            if (GameManager.Instance.GetStoryDirectorCurrentState()==PlayState.Playing)
            {
                return;
            }
            //GameManager.Instance.ChangeGameState(GAMESTATE.PAUSE);
            UIManager.Instance.ShowMask();
            DOVirtual.DelayedCall(0.6f, () => { GameManager.Instance.HandleMainStory(); });
            //if (storyID == 4)
            //{
            //    storyID += 1;
            //    gameObject.SetActive(false);
            //    //gameObject.SetActive(false);
            //}
        }
        else
        {
            return;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        //if (storyID!=5)
        //{
        //    return;
        //}
        //else
        //{
        //    if (GameManager.Instance.GetCurrentMainStoryIndex() == storyID)
        //    {
        //        if (GameManager.Instance.GetStoryDirectorCurrentState() == PlayState.Playing)
        //        {
        //            return;
        //        }
        //        GameManager.Instance.ChangeGameState(GAMESTATE.PAUSE);
        //        UIManager.Instance.ShowMask();
        //        DOVirtual.DelayedCall(1.5f, () => { GameManager.Instance.HandleMainStory(); });
        //        //if (storyID == 4)
        //        //{
        //        //    storyID += 1;
        //        //}
        //    }
        //    else
        //    {
        //        return;
        //    }
        //}
    }


    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowLadyWhiteBoneTalk()
    {
        UIManager.Instance.UpdateConversitionText("Äã²»½²ÎäµÂ", 1);
    }

}
