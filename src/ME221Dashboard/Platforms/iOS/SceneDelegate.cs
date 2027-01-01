using Foundation;
using Microsoft.Maui;

namespace ME221Dashboard;

// Required by apps built with the iOS / Mac Catalyst 27 SDK: without a
// scene manifest the app crashes at launch on iOS/macOS 27 (MT7199).
// See https://aka.ms/uiscene
[Register("SceneDelegate")]
public class SceneDelegate : MauiUISceneDelegate
{
}
