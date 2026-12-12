using System;

namespace Microsoft.Practices.Unity.Utility
{
	/// <summary>
	/// Container for a Pair helper method.
	/// </summary>
	// Token: 0x020000AB RID: 171
	public static class Pair
	{
		/// <summary>
		/// A helper factory method that lets users take advantage of type inference.
		/// </summary>
		/// <typeparam name="TFirstParameter">Type of first value.</typeparam>
		/// <typeparam name="TSecondParameter">Type of second value.</typeparam>
		/// <param name="first">First value.</param>
		/// <param name="second">Second value.</param>
		/// <returns>A new <see cref="T:Microsoft.Practices.Unity.Utility.Pair`2" /> instance.</returns>
		// Token: 0x06000361 RID: 865 RVA: 0x0000AEDA File Offset: 0x000090DA
		public static Pair<TFirstParameter, TSecondParameter> Make<TFirstParameter, TSecondParameter>(TFirstParameter first, TSecondParameter second)
		{
			return new Pair<TFirstParameter, TSecondParameter>(first, second);
		}
	}
}
