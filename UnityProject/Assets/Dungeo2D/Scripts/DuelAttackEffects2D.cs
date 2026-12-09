using UnityEngine;

namespace DungeoHero.TwoD {
    internal sealed class DuelAttackEffects2D : MonoBehaviour {
        internal enum Shape { Lightning, Fissure, Lunge, Spin }

        const int TraceCount = 6;
        const int SparkCount = 18;
        readonly LineRenderer[] warning = new LineRenderer[4];
        readonly LineRenderer[] traces = new LineRenderer[TraceCount * 2];
        readonly LineRenderer[] sparks = new LineRenderer[SparkCount];
        readonly Vector3[][] paths = new Vector3[TraceCount][];
        Material material;
        Vector3 origin;
        Color tint;
        Shape shape;
        float halfWidth, age, duration;

        internal void Warn(Vector3 ground, float radius, float progress, Color color) {
            Initialize();
            float left = ground.x - radius;
            float right = ground.x + radius;
            var edge = WithAlpha(color, .52f + progress * .42f);
            var start = new Vector3(left, ground.y);
            var end = new Vector3(right, ground.y);
            SetSegment(warning[0], start, end, .12f, WithAlpha(color, .15f + progress * .28f));
            SetSegment(warning[1], start, end, .031f, edge);
            Set(warning[2], .028f, edge, new Vector3(left+.16f, ground.y), new Vector3(left, ground.y),
                new Vector3(left, ground.y+.24f), new Vector3(left+.13f, ground.y+.34f));
            Set(warning[3], .028f, edge, new Vector3(right-.16f, ground.y), new Vector3(right, ground.y),
                new Vector3(right, ground.y+.24f), new Vector3(right-.13f, ground.y+.34f));
        }

        internal void HideWarning() {
            if (material) foreach (var line in warning) line.enabled = false;
        }

        internal void Play(Shape effect, Vector3 ground, float radius, int facing, Color color) {
            Initialize();
            HideWarning();
            shape = effect;
            origin = ground;
            halfWidth = radius;
            tint = color;
            age = 0;
            duration = effect == Shape.Lightning ? .58f : effect == Shape.Fissure ? .70f : .41f;

            for (int i = 0; i < TraceCount; i++) {
                var points = paths[i];
                for (int n = 0; n < points.Length; n++) {
                    float t = n / (points.Length - 1f);
                    float wiggle = Mathf.Sin(n * 14.7f + i * 4.3f) * Mathf.Sin(t * Mathf.PI);
                    points[n] = ground + Point(effect, t, i, facing, radius, wiggle);
                }
                traces[2*i].positionCount = traces[2*i+1].positionCount = points.Length;
                traces[2*i].SetPositions(points);
                traces[2*i+1].SetPositions(points);
            }
            Paint();
        }

        static Vector3 Point(Shape effect, float t, int row, int facing, float radius, float wiggle) {
            switch (effect) {
                case Shape.Lightning:
                    if (row == TraceCount-1)
                        return new Vector3((2*t-1)*radius,.025f+Mathf.Abs(wiggle)*.08f);
                    float fork = Mathf.Max(0,row-1)*.30f*(row%2==0 ? 1 : -1);
                    return new Vector3(t*fork+wiggle*(row<2 ? .26f : .14f),
                        t*(row<2 ? 6.2f : 2.6f+row*.46f));
                case Shape.Fissure:
                    float spread = (row%2==0 ? 1 : -1) * (row*.08f);
                    return new Vector3((2*t-1)*radius + wiggle*.13f,
                        Mathf.Max(.015f, t*spread+Mathf.Abs(wiggle)*(.18f+row*.018f)));
                default:
                    float arcStart = effect==Shape.Spin ? -.09f : -.07f;
                    float arcEnd = effect==Shape.Spin ? 1.09f : .67f;
                    float angle = Mathf.Lerp(arcStart+row*.022f,arcEnd-row*.055f,t)*Mathf.PI;
                    float taper = 1-row*.075f;
                    return new Vector3(Mathf.Cos(angle)*radius*taper*(effect==Shape.Spin ? 1 : facing),
                        .21f+Mathf.Sin(angle)*(.39f+row*.09f));
            }
        }

