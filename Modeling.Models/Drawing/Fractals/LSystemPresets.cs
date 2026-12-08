using System.Collections.Generic;

namespace Modeling.Models.Drawing.Fractals
{
    public sealed record LSystemPreset(string Name, string Axiom, string Rules, float AngleDegrees, float StartAngleDegrees, int Iterations);

    public static class LSystemPresets
    {
        public static IReadOnlyList<LSystemPreset> All { get; } =
        [
            new("14. Quadratic Koch curve (variant)", "F", "F -> F-F+F+F-F", 90, 0, 3),
            new("13. Koch curve", "F", "F -> F-F++F-F", 60, 0, 4),
            new("15. Koch snowflake", "F++F++F", "F -> F-F++F-F", 60, 0, 4),
            new("16. Quadratic Koch snowflake", "F+F+F+F", "F -> F+F-F-FF+F+F-F", 90, 0, 3),
            new("18. Dragon curve", "FX", "X -> X+YF+\nY -> -FX-Y", 90, 0, 10),
            new("20. Hilbert curve", "X", "X -> -YF+XFX+FY-\nY -> +XF-YFY-FX+", 90, 0, 5),
            new("30. Bush", "F", "F -> FF+[+F-F-F]-[-F+F+F]", 22.5f, 90, 4),
        ];
    }
}
