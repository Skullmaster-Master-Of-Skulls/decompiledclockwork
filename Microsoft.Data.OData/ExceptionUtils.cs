using System;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class with utility methods to work with exceptions
	/// </summary>
	// Token: 0x020002A8 RID: 680
	internal static class ExceptionUtils
	{
		/// <summary>
		/// Determines whether the specified exception can be caught and 
		/// handled, or whether it should be allowed to continue unwinding.
		/// </summary>
		/// <param name="e"><see cref="T:System.Exception" /> to test.</param>
		/// <returns>
		/// true if the specified exception can be caught and handled; 
		/// false otherwise.
		/// </returns>
		// Token: 0x060016EC RID: 5868 RVA: 0x00053650 File Offset: 0x00051850
		internal static bool IsCatchableExceptionType(Exception e)
		{
			Type type = e.GetType();
			return type != ExceptionUtils.ThreadAbortType && type != ExceptionUtils.StackOverflowType && type != ExceptionUtils.OutOfMemoryType;
		}

		/// <summary>
		/// Checks the argument value for null and throws <see cref="T:System.ArgumentNullException" /> if it is null.
		/// </summary>
		/// <typeparam name="T">Type of the argument, used to force usage only for reference types.</typeparam>
		/// <param name="value">Argument whose value needs to be checked.</param>
		/// <param name="parameterName">Name of the argument, used for exception message.</param>
		// Token: 0x060016ED RID: 5869 RVA: 0x0005368B File Offset: 0x0005188B
		internal static void CheckArgumentNotNull<T>([ExceptionUtils.ValidatedNotNullAttribute] T value, string parameterName) where T : class
		{
			if (value == null)
			{
				throw Error.ArgumentNull(parameterName);
			}
		}

		/// <summary>
		/// Checks the argument string value empty string and throws <see cref="T:System.ArgumentNullException" /> if it is empty. The value can be null though.
		/// </summary>
		/// <param name="value">Argument whose value needs to be checked.</param>
		/// <param name="parameterName">Name of the argument, used for exception message.</param>
		// Token: 0x060016EE RID: 5870 RVA: 0x0005369C File Offset: 0x0005189C
		internal static void CheckArgumentStringNotEmpty(string value, string parameterName)
		{
			if (value != null && value.Length == 0)
			{
				throw new ArgumentException(Strings.ExceptionUtils_ArgumentStringEmpty, parameterName);
			}
		}

		/// <summary>
		/// Checks the argument string value for null or empty string and throws <see cref="T:System.ArgumentNullException" /> if it is null or empty.
		/// </summary>
		/// <param name="value">Argument whose value needs to be checked.</param>
		/// <param name="parameterName">Name of the argument, used for exception message.</param>
		// Token: 0x060016EF RID: 5871 RVA: 0x000536B5 File Offset: 0x000518B5
		internal static void CheckArgumentStringNotNullOrEmpty([ExceptionUtils.ValidatedNotNullAttribute] string value, string parameterName)
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException(parameterName, Strings.ExceptionUtils_ArgumentStringNullOrEmpty);
			}
		}

		/// <summary>
		/// Checks the <paramref name="value" /> for not being negative and throws <see cref="T:System.ArgumentOutOfRangeException" /> if it is negative.
		/// </summary>
		/// <param name="value">Argument whose value needs to be checked.</param>
		/// <param name="parameterName">Name of the argument, used for exception message.</param>
		// Token: 0x060016F0 RID: 5872 RVA: 0x000536CB File Offset: 0x000518CB
		internal static void CheckIntegerNotNegative(int value, string parameterName)
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException(parameterName, Strings.ExceptionUtils_CheckIntegerNotNegative(value));
			}
		}

		/// <summary>
		/// Checks the <paramref name="value" /> for being greater than zero and throws <see cref="T:System.ArgumentOutOfRangeException" /> if it is not positive.
		/// </summary>
		/// <param name="value">Argument whose value needs to be checked.</param>
		/// <param name="parameterName">Name of the argument, used for exception message.</param>
		// Token: 0x060016F1 RID: 5873 RVA: 0x000536E3 File Offset: 0x000518E3
		internal static void CheckIntegerPositive(int value, string parameterName)
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException(parameterName, Strings.ExceptionUtils_CheckIntegerPositive(value));
			}
		}

		/// <summary>
		/// Checks the <paramref name="value" /> for being greater than zero and throws <see cref="T:System.ArgumentOutOfRangeException" /> if it is not positive.
		/// </summary>
		/// <param name="value">Argument whose value needs to be checked.</param>
		/// <param name="parameterName">Name of the argument, used for exception message.</param>
		// Token: 0x060016F2 RID: 5874 RVA: 0x000536FB File Offset: 0x000518FB
		internal static void CheckLongPositive(long value, string parameterName)
		{
			if (value <= 0L)
			{
				throw new ArgumentOutOfRangeException(parameterName, Strings.ExceptionUtils_CheckLongPositive(value));
			}
		}

		/// <summary>
		/// Checks the <paramref name="value" /> for not being empty.
		/// </summary>
		/// <param name="value">Argument whose value needs to be checked.</param>
		/// <param name="parameterName">Name of the argument, used for exception message.</param>
		/// <typeparam name="T">Type of the collection. It does not matter.</typeparam>
		// Token: 0x060016F3 RID: 5875 RVA: 0x00053714 File Offset: 0x00051914
		internal static void CheckArgumentCollectionNotNullOrEmpty<T>(ICollection<T> value, string parameterName)
		{
			if (value == null)
			{
				throw Error.ArgumentNull(parameterName);
			}
			if (value.Count == 0)
			{
				throw new ArgumentException(Strings.ExceptionUtils_ArgumentStringEmpty, parameterName);
			}
		}

		/// <summary>Type of OutOfMemoryException.</summary>
		// Token: 0x0400097A RID: 2426
		private static readonly Type OutOfMemoryType = typeof(OutOfMemoryException);

		/// <summary>Type of StackOverflowException.</summary>
		// Token: 0x0400097B RID: 2427
		private static readonly Type StackOverflowType = typeof(StackOverflowException);

		/// <summary>Type of ThreadAbortException.</summary>
		// Token: 0x0400097C RID: 2428
		private static readonly Type ThreadAbortType = typeof(ThreadAbortException);

		/// <summary>
		/// A workaround to a problem with FxCop which does not recognize the CheckArgumentNotNull method
		/// as the one which validates the argument is not null.
		/// </summary>
		/// <remarks>This has been suggested as a workaround in msdn forums by the VS team. Note that even though this is production code
		/// the attribute has no effect on anything else.</remarks>
		// Token: 0x020002A9 RID: 681
		private sealed class ValidatedNotNullAttribute : Attribute
		{
		}
	}
}
