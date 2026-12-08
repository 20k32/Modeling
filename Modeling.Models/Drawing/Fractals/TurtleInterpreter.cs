using Modeling.Core.Drawing;
using System;
using System.Collections.Generic;

namespace Modeling.Models.Drawing.Fractals
{
    /// <summary>
    /// "Turtle graphics" for the word of an L-system. The turtle has a position (x; y) and a direction α:
    ///   F, G — step forward by the length L: x' = x + L·cos α, y' = y + L·sin α, the line is drawn;
    ///   f    — step forward without drawing;
    ///   +    — turn to the right by the angle δ: α' = α − δ;
    ///   -    — turn to the left by the angle δ:  α' = α + δ;
    ///   [    — push the position and the direction into the stack, ] — pop them;
    ///   any other symbol (X, Y, …) only takes part in the rewriting and is skipped here.
    /// The drawn lines go into polylines; a new polyline starts after a jump (f, ]) and when the path comes back
    /// to a point of the current polyline (a polyline here can not hold the same point twice).
    /// </summary>
    public static class TurtleInterpreter
    {
        public static List<List<PointSingle>> Interpret(string word, double angleDegrees, double startAngleDegrees, double stepLength = 1)
        {
            var delta = angleDegrees * Math.PI / 180;

            var x = 0d;
            var y = 0d;
            var direction = startAngleDegrees * Math.PI / 180;

            var stack = new Stack<(double X, double Y, double Direction)>();
            var polylines = new List<List<PointSingle>>();
            List<PointSingle> current = null;
            HashSet<PointSingle> currentPoints = null;

            void StartPolyline()
            {
                current = [ToPoint(x, y)];
                currentPoints = [current[0]];
                polylines.Add(current);
            }

            foreach (var symbol in word)
            {
                switch (symbol)
                {
                    case 'F':
                    case 'G':
                        if (current is null)
                        {
                            StartPolyline();
                        }

                        x += stepLength * Math.Cos(direction);
                        y += stepLength * Math.Sin(direction);

                        var point = ToPoint(x, y);

                        if (!currentPoints.Add(point))
                        {
                            // the path came back to its own point: continue in a new polyline from the previous point
                            var previous = current[^1];

                            current = [previous, point];
                            currentPoints = [previous, point];
                            polylines.Add(current);
                        }
                        else
                        {
                            current.Add(point);
                        }

                        break;
                    case 'f':
                        x += stepLength * Math.Cos(direction);
                        y += stepLength * Math.Sin(direction);
                        current = null;
                        break;
                    case '+':
                        direction -= delta;
                        break;
                    case '-':
                        direction += delta;
                        break;
                    case '[':
                        stack.Push((x, y, direction));
                        break;
                    case ']':
                        if (stack.Count > 0)
                        {
                            (x, y, direction) = stack.Pop();
                        }

                        current = null;
                        break;
                }
            }

            return polylines;
        }

        // coordinates are rounded, so that the same point reached by different paths is the same value
        static PointSingle ToPoint(double x, double y) => new((float)Math.Round(x, 6), (float)Math.Round(y, 6));
    }
}
