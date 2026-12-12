using System;
using System.Runtime.Serialization;

namespace System.Web
{
	/// <summary>The exception that is thrown when a potentially malicious input string is received from the client as part of the request data. This class cannot be inherited.</summary>
	// Token: 0x0200009C RID: 156
	[Serializable]
	public sealed class HttpRequestValidationException : HttpException
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.HttpRequestValidationException" /> class.</summary>
		// Token: 0x06000A01 RID: 2561 RVA: 0x00016C58 File Offset: 0x00014E58
		public HttpRequestValidationException()
		{
		}

		/// <summary>Creates a new <see cref="T:System.Web.HttpRequestValidationException" /> exception with the specified error message.</summary>
		/// <param name="message">A string that describes the error.</param>
		// Token: 0x06000A02 RID: 2562 RVA: 0x00017007 File Offset: 0x00015207
		public HttpRequestValidationException(string message)
			: base(message)
		{
			base.SetFormatter(new UnhandledErrorFormatter(this, SR.GetString("Dangerous_input_detected_descr"), null));
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.HttpRequestValidationException" /> class with a specified error message and a reference to the inner exception that is the cause of the exception.</summary>
		/// <param name="message">An error message that explains the reason for the exception.</param>
		/// <param name="innerException">The exception that is the cause of the current exception. If this parameter is not <see langword="null" />, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x06000A03 RID: 2563 RVA: 0x00016CA3 File Offset: 0x00014EA3
		public HttpRequestValidationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x00016C99 File Offset: 0x00014E99
		private HttpRequestValidationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
