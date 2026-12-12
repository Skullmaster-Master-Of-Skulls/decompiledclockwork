using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using NLog.Config;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Replaces a string in the output of another layout with another string.
	/// </summary>
	/// <example>
	/// ${replace:searchFor=\\n+:replaceWith=-:regex=true:inner=${message}}
	/// </example>
	// Token: 0x02000103 RID: 259
	[LayoutRenderer("replace")]
	[ThreadAgnostic]
	public sealed class ReplaceLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Gets or sets the text to search for.
		/// </summary>
		/// <value>The text search for.</value>
		/// <docgen category="Search/Replace Options" order="10" />
		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x00010105 File Offset: 0x0000E305
		// (set) Token: 0x0600073C RID: 1852 RVA: 0x0001010D File Offset: 0x0000E30D
		public string SearchFor { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether regular expressions should be used.
		/// </summary>
		/// <value>A value of <c>true</c> if regular expressions should be used otherwise, <c>false</c>.</value>
		/// <docgen category="Search/Replace Options" order="10" />
		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x00010116 File Offset: 0x0000E316
		// (set) Token: 0x0600073E RID: 1854 RVA: 0x0001011E File Offset: 0x0000E31E
		public bool Regex { get; set; }

		/// <summary>
		/// Gets or sets the replacement string.
		/// </summary>
		/// <value>The replacement string.</value>
		/// <docgen category="Search/Replace Options" order="10" />
		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x00010127 File Offset: 0x0000E327
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x0001012F File Offset: 0x0000E32F
		public string ReplaceWith { get; set; }

		/// <summary>
		/// Gets or sets the group name to replace when using regular expressions.
		/// Leave null or empty to replace without using group name.
		/// </summary>
		/// <value>The group name.</value>
		/// <docgen category="Search/Replace Options" order="10" />
		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x00010138 File Offset: 0x0000E338
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x00010140 File Offset: 0x0000E340
		public string ReplaceGroupName { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to ignore case.
		/// </summary>
		/// <value>A value of <c>true</c> if case should be ignored when searching; otherwise, <c>false</c>.</value>
		/// <docgen category="Search/Replace Options" order="10" />
		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x00010149 File Offset: 0x0000E349
		// (set) Token: 0x06000744 RID: 1860 RVA: 0x00010151 File Offset: 0x0000E351
		public bool IgnoreCase { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to search for whole words.
		/// </summary>
		/// <value>A value of <c>true</c> if whole words should be searched for; otherwise, <c>false</c>.</value>
		/// <docgen category="Search/Replace Options" order="10" />
		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x0001015A File Offset: 0x0000E35A
		// (set) Token: 0x06000746 RID: 1862 RVA: 0x00010162 File Offset: 0x0000E362
		public bool WholeWords { get; set; }

		/// <summary>
		/// Initializes the layout renderer.
		/// </summary>
		// Token: 0x06000747 RID: 1863 RVA: 0x0001016C File Offset: 0x0000E36C
		protected override void InitializeLayoutRenderer()
		{
			base.InitializeLayoutRenderer();
			string text = this.SearchFor;
			if (!this.Regex)
			{
				text = global::System.Text.RegularExpressions.Regex.Escape(text);
			}
			RegexOptions regexOptions = RegexOptions.Compiled;
			if (this.IgnoreCase)
			{
				regexOptions |= RegexOptions.IgnoreCase;
			}
			if (this.WholeWords)
			{
				text = "\\b" + text + "\\b";
			}
			this.regex = new Regex(text, regexOptions);
		}

		/// <summary>
		/// Post-processes the rendered message. 
		/// </summary>
		/// <param name="text">The text to be post-processed.</param>
		/// <returns>Post-processed text.</returns>
		// Token: 0x06000748 RID: 1864 RVA: 0x000101CC File Offset: 0x0000E3CC
		protected override string Transform(string text)
		{
			ReplaceLayoutRendererWrapper.Replacer replacer = new ReplaceLayoutRendererWrapper.Replacer(text, this.ReplaceGroupName, this.ReplaceWith);
			if (!string.IsNullOrEmpty(this.ReplaceGroupName))
			{
				return this.regex.Replace(text, new MatchEvaluator(replacer.EvaluateMatch));
			}
			return this.regex.Replace(text, this.ReplaceWith);
		}

		/// <summary>
		/// A match evaluator for Regular Expression based replacing
		/// </summary>
		/// <param name="input">Input string.</param>
		/// <param name="groupName">Group name in the regex.</param>
		/// <param name="replacement">Replace value.</param>
		/// <param name="match">Match from regex.</param>
		/// <returns>Groups replaced with <paramref name="replacement" />.</returns>
		// Token: 0x06000749 RID: 1865 RVA: 0x0001022C File Offset: 0x0000E42C
		public static string ReplaceNamedGroup(string input, string groupName, string replacement, Match match)
		{
			StringBuilder stringBuilder = new StringBuilder(input);
			int index = match.Index;
			int num = match.Length;
			IOrderedEnumerable<Capture> orderedEnumerable = from c in match.Groups[groupName].Captures.OfType<Capture>()
				orderby c.Index descending
				select c;
			foreach (Capture capture in orderedEnumerable)
			{
				if (capture != null)
				{
					num += replacement.Length - capture.Length;
					stringBuilder.Remove(capture.Index, capture.Length);
					stringBuilder.Insert(capture.Index, replacement);
				}
			}
			int num2 = index + num;
			stringBuilder.Remove(num2, stringBuilder.Length - num2);
			stringBuilder.Remove(0, index);
			return stringBuilder.ToString();
		}

		// Token: 0x04000218 RID: 536
		private Regex regex;

		/// <summary>
		/// This class was created instead of simply using a lambda expression so that the "ThreadAgnosticAttributeTest" will pass
		/// </summary>
		// Token: 0x02000104 RID: 260
		[ThreadAgnostic]
		public class Replacer
		{
			// Token: 0x0600074C RID: 1868 RVA: 0x00010328 File Offset: 0x0000E528
			internal Replacer(string text, string replaceGroupName, string replaceWith)
			{
				this.text = text;
				this.replaceGroupName = replaceGroupName;
				this.replaceWith = replaceWith;
			}

			// Token: 0x0600074D RID: 1869 RVA: 0x00010345 File Offset: 0x0000E545
			internal string EvaluateMatch(Match match)
			{
				return ReplaceLayoutRendererWrapper.ReplaceNamedGroup(this.text, this.replaceGroupName, this.replaceWith, match);
			}

			// Token: 0x04000220 RID: 544
			private readonly string text;

			// Token: 0x04000221 RID: 545
			private readonly string replaceGroupName;

			// Token: 0x04000222 RID: 546
			private readonly string replaceWith;
		}
	}
}
