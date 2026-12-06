using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class DifficultyShuffle
{
    public static List<MajhongTileView> ShuffleEasy(List<MajhongTileView> listTiles)
    {
        List<MajhongTileView> result = new();
        List<Sprite> tilesShuffled = GetShuffeledDatas(listTiles);
        List<MajhongTileView> tilesToCheck = new(listTiles);
        
        //Decomposition
        //int layer = 1; //Debug
        List<MajhongTileView> tilesLayer = new();
        while (result.Count < listTiles.Count)
        {
            tilesLayer = new();
            foreach (var checkTile in tilesToCheck)
            {
                if(!CoreRulesManager.CheckNeighbors(checkTile))
                    tilesLayer.Add(checkTile);
            }
            foreach (var checkTile in tilesLayer)
            {
                checkTile.IsPlayable = false;
                checkTile.gameObject.SetActive(false);
                tilesToCheck.Remove(checkTile);
            }
            tilesLayer.Shuffle();
            
            //Debug.Log("Layer" + layer++ + " Count" + tilesLayer.Count);
            result.AddRange(tilesLayer);
        }
        
        //Initialization
        int currentIndex = 0;
        foreach (var tile in result)
        {
            tile.EnableVisual();
            tile.IsPlayable = true;
            tile.SetData(tilesShuffled[currentIndex]);
            tile.Unselect();
            currentIndex++;
        }
        Debug.LogWarning("tilesLayer count " + tilesLayer.Count);
        //We check that the same last tiles do not lie on top of each other
        foreach (MajhongTileView tile in tilesLayer)
        {
            Debug.LogWarning("tile " + tile.name);
            if (tile.UpNeighbors == null || tile.UpNeighbors.Count == 0)
                continue;
            
            Debug.LogWarning("UpNeighbors " + tile.UpNeighbors.Count);
            foreach (var upNeighbor in tile.UpNeighbors)
            {
                if(upNeighbor == null)
                    continue;
                
                if(upNeighbor.Sprite != tile.Sprite)
                    continue;

                Debug.LogWarning("upNeighbor " + upNeighbor.name);
                
                int randomIndex = Random.Range(0, result.Count - tilesLayer.Count);
                int lastIndex = result.FindIndex(t => t == tile);
                Sprite first = result[lastIndex].Sprite;
                Sprite second = result[randomIndex].Sprite;
                result[randomIndex].SetData(first);
                result[lastIndex].SetData(second);
                break;
            }
        }
        Debug.LogWarning("END");
        return result;
    }
    public static List<MajhongTileView> ShuffleNormal(List<MajhongTileView> listTiles)
    {
        List<MajhongTileView> tilesToSpawn = new();
        
        List<Sprite> tilesShuffled = GetShuffeledDatas(listTiles);
        
        //Decomposition
        int Count = listTiles.Count;
        while (tilesToSpawn.Count < Count)
        {
            List<MajhongTileView> tilesToCheck = new(listTiles);
            MajhongTileView randomTile1 = null;
            while(randomTile1 == null)
            {
                if (tilesToCheck.Count > 0)
                {
                    MajhongTileView randomTile = tilesToCheck.PullRandom();
                    if (CoreRulesManager.CheckNeighbors(randomTile))
                        continue;
                    randomTile1 = randomTile;
                    listTiles.Remove(randomTile1);
                }
                else
                {
                    MajhongTileView randomTile = listTiles.PullRandom();
                    randomTile1 = randomTile;
                }
                tilesToSpawn.Add(randomTile1);
            }
            MajhongTileView randomTile2 = null;
            while(randomTile2 == null)
            {
                if (tilesToCheck.Count > 0)
                {
                    MajhongTileView randomTile = tilesToCheck.PullRandom();
                    if (CoreRulesManager.CheckNeighbors(randomTile))
                        continue;
                    randomTile2 = randomTile;
                    listTiles.Remove(randomTile2);
                }
                else
                {
                    if(listTiles.Count <= 0)
                        break;
                    MajhongTileView randomTile = listTiles.PullRandom();
                    randomTile2 = randomTile;
                }
                tilesToSpawn.Add(randomTile2);
            }

            randomTile1.gameObject.SetActive(false);
            randomTile1.IsPlayable = false;
            if (randomTile2 != null)
            {
                randomTile2.gameObject.SetActive(false);
                randomTile2.IsPlayable = false;
            }
        }
        
        //Initialization
        int currentIndex = 0;
        foreach (var tile in tilesToSpawn)
        {
            tile.EnableVisual();
            tile.IsPlayable = true;
            tile.SetData(tilesShuffled[currentIndex]);
            tile.Unselect();
            currentIndex++;
        }

        return tilesToSpawn;
    }
    public static List<MajhongTileView> ShuffleHard(List<MajhongTileView> listTiles)
    {
        List<Sprite> tilesShuffled = GetShuffeledDatas(listTiles);
        
        tilesShuffled.Shuffle();
        
        //Initialization
        int currentIndex = 0;
        foreach (var tile in listTiles)
        {
            tile.EnableVisual();
            tile.SetData(tilesShuffled[currentIndex]);
            tile.Unselect();
            currentIndex++;
        }

        return listTiles;
    }
    
    private static List<Sprite> GetShuffeledDatas(List<MajhongTileView> listTiles)
    {
        List<Sprite> result = new();
        foreach (var tileView in listTiles)
        {
            result.Add(tileView.Sprite);
        }

        var sorted = result
            .OrderBy(t => t.GetHashCode())
            .ToList();
        
        var pairs = new List<List<Sprite>>();

        Sprite OddSprite = null;
        if (sorted.Count % 2 == 1)
            OddSprite = sorted[^1];
        
        for (int i = 0; i < sorted.Count-1; i += 2)
        {
            pairs.Add(new(){sorted[i], sorted[i+1]});
        }
        pairs.Shuffle();
        result = pairs.SelectMany(p => p).ToList();
        if(OddSprite is not null)
            result.Add(OddSprite);
        return result;
    }
}