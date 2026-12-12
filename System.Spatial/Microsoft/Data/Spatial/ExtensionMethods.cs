using System;
using System.Globalization;
using System.IO;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	///   Extension methods for TextWriter
	/// </summary>
	// Token: 0x0200007C RID: 124
	internal static class ExtensionMethods
	{
		/// <summary>
		///   Write a double to a TextWriter ensuring that the value will be roundtrippable thorugh double.parse
		/// </summary>
		/// <param name="writer">the writer</param>
		/// <param name="d">the double value to be written</param>
		// Token: 0x060002F3 RID: 755 RVA: 0x00008665 File Offset: 0x00006865
		public static void WriteRoundtrippable(this TextWriter writer, double d)
		{
			writer.Write(d.ToString("R", CultureInfo.InvariantCulture));
		}

		/// <summary>
		/// If the arg is non-null, evaluate the op. Otherwise, propogate the null.
		/// </summary>
		/// <typeparam name="TArg">The type of the arg.</typeparam>
		/// <typeparam name="TResult">The type of the result.</typeparam>
		/// <param name="arg">The arg.</param>
		/// <param name="op">The op.</param>
		/// <returns>op(arg) if arg is non-null; null if arg is null.</returns>
		// Token: 0x060002F4 RID: 756 RVA: 0x00008680 File Offset: 0x00006880
		internal static TResult? IfValidReturningNullable<TArg, TResult>(this TArg arg, Func<TArg, TResult> op) where TArg : class where TResult : struct
		{
			if (arg != null)
			{
				return new TResult?(op(arg));
			}
			return null;
		}

		/// <summary>
		/// If the arg is non-null, evaluate the op. Otherwise, propogate the null.
		/// </summary>
		/// <typeparam name="TArg">The type of the arg.</typeparam>
		/// <typeparam name="TResult">The type of the result.</typeparam>
		/// <param name="arg">The arg.</param>
		/// <param name="op">The op.</param>
		/// <returns>op(arg) if arg is non-null; null if arg is null.</returns>
		// Token: 0x060002F5 RID: 757 RVA: 0x000086AC File Offset: 0x000068AC
		internal static TResult IfValid<TArg, TResult>(this TArg arg, Func<TArg, TResult> op) where TArg : class where TResult : class
		{
			if (arg != null)
			{
				return op(arg);
			}
			return default(TResult);
		}
	}
}
