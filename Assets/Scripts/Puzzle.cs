using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Puzzle : MonoBehaviour
{
    public Texture2D[] images;

    public Texture2D sourceImage;

    public string loadFromPath = "";

    public int columns = 4;
    public int rows = 4;

    public RectTransform board;
    public RectTransform tray;
    public RectTransform pieceLayer;

    public float snapDistance = 40f;

    public bool showBorders = true;

    Canvas canvas;

    List<int> imageIndices = new List<int>();
    int imagePointer = 0;
    int lastImageIndex = -1;

    int placedCount = 0;
    int totalPieces = 0;

    const int MAX_DIMENSION = 10;

    void Start()
    {
        canvas = GetComponentInParent<Canvas>();

        if (pieceLayer == null)
            pieceLayer = (RectTransform)transform;

        pieceLayer.anchorMin = Vector2.zero;
        pieceLayer.anchorMax = Vector2.one;
        pieceLayer.pivot = new Vector2(0.5f, 0.5f);
        pieceLayer.offsetMin = Vector2.zero;
        pieceLayer.offsetMax = Vector2.zero;

        if (images != null && images.Length > 0)
        {
            InitializeImageOrder();
            sourceImage = GetNextImage();
        }
        else if (!string.IsNullOrEmpty(loadFromPath))
        {
            LoadImageFromDisk(loadFromPath);
        }

        if (sourceImage == null) return;

        if (board == null || tray == null) return;

        StartLevel();
    }

    void InitializeImageOrder()
    {
        imageIndices.Clear();
        for (int i = 0; i < images.Length; i++)
            imageIndices.Add(i);

        Shuffle(imageIndices);
        imagePointer = 0;
        lastImageIndex = -1;
    }

    Texture2D GetNextImage()
    {
        if (imageIndices.Count == 0) return sourceImage;

        if (imagePointer >= imageIndices.Count)
        {
            int currentFirst = imageIndices[0];
            Shuffle(imageIndices);
            if (images.Length > 1 && imageIndices[0] == lastImageIndex)
            {
                int tmp = imageIndices[0];
                imageIndices[0] = imageIndices[1];
                imageIndices[1] = tmp;
            }
            imagePointer = 0;
        }

        int idx = imageIndices[imagePointer++];
        lastImageIndex = idx;
        return images[idx];
    }

    void Shuffle(List<int> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int r = Random.Range(i, list.Count);
            int tmp = list[i];
            list[i] = list[r];
            list[r] = tmp;
        }
    }

    void LoadImageFromDisk(string path)
    {
        if (!File.Exists(path)) return;

        byte[] data = File.ReadAllBytes(path);
        var tex = new Texture2D(2, 2);
        tex.LoadImage(data);
        sourceImage = tex;
    }

    void StartLevel()
    {
        ClearPieces();
        placedCount = 0;
        BuildPuzzle();
    }

    void ClearPieces()
    {
        if (pieceLayer == null) return;

        for (int i = pieceLayer.childCount - 1; i >= 0; i--)
        {
            var child = pieceLayer.GetChild(i);
            if (Application.isPlaying)
                Destroy(child.gameObject);
            else
                DestroyImmediate(child.gameObject);
        }
    }

    void BuildPuzzle()
    {
        float boardW = board.rect.width;
        float boardH = board.rect.height;

        float cellW = boardW / columns;
        float cellH = boardH / rows;

        totalPieces = rows * columns;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                var go = new GameObject($"Piece_{j}_{i}", typeof(RectTransform));

                var pieceRect = go.GetComponent<RectTransform>();

                pieceRect.SetParent(pieceLayer, false);
                pieceRect.anchorMin = pieceRect.anchorMax = new Vector2(0.5f, 0.5f);
                pieceRect.pivot = new Vector2(0.5f, 0.5f);
                pieceRect.sizeDelta = new Vector2(cellW, cellH);

                var img = go.AddComponent<RawImage>();
                img.texture = sourceImage;
                img.uvRect = new Rect(
                    (float)j / columns,
                    (float)i / rows,
                    1f / columns,
                    1f / rows
                );

                if (showBorders)
                {
                    var outline = go.AddComponent<Outline>();
                    outline.effectColor = new Color(0f, 0f, 0f, 0.6f);
                    outline.effectDistance = new Vector2(2f, 2f);
                }

                go.AddComponent<CanvasGroup>();

                var drag = go.AddComponent<PuzzlePieceDrag>();
                drag.SnapDistance = snapDistance;
                drag.ParentPuzzle = this;

                Vector3 cellLocal = new Vector3(
                    board.rect.xMin + cellW * (j + 0.5f),
                    board.rect.yMin + cellH * (i + 0.5f),
                    0f
                );

                Vector3 cellWorld = board.TransformPoint(cellLocal);

                drag.TargetPosition = WorldToLayer(cellWorld);

                pieceRect.anchoredPosition = RandomPointInTray();
            }
        }
    }

    Vector2 RandomPointInTray()
    {
        float x = Random.Range(tray.rect.xMin, tray.rect.xMax);
        float y = Random.Range(tray.rect.yMin, tray.rect.yMax);

        Vector3 world = tray.TransformPoint(new Vector3(x, y, 0f));

        return WorldToLayer(world);
    }

    Vector2 WorldToLayer(Vector3 world)
    {
        Camera cam = (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            ? canvas.worldCamera
            : null;

        Vector2 screen = RectTransformUtility.WorldToScreenPoint(cam, world);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            pieceLayer,
            screen,
            cam,
            out Vector2 local
        );

        return local;
    }

    public void OnPiecePlaced()
    {
        placedCount++;
        if (placedCount >= totalPieces)
        {
            OnLevelCompleted();
        }
    }

    void OnLevelCompleted()
    {
        if (columns < MAX_DIMENSION) columns++;
        if (rows < MAX_DIMENSION) rows++;

        if (images != null && images.Length > 0)
        {
            sourceImage = GetNextImage();
        }

        StartLevel();
    }
}