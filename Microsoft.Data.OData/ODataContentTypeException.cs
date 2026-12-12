using System;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Data.OData
{
	/// <summary>Exception type representing exception when Content-Type of a message is not supported.</summary>
	// Token: 0x020001E8 RID: 488
	[DebuggerDisplay("{Message}")]
	[Serializable]
	public class ODataContentTypeException : ODataException
	{
		/// <summary>Creates a new instance of the <see cref="T:Microsoft.Data.OData.ODataContentTypeException" /> class.</summary>
		/// <remarks>
		/// The Message property is initialized to a system-supplied message
		/// that describes the error. This message takes into account the
		/// current system culture.
		/// </remarks>
		// Token: 0x06000F0E RID: 3854 RVA: 0x00035CB1 File Offset: 0x00033EB1
		public ODataContentTypeException()
			: this(Strings.ODataException_GeneralError)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:Microsoft.Data.OData.ODataContentTypeException" /> class.</summary>
		/// <param name="message">Plain text error message for this exception.</param>
		// Token: 0x06000F0F RID: 3855 RVA: 0x00035CBE File Offset: 0x00033EBE
		public ODataContentTypeException(string message)
			: this(message, null)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:Microsoft.Data.OData.ODataContentTypeException" /> class.</summary>
		/// <param name="message">Plain text error message for this exception.</param>
		/// <param name="innerException">Exception that caused this exception to be thrown.</param>
		// Token: 0x06000F10 RID: 3856 RVA: 0x00035CC8 File Offset: 0x00033EC8
		public ODataContentTypeException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:Microsoft.Data.OData.ODataContentTypeException" /> class from the  specified SerializationInfo and StreamingContext instances.</summary>
		/// <param name="info"> A SerializationInfo containing the information required to serialize  the new ODataException. </param>
		/// <param name="context"> A StreamingContext containing the source of the serialized stream  associated with the new ODataException. </param>
		// Token: 0x06000F11 RID: 3857 RVA: 0x00035CD2 File Offset: 0x00033ED2
		protected ODataContentTypeException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
