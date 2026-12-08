using System;
using System.Collections.Generic;
using System.Text;

namespace Modeling.Models.Drawing.Fractals
{
    /// <summary>
    /// L-system (Lindenmayer system) G = (V, ω, P): the alphabet V, the axiom ω and the production rules P.
    /// On every iteration all the symbols of the current word are replaced in parallel by their rules,
    /// a symbol without a rule (+, -, [, ]) stays as it is.
    /// Variant 14 — quadratic Koch curve: ω = "F", P = { F → F-F+F+F-F }, angle 90°.
    /// </summary>
    public sealed class LSystem
    {
        public const int MAXIMUM_WORD_LENGTH = 4_000_000;

        readonly Dictionary<char, string> _rules;

        public string Axiom { get; }

        public float AngleDegrees { get; }

        public IReadOnlyDictionary<char, string> Rules => _rules;

        public LSystem(string axiom, IReadOnlyDictionary<char, string> rules, float angleDegrees)
        {
            Axiom = axiom;
            AngleDegrees = angleDegrees;
            _rules = new Dictionary<char, string>(rules);
        }

        /// <summary>One parallel rewriting step: every symbol is replaced by its rule.</summary>
        public string Rewrite(string word)
        {
            var result = new StringBuilder(word.Length * 4);

            foreach (var symbol in word)
            {
                if (_rules.TryGetValue(symbol, out var replacement))
                {
                    result.Append(replacement);
                }
                else
                {
                    result.Append(symbol);
                }

                if (result.Length > MAXIMUM_WORD_LENGTH)
                {
                    throw new InvalidOperationException("The word of the L-system is too long, use fewer iterations.");
                }
            }

            return result.ToString();
        }

        /// <summary>The word after the given amount of iterations (0 — the axiom itself).</summary>
        public string Generate(int iterations)
        {
            var word = Axiom;

            for (var i = 0; i < iterations; i++)
            {
                word = Rewrite(word);
            }

            return word;
        }

        /// <summary>
        /// Rules are written one per line or separated by ';' or ',' in the form "F -> F-F+F+F-F" (also "F=…" or "F→…").
        /// </summary>
        public static bool TryParseRules(string text, out Dictionary<char, string> rules, out string error)
        {
            rules = [];
            error = string.Empty;

            foreach (var rawRule in text.Split(['\n', '\r', ';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                var rule = rawRule.Replace("->", "=").Replace("→", "=");
                var separator = rule.IndexOf('=');

                if (separator < 0)
                {
                    error = $"The rule \"{rawRule}\" has no \"->\".";
                    return false;
                }

                var symbol = rule[..separator].Trim();
                var replacement = rule[(separator + 1)..].Replace(" ", string.Empty);

                if (symbol.Length != 1)
                {
                    error = $"The left side of the rule \"{rawRule}\" must be one symbol.";
                    return false;
                }

                rules[symbol[0]] = replacement;
            }

            if (rules.Count == 0)
            {
                error = "There are no rules.";
                return false;
            }

            return true;
        }

        public static string FormatRules(IReadOnlyDictionary<char, string> rules)
        {
            var lines = new List<string>();

            foreach (var (symbol, replacement) in rules)
            {
                lines.Add($"{symbol} -> {replacement}");
            }

            return string.Join(Environment.NewLine, lines);
        }
    }
}
