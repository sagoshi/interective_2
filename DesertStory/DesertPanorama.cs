using UnityEngine;

// A small pixel-art landscape, drawn at its native resolution.
public static class DesertPanorama
{
    public static Texture2D Paint(int site)
    {
        const int width = 640, height = 360;
        var image = new Texture2D(width, height, TextureFormat.RGB24, false);
        var pixels = new Color32[width * height];
        var random = new System.Random(17 + site);
        bool twilight = site == 2 || site == 5;
        Color sky = twilight ? new Color32(45, 53, 91, 255) : new Color32(83, 145, 153, 255);
        Color horizon = twilight ? new Color32(244, 157, 137, 255) : new Color32(255, 220, 155, 255);
        for (int x = 0; x < width; x++)
        {
            float v = x + site * 137;
            float ridge = 157 + 10 * Mathf.Sin(v / 58) + 10 * Mathf.PerlinNoise(v / 30, 1);
            float far = 179 + 14 * Mathf.Sin(v / 83);
            float near = 221 + 25 * Mathf.Sin(v / 103) + 7 * Mathf.Cos(v / 48);
            for (int y = 0; y < height; y++)
            {
                Color c = Color.Lerp(sky, horizon, Mathf.Min(1f, y / 175f));
                int sunY = twilight ? 141 : 86;
                if ((x - 460)*(x - 460) + (y - sunY)*(y - sunY) < 32*32)
                    c = new Color32(255, 235, 183, 255);
                if (y > ridge) c = Color.Lerp(horizon, new Color32(152, 111, 105, 255), .52f);
                if (y > far) c = new Color32(233, 169, 109, 255);
                if (y > near) c = Color.Lerp(new Color32(202, 124, 88, 255), new Color32(104, 67, 69, 255), (y-near)/135f);
                if (twilight && y > ridge) c = Color.Lerp(c, sky, .32f);
                c *= 1f + (float)(random.NextDouble() - .5) * .032f;
                pixels[(height-1-y)*width+x] = c;
            }
        }
        Color32 iron = new Color32(74, 67, 69, 255), light = new Color32(177, 132, 104, 255);
        void Bar(int x, int y, int w, int h, Color32 color)
        {
            for(int j=y;j<y+h;j++)
                for(int i=x;i<x+w;i++) pixels[(height-1-j)*width+i]=color;
        }
        // Each location has a recognizable landmark at the horizon.
        if (site == 0)
        {
            Bar(90,141,98,31,light); Bar(86,138,107,5,iron); Bar(105,151,25,20,iron);
            Bar(155,146,21,6,iron); Bar(169,119,2,19,iron); Bar(161,122,17,2,iron);
        }
        else if (site == 1)
        {
            Bar(80,145,8,46,iron); Bar(200,135,8,54,iron); Bar(64,143,159,8,light);
            Bar(64,150,159,3,iron); Bar(73,139,15,4,iron); Bar(195,139,15,4,iron);
        }
        else if (site == 2)
        {
            Bar(90,153,70,29,light); Bar(84,150,83,5,iron); Bar(99,160,18,22,iron);
            Bar(142,110,3,40,iron); Bar(131,114,26,2,iron); Bar(136,120,15,2,iron);
        }
        else if (site == 3)
        {
            for (int step = 0; step < 48; step++)
            {
                Bar(177-step*2, 173+step, 4+step/3, 1, light);
                Bar(180+step*3, 173+step, 5+step/2, 1, light);
            }
            Bar(159,143,5,47,iron); Bar(145,145,32,14,light);
            Bar(150,148,14,8,iron); Bar(151,149,12,3,new Color32(236,210,159,255));
        }
        else if (site == 4)
        {
            Bar(77,131,115,49,light); Bar(70,126,129,7,iron);
            Bar(88,143,81,25,iron); Bar(83,167,91,4,light);
            Bar(97,162,21,4,new Color32(245,214,161,255));
            for (int i=0; i<64; i++)
            {
                Bar(164+i*3,175+i/4,3,2,iron);
                Bar(164+i*3,181+i/4,3,2,iron);
            }
        }
        else
        {
            // The siding ends beneath a sheltered bench and a hanging lamp.
            Bar(88,141,147,46,light); Bar(72,135,176,8,iron);
            Bar(78,142,5,52,iron); Bar(236,142,5,52,iron);
            Bar(102,154,21,33,iron); Bar(137,171,64,5,iron);
            Bar(141,176,4,11,iron); Bar(194,176,4,11,iron);
            Bar(174,143,2,9,iron); Bar(170,151,10,3,iron);
            Bar(172,154,6,5,new Color32(255,222,146,255));
            for (int i=0; i<56; i++)
            {
                Bar(216+i*4,189+i/2,4,2,iron);
                Bar(216+i*4,194+i/2,4,2,iron);
            }
        }
        // Survey terminal with folding stand, ribbed casing and a small phosphor display.
        Color32 rim = new Color32(230, 197, 148, 255), ink = new Color32(38, 54, 57, 255);
        Color32 glow = new Color32(140, 241, 204, 255);
        Bar(401,232,106,4,light); Bar(430,213,7,19,iron); Bar(480,213,7,19,iron);
        Bar(421,229,16,4,ink); Bar(480,229,17,4,ink);
        Bar(424,169,68,49,ink); Bar(420,172,74,40,iron); Bar(424,169,63,40,rim);
        Bar(429,174,48,27,ink); Bar(431,177,43,21,new Color32(50,85,82,255));
        Bar(440,184,5,4,glow); Bar(458,184,5,4,glow); Bar(447,192,9,2,glow);
        for(int j=0;j<5;j++) Bar(480,176+j*4,5,2,iron);
        Bar(428,204,40,2,light); Bar(482,157,2,12,iron); Bar(480,155,5,3,glow);
        image.SetPixels32(pixels); image.filterMode = FilterMode.Point; image.Apply(false,true);
        return image;
    }
}
