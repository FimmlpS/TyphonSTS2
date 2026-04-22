using Godot;

namespace Typhon.Scripts.Subscribers;

public interface IExtraAmountSubscriber
{
    Color GetExtraAmountColor();
    string GetExtraAmountText();
}