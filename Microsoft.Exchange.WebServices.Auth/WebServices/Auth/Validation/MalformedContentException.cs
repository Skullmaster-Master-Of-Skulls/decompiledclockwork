using System;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition for MalformedContentException
	/// </summary>
	// Token: 0x02000016 RID: 22
	internal class MalformedContentException : TokenValidationException
	{
		/// <summary>
		/// Initializes a new instance of the MalformedContentException class.
		/// </summary>
		/// <remarks>Reports that the JSON'ed content is malformed.</remarks>
		// Token: 0x06000055 RID: 85 RVA: 0x000033EF File Offset: 0x000015EF
		public MalformedContentException()
			: base(Strings.MalformedJson)
		{
		}

		/// <summary>
		/// Initializes a new instance of the MalformedContentException class.
		/// </summary>
		/// <param name="innerException">inner exception</param>
		/// <remarks>Reports that the JSON'ed content is malformed.</remarks>
		// Token: 0x06000056 RID: 86 RVA: 0x00003401 File Offset: 0x00001601
		public MalformedContentException(Exception innerException)
			: base(Strings.MalformedJson, innerException)
		{
		}

		/// <summary>
		/// Initializes a new instance of the MalformedContentException class.
		/// </summary>
		/// <param name="message">The message to report with an insertion point for the field.</param>
		/// <param name="fieldName">the name of the malformed field</param>
		// Token: 0x06000057 RID: 87 RVA: 0x00003414 File Offset: 0x00001614
		public MalformedContentException(string message, string fieldName)
			: base(string.Format(message, fieldName))
		{
		}
	}
}
