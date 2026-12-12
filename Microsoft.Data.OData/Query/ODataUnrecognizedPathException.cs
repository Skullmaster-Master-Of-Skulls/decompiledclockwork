using System;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// The exception that is thrown when path parsing detects an unrecognized or unresolvable token in a path (which servers should treat as a 404).
	/// </summary>
	// Token: 0x02000050 RID: 80
	[DebuggerDisplay("{Message}")]
	[Serializable]
	public sealed class ODataUnrecognizedPathException : ODataException
	{
		/// <summary>
		/// Initializes a new instance of the ODataUnrecognizedPathException class.
		/// </summary>
		/// <remarks>
		/// The Message property is initialized to a system-supplied message 
		/// that describes the error. This message takes into account the 
		/// current system culture. 
		/// </remarks>
		// Token: 0x0600021B RID: 539 RVA: 0x000081D8 File Offset: 0x000063D8
		public ODataUnrecognizedPathException()
			: this(Strings.ODataUriParserException_GeneralError, null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the ODataUnrecognizedPathException class.
		/// </summary>
		/// <param name="message">Plain text error message for this exception.</param>
		// Token: 0x0600021C RID: 540 RVA: 0x000081E6 File Offset: 0x000063E6
		public ODataUnrecognizedPathException(string message)
			: this(message, null)
		{
		}

		/// <summary>
		/// Initializes a new instance of the DataServiceException class.
		/// </summary>
		/// <param name="message">Plain text error message for this exception.</param>
		/// <param name="innerException">Exception that caused this exception to be thrown.</param>
		// Token: 0x0600021D RID: 541 RVA: 0x000081F0 File Offset: 0x000063F0
		public ODataUnrecognizedPathException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:Microsoft.Data.OData.ODataUnrecognizedPathException" /> class from the  specified SerializationInfo and StreamingContext instances.</summary>
		/// <param name="info"> A SerializationInfo containing the information required to serialize the new ODataUnrecognizedPathException. </param>
		/// <param name="context"> A StreamingContext containing the source of the serialized stream  associated with the new ODataUnrecognizedPathException. </param>
		// Token: 0x0600021E RID: 542 RVA: 0x000081FA File Offset: 0x000063FA
		private ODataUnrecognizedPathException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
