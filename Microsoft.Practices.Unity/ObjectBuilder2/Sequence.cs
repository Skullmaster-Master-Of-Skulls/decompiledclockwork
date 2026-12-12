using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// A series of helper methods to deal with sequences -
	/// objects that implement <see cref="T:System.Collections.Generic.IEnumerable`1" />.
	/// </summary>
	// Token: 0x02000076 RID: 118
	public static class Sequence
	{
		/// <summary>
		/// A function that turns an arbitrary parameter list into an
		/// <see cref="T:System.Collections.Generic.IEnumerable`1" />.
		/// </summary>
		/// <typeparam name="T">Type of arguments.</typeparam>
		/// <param name="arguments">The items to put into the collection.</param>
		/// <returns>An array that contains the values of the <paramref name="arguments" />.</returns>
		// Token: 0x060001F6 RID: 502 RVA: 0x0000725D File Offset: 0x0000545D
		public static T[] Collect<T>(params T[] arguments)
		{
			return arguments;
		}

		/// <summary>
		/// Given two sequences, return a new sequence containing the corresponding values
		/// from each one.
		/// </summary>
		/// <typeparam name="TFirstSequenceElement">Type of first sequence.</typeparam>
		/// <typeparam name="TSecondSequenceElement">Type of second sequence.</typeparam>
		/// <param name="sequence1">First sequence of items.</param>
		/// <param name="sequence2">Second sequence of items.</param>
		/// <returns>New sequence of pairs. This sequence ends when the shorter of sequence1 and sequence2 does.</returns>
		// Token: 0x060001F7 RID: 503 RVA: 0x00007388 File Offset: 0x00005588
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "No other way to do this")]
		public static IEnumerable<Pair<TFirstSequenceElement, TSecondSequenceElement>> Zip<TFirstSequenceElement, TSecondSequenceElement>(IEnumerable<TFirstSequenceElement> sequence1, IEnumerable<TSecondSequenceElement> sequence2)
		{
			IEnumerator<TFirstSequenceElement> @enum = sequence1.GetEnumerator();
			IEnumerator<TSecondSequenceElement> enum2 = sequence2.GetEnumerator();
			while (@enum.MoveNext() && enum2.MoveNext())
			{
				yield return new Pair<TFirstSequenceElement, TSecondSequenceElement>(@enum.Current, enum2.Current);
			}
			yield break;
		}
	}
}
