using System;
using System.Collections.Generic;

namespace MoreLinq
{
	// Token: 0x0200000D RID: 13
	internal static class MoreEnumerable
	{
		/// <summary>
		/// Returns a sequence resulting from applying a function to each 
		/// element in the source sequence and its 
		/// predecessor, with the exception of the first element which is 
		/// only returned as the predecessor of the second element.
		/// </summary>
		/// <typeparam name="TSource">The type of the elements of <paramref name="source" />.</typeparam>
		/// <typeparam name="TResult">The type of the element of the returned sequence.</typeparam>
		/// <param name="source">The source sequence.</param>
		/// <param name="resultSelector">A transform function to apply to 
		/// each pair of sequence.</param>
		/// <returns>
		/// Returns the resulting sequence.
		/// </returns>
		/// <remarks>
		/// This operator uses deferred execution and streams its results.
		/// </remarks>
		/// <example>
		/// <code>
		/// int[] numbers = { 123, 456, 789 };
		/// IEnumerable&lt;int&gt; result = numbers.Pairwise(5, (a, b) =&gt; a + b);
		/// </code>
		/// The <c>result</c> variable, when iterated over, will yield 
		/// 579 and 1245, in turn.
		/// </example>
		// Token: 0x06000046 RID: 70 RVA: 0x0000311C File Offset: 0x0000131C
		public static IEnumerable<TResult> Pairwise<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TSource, TResult> resultSelector)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (resultSelector == null)
			{
				throw new ArgumentNullException("resultSelector");
			}
			return source.PairwiseImpl<TSource, TResult>(resultSelector);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003148 File Offset: 0x00001348
		private static IEnumerable<TResult> PairwiseImpl<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TSource, TResult> resultSelector)
		{
			using (IEnumerator<TSource> e = source.GetEnumerator())
			{
				if (!e.MoveNext())
				{
					yield break;
				}
				TSource tsource = e.Current;
				while (e.MoveNext())
				{
					TSource tsource2 = e.Current;
					yield return resultSelector(tsource, tsource2);
					tsource = e.Current;
				}
			}
			IEnumerator<TSource> e = null;
			yield break;
			yield break;
		}
	}
}
