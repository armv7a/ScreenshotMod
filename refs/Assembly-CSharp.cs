using UnityEngine;

namespace MAI2System
{
    public static class ConstParameter { }
}

namespace Process
{
    public class ResultProcess
    {
        public enum ResultSequence { Staging = 2, Update = 4 }
    }

    public class ProcessDataContainer
    {
        public Manager.ProcessManager processManager;
    }

    public class WindowParam
    {
        public bool replaceText;
        public string text;
        public bool changeKind;
        public DB.WindowKindID kindID;
    }
}

namespace Manager
{
    public class ProcessManager
    {
        public void EnqueueMessage(int player, DB.WindowMessageID id, Process.WindowParam param) => throw null;
    }

    public static class InputManager
    {
        public enum ButtonSetting { Button05 = 4 }
        public static bool GetButtonDown(int player, ButtonSetting button) => throw null;
    }

    public class GameScoreList
    {
        public ulong UserID;
        public UserData.UserIDType UserType;
        public Game.SessionInfo SessionInfo;
        public int TrackNo { get; }
        public bool IsTrial() => throw null;
    }

    public class UserData
    {
        public enum UserIDType { }
        public static bool IsGuest(UserIDType type) => throw null;
    }
}

namespace Game
{
    public struct SessionInfo
    {
        public int musicId;
        public int difficulty;
    }
}

namespace Net
{
    public static class UserID
    {
        public static bool IsGuest(ulong id) => throw null;
    }
}

namespace DB
{
    public enum WindowKindID { Common = 0, Attention = 1 }
    public enum WindowMessageID { }

    public static class WindowMessageIDEnum
    {
        public static WindowMessageID FindID(string name) => throw null;
        public static bool IsValid(this WindowMessageID id) => throw null;
    }
}

public abstract class MonitorBase : MonoBehaviour
{
    public int MonitorIndex { get; }
    public virtual bool IsActive() => throw null;
}

namespace Monitor
{
    public class ResultMonitor : MonitorBase { }
}

public class ButtonControllerBase : MonoBehaviour
{
    public enum FlatButtonType { Ok = 2 }

    public struct ButtonInformation
    {
        public Sprite Image;
        public readonly UI.CommonButtonObject.LedColors LedColor;
    }

    public static ButtonInformation GetFlatButtonParam(FlatButtonType type) => throw null;
}

public static class CommonPrefab
{
    public static UI.CommonButtonObject GetFlatButtonObject() => throw null;
}

namespace UI
{
    public class CommonButtonObject : MonoBehaviour
    {
        public enum LedColors { }
        public void Initialize(int player, Manager.InputManager.ButtonSetting button, LedColors color) => throw null;
        public virtual void SetSymbol(ButtonControllerBase.ButtonInformation info, bool flip) => throw null;
        public bool IsVisible() => throw null;
        public virtual void SetActiveButton(bool active) => throw null;
        public void SetActiveImmediateButton(bool active) => throw null;
        public virtual void Pressed() => throw null;
    }
}
