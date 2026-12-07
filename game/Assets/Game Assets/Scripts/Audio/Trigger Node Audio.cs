using UnityEngine;

public class TriggerNodeAudio : MonoBehaviour
{
    public AK.Wwise.Event DoorOpenEvent;
    public AK.Wwise.Event TriggerNodeEvent;

    public void PostDoorOpenEvent(GameObject gameObject)
    {
        DoorOpenEvent.Post(gameObject);
    }

    public void TriggerSpot(GameObject gameObject)
    {
        TriggerNodeEvent.Post(gameObject);
    }
}
