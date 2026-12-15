using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class BrickDialogue : MonoBehaviour
{
    //[SerializeField] UnityEngine.TextAsset _DialogueTextFile;
    List<string> _RandomDialogue = new();
    List<string> _TargetedDialogue = new();

    BlockController2 _BlockController;
    SpriteRenderer _BlockSpriteRenderer;

    [SerializeField] private GameObject _BlockCanvas;
    [SerializeField] private GameObject _BrickContainer;
    //[SerializeField] private GameObject _BrickBox;
    [SerializeField] private TMP_Text _BrickText;

    //[SerializeField] private string[] _RandomLines;
    //[SerializeField] private string[] _TargetedLines;
    [SerializeField] private float _TypeSpeed = 0.05f;

    [HideInInspector] public UnityEvent<GameObject, BlockDialogueType> BlockDialogueEvent = new();

    bool _CanTalk = true;
    private bool _IsRandomTalking = false;
    private bool _IsTargetedTalking = false;
    private bool _IsRestartTalking = false;
    private bool _IsInsideTargetedCollider = false;
    bool _EndTalking = false;
    //private bool _NearNPC;

    [Header("Brick Box Parameters")]
    public bool _BlockActive;

    public float _DisplayDelay = 5.0f;
    public float _BetweenLineDelay;
    public float _Height = 3f;

    private RectTransform _DialogueTransform;
    Transform _PlayerTransform;

    private IEnumerator _RandomDialogueCoroutine;
    private IEnumerator _TargetedBrickCoroutine;
    private IEnumerator _RestartBrickCoroutine;
    int _CurrentDialogueIndex = -1;


    private void Start()
    {
        GameManager.Instance.Player.GetComponentInChildren<PlayerDialogueTrigger>().BlockDialogueEvent.AddListener(TargetedActivate);
        GameManager.Instance.Player.GetComponentInChildren<PlayerDialogueTrigger>().NPCDialogueEvent.AddListener(NPCActivated);
        GameManager.Instance.GameEvent.AddListener(OnGameEvent);

        _BlockController = GameManager.Instance.Player.GetComponent<BlockController2>();
        _BlockSpriteRenderer = GameManager.Instance.Player.transform.Find("Player Sprites").Find("Block Sprite").GetComponent<SpriteRenderer>();

        _PlayerTransform = GameManager.Instance.Player.transform;

        _DialogueTransform = _BrickContainer.transform as RectTransform;
        _BetweenLineDelay = UnityEngine.Random.Range(10.0f, 17.0f);

        LoadDialogue();
    }

    private void Update()
    {
        _BlockActive = _BlockController.IsBlockActive();
        if (_BlockActive)
            _DialogueTransform.position = Camera.main.WorldToScreenPoint(_BlockController.ActiveBlockPosition() + new Vector3(0, _Height, 0));
        else
            _DialogueTransform.position = Camera.main.WorldToScreenPoint(_PlayerTransform.position + new Vector3(0, _Height, 0));

        if (!_EndTalking && GameManager.Instance.Ending)
        {
            _EndTalking = true;
            ForceStopTalking();
        }
    }

    void LoadDialogue()
    {
        UnityEngine.TextAsset textFile = Resources.Load<UnityEngine.TextAsset>("Text Assets/Block Dialogue");
        string[] lines = textFile.text.Split(
            new string[] { "\r\n", "\r", "\n" },
            StringSplitOptions.None
            );
        List<string> currentDialogue = _RandomDialogue;
        int currentIndex = -1;
        string currentType = "";

        int currentLine = 0;
        string line = "";// lines[currentLine];//reader.ReadLine();
        //currentLine++;

        while (currentLine < lines.Length)
        {
            //Debug.Log(line);
            line = lines[currentLine];
            currentLine++;

            if (string.Compare(line, "Random", true) == 0)
            {
                if (string.Compare(line, currentType, true) != 0)
                    currentIndex = -1;
                currentType = "Random";
                currentDialogue = _RandomDialogue;
                currentIndex++;
            }
            else if (string.Compare(line, "Targeted", true) == 0)
            {
                if (string.Compare(line, currentType, true) != 0)
                    currentIndex = -1;
                currentType = "Targeted";
                currentDialogue = _TargetedDialogue;
                currentIndex++;
            }
            else
            {
                currentDialogue.Add(line);
            }

        }
    }


    private IEnumerator RandomDialogue()
    {
        _IsRandomTalking = true;
        while (_IsRandomTalking)
        {
            if (_CanTalk)
            {
                _BetweenLineDelay = UnityEngine.Random.Range(10.0f, 25.0f);
                yield return new WaitForSeconds(_BetweenLineDelay);

                _BrickContainer.SetActive(true);
                _BrickText.text = "";

                int lineIndex = UnityEngine.Random.Range(0, _RandomDialogue.Count);
                BlockDialogueEvent?.Invoke(_BrickContainer, BlockDialogueType.Random);

                foreach (char c in _RandomDialogue[lineIndex])
                {
                    _BrickText.text += c;
                    yield return new WaitForSeconds(_TypeSpeed);
                }

                yield return new WaitForSeconds(Mathf.Abs(_DisplayDelay));

                _BrickContainer.SetActive(false);
                _BetweenLineDelay = UnityEngine.Random.Range(10.0f, 25.0f);
                yield return new WaitForSeconds(Mathf.Abs(_BetweenLineDelay));
            }
            yield return null;
        }
    }

    private IEnumerator TargetedDialogue(int MinIndex, int MaxIndex)
    {
        _IsTargetedTalking = true;

        while (_IsInsideTargetedCollider)
        {
            if (_CanTalk)
            {
                _BrickContainer.SetActive(true);
                _BrickText.text = "";

                int index = UnityEngine.Random.Range(MinIndex, MaxIndex);

                BlockDialogueEvent?.Invoke(_BrickContainer, BlockDialogueType.Targeted);

                _BrickContainer.SetActive(true);
                _BrickText.text = "";

                foreach (char c in _TargetedDialogue[index])
                {
                    _BrickText.text += c;
                    yield return new WaitForSeconds(_TypeSpeed);
                }

                yield return new WaitForSeconds(Mathf.Abs(_DisplayDelay));

                _BrickContainer.SetActive(false);
                _BetweenLineDelay = UnityEngine.Random.Range(5.0f, 10.0f);
                yield return new WaitForSeconds(Mathf.Abs(_BetweenLineDelay));
            }
            yield return null;
        }

        _IsTargetedTalking = false;
        _RandomDialogueCoroutine = RandomDialogue();
        StartCoroutine(_RandomDialogueCoroutine);
    }

    private IEnumerator RestartDialogue(int index)
    {
        _IsRestartTalking = true;

        _BrickContainer.SetActive(true);
        _BrickText.text = "";
        BlockDialogueEvent?.Invoke(_BrickContainer, BlockDialogueType.Targeted);

        foreach (char c in _TargetedDialogue[index])
        {
            _BrickText.text += c;
            yield return new WaitForSeconds(_TypeSpeed);
        }

        yield return new WaitForSeconds(Mathf.Abs(_DisplayDelay));
        _BrickContainer.SetActive(false);

        _IsRestartTalking = false;
        _RandomDialogueCoroutine = RandomDialogue();
        StartCoroutine(_RandomDialogueCoroutine);
    }

    private void ForceStopTalking()
    {
        if (_RandomDialogueCoroutine != null)
            StopCoroutine(_RandomDialogueCoroutine);
        if (_TargetedBrickCoroutine != null)
            StopCoroutine(_TargetedBrickCoroutine);
        if (_RestartBrickCoroutine != null)
            StopCoroutine(_RestartBrickCoroutine);
        _IsRandomTalking = false;
        _IsTargetedTalking = false;
        _IsRestartTalking = false;
        _BrickText.text = "";
        _BrickContainer.SetActive(false);
    }

    void TargetedActivate(GameObject _obj, bool _enter, int _index)
    {
        
        if (_enter)
        {
            _IsInsideTargetedCollider = true;
            if (_CurrentDialogueIndex != _index)
            {
                _CurrentDialogueIndex = _index;
                ForceStopTalking();
            }


            if (!_IsTargetedTalking)
            {
                ForceStopTalking();
                switch (_index)
                {
                    case 0:
                        _TargetedBrickCoroutine = TargetedDialogue(0, 0);
                        break;
                    case 1:
                        _TargetedBrickCoroutine = TargetedDialogue(1, 4);
                        break;
                    case 2:
                        _TargetedBrickCoroutine = TargetedDialogue(7, 7);
                        break;
                    case 3:
                        _TargetedBrickCoroutine = TargetedDialogue(8, 8);
                        break;
                    default:
                        break;
                }
                StartCoroutine(_TargetedBrickCoroutine);
            }
        }
        else
        {
            _IsInsideTargetedCollider = false;
        }
    }

    void NPCActivated(GameObject _obj, bool _enter, int _index)
    {
        if (_enter)
            _CanTalk = false;//ForceStopTalking();
        else
            _CanTalk = true;
    }

    /*
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("NPC"))
        {
            _NearNPC = true;
            StopTalking();
        }
        else if (collision.tag.StartsWith("Block Dialogue"))
        {
            _IsInsideTargetedCollider = true;
            if (!_IsTargetedTalking || _IsRandomTalking) {
                StopTalking();
                if (collision.CompareTag("Block Dialogue 0"))
                {
                    _TargetedBrickCoroutine = TargetedDialogue(0, 0);
                }
                else if (collision.CompareTag("Block Dialogue 1"))
                {
                    _TargetedBrickCoroutine = TargetedDialogue(1, 3);

                }
                else if (collision.CompareTag("Block Dialogue 2"))
                {

                }
                StartCoroutine(_TargetedBrickCoroutine);
            }
        }
    }

    private void OnTriggerExit(Collider collision)
    {
        if (collision.CompareTag("NPC"))
        {
            _NearNPC = false;
        } else if (collision.CompareTag("Block Dialogue"))
        {
            _IsInsideTargetedCollider = false;
        }
    }
    */

    private void OnGameEvent(GameEventTypes _type)
    {
        if (_type == GameEventTypes.Restart)
        {
            ForceStopTalking();
            if (GameManager.Instance.InitialBlockCheck())
            {
                _RestartBrickCoroutine = RestartDialogue(UnityEngine.Random.Range(4, 7));
                StartCoroutine(_RestartBrickCoroutine);
            }
        }
        else if (_type == GameEventTypes.Block)
        {
            _CanTalk = true;
            _RandomDialogueCoroutine = RandomDialogue();
            StartCoroutine(_RandomDialogueCoroutine);
        }
    }
}