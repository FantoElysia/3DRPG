using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class InputController
{
    private Dictionary<string, float> inputFloatValueDict;
    private Dictionary<string, bool> inputBoolValueDict;
    public bool isAI;
    
    public void InitIC(bool ai)
    {
        inputBoolValueDict = new Dictionary<string, bool>()
        {
            {InputCode.RushState,false },
            {InputCode.RushStateStop,false },
            {InputCode.DodgeState,false },
            {InputCode.ClickTargetState,false },
            {InputCode.AttackState,false },
            {InputCode.AttackStartHeavyState,false },
            {InputCode.AttackHeavyState,false },
            {InputCode.AttackResetHeavyState,false },
            {InputCode.FlingState,false },
            {InputCode.TakeMedicine,false },
            {InputCode.Meditate,false },
            {InputCode.HenShin,false },
            {InputCode.BAG,false },
            {InputCode.OpenMap,false },
        };

        inputFloatValueDict = new Dictionary<string, float>()
        {
            {InputCode.HorizontalMoveValue,0 },
            {InputCode.VerticalMoveValue,0 },
            {InputCode.HorizontalRotateValue,0 },
            {InputCode.VerticalRotateValue,0 },
        };

        for (int i = 0; i < 4; i++)
        {
            inputBoolValueDict.Add(InputCode.SpellState[i], false);
        }
        isAI = ai;

    }


    public void UpdateIC()
    {
        if (GameManager.Instance.currentGameState==GAMESTATE.PAUSE)
        {
            return;
        }
        if (isAI)
        {
            UpdateAIInputValue();
            return;
        }


        /*
         for (int i = 0; i < 4; i++)
        {
            SetInputValue(InputCode.SpellState[i], Input.GetKeyDown(KeyCode.Alpha1 + i) ? true : false);
        }

        SetInputValue(InputCode.RushState, Input.GetKey(KeyCode.LeftShift));
        SetInputValue(InputCode.RushStateStop, Input.GetKeyUp(KeyCode.LeftShift));
        SetInputValue(InputCode.DodgeState, Input.GetKeyDown(KeyCode.Space));
        SetInputValue(InputCode.ClickTargetState, Input.GetMouseButtonDown(2));
        SetInputValue(InputCode.AttackState, Input.GetMouseButtonDown(0));
        SetInputValue(InputCode.AttackStartHeavyState, Input.GetMouseButtonDown(1));
        SetInputValue(InputCode.AttackHeavyState, Input.GetMouseButton(1));
        SetInputValue(InputCode.AttackResetHeavyState, Input.GetMouseButtonUp(1));
        SetInputValue(InputCode.FlingState, Input.GetKeyDown(KeyCode.F));
        SetInputValue(InputCode.TakeMedicine, Input.GetKeyDown(KeyCode.R));
        SetInputValue(InputCode.Meditate, Input.GetKeyDown(KeyCode.E));
        SetInputValue(InputCode.HenShin, Input.GetKeyDown(KeyCode.Q));
        SetInputValue(InputCode.BAG, Input.GetKeyDown(KeyCode.Escape));
        SetInputValue(InputCode.OpenMap, Input.GetKeyDown(KeyCode.M));


        SetInputValue(InputCode.HorizontalMoveValue, Input.GetAxisRaw("Horizontal"));
        SetInputValue(InputCode.VerticalMoveValue, Input.GetAxisRaw("Vertical"));
        SetInputValue(InputCode.HorizontalRotateValue, Input.GetAxis("Mouse X"));
        SetInputValue(InputCode.VerticalRotateValue, Input.GetAxis("Mouse Y"));
         */
        

    }

    public void SetInputValue(string inputCode,bool inputValue)
    {
        if (inputBoolValueDict.ContainsKey(inputCode))
        {
            inputBoolValueDict[inputCode] = inputValue;
        }
        else
        {
            Debug.LogWarning("ÊäÈëÂë´íÎó£¬´íÎóÂëÎª£º" + inputCode);
        }
    }

    public void SetInputValue(string inputCode, float inputValue)
    {
        if (inputFloatValueDict.ContainsKey(inputCode))
        {
            inputFloatValueDict[inputCode] = inputValue;
        }
        else
        {
            Debug.LogWarning("ÊäÈëÂë´íÎó£¬´íÎóÂëÎª£º" + inputCode);
        }
    }

    public bool GetBIV(string inputCode)
    {
        if (inputBoolValueDict.ContainsKey(inputCode))
        {
            return inputBoolValueDict[inputCode];
        }
        else
        {
            Debug.LogWarning("ÊäÈëÂë´íÎó£¬´íÎóÂëÎª£º" + inputCode);
            return false;
        }
    }

    public float GetFIV(string inputCode)
    {
        if (inputFloatValueDict.ContainsKey(inputCode))
        {
            return inputFloatValueDict[inputCode];
        }
        else
        {
            Debug.LogWarning("ÊäÈëÂë´íÎó£¬´íÎóÂëÎª£º" + inputCode);
            return 0;
        }
    }

    private void UpdateAIInputValue()
    {
        SetInputValue(InputCode.AttackState, false);
        for (int i = 0; i < 4; i++)
        {
            SetInputValue(InputCode.SpellState[i], false);
        }
    }


}

/// <summary>
/// ÊäÈëÂë
/// </summary>
public static class InputCode
{
    //Move
    public const string HorizontalMoveValue = "HMV";
    public const string VerticalMoveValue = "VMV";
    public const string RushState = "RS";//³å´Ì×´Ì¬
    public const string RushStateStop = "RSS";//ÖØÖÃ³å´Ì

    //Rotate
    public const string HorizontalRotateValue = "HRV";//Ë®Æ½ÖáÏòÐý×ª
    public const string VerticalRotateValue = "VRV";//´¹Ö±ÖáÏñÐý×ª

    public const string DodgeState = "DS";//ÉÁ±Ü×´Ì¬

    public const string ClickTargetState = "CTS";//Ëø¶¨Ä¿±ê×´Ì¬

    public const string AttackState = "AS";//¹¥»÷×´Ì¬
    public const string AttackStartHeavyState = "ASHS";//¿ªÊ¼ÐîÁ¦×´Ì¬
    public const string AttackHeavyState = "AHS";//ÐîÁ¦ÖÐ×´Ì¬
    public const string AttackResetHeavyState = "ARHS";//ÐîÁ¦½áÊø×´Ì¬

    public const string FlingState = "FS";//Ë¦Ðä¸ñµ²×´Ì¬
    public const string TakeMedicine = "TM";//ºÈÒ©

    public static string[] SpellState = new string[] {"SS1","SS2","SS3","SS4" };//Ê¹ÓÃ¼¼ÄÜ
    public const string Meditate = "Meditate";//´ò×ø

    public const string HenShin = "HENSHIN";//±äÉí£¡£¡£¡
    public const string BAG = "BAG";

    public const string OpenMap = "OpenMap";


}
