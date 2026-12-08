using UnityEngine;
using UnityEngine.Events;

public class PlayerDialogueTrigger : MonoBehaviour
{
    [SerializeField] string _NPCDialogueTag = "NPC Dialogue";
    [SerializeField] string _BlockDialogueTag = "Block Dialogue";
    [HideInInspector] public UnityEvent<GameObject, bool, int> NPCDialogueEvent = new();
    [HideInInspector] public UnityEvent<GameObject, bool, int> BlockDialogueEvent = new();
    PlayerMovement _PlayerMovement;

    private void Start()
    {
        _PlayerMovement = GetComponent<PlayerMovement>();
    }

    private void OnTriggerEnter(Collider other)
    {
        int tagIndex = (int)char.GetNumericValue(other.tag[^1]);

        if (other.tag.StartsWith(_NPCDialogueTag))
        {
            _PlayerMovement.WalkMode(true);
            NPCDialogueEvent?.Invoke(other.gameObject, true, tagIndex);
        }
        else if (other.tag.StartsWith(_BlockDialogueTag))
        {
            BlockDialogueEvent?.Invoke(other.gameObject, true, tagIndex);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag.StartsWith(_NPCDialogueTag))
        {
            _PlayerMovement.WalkMode(false);
            NPCDialogueEvent?.Invoke(other.gameObject, false, 0);
        }
        else if (other.tag.StartsWith(_BlockDialogueTag))
        {
            BlockDialogueEvent?.Invoke(other.gameObject, false, 0);
        }
    }
}
