using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Generic  utility methods.
	/// </summary>
	// Token: 0x02000255 RID: 597
	internal static class Utils
	{
		/// <summary>
		/// Calls IDisposable.Dispose() on the argument if it is not null 
		/// and is an IDisposable.
		/// </summary>
		/// <param name="o">The instance to dispose.</param>
		/// <returns>'True' if IDisposable.Dispose() was called; 'false' otherwise.</returns>
		// Token: 0x060013A3 RID: 5027 RVA: 0x0004A030 File Offset: 0x00048230
		internal static bool TryDispose(object o)
		{
			IDisposable disposable = o as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
				return true;
			}
			return false;
		}

		/// <summary>
		/// Asynchronously flushes a stream.
		/// </summary>
		/// <param name="stream">The stream to flush.</param>
		/// <returns>Task which represents the pending Flush operation.</returns>
		// Token: 0x060013A4 RID: 5028 RVA: 0x0004A050 File Offset: 0x00048250
		internal static Task FlushAsync(this Stream stream)
		{
			return Task.Factory.StartNew(new Action(stream.Flush));
		}

		/// <summary>
		/// Perform a stable sort of the <paramref name="array" /> using the specified <paramref name="comparison" />.
		/// </summary>
		/// <typeparam name="T">The type of the items in the array to sort.</typeparam>
		/// <param name="array">The array to sort.</param>
		/// <param name="comparison">The comparison to use to compare items in the array</param>
		/// <returns>Array of KeyValuePairs where the sequence of Values is the sorted representation of <paramref name="array" />.</returns>
		// Token: 0x060013A5 RID: 5029 RVA: 0x0004A06C File Offset: 0x0004826C
		internal static KeyValuePair<int, T>[] StableSort<T>(this T[] array, Comparison<T> comparison)
		{
			ExceptionUtils.CheckArgumentNotNull<T[]>(array, "array");
			ExceptionUtils.CheckArgumentNotNull<Comparison<T>>(comparison, "comparison");
			KeyValuePair<int, T>[] array2 = new KeyValuePair<int, T>[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = new KeyValuePair<int, T>(i, array[i]);
			}
			Array.Sort<KeyValuePair<int, T>>(array2, new Utils.StableComparer<T>(comparison));
			return array2;
		}

		/// <summary>
		/// Stable comparer of a sequence of key/value pairs where each pair 
		/// knows its position in the sequence and its value.
		/// </summary>
		/// <typeparam name="T">The type of the values in the sequence.</typeparam>
		// Token: 0x02000256 RID: 598
		private sealed class StableComparer<T> : IComparer<KeyValuePair<int, T>>
		{
			/// <summary>
			/// Constructor.
			/// </summary>
			/// <param name="innerComparer">The <see cref="T:System.Comparison`1" /> to compare the values.</param>
			// Token: 0x060013A6 RID: 5030 RVA: 0x0004A0CC File Offset: 0x000482CC
			public StableComparer(Comparison<T> innerComparer)
			{
				this.innerComparer = innerComparer;
			}

			/// <summary>
			/// Compares two key/value pairs by first comparing their value. If the values are equal,
			/// the position in the array determines the relative order (and preserves the original relative order).
			/// </summary>
			/// <param name="x">First key/value pair.</param>
			/// <param name="y">Second key/value pair.</param>
			/// <returns>
			/// A value &lt; 0 if <paramref name="x" /> is less than <paramref name="y" />.
			/// The value 0 if <paramref name="x" /> is equal to <paramref name="y" />. Note this only happens when comparing the same items when used in StableSort.
			/// A value &gt; 0 if <paramref name="x" /> is greater than <paramref name="y" />.
			/// </returns>
			/// <remarks>This method will never return the value 0 since the input sequence is constructed in a way
			/// that all key/value pairs have unique indeces.</remarks>
			// Token: 0x060013A7 RID: 5031 RVA: 0x0004A0DC File Offset: 0x000482DC
			public int Compare(KeyValuePair<int, T> x, KeyValuePair<int, T> y)
			{
				int num = this.innerComparer(x.Value, y.Value);
				if (num == 0)
				{
					num = x.Key - y.Key;
				}
				return num;
			}

			/// <summary>
			/// The <see cref="T:System.Comparison`1" /> to compare the values.
			/// </summary>
			// Token: 0x04000705 RID: 1797
			private readonly Comparison<T> innerComparer;
		}
	}
}
