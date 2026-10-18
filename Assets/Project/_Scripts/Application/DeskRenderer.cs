using System;
using System.Collections.Generic;
using UnityEngine;

public static class DeskRenderer
{
    private static Dictionary<Desk2, Sprite> resultsCash = new();

    private static readonly List<KeyValuePair<float, Color>> palette = new List<KeyValuePair<float, Color>>
    {
        new KeyValuePair<float, Color>( 0f,     Color.white), 
        new KeyValuePair<float, Color>(-0.608f, new Color32(0xFF, 0xCE, 0xD8, 0xFF)),
        new KeyValuePair<float, Color>(-1.216f, new Color32(0xC8, 0xF0, 0xF0, 0xFF)),
        new KeyValuePair<float, Color>(-1.824f, new Color32(0xF9, 0xE8, 0xB8, 0xFF)),
        new KeyValuePair<float, Color>(-2.432f, new Color32(0xBE, 0xF3, 0xB7, 0xFF)),
        new KeyValuePair<float, Color>(-3.040f, new Color32(0xE1, 0xE1, 0xE1, 0xFF)),
        new KeyValuePair<float, Color>(-3.648f, Color.white),
    };
    
    public static Sprite GetLevelRender(Desk2 desk, Texture2D tile, float multiplicator = 1)
    {
        //Debug.Log(desk.ID);
        
        if (resultsCash.TryGetValue(desk, out var spriteResult))
            return spriteResult;
        
        float minX = float.MaxValue, maxX = float.MinValue;
        float minY = float.MaxValue, maxY = float.MinValue;
        foreach (DeckTile t in desk.TilesPositions)
        {
            minX = Mathf.Min(minX, t.position.x * multiplicator); 
            maxX = Mathf.Max(maxX, t.position.x * multiplicator);
            minY = Mathf.Min(minY, t.position.y * multiplicator); 
            maxY = Mathf.Max(maxY, t.position.y * multiplicator);
        }
        
        float stepX = 0.836f * multiplicator;
        float stepY = 1.14f * multiplicator;
        
        int pixelsPerUnit = 100;
        
        int textureWidth  = Mathf.CeilToInt((maxX - minX + stepX) * pixelsPerUnit);
        int textureHeight = Mathf.CeilToInt((maxY - minY + stepY) * pixelsPerUnit);
        
        var tex = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Bilinear
        };
        var pixels = new Color32[textureWidth * textureHeight];
        //for (int i = 0; i < pixels.Length; i++) 
        //    pixels[i] = Color.clear;

        var tilePixels = tile.GetPixels32();
        int tileWidth = tile.width, tileHeight = tile.height;

        int deltaWidth = Mathf.RoundToInt(stepX * pixelsPerUnit);
        int deltaHeight = Mathf.RoundToInt(stepY * pixelsPerUnit);
        
