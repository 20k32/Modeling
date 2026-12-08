namespace Modeling.ViewModels.Miscellaneous
{
    static class FractalRelatedConstants
    {
        public const float MINIMUM_ITERATIONS = 0;
        public const float MAXIMUM_ITERATIONS = 14;

        public const float MINIMUM_ANGLE_DEGREES = -360;
        public const float MAXIMUM_ANGLE_DEGREES = 360;

        // more segments are slow to draw
        public const int MAXIMUM_SEGMENTS_COUNT = 400_000;

        public const float CANVAS_MARGIN_RATIO = 0.06f;
        public const int WORD_PREVIEW_LENGTH = 400;

        public const string NUMBER_FORMAT = "0.###";
    }
}
