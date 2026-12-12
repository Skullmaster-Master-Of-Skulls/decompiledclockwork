using System;
using System.Runtime.Serialization;

namespace System.Web.Mvc.Async
{
	/// <summary>Represents an exception that occurred during the synchronous processing of an HTTP request in an ASP.NET MVC application.</summary>
	// Token: 0x020000EF RID: 239
	[Serializable]
	public sealed class SynchronousOperationException : HttpException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.Async.SynchronousOperationException" /> class using a system-supplied message.</summary>
		// Token: 0x0600062F RID: 1583 RVA: 0x00011C74 File Offset: 0x0000FE74
		public SynchronousOperationException()
		{
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x00011C7C File Offset: 0x0000FE7C
		private SynchronousOperationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.Async.SynchronousOperationException" /> class using the specified message.</summary>
		/// <param name="message">The message that describes the exception. The caller of this constructor must make sure that this string has been localized for the current system culture.</param>
		// Token: 0x06000631 RID: 1585 RVA: 0x00011C86 File Offset: 0x0000FE86
		public SynchronousOperationException(string message)
			: base(message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.Async.SynchronousOperationException" /> class using a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The message that describes the exception. The caller of this constructor must make sure that this string has been localized for the current system culture. </param>
		/// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter is not null, the current exception is raised in a catch block that handles the inner exception. </param>
		// Token: 0x06000632 RID: 1586 RVA: 0x00011C8F File Offset: 0x0000FE8F
		public SynchronousOperationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
