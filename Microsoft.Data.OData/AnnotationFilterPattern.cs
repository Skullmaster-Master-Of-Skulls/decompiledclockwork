using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Filter pattern class to determine whether an annotation name matches the pattern.
	/// </summary>
	// Token: 0x0200012D RID: 301
	internal abstract class AnnotationFilterPattern : IComparable<AnnotationFilterPattern>
	{
		/// <summary>
		/// Constructs a pattern instance to determine whether an annotation name matches the pattern.
		/// </summary>
		/// <param name="pattern">The pattern to match.</param>
		/// <param name="isExclude">true if the annotation should be excluded from reading when its name matches this pattern; false otherwise.</param>
		// Token: 0x060007ED RID: 2029 RVA: 0x0001A4DB File Offset: 0x000186DB
		private AnnotationFilterPattern(string pattern, bool isExclude)
		{
			this.isExclude = isExclude;
			this.Pattern = pattern;
		}

		/// <summary>
		/// true if the annotation should be excluded from reading when its name matches this pattern; false otherwise.
		/// </summary>
		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060007EE RID: 2030 RVA: 0x0001A4F1 File Offset: 0x000186F1
		internal virtual bool IsExclude
		{
			get
			{
				return this.isExclude;
			}
		}

		/// <summary>
		/// Compares the priority of current pattern with the priority of <paramref name="other" />.
		/// </summary>
		/// <returns>
		/// A 32-bit signed integer that indicates the relative priority of the patterns being compared. The return value has the following meanings:
		///   -1 means this pattern has higher priority than <paramref name="other" />.
		///   0 means this pattern has the same priority as <paramref name="other" />.
		///   1 means this pattern has lower priority than <paramref name="other" />.
		/// </returns>
		/// <param name="other">A pattern to compare with this pattern.</param>
		// Token: 0x060007EF RID: 2031 RVA: 0x0001A4FC File Offset: 0x000186FC
		public int CompareTo(AnnotationFilterPattern other)
		{
			ExceptionUtils.CheckArgumentNotNull<AnnotationFilterPattern>(other, "other");
			int num = AnnotationFilterPattern.ComparePatternPriority(this.Pattern, other.Pattern);
			if (num != 0)
			{
				return num;
			}
			if (this.IsExclude == other.IsExclude)
			{
				return 0;
			}
			if (!this.IsExclude)
			{
				return 1;
			}
			return -1;
		}

		/// <summary>
		/// Creates a pattern instance to determine whether an annotation name matches the pattern.
		/// </summary>
		/// <param name="pattern">The pattern for this instance.</param>
		/// <returns>The newly created <see cref="T:Microsoft.Data.OData.AnnotationFilterPattern" /> instance.</returns>
		// Token: 0x060007F0 RID: 2032 RVA: 0x0001A548 File Offset: 0x00018748
		internal static AnnotationFilterPattern Create(string pattern)
		{
			AnnotationFilterPattern.ValidatePattern(pattern);
			bool flag = AnnotationFilterPattern.RemoveExcludeOperator(ref pattern);
			if (pattern == "*")
			{
				if (!flag)
				{
					return AnnotationFilterPattern.IncludeAllPattern;
				}
				return AnnotationFilterPattern.ExcludeAllPattern;
			}
			else
			{
				if (pattern.EndsWith(".*", StringComparison.Ordinal))
				{
					return new AnnotationFilterPattern.StartsWithPattern(pattern.Substring(0, pattern.Length - 1), flag);
				}
				return new AnnotationFilterPattern.ExactMatchPattern(pattern, flag);
			}
		}

		/// <summary>
		/// Sorts the patterns in the array from highest to lowest priorities.
		/// </summary>
		/// <param name="pattersToSort">The source array to sort. When the method returns the items in this array instance will be rearragned.</param>
		// Token: 0x060007F1 RID: 2033 RVA: 0x0001A5AA File Offset: 0x000187AA
		internal static void Sort(AnnotationFilterPattern[] pattersToSort)
		{
			Array.Sort<AnnotationFilterPattern>(pattersToSort);
		}

		/// <summary>
		/// Match the given annotation name against the pattern.
		/// </summary>
		/// <param name="annotationName">Annotation name in question.</param>
		/// <returns>Returns true if the given annotation name matches the pattern, false otherwise.</returns>
		// Token: 0x060007F2 RID: 2034
		internal abstract bool Matches(string annotationName);

		/// <summary>
		/// Compares the priority of <paramref name="pattern1" /> with <paramref name="pattern2" />.
		/// </summary>
		/// <param name="pattern1">The left hand side pattern to compare.</param>
		/// <param name="pattern2">The right hand side pattern to compare.</param>
		/// <returns>
		/// A 32-bit signed integer that indicates the relative priority of the patterns being compared. The return value has the following meanings:
		///   -1 means <paramref name="pattern1" /> has higher priority than <paramref name="pattern2" />.
		///   0 means <paramref name="pattern1" /> has same priority as <paramref name="pattern2" />.
		///   1 means <paramref name="pattern1" /> has lower priority than <paramref name="pattern2" />.
		/// </returns>
		// Token: 0x060007F3 RID: 2035 RVA: 0x0001A5B4 File Offset: 0x000187B4
		private static int ComparePatternPriority(string pattern1, string pattern2)
		{
			if (pattern1 == pattern2)
			{
				return 0;
			}
			if (pattern1 == "*")
			{
				return 1;
			}
			if (pattern2 == "*")
			{
				return -1;
			}
			if (pattern1.StartsWith(pattern2, StringComparison.Ordinal))
			{
				return -1;
			}
			if (pattern2.StartsWith(pattern1, StringComparison.Ordinal))
			{
				return 1;
			}
			return 0;
		}

		/// <summary>
		/// Removes the exclude operator from the given pattern string.
		/// </summary>
		/// <param name="pattern">The input pattern to the method and will return the pattern without the exclude operator if it's found.</param>
		/// <returns>Returns true if the exclude operator is found and removed from the input pattern; false otherwise.</returns>
		// Token: 0x060007F4 RID: 2036 RVA: 0x0001A603 File Offset: 0x00018803
		private static bool RemoveExcludeOperator(ref string pattern)
		{
			if (pattern[0] == '-')
			{
				pattern = pattern.Substring(1);
				return true;
			}
			return false;
		}

		/// <summary>
		/// Validates the pattern.
		/// </summary>
		/// <param name="pattern">The pattern to validate.</param>
		// Token: 0x060007F5 RID: 2037 RVA: 0x0001A620 File Offset: 0x00018820
		private static void ValidatePattern(string pattern)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(pattern, "pattern");
			string text = pattern;
			AnnotationFilterPattern.RemoveExcludeOperator(ref text);
			if (text == "*")
			{
				return;
			}
			string[] array = text.Split(new char[] { '.' });
			int num = array.Length;
			if (num == 1)
			{
				throw new ArgumentException(Strings.AnnotationFilterPattern_InvalidPatternMissingDot(pattern));
			}
			for (int i = 0; i < num; i++)
			{
				string text2 = array[i];
				if (string.IsNullOrEmpty(text2))
				{
					throw new ArgumentException(Strings.AnnotationFilterPattern_InvalidPatternEmptySegment(pattern));
				}
				if (text2 != "*" && text2.Contains("*"))
				{
					throw new ArgumentException(Strings.AnnotationFilterPattern_InvalidPatternWildCardInSegment(pattern));
				}
				bool flag = i + 1 == num;
				if (text2 == "*" && !flag)
				{
					throw new ArgumentException(Strings.AnnotationFilterPattern_InvalidPatternWildCardMustBeInLastSegment(pattern));
				}
			}
		}

		/// <summary>
		/// The '.' namespace separator.
		/// </summary>
		// Token: 0x04000304 RID: 772
		private const char NamespaceSeparator = '.';

		/// <summary>
		/// The '-' operator to indicate that the annotation should be excluded from read when it matches the pattern.
		/// </summary>
		// Token: 0x04000305 RID: 773
		private const char ExcludeOperator = '-';

		/// <summary>
		/// The wild card constant.
		/// </summary>
		// Token: 0x04000306 RID: 774
		private const string WildCard = "*";

		/// <summary>
		/// String constant for .*
		/// </summary>
		// Token: 0x04000307 RID: 775
		private const string DotStar = ".*";

		/// <summary>
		/// The "*" pattern that includes all annotations.
		/// </summary>
		// Token: 0x04000308 RID: 776
		internal static readonly AnnotationFilterPattern IncludeAllPattern = new AnnotationFilterPattern.WildCardPattern(false);

		/// <summary>
		/// The "-*" pattern that excludes all annotations.
		/// </summary>
		// Token: 0x04000309 RID: 777
		internal static readonly AnnotationFilterPattern ExcludeAllPattern = new AnnotationFilterPattern.WildCardPattern(true);

		/// <summary>
		/// The pattern to match.
		/// </summary>
		// Token: 0x0400030A RID: 778
		protected readonly string Pattern;

		/// <summary>
		/// true if the annotation should be excluded from reading when its name matches this pattern; false otherwise.
		/// </summary>
		// Token: 0x0400030B RID: 779
		private readonly bool isExclude;

		/// <summary>
		/// The wild card pattern that matches everything.
		/// </summary>
		// Token: 0x0200012E RID: 302
		private sealed class WildCardPattern : AnnotationFilterPattern
		{
			/// <summary>
			/// Constructs the wild card pattern.
			/// </summary>
			/// <param name="isExclude">true if the annotation should be excluded from reading when its name matches this pattern; false otherwise.</param>
			// Token: 0x060007F7 RID: 2039 RVA: 0x0001A707 File Offset: 0x00018907
			internal WildCardPattern(bool isExclude)
				: base("*", isExclude)
			{
			}

			/// <summary>
			/// Match the given annotation name against the pattern.
			/// </summary>
			/// <param name="annotationName">Annotation name in question.</param>
			/// <returns>Returns true if the given annotation name matches the pattern, false otherwise.</returns>
			// Token: 0x060007F8 RID: 2040 RVA: 0x0001A715 File Offset: 0x00018915
			internal override bool Matches(string annotationName)
			{
				return true;
			}
		}

		/// <summary>
		/// Pattern class to match any annotation name that starts with this pattern.
		/// </summary>
		// Token: 0x0200012F RID: 303
		private sealed class StartsWithPattern : AnnotationFilterPattern
		{
			/// <summary>
			/// Constructs the starts with pattern.
			/// </summary>
			/// <param name="pattern">The pattern to start with.</param>
			/// <param name="isExclude">true if the annotation should be excluded from reading when its name matches this pattern; false otherwise.</param>
			// Token: 0x060007F9 RID: 2041 RVA: 0x0001A718 File Offset: 0x00018918
			internal StartsWithPattern(string pattern, bool isExclude)
				: base(pattern, isExclude)
			{
			}

			/// <summary>
			/// Match the given annotation name against the pattern.
			/// </summary>
			/// <param name="annotationName">Annotation name in question.</param>
			/// <returns>Returns true if the given annotation name matches the pattern, false otherwise.</returns>
			// Token: 0x060007FA RID: 2042 RVA: 0x0001A722 File Offset: 0x00018922
			internal override bool Matches(string annotationName)
			{
				return annotationName.StartsWith(this.Pattern, StringComparison.Ordinal);
			}
		}

		/// <summary>
		/// Pattern class to match a annotation name that is exactly the same as this pattern.
		/// </summary>
		// Token: 0x02000130 RID: 304
		private sealed class ExactMatchPattern : AnnotationFilterPattern
		{
			/// <summary>
			/// Constructs the exact match pattern.
			/// </summary>
			/// <param name="pattern">The exact pattern to match</param>
			/// <param name="isExclude">true if the annotation should be excluded from reading when its name matches this pattern; false otherwise.</param>
			// Token: 0x060007FB RID: 2043 RVA: 0x0001A731 File Offset: 0x00018931
			internal ExactMatchPattern(string pattern, bool isExclude)
				: base(pattern, isExclude)
			{
			}

			/// <summary>
			/// Match the given annotation name against the pattern.
			/// </summary>
			/// <param name="annotationName">Annotation name in question.</param>
			/// <returns>Returns true if the given annotation name matches the pattern, false otherwise.</returns>
			// Token: 0x060007FC RID: 2044 RVA: 0x0001A73B File Offset: 0x0001893B
			internal override bool Matches(string annotationName)
			{
				return annotationName.Equals(this.Pattern, StringComparison.Ordinal);
			}
		}
	}
}
