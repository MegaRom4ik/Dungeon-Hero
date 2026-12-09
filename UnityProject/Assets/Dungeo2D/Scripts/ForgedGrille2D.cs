using UnityEngine;

namespace DungeoHero.TwoD {
    public sealed class ForgedGrille2D : MonoBehaviour {
        Material clipMaterial;

        public static void Replace(Transform bars, Vector2 threshold, Vector2 size, Color tint, int order) {
            if (!bars || bars.GetComponentInChildren<ForgedGrille2D>(true)) return;
            var previous = bars.GetComponentsInChildren<SpriteRenderer>(true);
            if (Create(bars, threshold, size, tint, order, true))
                foreach (var renderer in previous) renderer.enabled = false;
        }

        public static void ReplaceFramed(Transform bars, Vector2 threshold, Vector2 size, Color tint, Color masonryTint) {
            if (!bars || bars.GetComponentInChildren<ForgedGrille2D>(true)) return;
            Replace(bars, threshold, size, tint, 6);
            var frame = Resources.Load<Sprite>("Gate350/StoneGateFrame");
            if (!frame) return;

            // Width and height of the clear opening as fractions of the trimmed frame sprite.
            const float openingWidth = .645f;
            const float openingHeight = .82f;
            var frameSize = new Vector2(size.x / openingWidth, size.y / openingHeight);
            var stone = PlaceSprite("Stone gate frame and rails", bars.parent, frame, threshold, frameSize, masonryTint, 7);
            GateDepth350.LayerFrame(stone);
        }

        public static void ReplaceThroneCell() {
            var recess = GameObject.Find("Prison cell recess");
            if (!recess || recess.GetComponentInChildren<ForgedGrille2D>(true)) return;
            var center = recess.transform.position;
            if (!Create(recess.transform, new Vector2(center.x, center.y - 1.35f),
                new Vector2(2.86f, 2.7f), new Color(.65f, .71f, .76f), -31)) return;
            foreach (Transform sibling in recess.transform.parent) {
                if ((sibling.name == "Cell iron bar" || sibling.name == "Cell cross brace")
                    && sibling.TryGetComponent<SpriteRenderer>(out var renderer)) renderer.enabled = false;
            }
        }

        public static SpriteRenderer Create(Transform parent, Vector2 threshold, Vector2 size, Color tint,
            int order, bool clipOnLift = false) {
            var sprite = Resources.Load<Sprite>("Gate350/ForgedGrille");
            var shader = clipOnLift ? Resources.Load<Shader>("Gate350/Grille350") : null;
            if (!sprite || (clipOnLift && (!shader || !shader.isSupported))) return null;

            var renderer = PlaceSprite("Detailed forged grille", parent, sprite, threshold, size, tint, order);
            var appearance = renderer.gameObject.AddComponent<ForgedGrille2D>();
            if (clipOnLift) {
                appearance.clipMaterial = new Material(shader);
                appearance.clipMaterial.SetFloat("_ClipBottom", threshold.y);
                appearance.clipMaterial.SetFloat("_ClipTop", threshold.y + size.y);
                renderer.sharedMaterial = appearance.clipMaterial;
            }

            return renderer;
        }

        static SpriteRenderer PlaceSprite(string name, Transform parent, Sprite sprite, Vector2 threshold,
            Vector2 size, Color tint, int order) {
            var panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            var offset = sprite.bounds.center;
            var artScale = new Vector2(size.x / sprite.bounds.size.x, size.y / sprite.bounds.size.y);
            panel.transform.position = new Vector3(threshold.x - offset.x * artScale.x,
                threshold.y + size.y * .5f - offset.y * artScale.y, parent.position.z);
            var parentScale = parent.lossyScale;
            panel.transform.localScale = new Vector3(artScale.x / parentScale.x, artScale.y / parentScale.y, 1);

            var renderer = panel.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = tint;
            renderer.sortingOrder = order;
            return renderer;
        }

        void OnDestroy() {
            if (clipMaterial) Destroy(clipMaterial);
        }
    }
}
