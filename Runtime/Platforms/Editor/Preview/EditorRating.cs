using UnityEngine;
using UnityEngine.UI;

namespace RiseOn.NativeAdMob.Editor {
    /// <summary>Antialiased full, half, and outlined rating sprites; no font glyphs.</summary>
    internal static class EditorRating {
        private static Sprite[] sprites;

        internal static void Create(Transform parent, float rating, int size, Color color, float heightMultiplier = 1.3f) {
            sprites ??= new[] { Draw(0f), Draw(.5f), Draw(1f) };
            var row = new GameObject("Rating", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            row.transform.SetParent(parent, false);
            var layout = row.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = 2;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;
            row.GetComponent<LayoutElement>().preferredHeight = size * heightMultiplier;
            for (var index = 0; index < 5; index++) {
                var star = new GameObject("Star", typeof(RectTransform), typeof(Image), typeof(LayoutElement));
                star.transform.SetParent(row.transform, false);
                var image = star.GetComponent<Image>();
                image.sprite = sprites[rating - index >= 1f ? 2 : rating - index >= .5f ? 1 : 0];
                image.color = color;
                image.raycastTarget = false;
                image.preserveAspect = true;
                var element = star.GetComponent<LayoutElement>();
                element.minWidth = element.preferredWidth = size;
                element.minHeight = element.preferredHeight = size;
            }
            var number = new GameObject("Rating value", typeof(RectTransform), typeof(Text));
            number.transform.SetParent(row.transform, false);
            var text = number.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.text = rating.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
            text.color = color;
            text.raycastTarget = false;
            text.alignment = TextAnchor.MiddleLeft;

            static Sprite Draw(float fill) {
                const int Size = 64;
                const int Samples = 4;
                var vertices = new Vector2[10];
                for (var i = 0; i < vertices.Length; i++) {
                    var angle = (90f + i * 36f) * Mathf.Deg2Rad;
                    vertices[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (i % 2 is 0 ? .9f : .4f);
                }
                var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { name = "Rating star", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
                var pixels = new Color32[Size * Size];
                for (var y = 0; y < Size; y++) for (var x = 0; x < Size; x++) {
                    var covered = 0;
                    for (var sy = 0; sy < Samples; sy++) for (var sx = 0; sx < Samples; sx++) {
                        var point = new Vector2((x + (sx + .5f) / Samples) / Size * 2f - 1f, (y + (sy + .5f) / Samples) / Size * 2f - 1f);
                        var inside = false;
                        var distance = float.MaxValue;
                        for (var i = 0; i < vertices.Length; i++) {
                            var a = vertices[i]; var b = vertices[(i + 1) % vertices.Length];
                            if ((a.y > point.y) != (b.y > point.y) && point.x < (b.x - a.x) * (point.y - a.y) / (b.y - a.y) + a.x) inside = !inside;
                            var edge = b - a;
                            distance = Mathf.Min(distance, (point - a - edge * Mathf.Clamp01(Vector2.Dot(point - a, edge) / edge.sqrMagnitude)).magnitude);
                        }
                        if (inside && (distance <= .105f || fill >= 1f || fill > 0f && point.x <= 0f)) covered++;
                    }
                    pixels[y * Size + x] = new Color32(255, 255, 255, (byte)(255 * covered / (Samples * Samples)));
                }
                texture.SetPixels32(pixels); texture.Apply(false, true);
                var sprite = Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(.5f, .5f), Size, 0, SpriteMeshType.FullRect);
                sprite.hideFlags = HideFlags.HideAndDontSave;
                return sprite;
            }
        }
    }
}