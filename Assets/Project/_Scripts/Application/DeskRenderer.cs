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
    
    public static Sprite GetLevelRender(Desk2 desk, Texture2D tile)
    {
        if (resultsCash.TryGetValue(desk, out var sprite))
            return sprite;
        
        float minX = float.MaxValue, maxX = float.MinValue;
        float minY = float.MaxValue, maxY = float.MinValue;
        foreach (DeckTile t in desk.TilesPositions)
        {
            minX = Mathf.Min(minX, t.position.x); 
            maxX = Mathf.Max(maxX, t.position.x);
            minY = Mathf.Min(minY, t.position.y); 
            maxY = Mathf.Max(maxY, t.position.y);
        }
        
        const float stepX = 0.836f;
        const float stepY = 1.14f;

        int pixelsPerUnit = 100;
        int texW = Mathf.CeilToInt((maxX - minX + stepX) * pixelsPerUnit);
        int texH = Mathf.CeilToInt((maxY - minY + stepY) * pixelsPerUnit);
        
        var tex = new Texture2D(texW, texH, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };

        var pixels = new Color32[texW * texH];
        var clear = new Color32(0, 0, 0, 0);
        for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;

        var src = tile.GetPixels32();
        int tw = tile.width, th = tile.height;

        int dw = Mathf.RoundToInt(stepX * pixelsPerUnit);
        int dh = Mathf.RoundToInt(stepY * pixelsPerUnit);

        foreach (DeckTile t in desk.TilesPositions)
        {
            Color tint = NearestColor(t.position.z);
            
            int px = Mathf.RoundToInt((t.position.x - minX) * pixelsPerUnit);
            int py = Mathf.RoundToInt((t.position.y - minY) * pixelsPerUnit);

            for (int y = 0; y < dh; y++)
            {
                int sy = Mathf.Clamp(y * th / dh, 0, th - 1);
                for (int x = 0; x < dw; x++)
                {
                    int sx = Mathf.Clamp(x * tw / dw, 0, tw - 1);
                    var c = src[sy * tw + sx];
                    if (c.a == 0) 
                        continue;

                    byte r = (byte)(c.r * tint.r);
                    byte g = (byte)(c.g * tint.g);
                    byte b = (byte)(c.b * tint.b);
                    
                    int dx = px + x, dy = py + y;
                    if (dx < 0 || dy < 0 || dx >= texW || dy >= texH) 
                        continue;

                    int idx = dy * texW + dx;
                    var dst = pixels[idx];
                    float a = c.a / 255f;
                    pixels[idx] = new Color32(
                        (byte)(r * a + dst.r * (1 - a)),
                        (byte)(g * a + dst.g * (1 - a)),
                        (byte)(b * a + dst.b * (1 - a)),
                        (byte)Mathf.Min(255, c.a + dst.a * (1 - a))
                    );
                }
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply(false, false);

        resultsCash.Add(desk,
            Sprite.Create(
            tex,
            new Rect(0, 0, texW, texH),
            new Vector2(0.5f, 0.5f),
            pixelsPerUnit
        ));
        return resultsCash[desk];
    }
    
    private static Color NearestColor(float z)
    {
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