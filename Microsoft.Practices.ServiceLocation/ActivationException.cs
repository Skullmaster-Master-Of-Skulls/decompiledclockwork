using System;

namespace Microsoft.Practices.ServiceLocation
{
	/// <summary>
	/// The standard exception thrown when a ServiceLocator has an error in resolving an object.
	/// </summary>
	// Token: 0x02000002 RID: 2
	public class ActivationException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Exception" /> class.
		/// </summary>
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		public ActivationException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Exception" /> class with a specified error message.
		/// </summary>
		/// <param name="message">
		/// The message that describes the error. 
		///  </param>
		// Token: 0x06000002 RID: 2 RVA: 0x000020D8 File Offset: 0x000002D8
		public ActivationException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Exception" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.
		/// </summary>
		/// <param name="message">
		/// The error message that explains the reason for the exception. 
		/// </param>
		/// <param name="innerException">
		/// The exception that is the cause of the current exception, or a null reference (Nothing in Visual Basic) if no inner exception is specified. 
		/// </param>
		// Token: 0x06000003 RID: 3 RVA: 0x000020E1 File Offset: 0x000002E1
		public ActivationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
