using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	/// <summary>
	/// The exception thrown when injection is attempted on a method
	/// that is an open generic or has out or ref params.
	/// </summary>
	// Token: 0x0200003A RID: 58
	public class IllegalInjectionMethodException : Exception
	{
		/// <summary>
		/// Construct a new <see cref="T:Microsoft.Practices.ObjectBuilder2.IllegalInjectionMethodException" /> with no
		/// message.
		/// </summary>
		// Token: 0x060000EF RID: 239 RVA: 0x00003B9E File Offset: 0x00001D9E
		public IllegalInjectionMethodException()
		{
		}

		/// <summary>
		/// Construct a <see cref="T:Microsoft.Practices.ObjectBuilder2.IllegalInjectionMethodException" /> with the given message
		/// </summary>
		/// <param name="message">Message to return.</param>
		// Token: 0x060000F0 RID: 240 RVA: 0x00003BA6 File Offset: 0x00001DA6
		public IllegalInjectionMethodException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Construct a <see cref="T:Microsoft.Practices.ObjectBuilder2.IllegalInjectionMethodException" /> with the given message
		/// and inner exception.
		/// </summary>
		/// <param name="message">Message to return.</param>
		/// <param name="innerException">Inner exception</param>
		// Token: 0x060000F1 RID: 241 RVA: 0x00003BAF File Offset: 0x00001DAF
		public IllegalInjectionMethodException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
