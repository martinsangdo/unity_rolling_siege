using UnityEngine;
using UnityEngine.Events;

public sealed class AdManager : MonoBehaviour
{
    public UnityEvent extraKnight = new UnityEvent();
    public UnityEvent doubleGold = new UnityEvent();
    public UnityEvent interstitial = new UnityEvent();
    public enum Placement { None, Extra, Double, Result }
    public Placement Pending { get; private set; }
    public event System.Action<Placement, bool> Closed;

    public void Show(Placement slot)
    {
        if (Pending != Placement.None || slot == Placement.None) return;
        Pending = slot;
        var request = slot == Placement.Extra ? extraKnight :
            slot == Placement.Double ? doubleGold : interstitial;
        #if UNITY_EDITOR
        if (slot != Placement.Result && request.GetPersistentEventCount() == 0)
        {
            Debug.Log($"Simulating rewarded ad in Editor: {slot}");
            Earned();
            return;
        }
#endif
        if (request.GetPersistentEventCount() == 0) Cancel();
        else request.Invoke();
    }

    // Inspector adapter reports the final outcome on the main thread after close.
    public void Earned() => Complete(true);
    public void Cancel() => Complete(false);
    void Complete(bool earned)
    {
        var slot = Pending;
        if (slot == Placement.None) return;
        Pending = Placement.None;
        Closed?.Invoke(slot, earned);
    }
}
