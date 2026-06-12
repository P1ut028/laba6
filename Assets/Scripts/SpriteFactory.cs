using UnityEngine;

namespace GravityHook
{
    public static class SpriteFactory
    {
        private static Sprite _square;
        private static Sprite _circle;

        public static Sprite Square
        {
            get
            {
                if (_square == null)
                {
                    var tex = new Texture2D(4, 4);
                    var px = new Color[16];
                    for (int i = 0; i < px.Length; i++) px[i] = Color.white;
                    tex.SetPixels(px);
                    tex.Apply();
                    tex.filterMode = FilterMode.Bilinear;
                    _square = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
                }
                return _square;
            }
        }

        public static Sprite Circle
        {
            get
            {
                if (_circle == null)
                {
                    const int size = 64;
                    var tex = new Texture2D(size, size);
                    var px = new Color[size * size];
                    float r = size * 0.5f;
                    var c = new Vector2(r, r);
                    for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), c);
                        float a = Mathf.Clamp01(r - d);
                        px[y * size + x] = new Color(1, 1, 1, a);
                    }
                    tex.SetPixels(px);
                    tex.Apply();
                    tex.filterMode = FilterMode.Bilinear;
                    _circle = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
                }
                return _circle;
            }
        }
    }
}
