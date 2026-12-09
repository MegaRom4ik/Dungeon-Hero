using UnityEngine;

public static class StonePlatformArtwork {
    // The rock's walkable moss shelf is below the flowers at the top of Prop3.
    const float ShelfFraction = .625f;

    public static void Fit(SpriteRenderer rock, BoxCollider2D platform, bool keepBase) {
        float surface = platform.transform.TransformPoint(platform.offset + Vector2.up * (platform.size.y / 2)).y;
        float shelf = rock.sprite.bounds.min.y + rock.sprite.bounds.size.y * ShelfFraction;
        if (keepBase) {
            Vector3 scale = rock.transform.localScale;
            float currentHeight = rock.transform.TransformVector(Vector3.up * shelf).y;
            scale.y *= (surface - rock.transform.position.y) / currentHeight;
            rock.transform.localScale = scale;
        } else {
            rock.transform.position += Vector3.up * (surface - rock.transform.TransformPoint(0, shelf, 0).y);
        }
    }
}
