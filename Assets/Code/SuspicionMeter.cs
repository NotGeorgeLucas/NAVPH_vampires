
using UnityEngine;
using UnityEngine.UIElements;

[UxmlElement]
public partial class SuspicionMeter : VisualElement
{
    private float _value;
    private float _targetValue;

    private IVisualElementScheduledItem _animation;

    // Higher = faster animation.
    public float AnimationSpeed { get; set; } = 8f;
    public float Value
    {
        get => _targetValue;
        set
        {
            float newValue = Mathf.Clamp01(value);

            if (Mathf.Approximately(_targetValue, newValue))
                return;

            _targetValue = newValue;

            if (_animation == null)
            {
                _animation = schedule
                    .Execute(AnimateValue)
                    .Every(16);
            }
            else
            {
                _animation.Resume();
            }
        }
    }


    private Color _backgroundColor = new(0.25f, 0.25f, 0.25f, 0.9f);
    private Color _fillColor = Color.red;
    public Color BackgroundColor
    {
        get => _backgroundColor;
        set
        {
            _backgroundColor = value;
            MarkDirtyRepaint();
        }
    }
    public Color FillColor
    {
        get => _fillColor;
        set
        {
            _fillColor = value;
            MarkDirtyRepaint();
        }
    }


    public SuspicionMeter()
    {
        generateVisualContent += GenerateVisualContent;
    }


    private void GenerateVisualContent(MeshGenerationContext context)
    {
        Rect rect = contentRect;

        if (rect.width <= 0 || rect.height <= 0)
            return;

        const float thickness = 10f;
        const int segments = 64;

        float inset = thickness * 0.5f + 1f;

        // Start at the bottom, finish at the top.
        Vector2 start = new Vector2(
            rect.xMin + rect.width * 0.22f,
            rect.yMax - inset
        );

        // Control points determine how much the curve bends.
        Vector2 control1 = new Vector2(
            rect.xMax - inset,
            rect.yMin + rect.height * 0.75f
        );

        Vector2 control2 = new Vector2(
            rect.xMax - inset,
            rect.yMin + rect.height * 0.25f
        );

        Vector2 end = new Vector2(
            rect.xMin + rect.width * 0.22f,
            rect.yMin + inset
        );

        Painter2D painter = context.painter2D;

        painter.lineWidth = thickness;
        painter.lineCap = LineCap.Round;
        painter.lineJoin = LineJoin.Round;

        // Draw the background track.
        painter.strokeColor = BackgroundColor;

        painter.BeginPath();
        painter.MoveTo(start);
        painter.BezierCurveTo(control1, control2, end);
        painter.Stroke();

        // Nothing else to draw when the meter is empty.
        if (_value <= 0f)
            return;

        // Green when empty, red when full.
        painter.strokeColor = FillColor;

        // Draw only the portion representing the current value.
        painter.BeginPath();
        painter.MoveTo(start);

        int activeSegments = Mathf.Max(
            1,
            Mathf.CeilToInt(segments * _value)
        );

        for (int i = 1; i <= activeSegments; i++)
        {
            float t = _value * i / activeSegments;
            Vector2 point = CubicBezier(start, control1, control2, end, t);
            painter.LineTo(point);
        }

        painter.Stroke();
    }


    private void AnimateValue()
    {
        float smoothing = 1f - Mathf.Exp(-AnimationSpeed * Time.unscaledDeltaTime);

        _value = Mathf.Lerp(
            _value,
            _targetValue,
            smoothing
        );

        // Snap to the target when sufficiently close.
        if (Mathf.Abs(_value - _targetValue) < 0.001f)
        {
            _value = _targetValue;
            _animation.Pause();
        }

        MarkDirtyRepaint();
    }


    // Calculates a point on a cubic Bezier curve.
    // Thanks for PPGSO, this is the second subject where I remember the code from there
    private static Vector2 CubicBezier(Vector2 p0, Vector2 p1, Vector2 p2, Vector2 p3, float t)
    {
        float u = 1f - t;

        return
            u * u * u * p0 +
            3f * u * u * t * p1 +
            3f * u * t * t * p2 +
            t * t * t * p3;
    }
}
