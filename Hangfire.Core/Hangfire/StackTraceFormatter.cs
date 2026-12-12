using System;
using System.Collections.Generic;
using System.Linq;
using MoreLinq;

namespace Hangfire
{
	// Token: 0x02000012 RID: 18
	internal static class StackTraceFormatter
	{
		// Token: 0x0600008B RID: 139 RVA: 0x000035A0 File Offset: 0x000017A0
		public static string FormatHtml(string text, IStackTraceFormatter<string> formatter)
		{
			return string.Concat(StackTraceFormatter.Format<string>(text, formatter ?? StackTraceFormatter.DefaultStackTraceHtmlFragments));
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000035BC File Offset: 0x000017BC
		public static IEnumerable<T> Format<T>(string text, IStackTraceFormatter<T> formatter)
		{
			var enumerable = StackTraceParser.Parse(text, (int idx, int len, string txt) => new
			{
				Index = idx,
				End = idx + len,
				Text = txt,
				Markup = formatter.Text(txt)
			}, (t, m) => new
			{
				Type = new
				{
					Index = t.Index,
					End = t.End,
					Markup = formatter.Type(t.Markup)
				},
				Method = new
				{
					Index = m.Index,
					End = m.End,
					Markup = formatter.Method(m.Markup)
				}
			}, (t, n) => new
			{
				Type = new
				{
					Index = t.Index,
					End = t.End,
					Markup = formatter.ParameterType(t.Markup)
				},
				Name = new
				{
					Index = n.Index,
					End = n.End,
					Markup = formatter.ParameterName(n.Markup)
				}
			}, (p, ps) => new
			{
				List = p,
				Parameters = ps.ToArray()
			}, (f, l) => new
			{
				File = ((f.Text.Length > 0) ? new
				{
					Index = f.Index,
					End = f.End,
					Markup = formatter.File(f.Markup)
				} : null),
				Line = ((l.Text.Length > 0) ? new
				{
					Index = l.Index,
					End = l.End,
					Markup = formatter.Line(l.Markup)
				} : null)
			}, delegate(f, tm, p, fl)
			{
				var array = new IEnumerable<<>f__AnonymousType2<int, int, T>>[3];
				array[0] = new <>f__AnonymousType2<int, int, T>[]
				{
					new
					{
						Index = f.Index,
						End = f.Index,
						Markup = formatter.BeforeFrame
					},
					tm.Type,
					tm.Method,
					new
					{
						Index = p.List.Index,
						End = p.List.Index,
						Markup = formatter.BeforeParameters
					}
				};
				array[1] = from pe in p.Parameters
					from e in new <>f__AnonymousType2<int, int, T>[] { pe.Type, pe.Name }
					select e;
				array[2] = new <>f__AnonymousType2<int, int, T>[]
				{
					new
					{
						Index = p.List.End,
						End = p.List.End,
						Markup = formatter.AfterParameters
					},
					fl.File,
					fl.Line,
					new
					{
						Index = f.End,
						End = f.End,
						Markup = formatter.AfterFrame
					}
				};
				return from tokens in array
					from token in tokens
					where token != null
					select token;
			});
			return from token in Enumerable.Repeat(new
				{
					Index = 0,
					End = 0,
					Markup = default(T)
				}, 1).Concat(from tokens in enumerable
					from token in tokens
					select token).Pairwise((prev, curr) => new
				{
					Previous = prev,
					Current = curr
				})
				from m in new T[]
				{
					formatter.Text(text.Substring(token.Previous.End, token.Current.Index - token.Previous.End)),
					token.Current.Markup
				}
				select m;
		}

		// Token: 0x0400002E RID: 46
		private static readonly StackTraceHtmlFragments DefaultStackTraceHtmlFragments = new StackTraceHtmlFragments();
	}
}
