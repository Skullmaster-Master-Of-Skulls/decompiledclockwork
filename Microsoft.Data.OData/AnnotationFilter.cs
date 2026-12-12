using System;
using System.Linq;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Filter class to determine whether or not to read an annotation.
	/// </summary>
	// Token: 0x0200012A RID: 298
	internal class AnnotationFilter
	{
		/// <summary>
		/// Private constructor to create a filter from comma delimited patterns to match to include or exclude annotations.
		/// </summary>
		/// <param name="prioritizedPatternsToMatch">Patters to match to include or exclude annotations.</param>
		// Token: 0x060007E4 RID: 2020 RVA: 0x0001A38B File Offset: 0x0001858B
		private AnnotationFilter(AnnotationFilterPattern[] prioritizedPatternsToMatch)
		{
			this.prioritizedPatternsToMatch = prioritizedPatternsToMatch;
		}

		/// <summary>
		/// Create a filter from comma delimited patterns to match to include or exclude annotations.
		/// </summary>
		/// <param name="filter">Comma delimited patterns to match to include or exclude annotations.</param>
		/// <returns>The newly created filter.</returns>
		// Token: 0x060007E5 RID: 2021 RVA: 0x0001A3A8 File Offset: 0x000185A8
		internal static AnnotationFilter Create(string filter)
		{
			if (string.IsNullOrEmpty(filter))
			{
				return AnnotationFilter.ExcludeAll;
			}
			AnnotationFilterPattern[] array = (from pattern in filter.Split(AnnotationFilter.AnnotationFilterPatternSeparator)
				select AnnotationFilterPattern.Create(pattern.Trim())).ToArray<AnnotationFilterPattern>();
			AnnotationFilterPattern.Sort(array);
			if (array[0] == AnnotationFilterPattern.IncludeAllPattern)
			{
				return AnnotationFilter.IncludeAll;
			}
			if (array[0] == AnnotationFilterPattern.ExcludeAllPattern)
			{
				return AnnotationFilter.ExcludeAll;
			}
			return new AnnotationFilter(array);
		}

		/// <summary>
		/// Returns true to indicate that the annotation with the name <paramref name="annotationName" /> should be read, false otherwise.
		/// </summary>
		/// <param name="annotationName">The name of the annotation in question.</param>
		/// <returns>Returns true to indicate that the annotation with the name <paramref name="annotationName" /> should be read, false otherwise.</returns>
		// Token: 0x060007E6 RID: 2022 RVA: 0x0001A424 File Offset: 0x00018624
		internal virtual bool Matches(string annotationName)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(annotationName, "annotationName");
			foreach (AnnotationFilterPattern annotationFilterPattern in this.prioritizedPatternsToMatch)
			{
				if (annotationFilterPattern.Matches(annotationName))
				{
					return !annotationFilterPattern.IsExclude;
				}
			}
			return false;
		}

		/// <summary>
		/// Filter that maches all annotation names.
		/// </summary>
		// Token: 0x040002FF RID: 767
		private static readonly AnnotationFilter IncludeAll = new AnnotationFilter.IncludeAllFilter();

		/// <summary>
		/// Filter than maches no annotation names.
		/// </summary>
		// Token: 0x04000300 RID: 768
		private static readonly AnnotationFilter ExcludeAll = new AnnotationFilter.ExcludeAllFilter();

		/// <summary>
		/// Separator for annotation filter patterns.
		/// </summary>
		// Token: 0x04000301 RID: 769
		private static readonly char[] AnnotationFilterPatternSeparator = new char[] { ',' };

		/// <summary>
		/// Patterns to match, sorted in the order of higher to lower priorities to match.
		/// </summary>
		// Token: 0x04000302 RID: 770
		private readonly AnnotationFilterPattern[] prioritizedPatternsToMatch;

		/// <summary>
		/// Filter to read all annotations.
		/// </summary>
		// Token: 0x0200012B RID: 299
		private sealed class IncludeAllFilter : AnnotationFilter
		{
			/// <summary>
			/// Private default constructor.
			/// </summary>
			// Token: 0x060007E9 RID: 2025 RVA: 0x0001A4A3 File Offset: 0x000186A3
			internal IncludeAllFilter()
				: base(new AnnotationFilterPattern[0])
			{
			}

			/// <summary>
			/// Returns true to indicate that the annotation with the name <paramref name="annotationName" /> should be read, false otherwise.
			/// </summary>
			/// <param name="annotationName">The name of the annotation in question.</param>
			/// <returns>Returns true to indicate that the annotation with the name <paramref name="annotationName" /> should be read, false otherwise.</returns>
			// Token: 0x060007EA RID: 2026 RVA: 0x0001A4B1 File Offset: 0x000186B1
			internal override bool Matches(string annotationName)
			{
				ExceptionUtils.CheckArgumentStringNotNullOrEmpty(annotationName, "annotationName");
				return true;
			}
		}

		/// <summary>
		/// Filter to read no annotation.
		/// </summary>
		// Token: 0x0200012C RID: 300
		private sealed class ExcludeAllFilter : AnnotationFilter
		{
			/// <summary>
			/// Private default constructor.
			/// </summary>
			// Token: 0x060007EB RID: 2027 RVA: 0x0001A4BF File Offset: 0x000186BF
			internal ExcludeAllFilter()
				: base(new AnnotationFilterPattern[0])
			{
			}

			/// <summary>
			/// Returns true to indicate that the annotation with the name <paramref name="annotationName" /> should be read, false otherwise.
			/// </summary>
			/// <param name="annotationName">The name of the annotation in question.</param>
			/// <returns>Returns true to indicate that the annotation with the name <paramref name="annotationName" /> should be read, false otherwise.</returns>
			// Token: 0x060007EC RID: 2028 RVA: 0x0001A4CD File Offset: 0x000186CD
			internal override bool Matches(string annotationName)
			{
				ExceptionUtils.CheckArgumentStringNotNullOrEmpty(annotationName, "annotationName");
				return false;
			}
		}
	}
}
