using Microsoft.UI;
using Modeling.Core.Drawing;
using System;
using Windows.Graphics;
using Windows.UI;

namespace Modeling.Core.Constants
{
    public static class DrawingConstants
    {
        public const float BREAK_POINT_COORDIATE = float.NaN;
        public const float DEFAULT_POINT_COORDINATE = 0;

        public static readonly PointSingle DEFAULT_POINT = new();
        public static readonly PointSingle BREAK_POINT = new(BREAK_POINT_COORDIATE);

        public const float GRID_DRAWING_THICKNESS = 1;
        public const float FIGURE_DRAWING_THICKNESS = 2.5f;
        public const float DEFAULT_SCALE = 1;

        public static readonly Color DEFAULT_COLOR = Colors.Black;
        public static readonly DrawingColor DEFAULT_DRAWING_COLOR = new(DEFAULT_COLOR);

        public static readonly Color DEFAULT_BACKGROUND_COLOR = Colors.White;
        public static readonly DrawingColor DEFAULT_DRAWING_BACKGROUND_COLOR = new(DEFAULT_BACKGROUND_COLOR);

        public static readonly DrawingColor TRANSPARENT_DRAWING_COLOR = new(Colors.Transparent);

        public static readonly PointSingle DEFAULT_CENTER_CANVAS_POSITION = BREAK_POINT;
        public static readonly PointSingle DEFAULT_ROTATE_POINT_POSITION = BREAK_POINT;

        public const bool DISPLAY_MARK_IN_CANVAS_CENTER_BY_DEFAULT = false;
        public const bool DISPLAY_AXIS_BY_DEFAULT = true;
        public const bool DISPLAY_GRID_BY_DEFAULT = true;

        public const int ONE_SECOND_MILISECONDS = 1000;
        public const int DEFAULT_FRAMES_PER_SECOND = 60;

        public const int STANDART_DPI = 96;

        public static readonly Matrix3x3Single NON_TRANSFORM_MATRIX = new()
        {
            M11 = 1,
            M12 = 0,
            M13 = 0,

            M21 = 0,
            M22 = 1,
            M23 = 0,

            M31 = 0,
            M32 = 0,
            M33 = 1
        };

        public const int PIXELS_PER_CENTIMETER = 35;
        public static readonly SizeInt32 CANVAS_SIZE = new(1000, 1000);
        public const float START_POINT_DRAWING_COORDINATE_X_Y = 1;
        public const float START_POINT_DRAWING_AXIST_COORDINATE_X_Y = PIXELS_PER_CENTIMETER * 2;
        public static readonly PointSingle START_DRAWING_POINT = new(START_POINT_DRAWING_COORDINATE_X_Y, START_POINT_DRAWING_COORDINATE_X_Y);

        public static readonly Color X_AXIS_COLOR = Colors.Red;
        public static readonly Color Y_AXIS_COLOR = Colors.Green;
        public static readonly Color Z_AXIS_COLOR = Colors.Blue;

        public static readonly Color X_AXIS_TICKS_COLOR = Colors.Blue;
        public static readonly Color Y_AXIS_TICKS_COLOR = Colors.Blue;
        public static readonly Color FIGURE_BOUNDS_COLOR = Colors.Magenta;

        public static readonly Color CURVE_TANGENT_COLOR = Colors.DarkOrange;
        public static readonly Color CURVE_NORMAL_COLOR = Colors.DarkViolet;
        public static readonly Color CURVE_POINT_COLOR = Colors.Crimson;
        public static readonly Color CURVE_INFLECTION_POINT_COLOR = Colors.DodgerBlue;
        public static readonly Color CURVE_ROTATION_POINT_COLOR = Colors.SeaGreen;

        public static readonly Color CONTOUR_POLYGON_COLOR = Colors.SteelBlue;
        public static readonly Color CONTOUR_ANCHOR_POINT_COLOR = Colors.DodgerBlue;
        public static readonly Color CONTOUR_CONTROL_POINT_COLOR = Colors.DarkOrange;
        public static readonly Color CONTOUR_REFERENCE_POINT_COLOR = Colors.ForestGreen;
        public static readonly Color CONTOUR_BREAK_POINT_COLOR = Colors.Red;
        public static readonly Color CONTOUR_SELECTED_POINT_COLOR = Colors.DarkOrange;

        public static readonly Color VANISHING_POINT_COLOR = Colors.DarkViolet;
        public static readonly Color SURFACE_CONTOUR_COLOR = Colors.Magenta;
        public static readonly Color FRACTAL_COLOR = Colors.DarkGreen;
        public static readonly Color FRACTAL_PREVIOUS_ITERATION_COLOR = Colors.LightGray;

        public const float X_Y_AXIS_THICKNESS = 3;
        public const float X_Y_AXIS_TICKS_LENGTH_PIXELS = 15;
        public const float X_Y_AXIST_TICKS_THICKNESS = 5;

        public const float MINIMUM_CANVAS_SIZE_PIXELS = 500;
        public const float MAXIMUM_CANVAS_SIZE_PIXELS = 3000;
        public const float MAXIMUM_CANVAS_PIXELS_PER_CENTIMETER = 400;
        public const float MINIMUM_CANVAS_PIXELS_PER_CENTIMETER = 1;

        public const int DEFAULT_CANVAS_REFRESH_RATE = 60;

        public const float CIRCLE_START_ANGLE_DEGREES = 0f;
        public const float CIRCLE_END_ANGLE_DEGREES = 360;

        public const bool APPLY_ANTI_ALIASING_TO_GRID = false;
        public const bool APPLY_ANTI_ALIASING_TO_DRAWINGS = false;

        public static readonly PointSingle DEFAULT_COORDINATE_SYSTEM_START_POINT = new(0, 0);
        public static readonly PointSingle DEFAULT_X_AXIS_VECTOR = new (1, 0);
        public static readonly PointSingle DEFAULT_Y_AXIS_VECTOR = new(0, 1);
    }
}