using System;
using System.Runtime.Serialization;

namespace System.Web
{
	/// <summary>The exception that is thrown when a generic exception occurs.</summary>
	// Token: 0x02000099 RID: 153
	[Serializable]
	public sealed class HttpUnhandledException : HttpException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.HttpUnhandledException" /> class.</summary>
		// Token: 0x060009E0 RID: 2528 RVA: 0x00016C58 File Offset: 0x00014E58
		public HttpUnhandledException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.HttpUnhandledException" /> class with the specified error messages.</summary>
		/// <param name="message">The message displayed to the client when the exception is thrown. </param>
		// Token: 0x060009E1 RID: 2529 RVA: 0x00016C60 File Offset: 0x00014E60
		public HttpUnhandledException(string message)
			: base(message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.HttpUnhandledException" /> class with the specified error message and inner exception.</summary>
		/// <param name="message">The message displayed to the client when the exception is thrown. </param>
		/// <param name="innerException">The <see cref="P:System.Exception.InnerException" />, if any, that threw the current exception. </param>
		// Token: 0x060009E2 RID: 2530 RVA: 0x00016C69 File Offset: 0x00014E69
		public HttpUnhandledException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetFormatter(new UnhandledErrorFormatter(innerException, message, null));
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x00016C81 File Offset: 0x00014E81
		internal HttpUnhandledException(string message, string postMessage, Exception innerException)
			: base(message, innerException)
		{
			base.SetFormatter(new UnhandledErrorFormatter(innerException, message, postMessage));
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x00016C99 File Offset: 0x00014E99
		private HttpUnhandledException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
