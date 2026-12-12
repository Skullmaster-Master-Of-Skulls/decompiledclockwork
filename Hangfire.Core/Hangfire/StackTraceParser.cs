using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Hangfire
{
	// Token: 0x02000013 RID: 19
	internal class StackTraceParser
	{
		// Token: 0x0600008E RID: 142 RVA: 0x00003718 File Offset: 0x00001918
		public static IEnumerable<T> Parse<T>(string text, Func<string, string, string, string, IEnumerable<KeyValuePair<string, string>>, string, string, T> selector)
		{
			if (selector == null)
			{
				throw new ArgumentNullException("selector");
			}
			return StackTraceParser.Parse(text, (int idx, int len, string txt) => txt, (string t, string m) => new
			{
				Type = t,
				Method = m
			}, (string pt, string pn) => new KeyValuePair<string, string>(pt, pn), (string pl, IEnumerable<KeyValuePair<string, string>> ps) => new
			{
				List = pl,
				Items = ps
			}, (string fn, string ln) => new
			{
				File = fn,
				Line = ln
			}, (string f, tm, p, fl) => selector(f, tm.Type, tm.Method, p.List, p.Items, fl.File, fl.Line));
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00003808 File Offset: 0x00001A08
		public static IEnumerable<TFrame> Parse<TToken, TMethod, TParameters, TParameter, TSourceLocation, TFrame>(string text, Func<int, int, string, TToken> tokenSelector, Func<TToken, TToken, TMethod> methodSelector, Func<TToken, TToken, TParameter> parameterSelector, Func<TToken, IEnumerable<TParameter>, TParameters> parametersSelector, Func<TToken, TToken, TSourceLocation> sourceLocationSelector, Func<TToken, TMethod, TParameters, TSourceLocation, TFrame> selector)
		{
			if (tokenSelector == null)
			{
				throw new ArgumentNullException("tokenSelector");
			}
			if (methodSelector == null)
			{
				throw new ArgumentNullException("methodSelector");
			}
			if (parameterSelector == null)
			{
				throw new ArgumentNullException("parameterSelector");
			}
			if (parametersSelector == null)
			{
				throw new ArgumentNullException("parametersSelector");
			}
			if (sourceLocationSelector == null)
			{
				throw new ArgumentNullException("sourceLocationSelector");
			}
			if (selector == null)
			{
				throw new ArgumentNullException("selector");
			}
			return from Match m in StackTraceParser.Regex.Matches(text)
				select m.Groups into groups
				let pt = groups["pt"].Captures
				let pn = groups["pn"].Captures
				select selector(StackTraceParser.Token<TToken>(groups["frame"], tokenSelector), methodSelector(StackTraceParser.Token<TToken>(groups["type"], tokenSelector), StackTraceParser.Token<TToken>(groups["method"], tokenSelector)), parametersSelector(StackTraceParser.Token<TToken>(groups["params"], tokenSelector), from i in Enumerable.Range(0, pt.Count)
					select parameterSelector(StackTraceParser.Token<TToken>(pt[i], tokenSelector), StackTraceParser.Token<TToken>(pn[i], tokenSelector))), sourceLocationSelector(StackTraceParser.Token<TToken>(groups["file"], tokenSelector), StackTraceParser.Token<TToken>(groups["line"], tokenSelector)));
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00003968 File Offset: 0x00001B68
		private static T Token<T>(Capture capture, Func<int, int, string, T> tokenSelector)
		{
			return tokenSelector(capture.Index, capture.Length, capture.Value);
		}

		// Token: 0x0400002F RID: 47
		private const string Space = "[\\x20\\t]";

		// Token: 0x04000030 RID: 48
		private const string NotSpace = "[^\\x20\\t]";

		// Token: 0x04000031 RID: 49
		private static readonly Regex Regex = new Regex("\n            ^\n            [\\x20\\t]*\n            \\w+ [\\x20\\t]+\n            (?<frame>\n                (?<type> [^\\x20\\t]+ ) \\.\n                (?<method> [^\\x20\\t]+? ) [\\x20\\t]*\n                (?<params>  \\( ( [\\x20\\t]* \\)\n                               |                    (?<pt> .+?) [\\x20\\t]+ (?<pn> .+?)\n                                 (, [\\x20\\t]* (?<pt> .+?) [\\x20\\t]+ (?<pn> .+?) )* \\) ) )\n                ( [\\x20\\t]+\n                    ( # Microsoft .NET stack traces\n                    \\w+ [\\x20\\t]+\n                    (?<file> [a-z] \\: .+? )\n                    \\: \\w+ [\\x20\\t]+\n                    (?<line> [0-9]+ ) \\p{P}?\n                    | # Mono stack traces\n                    \\[0x[0-9a-f]+\\] [\\x20\\t]+ \\w+ [\\x20\\t]+\n                    <(?<file> [^>]+ )>\n                    :(?<line> [0-9]+ )\n                    )\n                )?\n            )\n            \\s*\n            $", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(5.0));
	}
}
