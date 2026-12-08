using CommunityToolkit.Mvvm.DependencyInjection;
using Modeling.Core.Constants;
using Modeling.Core.Drawing;
using Modeling.Core.Messages.Parameters.Canvas.Drawing;
using Modeling.Models.Abstractions.Drawing.Figure;
using Modeling.Models.Drawing.Figures.PointGeometries;
using Modeling.Models.Drawing.Figures.PointGeometries.GeometryCreationFactory;
using Modeling.Models.Drawing.Fractals;
using Modeling.Models.Miscellaneous;
using Modeling.ViewModels.Miscellaneous;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Modeling.ViewModels.Pages.MainPage.Drawing
{
    // Lab 7: fractal of the variant 14 (quadratic Koch curve) built with an L-system and turtle graphics.
    public sealed partial class DrawingViewModel : BaseViewModel
    {
        readonly IFigure _fractalCurve = Ioc.Default.GetRequiredService<IFigure>();
        readonly IFigure _fractalPreviousCurve = Ioc.Default.GetRequiredService<IFigure>();

        SizeSingle _fractalCanvasSize;
        bool _isFractalInitialized;

        public IReadOnlyList<string> FractalPresetNames { get; } = LSystemPresets.All.Select(preset => preset.Name).ToList();

        void InitializeFractal(SizeSingle canvasSize)
        {
            _fractalCanvasSize = canvasSize;

            ApplyFractalPreset(0);

            _isFractalInitialized = true;

            UpdateFractalState();
        }

        void ClearFractal()
        {
            _isFractalInitialized = false;

            _fractalCurve.Clear();
            _fractalPreviousCurve.Clear();
        }

        void ApplyFractalPreset(int index)
        {
            var preset = LSystemPresets.All[Math.Clamp(index, 0, LSystemPresets.All.Count - 1)];

            SetFractalPresetIndexSilent(Math.Clamp(index, 0, LSystemPresets.All.Count - 1));
            SetFractalAxiomSilent(preset.Axiom);
            SetFractalRulesSilent(preset.Rules);
            SetFractalAngleSilent(preset.AngleDegrees);
            SetFractalStartAngleSilent(preset.StartAngleDegrees);
            SetFractalIterationsSilent(preset.Iterations);
        }

        async Task RefreshFractalAsync()
        {
            if (_isFractalInitialized)
            {
                UpdateFractalState();

                await RedrawAllAsync();
            }
        }

        async Task RefreshFractalWithDelayAsync()
        {
            await WaitBeforeExecutionAsync(RefreshFractalAsync);
        }

        // the word of the iteration n is drawn by the turtle; the iteration n − 1 is drawn under it, scaled so that
        // its start and end coincide with the start and end of the iteration n (for a curve this shows how every segment is replaced)
        void UpdateFractalState()
        {
            _fractalCurve.Clear();
            _fractalPreviousCurve.Clear();

            if (!LSystem.TryParseRules(FractalRules ?? string.Empty, out var rules, out var error))
            {
                FractalErrorText = error;
                return;
            }

            var lSystem = new LSystem(FractalAxiom ?? string.Empty, rules, FractalAngle);
            var iterations = (int)FractalIterations;

            string word;
            string previousWord;

            try
            {
                word = lSystem.Generate(iterations);
                previousWord = iterations > 0 ? lSystem.Generate(iterations - 1) : null;
            }
            catch (InvalidOperationException ex)
            {
                FractalErrorText = ex.Message;
                return;
            }

            var segmentsCount = word.Count(symbol => symbol is 'F' or 'G');

            if (segmentsCount > FractalRelatedConstants.MAXIMUM_SEGMENTS_COUNT)
            {
                FractalErrorText = $"{segmentsCount} segments are too many to draw, use fewer iterations.";
                return;
            }

            FractalErrorText = string.Empty;

            var polylines = TurtleInterpreter.Interpret(word, FractalAngle, FractalStartAngle);
            var allPoints = polylines.SelectMany(polyline => polyline).ToList();

            if (allPoints.Count < 2)
            {
                FractalErrorText = "The word has no F: nothing to draw.";
                return;
            }

            var (toCanvas, stepPixels) = CreateFractalCanvasTransform(allPoints);

            AddFractalPolylines(_fractalCurve, polylines, toCanvas);

            if (previousWord is not null && FractalPreviousIterationVisible)
            {
                var previousPolylines = TurtleInterpreter.Interpret(previousWord, FractalAngle, FractalStartAngle);
                var alignment = CreateEndpointsAlignment(previousPolylines, polylines);

                if (alignment is not null)
                {
                    AddFractalPolylines(_fractalPreviousCurve, previousPolylines, point => toCanvas(alignment(point)));
                }
            }

            UpdateFractalInformation(lSystem, iterations, word, segmentsCount, polylines.Count, stepPixels);
        }

        // the fractal is fitted into the canvas: the bounding box of the points goes to the middle, with a margin
        (Func<PointSingle, PointSingle> ToCanvas, float StepPixels) CreateFractalCanvasTransform(List<PointSingle> points)
        {
            var left = points.Min(point => point.X);
            var right = points.Max(point => point.X);
            var bottom = points.Min(point => point.Y);
            var top = points.Max(point => point.Y);

            var width = MathF.Max(right - left, 1e-6f);
            var height = MathF.Max(top - bottom, 1e-6f);
            var usable = 1 - 2 * FractalRelatedConstants.CANVAS_MARGIN_RATIO;
            var scale = MathF.Min(_fractalCanvasSize.Width * usable / width, _fractalCanvasSize.Height * usable / height);

            var centerX = (left + right) / 2;
            var centerY = (bottom + top) / 2;

            PointSingle ToCanvas(PointSingle point) => new(
                _fractalCanvasSize.Width / 2 + (point.X - centerX) * scale,
                _fractalCanvasSize.Height / 2 - (point.Y - centerY) * scale);

            return (ToCanvas, scale);
        }

        // similarity that maps the chord start → end of the previous iteration onto the chord of the current one
        static Func<PointSingle, PointSingle> CreateEndpointsAlignment(List<List<PointSingle>> previous, List<List<PointSingle>> current)
        {
            if (previous.Count == 0 || current.Count == 0)
            {
                return null;
            }

            var previousStart = previous[0][0];
            var previousEnd = previous[^1][^1];
            var currentStart = current[0][0];
            var currentEnd = current[^1][^1];

            var previousChordX = previousEnd.X - previousStart.X;
            var previousChordY = previousEnd.Y - previousStart.Y;
            var currentChordX = currentEnd.X - currentStart.X;
            var currentChordY = currentEnd.Y - currentStart.Y;
            var previousLength = previousChordX * previousChordX + previousChordY * previousChordY;

            // a closed figure (snowflake) or a branching one has no chord: no alignment
            if (previousLength < 1e-6f || currentChordX * currentChordX + currentChordY * currentChordY < 1e-6f)
            {
                return null;
            }

            // complex number k = current chord / previous chord: rotation and scale in one multiplication
            var kx = (currentChordX * previousChordX + currentChordY * previousChordY) / previousLength;
            var ky = (currentChordY * previousChordX - currentChordX * previousChordY) / previousLength;

            return point =>
            {
                var x = point.X - previousStart.X;
                var y = point.Y - previousStart.Y;

                return new PointSingle(currentStart.X + kx * x - ky * y, currentStart.Y + ky * x + kx * y);
            };
        }

        void AddFractalPolylines(IFigure figure, List<List<PointSingle>> polylines, Func<PointSingle, PointSingle> transform)
        {
            var geometryFactory = Ioc.Default.GetRequiredService<IPointGeometryCreationFactory>();

            foreach (var polyline in polylines)
            {
                var geometry = geometryFactory.CreateLinePointGeometry(SegmentDimensionParameter.None);

                foreach (var point in polyline)
                {
                    geometry.AddPoint(transform(point));
                }

                geometry.CalculateBounds();
                figure.AddSegment(geometry, 1);
            }

            figure.CalculatePropertiesFromSegments();
        }

        static string FormatFractalNumber(float value) => value.ToString(FractalRelatedConstants.NUMBER_FORMAT);

        void UpdateFractalInformation(LSystem lSystem, int iterations, string word, int segmentsCount, int polylinesCount, float stepPixels)
        {
            FractalInfoText = $"Iteration {iterations}: word of {word.Length} symbols, {segmentsCount} segments F "
                + $"({polylinesCount} polylines), segment length {FormatFractalNumber(stepPixels)} px, turn angle {FormatFractalNumber(lSystem.AngleDegrees)}°";

            FractalWordText = word.Length <= FractalRelatedConstants.WORD_PREVIEW_LENGTH
                ? word
                : word[..FractalRelatedConstants.WORD_PREVIEW_LENGTH] + "…";
        }

        PointListTransformMessageParameter GetDrawingFractalMessage(PointListTransformMessageParameter parentMessage)
        {
            var identity = DrawingConstants.NON_TRANSFORM_MATRIX;
            var result = parentMessage;

            if (FractalPreviousIterationVisible && _fractalPreviousCurve.Segments.Count > 0)
            {
                result = GetDrawingCurveFigureMessage(result, _fractalPreviousCurve,
                    new DrawingColor(DrawingConstants.FRACTAL_PREVIOUS_ITERATION_COLOR),
                    identity,
                    _drawingSettingsProvider.Settings.FigureDrawingThickness * 2);
            }

            return GetDrawingCurveFigureMessage(result, _fractalCurve,
                new DrawingColor(DrawingConstants.FRACTAL_COLOR),
                identity,
                _drawingSettingsProvider.Settings.FigureDrawingThickness);
        }
    }
}