        void Update() {
            if (age >= duration || Time.deltaTime <= 0) return;
            age += Time.deltaTime;
            if (age >= duration) {
                HideImpact();
                return;
            }
            Paint();
        }

        void Paint() {
            float alpha = 1-age/duration;
            for (int i = 0; i < TraceCount; i++) {
                float weight = Mathf.Lerp(1,.25f,i/(TraceCount-1f));
                float fade = alpha*(shape==Shape.Lightning ? .87f+.13f*Mathf.Cos(age*71+i) : 1);
                Style(traces[2*i], (.1f + alpha*.1f)*weight, WithAlpha(tint, fade*.30f));
                Style(traces[2*i+1], (.021f + alpha*.022f)*weight,
                    WithAlpha(Color.Lerp(tint,Color.white,alpha*(i==0 ? .82f : .43f)), fade*(i==0 ? 1 : .69f)));
            }
            for (int i = 0; i < SparkCount; i++) {
                float x = Mathf.Sin(i*2.399f);
                float power = .8f+i%5*.4f;
                float spread = shape == Shape.Fissure ? halfWidth : halfWidth*.52f;
                var from = origin + new Vector3(x*spread, .09f);
                var velocity = new Vector3(x*power, .8f+power);
                var head = from + velocity*age + Vector3.down*(age*age*2.2f);
                SetSegment(sparks[i], head-velocity*.037f, head, .012f+(i%3)*.006f,
                    WithAlpha(Color.Lerp(tint,Color.white,.48f), alpha*(i%4==0 ? .5f : .88f)));
            }
        }

        internal void Clear() {
            HideWarning();
            if (material) HideImpact();
            age = duration;
        }

        void HideImpact() {
            foreach (var line in traces) line.enabled = false;
            foreach (var line in sparks) line.enabled = false;
        }

        void Initialize() {
            if (material) return;
            material = new Material(Shader.Find("Sprites/Default"));
            for (int i = 0; i < warning.Length; i++) warning[i] = MakeLine(16);
            var taper = new AnimationCurve(new Keyframe(0,.12f),new Keyframe(.27f,1),
                new Keyframe(.70f,.67f),new Keyframe(1,.025f));
            for (int i = 0; i < traces.Length; i++) {
                traces[i] = MakeLine(i%2==0 ? 24 : 25);
                traces[i].widthCurve = taper;
            }
            for (int i = 0; i < paths.Length; i++) paths[i] = new Vector3[10];
            for (int i = 0; i < sparks.Length; i++) sparks[i] = MakeLine(26);
        }

        LineRenderer MakeLine(int order) {
            var node = new GameObject("Duel attack stroke");
            node.transform.SetParent(transform, false);
            var line = node.AddComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.useWorldSpace = true;
            line.sortingOrder = order;
            line.numCapVertices = 2;
            line.enabled = false;
            return line;
        }

        static Color WithAlpha(Color color, float alpha) => new Color(color.r,color.g,color.b,alpha);
        static void Style(LineRenderer line, float width, Color color) {
            line.widthMultiplier = width;
            line.startColor = color;
            line.endColor = color;
            line.enabled = true;
        }

        static void SetSegment(LineRenderer line, Vector3 from, Vector3 to, float width, Color color) {
            line.positionCount = 2;
            line.SetPosition(0, from);
            line.SetPosition(1, to);
            Style(line, width, color);
        }

        static void Set(LineRenderer line, float width, Color color, params Vector3[] points) {
            line.positionCount = points.Length;
            line.SetPositions(points);
            Style(line, width, color);
        }

        void OnDisable() => Clear();
        void OnDestroy() { if (material) Destroy(material); }
    }
}
