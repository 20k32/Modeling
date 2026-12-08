using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Modeling.Core.Constants;
using Modeling.Core.Drawing;
using Modeling.Core.Logging;
using Modeling.Core.Messages.Base.SynchronousMessages;
using System;
using System.Threading.Tasks;

namespace Modeling.ViewModels.Pages.MainPage.Drawing
{
    public sealed partial class DrawingViewModel : BaseViewModel
    {
        [RelayCommand]
        void Initialize()
        {
            Logger.LoadedInformation("Main page");

            InitializeCanvas();

            InitializeDrawingSession();

            InitializeSettings();
        }

        [RelayCommand]
        async Task DrawLinesAsync()
        {
            _drawingAction = UserPointDrawingAction.AxisPointSelection;
            await RedrawAllAsync();
        }

        [RelayCommand]
        async Task CanvasPointerMovedAsync(PointSingle point)
        {
            switch (_drawingAction)
            {
                case UserPointDrawingAction.AxisPointSelection: await RedrawUserPointCoreAsync(point); break;
                case UserPointDrawingAction.FigurePointSelection: SelectSegmentOnFigure(point); break;
                case UserPointDrawingAction.EntireFigureSelection: await SelectEntireFigureAsync(point); break;
                case UserPointDrawingAction.CurveRelatedPointSelection: await HandleCurvePointerMovedAsync(point); break;
                case UserPointDrawingAction.ContourPointSelection: await HandleContourPointerMovedAsync(point); break;
                default: break;
            }
        }

        [RelayCommand]
        async Task CanvasPointerPressedAsync(PointSingle point)
        {
            switch (_drawingAction)
            {
                case UserPointDrawingAction.AxisPointSelection: StartUserPointSelection(point); break;
                case UserPointDrawingAction.FigurePointSelection: EndSegmentSelection(); break;
                case UserPointDrawingAction.EntireFigureSelection: StartFigureSelection(point); break;
                case UserPointDrawingAction.CurveRelatedPointSelection: await HandleCurvePointerPressedAsync(point); break;
                case UserPointDrawingAction.ContourPointSelection: await HandleContourPointerPressedAsync(point); break;
                default: break;
            }
        }

        [RelayCommand]
        void CanvasPointerReleased(PointSingle point)
        {
            switch (_drawingAction)
            {
                case UserPointDrawingAction.AxisPointSelection: EndUserPointRedrawing(point); break;
                case UserPointDrawingAction.EntireFigureSelection: EndFigureSelection(point); break;
                case UserPointDrawingAction.CurveRelatedPointSelection: HandleCurvePointerReleased(); break;
                case UserPointDrawingAction.ContourPointSelection: HandleContourPointerReleased(); break;
                default: break;
            }
        }

        [RelayCommand]
        async Task InitializeCanvasAsync()
        {
            await LoadSettingsAsync();

            LoadCanvasState();
        }

        [RelayCommand]
        async Task CancelPickingShape()
        {
            PositionEditingPanelVisible = false;
            SizeEditingPanelVisible = false;

            PickButtonsVisible = true;

            CancelButtonVisible = false;

            ChangeFigurePosition = false;

            PositionEditingControlVisible = false;

            AnimateRotation = false;

            NearestSegment = default;

            if (NearestSegment is not null)
            {
                await RedrawAllAsync();
            }

            await CancelApiLayerAsync();
        }

        [RelayCommand]
        async Task ResetFigureAsync()
        {
            await ResetFigureCoreAsync();
        }

        async Task ResetFigureCoreAsync(bool resetDrawingAction = true)
        {
            var canvasSize = _drawingSettingsProvider.Settings.CanvasSize;
            var pixelsPerCentimeter = _drawingSettingsProvider.Settings.PixelsPerCentimeter;

            ClearDrawingElements();

            InitializeDrawingElements(new SizeSingle(canvasSize.Width, canvasSize.Height),
                pixelsPerCentimeter);

            SetRotationAngleSilent(0);

            SetRotationPointControlVisibleSilent(false);

            // the Lab 2 curve and the Lab 3 contour handle the canvas pointer events themselves, their action must survive the reset
            await ResetApiLayerAsync(resetDrawingAction && !_isCurveInitialized && !_isContourInitialized);
        }