        foreach (DeckTile t in desk.TilesPositions)
        {
            if(!IsVisible(t))
                continue;
            
            Color layerColor = NearestColor(t.position.z);
            
            int cellCenterX = Mathf.RoundToInt((t.position.x * multiplicator - minX + stepX/2) * pixelsPerUnit);
            int cellCenterY = Mathf.RoundToInt((t.position.y * multiplicator - minY + stepY/2) * pixelsPerUnit);
            
            int pixelX = cellCenterX - tileWidth  / 2;
            int pixelY = cellCenterY - tileHeight / 2;
            
            int destX0 = cellCenterX - deltaWidth  / 2;
            int destY0 = cellCenterY - deltaHeight / 2;

            /*for (int dy = 0; dy < deltaHeight; dy++)
            {
                int destY = destY0 + dy;
                if (destY < 0 || destY >= textureHeight) 
                    continue;
                
                int sy = dy * tileHeight / deltaHeight;

                for (int dx = 0; dx < deltaWidth; dx++)
                {
                    int destX = destX0 + dx;
                    if (destX < 0 || destX >= textureWidth) 
                        continue;

                    int sx = dx * tileWidth / deltaWidth;

                    var sourceColor = tilePixels[sy * tileWidth + sx];
                    if (sourceColor.a < 25) 
                        continue;
                    
                    byte red = (byte)(sourceColor.r * layerColor.r);
                    byte green = (byte)(sourceColor.g * layerColor.g);
                    byte blue = (byte)(sourceColor.b * layerColor.b);
                    byte alpha = (byte)(sourceColor.a * layerColor.a);

                    int destinationX = destX0 + destX;
                    int destinationY = destY0 + destY;
                    if (destinationX < 0 || destinationY < 0 ||
                        destinationX >= textureWidth || destinationY >= textureHeight) continue;

                    int index = destinationY * textureWidth + destinationX;
                    var destinationColor = pixels[index];
                    float alphaFactor = alpha / 255f;
                    pixels[index] = new Color32(
                        (byte)(red * alphaFactor + destinationColor.r * (1 - alphaFactor)),
                        (byte)(green * alphaFactor + destinationColor.g * (1 - alphaFactor)),
                        (byte)(blue * alphaFactor + destinationColor.b * (1 - alphaFactor)),
                        (byte)Mathf.Min(255, alpha + destinationColor.a * (1 - alphaFactor))
                    );
                }
            }*/

            for (int y = 0; y < tileHeight; y++)
            {
                //int sy = Mathf.Clamp(y * textureHeight / deltaHeight, 0, textureHeight - 1);
                for (int x = 0; x < tileWidth; x++)
                {
                    //int sx = Mathf.Clamp(x * tileWidth / deltaWidth, 0, tileWidth - 1);
                    
                    var sourceColor = tilePixels[y * tileWidth + x];
                    if (sourceColor.a < 0.1f) 
                        continue;
                    
                    byte red = (byte)(sourceColor.r * layerColor.r);
                    byte green = (byte)(sourceColor.g * layerColor.g);
                    byte blue = (byte)(sourceColor.b * layerColor.b);
                    byte alpha = (byte)(sourceColor.a * layerColor.a);

                    int destinationX = pixelX + x;
                    int destinationY = pixelY + y;
                    if (destinationX < 0 || destinationY < 0 ||
                        destinationX >= textureWidth || destinationY >= textureHeight) continue;

                    int index = destinationY * textureWidth + destinationX;
                    var destinationColor = pixels[index];
                    float alphaFactor = alpha / 255f;
                    pixels[index] = new Color32(
                        (byte)(red * alphaFactor + destinationColor.r * (1 - alphaFactor)),
                        (byte)(green * alphaFactor + destinationColor.g * (1 - alphaFactor)),
                        (byte)(blue * alphaFactor + destinationColor.b * (1 - alphaFactor)),
                        (byte)Mathf.Min(255, alpha + destinationColor.a * (1 - alphaFactor))
                    );
                }
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply(false, false);

        resultsCash.Add(desk,
            Sprite.Create(
            tex,
            new Rect(0, 0, textureWidth, textureHeight),
            new Vector2(0.5f, 0.5f),
            pixelsPerUnit
        ));
        return resultsCash[desk];
    }

    private static bool IsVisible(DeckTile tile)
    {
        if(tile.UpNeighbors.Count >= 4)
            return false;

        if(tile.UpNeighbors.Count == 0)
            return true;
        
        bool[] covered = new bool[4];
        
        foreach (var neighbor in tile.UpNeighbors)
        {
            float deltaX = neighbor.x - tile.position.x;
            float deltaY = neighbor.y - tile.position.y;

            //center
            if (Mathf.Abs(deltaX) < .1f && Mathf.Abs(deltaY) < .1f)
            {
                return false;
            }
            
            //up
            if (Mathf.Abs(deltaX) < .1f && deltaY > .1f)
            {
                covered[0] = covered[1] = true; 
                continue;
            }
            
            //up-right
            if (deltaX > .1f && deltaY > .1f)
            {
                covered[1] = true; 
                continue;
            }
            
            //right
            if (deltaX > .1f && Mathf.Abs(deltaY) < .1f)
            {
                covered[1] = covered[3] = true;
                continue;
            }
            
            //bot-right
            if (deltaX > .1f && deltaY < -.1f)
            {
                covered[3] = true; 
                continue;
            }
            
            //bot
            if (Mathf.Abs(deltaX) < .1f && deltaY < -.1f)
            {
                covered[2] = covered[3] = true;
                continue;
            }
            
            //bot-left
            if (deltaX < -.1f && deltaY < -.1f)
            {
                covered[2] = true;
                continue;
            }
            
            //left
            if (deltaX < -.1f && Mathf.Abs(deltaY) < .1f)
            {
                covered[0] = covered[2] = true;
                continue;
            }
            
            //up-left
            if (deltaX < -.1f && deltaY > .1f)
            {
                covered[0] = true;
                continue;
            }

            Debug.LogError(tile.UpNeighbors.Count + ") tile.position: " + tile.position + " neighbor: " + neighbor);
            //throw new Exception();
        }

        foreach (var c in covered)
        {
            if (!c)
                return true;
        }
        
        return false;
    }

    private static Color NearestColor(float z)
    {
        //return Color.white;
        float best = float.MaxValue;
        Color result = Color.white;
        foreach (var kv in palette)
        {
            float d = Mathf.Abs(kv.Key - z);
            if (d < best) { best = d; result = kv.Value; }
        }
        return result;
    }
}