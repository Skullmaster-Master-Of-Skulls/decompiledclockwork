using System;
using System.Security;
using System.Threading;

namespace System.Spatial
{
	/// <summary>
	/// Util class
	/// </summary>
	// Token: 0x02000088 RID: 136
	internal class Util
	{
		/// <summary>
		/// Check if input is null, throw an ArgumentNullException if it is.
		/// </summary>
		/// <param name="arg">The input argument</param>
		/// <param name="errorMessage">The error to throw</param>
		// Token: 0x0600036B RID: 875 RVA: 0x00009976 File Offset: 0x00007B76
		internal static void CheckArgumentNull([Util.ValidatedNotNullAttribute] object arg, string errorMessage)
		{
			if (arg == null)
			{
				throw new ArgumentNullException(errorMessage);
			}
		}

		/// <summary>
		/// Determines if the exception is one of the prohibited types that should not be caught.
		/// </summary>
		/// <param name="e">The exception to be checked against the prohibited list.</param>
		/// <returns>True if the exception is ok to be caught, false otherwise.</returns>
		// Token: 0x0600036C RID: 876 RVA: 0x00009984 File Offset: 0x00007B84
		internal static bool IsCatchableExceptionType(Exception e)
		{
			Type type = e.GetType();
			return type != Util.OutOfMemoryType && type != Util.StackOverflowType && type != Util.ThreadAbortType && type != Util.AccessViolationType && type != Util.NullReferenceType && !Util.SecurityType.IsAssignableFrom(type);
		}

		/// <summary>StackOverFlow exception type</summary>
		// Token: 0x0400010D RID: 269
		private static readonly Type StackOverflowType = typeof(StackOverflowException);

		/// <summary>ThreadAbortException exception type</summary>
		// Token: 0x0400010E RID: 270
		private static readonly Type ThreadAbortType = typeof(ThreadAbortException);

		/// <summary>AccessViolationException exception type</summary>
		// Token: 0x0400010F RID: 271
		private static readonly Type AccessViolationType = typeof(AccessViolationException);

		/// <summary>OutOfMemoryException exception type</summary>
		// Token: 0x04000110 RID: 272
		private static readonly Type OutOfMemoryType = typeof(OutOfMemoryException);

		/// <summary>NullReferenceException exception type</summary>
		// Token: 0x04000111 RID: 273
		private static readonly Type NullReferenceType = typeof(NullReferenceException);

		/// <summary>SecurityException exception type</summary>
		// Token: 0x04000112 RID: 274
		private static readonly Type SecurityType = typeof(SecurityException);

		/// <summary>
		/// A workaround to a problem with FxCop which does not recognize the CheckArgumentNotNull method
		/// as the one which validates the argument is not null.
		/// </summary>
		/// <remarks>This has been suggested as a workaround in msdn forums by the VS team. Note that even though this is production code
		/// the attribute has no effect on anything else.</remarks>
		// Token: 0x02000089 RID: 137
		private sealed class ValidatedNotNullAttribute : Attribute
		{
		}
	}
}
