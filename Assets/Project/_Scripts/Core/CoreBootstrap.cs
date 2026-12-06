using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FirAnimations;
using UnityEngine;

public class CoreBootstrap : MonoBehaviour
{
    public FirAnimation closeСurtain;  
    
    [SerializeField] 
    private TilesData[] tiles;
    [SerializeField] 
    private Unlocks unlocks;
    //[SerializeField, Min(9)] 
    //private int NumberOfUniqueTiles;
    [SerializeField] 
    private Settings settings;
    [SerializeField] 
    private TilePool pool;
    [SerializeField] 
    private CoreRulesManager rulesManager;
    [SerializeField] 
    private CameraMover cameraMover;
    [SerializeField] 
    private SpellManager spells;
    [SerializeField] 
    private ADSButtons ADSButtons;
    [SerializeField] 
    private PlayerInputHolder inputHolder;
    [SerializeField] 
    private CameraStartPosition cameraStartPosition;
    
    [SerializeField] 
    private Transform tileStartAnimationPoint;
    
    [SerializeField] 
    private Color HardColor;
    [SerializeField] 
    private SpriteRenderer BackgroundImage;
    
    [SerializeField] 
    private Material[] floorMaterials;
    
    private SaveData player;
    private TilesData tileData;
    private Desk2 desk;

    private bool startSignal;
    
    [ContextMenu("DeckInitialize")]
    private IEnumerator Start()
    {
        closeСurtain.Initialize();
        
        yield return null;
        
        closeСurtain.Play();//OpenScene
        
        LoadPlayerData();
        
        settings.Initialize();
        pool.ClearAll(instant: true);
        StartCoroutine(DeckInitialize(EmptyDesk()));
        rulesManager.Initialize(player, unlocks.LevelsData);
        spells.Initialize(player);
        cameraMover.Initialize();
        cameraStartPosition.Initialize(player);
        bool isHardMode = player.Difficulty > 2;
        ADSButtons.Initialize(isHardMode);
        if (isHardMode)
        {
            BackgroundImage.color = HardColor;
            Camera.main!.backgroundColor = HardColor;
        }

        inputHolder.onClick += FastStart;
    }

    private void FastStart(Vector2 point)
    {
        startSignal = true;
    }
    
    private List<MajhongTileView> EmptyDesk()
    {
        Debug.LogWarning("EmptyDesk1");
        List<Sprite> listTiles = new(desk.TilesPositions.Count);
        List<int> possibleTiles = FillListWhisTiles();
        List<int> copyTiles = new List<int>(possibleTiles);
        while(listTiles.Count < desk.TilesPositions.Count)
        {
            int randomTile = copyTiles.PullRandom();
            if (copyTiles.Count <= 0)
                copyTiles = new List<int>(possibleTiles);
            
            listTiles.Add(tileData.Tiles[randomTile]);
            listTiles.Add(tileData.Tiles[randomTile]);
        }

        Debug.LogWarning("EmptyDesk2");
        
        //Empty Desk
        List<MajhongTileView> tilesView = new();
        Dictionary<MajhongTileView, DeckTile> dictionaryViewTile = new();
        Dictionary<Vector3, MajhongTileView> dictionaryTileView = new();
        int index = 0;
        
        foreach(var deckTile in desk.TilesPositions)
        {
            MajhongTileView tile = pool.Get();
            tile.DisableVisual();
            int floor = (int)(deckTile.position.z / -0.607f);//22*30*16 default tile size * 38% scale
            tile.gameObject.name = "Tile z" + floor + $"x{deckTile.position.x:F5}" + $"y{deckTile.position.y:F5}";
            tile.transform.position = deckTile.position;
            tile.SetData(listTiles[index]);
            index++;
            tile.SetDefaultMaterial(floorMaterials[floor]);
            tilesView.Add(tile);
            dictionaryViewTile.Add(tile, deckTile);
            dictionaryTileView.Add(deckTile.position, tile);
        }
        
        Debug.LogWarning("EmptyDesk3");
        
        foreach(MajhongTileView tileView in tilesView)
        {
            DeckTile deckTile = dictionaryViewTile[tileView];
            tileView.IsOpenOnStart = deckTile.IsOpenOnStart;
            if(tileView.IsOpenOnStart)
                continue;

            tileView.UpNeighbors = new(4);
            foreach (Vector3 tile in deckTile.UpNeighbors)
            {
                //if(dictionaryTileView.ContainsKey(tile))
                    tileView.UpNeighbors.Add(dictionaryTileView[tile]);
            }
            tileView.LeftNeighbors = new(2);
            foreach (Vector3 tile in deckTile.LeftNeighbors)
            {
                //if(dictionaryTileView.ContainsKey(tile))
                    tileView.LeftNeighbors.Add(dictionaryTileView[tile]);
            }
            tileView.RightNeighbors = new(2);
            foreach (Vector3 tile in deckTile.RightNeighbors)
            {
                //if(dictionaryTileView.ContainsKey(tile))
                    tileView.RightNeighbors.Add(dictionaryTileView[tile]);
            }
        }
        Debug.LogWarning("EmptyDesk4");
        
        return tilesView;
    }
    private List<int> FillListWhisTiles()
    {
        bool coinFlip = Random.value < 0.5f;

        List<int> ints;
        if (coinFlip)
        {
            //Debug.Log("42 tiles");
            ints = Extensions.AFewCardsFromTheDeck(36, tileData.Tiles.Length);
            int Seasons = ints[^1];
            int Plants = ints[^2];
            ints.Add(Seasons);
            ints.Add(Seasons);
            ints.Add(Seasons);
            ints.Add(Plants);
            ints.Add(Plants);
            ints.Add(Plants);
        }
        else
        {
            //Debug.Log("all tiles x1");
            ints = Extensions.Full(tileData.Tiles.Length);
        }
        
        /*string result = "";
        foreach (var value in ints)
        {
            result += ", " + value;
        }
        Debug.Log(result);*/
        return ints;
    }

