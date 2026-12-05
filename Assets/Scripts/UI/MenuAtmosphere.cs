using UnityEngine;
using UnityEngine.UI;

namespace CountyMystery.UI
{
    public sealed class MenuAtmosphere : MaskableGraphic
    {
        private const int GlintCount = 48;
        private readonly Vector4[] glints = new Vector4[GlintCount];
        private RectTransform backdrop;
        private float time;
        private Material backgroundMaterial;
        private Image backgroundImage;
        private Material originalMaterial;
        private static readonly int MotionTime = Shader.PropertyToID("_MotionTime");

        public static void Attach(RectTransform background)
        {
            if (background == null) return;
            var layer = new GameObject("Water Glints", typeof(RectTransform), typeof(CanvasRenderer));
            var rect = (RectTransform)layer.transform;
            rect.SetParent(background.parent, false);
            rect.SetSiblingIndex(background.GetSiblingIndex() + 1);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var water = layer.AddComponent<MenuAtmosphere>();
            water.backdrop = background;
            water.raycastTarget = false;
            water.SetUpBackgroundMaterial(background.GetComponent<Image>());
        }

        protected override void Awake()
        {
            base.Awake();
            var random = new System.Random(2718);
            for (int i = 0; i < glints.Length; i++)
                glints[i] = new Vector4((float)random.NextDouble(), (float)random.NextDouble(),
                    (float)random.NextDouble(), (float)random.NextDouble());
        }

        private void SetUpBackgroundMaterial(Image image)
        {
            Shader shader = Resources.Load<Shader>("StationSkyAndWater");
            if (image == null || shader == null || !shader.isSupported) return;
            backgroundImage = image;
            originalMaterial = image.material;
            backgroundMaterial = new Material(shader);
            image.material = backgroundMaterial;
        }

        protected override void OnDestroy()
        {
            if (backgroundMaterial != null)
            {
                if (backgroundImage != null && backgroundImage.material == backgroundMaterial)
                    backgroundImage.material = originalMaterial;
                Destroy(backgroundMaterial);
            }
            base.OnDestroy();
        }

        private void Update()
        {
            time += Time.unscaledDeltaTime;
            if (backgroundMaterial != null) backgroundMaterial.SetFloat(MotionTime, time);
            if (backdrop != null)
            {
                backdrop.localScale = Vector3.one * 1.018f;
                backdrop.anchoredPosition = new Vector2(Mathf.Sin(time * .16f) * 4f,
                    Mathf.Sin(time * .13f) * 2f);
            }
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect area = rectTransform.rect;
            if (area.width <= 0 || area.height <= 0) return;

            for (int i = 0; i < glints.Length; i++)
            {
                Vector4 glint = glints[i];
                float depth = Mathf.Lerp(.05f, .35f, glint.y);
                float phase = time * Mathf.Lerp(.65f, 1.4f, glint.z) + glint.w * Mathf.PI * 2f;
                float strength = Mathf.Pow(.5f + .5f * Mathf.Sin(phase), 3f);
                float side = i % 2 == 0 ? 1f : -1f;
                float x = area.center.x + side * area.width * Mathf.Lerp(.30f, .485f, glint.x);
                x += Mathf.Sin(phase * .68f) * 7f;
                float y = area.yMin + depth * area.height;
                float halfWidth = Mathf.Lerp(3f, 19f, glint.w) * (.55f + depth);
                float halfHeight = Mathf.Lerp(.3f, 1.05f, glint.z);
                var tint = new Color32(231, 251, 255, (byte)(strength * 73f));
                var transparent = new Color32(tint.r, tint.g, tint.b, 0);
                int start = mesh.currentVertCount;
                mesh.AddVert(new Vector3(x - halfWidth, y), transparent, Vector2.zero);
                mesh.AddVert(new Vector3(x, y - halfHeight), tint, Vector2.zero);
                mesh.AddVert(new Vector3(x + halfWidth, y), transparent, Vector2.zero);
                mesh.AddVert(new Vector3(x, y + halfHeight), tint, Vector2.zero);
                mesh.AddTriangle(start, start + 1, start + 2);
                mesh.AddTriangle(start, start + 2, start + 3);
            }
        }
    }
}



