using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerBlockUI : MonoBehaviour {
    [Serializable]
    private class BlockTile
    {
        public GameObject full;
        public GameObject empty;

        public void SetActive(bool active, bool filled)
        {
            empty.SetActive(active);
            full.SetActive(filled);
        }

        public void Fill(bool fill)
        {
            full.SetActive(fill);
        }
    }

    [Header("Prefabs")]
    public GameObject _FullBlockTilePrefab;
    public GameObject _EmptyBlockTilePrefab;
    public GameObject _BlockUIPrefab;

    [Header("Settings")]
    public int _MaxBlockTiles = 20;
    public int _PixelSpacing = 5;
    public int _TileSize = 32;
    public int _ActiveTileCount = 1;
    public float _RecoverFadeTime = 2f;
    IEnumerator _FadeCoroutine;
    BlockTile[] _BlockTileList;

    public float Scalar = 1f;
    CanvasScaler _CanvasScalar;

    GameObject _UIObject;

    [HideInInspector] public GameObject blockTilePanel;
    [HideInInspector] public GameObject playerPanel;
    [HideInInspector] public GameObject crossPanel;
    [HideInInspector] public GameObject arrowPanel;
    [HideInInspector] public GameObject placePanel;
    [HideInInspector] public GameObject basicPanel;
    [HideInInspector] public GameObject shiftPanel;
    [HideInInspector] public GameObject circlePanel;
    [HideInInspector] public GameObject recoverPanel;
    [HideInInspector] public RectTransform blockUIUp;
    [HideInInspector] public RectTransform blockUIDown;
    [HideInInspector] public RectTransform blockUILeft;
    [HideInInspector] public RectTransform blockUIRight;

    void Start()
    {
        _UIObject = Instantiate(_BlockUIPrefab, GameManager.Instance.UI.transform);
        Transform uiTransform = _UIObject.transform;
        arrowPanel = uiTransform.Find("Arrow Panel").gameObject;
        crossPanel = uiTransform.Find("Cross").gameObject;
        placePanel = uiTransform.Find("Place").gameObject;
        basicPanel = uiTransform.Find("Basic Panel").gameObject;
        shiftPanel = uiTransform.Find("Basic Panel/Shift").gameObject;
        circlePanel = uiTransform.Find("Basic Panel/Circle").gameObject;
        playerPanel = uiTransform.Find("Player Panel").gameObject;
        recoverPanel = uiTransform.Find("Player Panel/Recover").gameObject;
        recoverPanel.GetComponent<Image>().CrossFadeAlpha(0f, 0f, true);
        blockTilePanel = uiTransform.Find("Player Panel/Block Tile Panel").gameObject;

        blockUIUp = uiTransform.Find("Arrow Panel/Up").gameObject.transform as RectTransform;
        blockUIDown = uiTransform.Find("Arrow Panel/Down").gameObject.transform as RectTransform;
        blockUILeft = uiTransform.Find("Arrow Panel/Left").gameObject.transform as RectTransform;
        blockUIRight = uiTransform.Find("Arrow Panel/Right").gameObject.transform as RectTransform;

        _BlockTileList = new BlockTile[_MaxBlockTiles];
        for (int i = 0; i < _BlockTileList.Length; i++)
        {
            BlockTile tile = new();
            _BlockTileList[i] = tile;
            tile.empty = Instantiate(_EmptyBlockTilePrefab, blockTilePanel.transform);
            tile.full = Instantiate(_FullBlockTilePrefab, blockTilePanel.transform);
            RectTransform fullTransform = tile.full.transform as RectTransform;
            RectTransform emptyTransform = tile.empty.transform as RectTransform;
            fullTransform.localPosition = new Vector3((i * _TileSize) + (_PixelSpacing * i), 0f, 0f);
            emptyTransform.localPosition = new Vector3((i * _TileSize) + (_PixelSpacing * i), 0f, 0f);
            if (i < _ActiveTileCount)
                _BlockTileList[i].SetActive(true, false);
        }

        Vector3 localPos = blockTilePanel.transform.localPosition;
        blockTilePanel.transform.localPosition = new Vector3(-((_ActiveTileCount - 1f) * _TileSize * 0.5f) - (_PixelSpacing * 0.5f * (_ActiveTileCount - 1f)), localPos.y, localPos.z);

        _CanvasScalar = _UIObject.GetComponent<CanvasScaler>();
    }

    // Update is called once per frame
    void Update()
    {
        Scalar = _CanvasScalar.scaleFactor;
    }

    public void SetTile(int index, bool full)
    {
        if (index < _MaxBlockTiles)
            _BlockTileList[index].Fill(full);
    }

    public void EmptyTiles()
    {
        foreach (BlockTile tile in _BlockTileList)
        {
            tile.Fill(false);
        }
    }

    public void SetLimit(int count)
    {
        _ActiveTileCount = count;

        if (_BlockTileList != null)
        {
            for (int i = 0; i < _BlockTileList.Length; i++)
            {
                if (i < _ActiveTileCount)
                    _BlockTileList[i].SetActive(true, _BlockTileList[i].full.activeSelf);
                else
                    _BlockTileList[i].SetActive(false, false);
            }
            Vector3 localPos = blockTilePanel.transform.localPosition;
            blockTilePanel.transform.localPosition = new Vector3(-((_ActiveTileCount - 1f) * _TileSize * 0.5f) - (_PixelSpacing * 0.5f * (_ActiveTileCount - 1f)), localPos.y, localPos.z);
        }
    }

    public void SetPanelsActive(bool active)
    {
        crossPanel.SetActive(active);
        arrowPanel.SetActive(active);
        shiftPanel.SetActive(active);
        blockTilePanel.SetActive(active);
        circlePanel.SetActive(active);
    }

    public void StartFade()
    {
        if (_FadeCoroutine != null)
            StopCoroutine(_FadeCoroutine);
        _FadeCoroutine = FadeRecover();
        StartCoroutine(_FadeCoroutine);
    }

    private IEnumerator FadeRecover()
    {
        Image recoverImage = recoverPanel.GetComponent<Image>();
        recoverImage.color = Color.white;
        recoverImage.CrossFadeAlpha(1f, 0.1f, true);
        yield return new WaitForSeconds(2f);
        recoverImage.CrossFadeAlpha(0f, _RecoverFadeTime, true);
        yield return null;
        /*
        for (float fadeFraction = 0; fadeFraction < 1; fadeFraction += Time.deltaTime / _RecoverFadeTime)
        {
            Color newColor = recoverImage.color;
            newColor.a = Mathf.Lerp(1f, 0f, fadeFraction);
            recoverImage.color = newColor;
            yield return null;
        }*/
    }

    public void SetColour(Color color)
    {
        foreach (BlockTile tile in _BlockTileList)
        {
            tile.empty.GetComponent<Image>().color = color;
            tile.full.GetComponent<Image>().color = color;
        }
    }
}
