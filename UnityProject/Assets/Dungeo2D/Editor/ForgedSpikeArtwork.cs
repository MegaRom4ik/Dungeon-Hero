using UnityEditor;
using UnityEngine;

public static class ForgedSpikeArtwork {
    public const string AssetPath = "Assets/Dungeo2D/Art/ForgedTrapSpikes.png";

    public static void Add(Transform parent, Vector3 position, float width, int sortingOrder) {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(AssetPath);
        if (!sprite) throw new System.InvalidOperationException("Missing forged spike art: " + AssetPath);

        var artwork = new GameObject("Forged trap spikes");
        artwork.transform.SetParent(parent, false);
        artwork.transform.position = position;
        artwork.transform.localScale = Vector3.one * (width / sprite.bounds.size.x);

        var renderer = artwork.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = sortingOrder;
    }
}
