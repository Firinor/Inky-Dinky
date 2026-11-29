using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class MainImageManager : MonoBehaviour
{
    public PointyPlace PointyPrefab;
    public Transform PointyPool;
    public PointyPlace[,] Places;
    public Transform LowerLeftCorner;
    public Transform UperRightCorner;
    public Vector2 MainImageSize;
    public float deltaX;
    
    public TextMeshProUGUI LevelName;
    public TextMeshProUGUI LevelLore;
    public GameObject LoreGameObject;
    
    public Sprite[] Levels;
    public Image Background;
    
    public static Sprite MainSprite;
    private const int maxPointyCount = 10000;

    public int PixelCount;

    public void Initialize(SaveData player)
    {
        LoadLevel(player.Level);
        CreateMainImage();
    }

    private void LoadLevel(int level)
    {
        bool isOverLevel = false;
        if (level >= Levels.Length)
        {
            level = UnityEngine.Random.Range(0, Levels.Length);
            isOverLevel = true;
        }
        
        if (isOverLevel)
        {
            MainSprite = GetRandomColorLevel(Levels[level]);
            SetLoreText(level);
            LoreGameObject.SetActive(false);
        }
        else
        {
            MainSprite = Levels[level];
            SetLevelText(level);
            SetLoreText(level);
            LoreGameObject.SetActive(true);
        }
        StartCoroutine(LoadBackground(level));
    }
    
    private void SetLevelText(int level)
    {
        level++;//The level count starts not from 0, but from 1
        LevelName.GetComponent<LocalizeStringEvent>().StringReference.SetReference("Levels", "Level" + level);
        
        /*string localizedText = LocalizationSettings.StringDatabase
            .GetLocalizedString("Levels", "Level"+level);
        LevelName.text = localizedText;
        LevelName.GetComponent<LocalizeStringEvent>().StringReference.SetReference("Levels", "Level"+level);*/
    }
    private void SetLoreText(int level)
    {
        level++;//The level count starts not from 0, but from 1
        LevelLore.GetComponent<LocalizeStringEvent>().StringReference.SetReference("Levels", "Lore" + level);
        /*string localizedText2 = LocalizationSettings.StringDatabase
            .GetLocalizedString("Levels", "Lore"+level);
        LevelLore.text = localizedText2;
        LevelLore.GetComponent<LocalizeStringEvent>().StringReference.SetReference("Levels", "Lore"+level);*/
    }

    private IEnumerator LoadBackground(int level)
    {
        ResourceRequest  loadResult = Resources.LoadAsync<Sprite>("Bioms/" + (level / 10));
        yield return loadResult;
        Background.sprite = loadResult.asset as Sprite;
    }
    
    private Sprite GetRandomColorLevel(Sprite source, float tolerance = 0.01f)
    {
        Texture2D result = new Texture2D((int)source.rect.width, (int)source.rect.height);
        
        Texture2D tex = source.texture;
        Rect rect = source.textureRect;
        
        Color[] pixels = tex.GetPixels(
            (int)rect.x, (int)rect.y,
            (int)rect.width, (int)rect.height
        );
        
        var shuffleColors = pixels
            .Where(c => c.a > .8f)
            .GroupBy(c => c)
            .ToDictionary(g => g.Key, g => g.Key);

        List<Color> colors = shuffleColors.Keys.ToList();
        List<Color> shuffledColors = shuffleColors.Keys.ToList();
        shuffledColors.Shuffle();
        int index = 0;
        foreach (var color in colors)
        {
            shuffleColors[color] = shuffledColors[index];
            index++;
        }
        for (int i = 0; i < pixels.Length; i++)
        {
            if (pixels[i].a < .8f)
                continue;
            pixels[i] = shuffleColors[pixels[i]];
        }
        result.SetPixels(pixels);
        result.Apply();
        
        return Sprite.Create(result, new Rect(0,0,rect.width, rect.height), new Vector2(.5f,1f));
    }
    
    [ContextMenu(nameof(CreateMainImage))]
    private void CreateMainImage()
    {
        if (MainSprite == null || PointyPrefab == null) 
            return;
        
        PointyPool.ClearAll(instant: true);
        PixelCount = 0;
        
        Texture2D tex = MainSprite.texture;
        Rect rect = MainSprite.textureRect;
        
        Color[] pixels = tex.GetPixels(
            (int)rect.x, (int)rect.y,
            (int)rect.width, (int)rect.height
        );
        
        int w = (int)rect.width;
        int h = (int)rect.height;
        
        deltaX = UperRightCorner.position.x - LowerLeftCorner.position.x;
        deltaX = deltaX / MainImageSize.x;
        
        Vector2 pivot = MainSprite.pivot;

        int created = 0;

        Places = new PointyPlace[w,h];
        
        PointyPlace deadEnd = Instantiate(PointyPrefab, PointyPool);
        deadEnd.gameObject.SetActive(false);
        deadEnd.name = "DeadEnd";
        deadEnd.IsDeadEnd = true;
        
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                PixelCount++;
                Color c = pixels[y * w + x];
                
                float px = (x - pivot.x) * deltaX + deltaX/2;
                float py = (y - pivot.y) * deltaX + deltaX/2;

                PointyPlace pointy = Instantiate(PointyPrefab, PointyPool);
                pointy.name = pointy.name + $"X{x}Y{y}";
                pointy.transform.localPosition = new Vector3(px, py, 0f);
                pointy.transform.localScale = Vector3.one * deltaX;
                pointy.Renderer.color = c;
                pointy.Neighbors = new PointyPlace[4];
                /*if (y == 0)
                {
                    pointy.WayCost = 0;
                }*/

                created++;
                if (created >= maxPointyCount) 
                    throw new Exception();
                
                if(x == 0)
                    pointy.Neighbors[(int)ESide.Left] = deadEnd;
                else if (x == w - 1)
                {
                    pointy.Neighbors[(int)ESide.Left] = Places[x-1,y];
                    pointy.Neighbors[(int)ESide.Right] = deadEnd;
                    Places[x-1,y].Neighbors[(int)ESide.Right] = pointy;
                }
                else
                {
                    pointy.Neighbors[(int)ESide.Left] = Places[x-1,y];
                    Places[x-1,y].Neighbors[(int)ESide.Right] = pointy;
                }

                if (y == 0)
                    { }
                else if (y == h - 1)
                {
                    pointy.Neighbors[(int)ESide.Down] = Places[x,y-1];
                    pointy.Neighbors[(int)ESide.Up] = deadEnd;
                    Places[x,y-1].Neighbors[(int)ESide.Up] = pointy;
                }
                else
                {
                    pointy.Neighbors[(int)ESide.Down] = Places[x,y-1];
                    Places[x,y-1].Neighbors[(int)ESide.Up] = pointy;
                }
                
                Places[x,y] = pointy;
            }
        }
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                var place = Places[x, y];
                if(Mathf.Approximately(place.Renderer.color.a, 1))
                    continue;
                
                PixelCount--;
                place.Eat();
                place.InGame = false;
                place.CheckWayCost();
            }
        }
    }
}

public enum ESide
{
    Down = 0,
    Left = 1,
    Right = 2,
    Up = 3,
}