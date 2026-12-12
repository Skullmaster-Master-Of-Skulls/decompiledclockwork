using System;
using System.Runtime.Serialization;

namespace Newtonsoft.Json
{
	/// <summary>
	/// The exception thrown when an error occurs while writing JSON text.
	/// </summary>
	// Token: 0x02000027 RID: 39
	[Serializable]
	public class JsonWriterException : JsonException
	{
		/// <summary>
		/// Gets the path to the JSON where the error occurred.
		/// </summary>
		/// <value>The path to the JSON where the error occurred.</value>
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x0000FC27 File Offset: 0x0000DE27
		public string Path { get; }

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonWriterException" /> class.
		/// </summary>
		// Token: 0x060003E4 RID: 996 RVA: 0x0000FC2F File Offset: 0x0000DE2F
		public JsonWriterException()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonWriterException" /> class
		/// with a specified error message.
		/// </summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		// Token: 0x060003E5 RID: 997 RVA: 0x0000FC37 File Offset: 0x0000DE37
		public JsonWriterException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonWriterException" /> class
		/// with a specified error message and a reference to the inner exception that is the cause of this exception.
		/// </summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="innerException">The exception that is the cause of the current exception, or <c>null</c> if no inner exception is specified.</param>
		// Token: 0x060003E6 RID: 998 RVA: 0x0000FC40 File Offset: 0x0000DE40
		public JsonWriterException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonWriterException" /> class.
		/// </summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is <c>null</c>.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is <c>null</c> or <see cref="P:System.Exception.HResult" /> is zero (0).</exception>
		// Token: 0x060003E7 RID: 999 RVA: 0x0000FC4A File Offset: 0x0000DE4A
		public JsonWriterException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Newtonsoft.Json.JsonWriterException" /> class
		/// with a specified error message, JSON path and a reference to the inner exception that is the cause of this exception.
		/// </summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="path">The path to the JSON where the error occurred.</param>
		/// <param name="innerException">The exception that is the cause of the current exception, or <c>null</c> if no inner exception is specified.</param>
		// Token: 0x060003E8 RID: 1000 RVA: 0x0000FC54 File Offset: 0x0000DE54
		public JsonWriterException(string message, string path, Exception innerException)
			: base(message, innerException)
		{
			this.Path = path;
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000FC65 File Offset: 0x0000DE65
		internal static JsonWriterException Create(JsonWriter writer, string message, Exception ex)
		{
			return JsonWriterException.Create(writer.ContainerPath, message, ex);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000FC74 File Offset: 0x0000DE74
		internal static JsonWriterException Create(string path, string message, Exception ex)
		{
			message = JsonPosition.FormatMessage(null, path, message);
			return new JsonWriterException(message, path, ex);
		}
	}
}
