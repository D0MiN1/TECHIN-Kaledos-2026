using System;
using UnityEngine.InputSystem;

// Give simulated keys to Play Mode even if the Editor changes focus during scene startup.
internal sealed class FocusedTestKeyboard : IDisposable
{
    readonly InputSettings.BackgroundBehavior background=InputSystem.settings.backgroundBehavior;
    readonly InputSettings.EditorInputBehaviorInPlayMode routing=InputSystem.settings.editorInputBehaviorInPlayMode;
    internal Keyboard Device { get; }

    internal FocusedTestKeyboard()
    {
        InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        Device=InputSystem.AddDevice<Keyboard>();
    }

    public void Dispose()
    {
        InputSystem.RemoveDevice(Device);
        InputSystem.settings.editorInputBehaviorInPlayMode=routing;
        InputSystem.settings.backgroundBehavior=background;
    }
}