        [RelayCommand]
        async Task ApplySymmetryTransformAsync()
        {
            await ApplySymmetryTransformRelativeRotationPointAsync();
        }

        [RelayCommand]
        async Task ApplyDefaultProjectiveTransformAsync()
        {
            await ResetProjectiveTransformAsync();
        }

        [RelayCommand]
        async Task StartCurveAnimationAsync()
        {
            await StartCurveAnimationCoreAsync();
        }

        [RelayCommand]
        async Task PauseCurveAnimationAsync()
        {
            await StopCurveAnimationAsync();
        }

        [RelayCommand]
        async Task ResetCurveAnimationAsync()
        {
            await ResetCurveAnimationCoreAsync();
        }

        [RelayCommand]
        async Task ResetCurveTransformsAsync()
        {
            await ResetCurveTransformsCoreAsync();
        }

        [RelayCommand]
        async Task StartContourAnimationAsync()
        {
            await StartContourAnimationCoreAsync();
        }

        [RelayCommand]
        async Task PauseContourAnimationAsync()
        {
            await StopContourAnimationAsync();
        }

        [RelayCommand]
        async Task ResetContourAnimationAsync()
        {
            await ResetContourAnimationCoreAsync();
        }

        [RelayCommand]
        async Task ResetContourTransformsAsync()
        {
            await ResetContourTransformsCoreAsync();
        }

        [RelayCommand]
        async Task MakeAllContourNodesSmoothAsync()
        {
            await SetAllContourNodesBreakPointsAsync(isBreakPoint: false);
        }

        [RelayCommand]
        async Task MakeAllContourNodesBreakPointsAsync()
        {
            await SetAllContourNodesBreakPointsAsync(isBreakPoint: true);
        }

        [RelayCommand]
        async Task StartPolyhedronAnimationAsync()
        {
            await StartPolyhedronAnimationCoreAsync();
        }

        [RelayCommand]
        async Task PausePolyhedronAnimationAsync()
        {
            await StopPolyhedronAnimationAsync();
        }

        [RelayCommand]
        async Task ResetPolyhedronAnimationAsync()
        {
            await ResetPolyhedronAnimationCoreAsync();
        }

        [RelayCommand]
        async Task ResetPolyhedronTransformsAsync()
        {
            ResetPolyhedronTransformValues();

            await RefreshPolyhedronAsync();
        }

        [RelayCommand]
        async Task ResetProjectionAsync()
        {
            if (_isSurfaceInitialized)
            {
                ResetSurfaceProjectionValues();
            }
            else
            {
                ResetProjectionValues();
            }

            await RefreshProjectionSceneAsync();
        }

        [RelayCommand]
        async Task DrawFractalAsync()
        {
            await RefreshFractalAsync();
        }

        [RelayCommand]
        async Task StartSurfaceAnimationAsync()
        {
            await StartSurfaceAnimationCoreAsync();
        }

        [RelayCommand]
        async Task PauseSurfaceAnimationAsync()
        {
            await StopSurfaceAnimationAsync();
        }

        [RelayCommand]
        async Task ResetSurfaceAnimationAsync()
        {
            await ResetSurfaceAnimationCoreAsync();
        }

        [RelayCommand]
        async Task ResetSurfaceTransformsAsync()
        {
            ResetSurfaceTransformValues();

            await RefreshSurfaceAsync();
        }

        [RelayCommand]
        async Task ResetSurfaceContourTransformsAsync()
        {
            ResetSurfaceContourTransformValues();

            await RefreshSurfaceAsync();
        }
    }
}
