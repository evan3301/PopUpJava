using System;
using System.Collections.Generic;
using System.Globalization;
using Codebase.Core.Domain;

namespace Codebase.Core.Execution
{
    // Supported (one per line):
    // cat1.moveSteps(2);
    // cat1.turnLeft(90);
    // cat1.turnRight(90);
    public static class SimpleCompiler
    {
        public static bool TryCompile(string source, out List<Instruction> program, out List<CompileError> errors)
        {
            program = new List<Instruction>();
            errors = new List<CompileError>();

            if (string.IsNullOrWhiteSpace(source))
            {
                errors.Add(new CompileError(1, 1, "Program is empty."));
                return false;
            }

            var lines = source.Replace("\r\n", "\n").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                var lineNum = i + 1;
                var raw = lines[i];
                var line = raw.Trim();

                if (string.IsNullOrEmpty(line)) continue;

                if (!line.EndsWith(";"))
                {
                    errors.Add(new CompileError(lineNum, Math.Max(1, raw.Length), "Missing ';' at end of statement."));
                    continue;
                }

                line = line.Substring(0, line.Length - 1); // remove ;

                // Expect: <name>.<method>(<number>)
                var dot = line.IndexOf('.');
                if (dot <= 0)
                {
                    errors.Add(new CompileError(lineNum, 1, "Expected '<object>.<method>(value);'"));
                    continue;
                }

                var target = line.Substring(0, dot).Trim();
                var rest = line.Substring(dot + 1).Trim();

                var lparen = rest.IndexOf('(');
                var rparen = rest.LastIndexOf(')');

                if (lparen <= 0 || rparen <= lparen)
                {
                    errors.Add(new CompileError(lineNum, dot + 2, "Expected '(value)'"));
                    continue;
                }

                var method = rest.Substring(0, lparen).Trim();
                var argText = rest.Substring(lparen + 1, rparen - lparen - 1).Trim();

                if (!float.TryParse(argText, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
                {
                    errors.Add(new CompileError(lineNum, dot + 2, $"Could not parse number '{argText}'. Use digits like 90 or 2.5"));
                    continue;
                }

                OpCode op;
                if (string.Equals(method, "moveSteps", StringComparison.OrdinalIgnoreCase)) op = OpCode.MoveSteps;
                else if (string.Equals(method, "turnLeft", StringComparison.OrdinalIgnoreCase)) op = OpCode.TurnLeft;
                else if (string.Equals(method, "turnRight", StringComparison.OrdinalIgnoreCase)) op = OpCode.TurnRight;
                else
                {
                    errors.Add(new CompileError(lineNum, dot + 2, $"Unknown method '{method}'."));
                    continue;
                }

                if (string.IsNullOrWhiteSpace(target))
                {
                    errors.Add(new CompileError(lineNum, 1, "Missing object name before '.'"));
                    continue;
                }

                program.Add(new Instruction(target, op, value));
            }

            return errors.Count == 0;
        }
    }
}