    private void LoadPlayerData()
    {
        player = SaveData.GetPlayer();
        player.FirstLoad();
        tileData = tiles.First(t => string.Equals(t.ID, player.TilesID));
        desk = unlocks.LevelsData.First(d => string.Equals(d.ID, player.DeskID));
    }

    public void Shuffle()
    {
        Debug.LogError("Shuffle");
        if(player.Difficulty < 3)
            StartCoroutine(DeckInitialize(pool.GetAll()));
        else
        {
            spells.DisableSpotLight();
            rulesManager.comboCounter = 0;
            rulesManager.roundScores = 0;
            rulesManager.roundPlayerGold.text = "+0";
            pool.ClearAll(instant: true);
            StartCoroutine(DeckInitialize(EmptyDesk()));
        }
    }
    
    private IEnumerator DeckInitialize(List<MajhongTileView> listTiles)
    {
        Debug.LogError("DeckInitialize");
        startSignal = false;
        Debug.LogError("rulesManager.UnselectTile");
        rulesManager.UnselectTile();
        Debug.LogError("spells.DisableShuffle");
        spells.DisableShuffle();
        Debug.LogError("foreach (var tile in listTiles)");
        foreach (var tile in listTiles)
        {
            tile.isHint = false;
        }
        Debug.LogError("yield return null");
        yield return null;
        Debug.LogError("Before");
        List<MajhongTileView> tilesToSpawn;
        int fallbackIndexer = 0;
        do {
            Debug.LogError("next shuffle");
            tilesToSpawn = (player.Difficulty) switch
            {
                0 => DifficultyShuffle.ShuffleEasy(listTiles),
                2 => DifficultyShuffle.ShuffleHard(listTiles),
                3 => DifficultyShuffle.ShuffleNormal(listTiles),
                4 => DifficultyShuffle.ShuffleHard(listTiles),
                _ => DifficultyShuffle.ShuffleNormal(listTiles),
            };
            fallbackIndexer++;
            Debug.LogError("fallbackIndexer:" + fallbackIndexer);
        } 
        while (!rulesManager.IsHasPairs(out int pairs) && fallbackIndexer < 10);
        Debug.LogError("After");

        //Animations
        tilesToSpawn = tilesToSpawn
            .OrderByDescending(t => (int)(t.transform.position.z*10))
            .ThenByDescending(t => (int)(t.transform.position.y*10))
            .ThenBy(t => t.transform.position.x)
            .ToList();

        AnimationCurve curve = new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 0f),
            new Keyframe(1f, 1f, 2f, 2f)
        );
        AnimationCurve curveRotation = new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 0f),
            new Keyframe(1f, 2f, 2f, 2f)
        );
        int index = 0;
        float tileOffset = 0.003f;
        FirPositionAnimation lastAnimation = null;

        foreach (var tile in tilesToSpawn)
        {
            tile.RaycastDisableEditor();
            Vector3 startPosition = tile.GetComponent<RectTransform>().anchoredPosition3D;
            var animation = tile.gameObject.AddComponent<FirPositionAnimation>();
            lastAnimation = animation;
            animation.OnComplete += () =>
            {
                animation.OnComplete = null;
                Destroy(animation);
            };
            animation.Curve = curve;
            animation.enabled = false;
            Vector3 _startAnimationPosition = tileStartAnimationPoint.position + Vector3.forward * tileOffset * index;
            index++;
            animation.StartPosition = _startAnimationPosition;
            animation.EndPosition = startPosition;
            tile.transform.position = _startAnimationPosition;
            tile.gameObject.SetActive(true);
            //Debug.Log($"{startPosition.x:F5}, {startPosition.y:F5}, {startPosition.z:F5}");
        }

        //release last pair
        if (tilesToSpawn.Count == 2
            && 
            (tilesToSpawn[0].UpNeighbors.Contains(tilesToSpawn[1]) || tilesToSpawn[1].UpNeighbors.Contains(tilesToSpawn[0]))
            )
        {
            tilesToSpawn[0].UpNeighbors = null;
            tilesToSpawn[1].UpNeighbors = null;
            lastAnimation!.EndPosition = lastAnimation!.EndPosition + new Vector3(.836f, 0, 0);
        }
        
        float delta = 0.04f;
        int tilesCounter = 0;
        MajhongTileView lastTile = tilesToSpawn[^1];
        foreach (var tile in tilesToSpawn)
        {
            if(tile == lastTile)
                continue;
            
            tile.GetComponent<FirPositionAnimation>().Play();
            var animationRotation = tile.gameObject.AddComponent<FirRotationAnimation>();
            animationRotation.StartZoom = Vector3.zero;
            animationRotation.EndZoom = new Vector3(0,180,180);
            animationRotation.OnComplete += () =>
            {
                tile.GetComponent<FirZoomAnimation>().Play();
                tile.EnableShadow();
                animationRotation.OnComplete = null;
                Destroy(animationRotation);
                SoundManager.Instance.PlayTileSelect(transform.position, 0.4f);
                tilesCounter++;
            };
            animationRotation.Curve = curveRotation;
            animationRotation.Play();
            if(!startSignal)
                yield return new WaitForSeconds(delta);
            delta *= 0.996f;
        }
        if(!startSignal)
            yield return new WaitForSeconds(1);
        
        //lastTile
        lastTile.GetComponent<FirPositionAnimation>().Play();
        var lastAnimationRotation = lastTile.gameObject.AddComponent<FirRotationAnimation>();
        lastAnimationRotation.StartZoom = Vector3.zero;
        lastAnimationRotation.EndZoom = new Vector3(0,180,180);
        lastAnimationRotation.OnComplete += () =>
        {
            lastTile.GetComponent<FirZoomAnimation>().Play();
            lastTile.EnableShadow();
            lastAnimationRotation.OnComplete = null;
            Destroy(lastAnimationRotation);
            SoundManager.Instance.PlayTileSelect(transform.position);
            tilesCounter++;
        };
        lastAnimationRotation.Curve = curveRotation;
        lastAnimationRotation.Play();
        
        yield return new WaitUntil(() => tilesCounter == tilesToSpawn.Count);
        
        foreach (var tile in tilesToSpawn)
        {
            tile.RaycastEnableEditor();
        }

        rulesManager.CheckWinCondition();
        spells.ButtonsOn();
        spells.EnableShuffle();
    }

    private void OnDestroy()
    {
        inputHolder.onClick -= FastStart;
    }
}
