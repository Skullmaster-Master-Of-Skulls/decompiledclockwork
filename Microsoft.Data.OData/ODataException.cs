using System;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Exception type representing exceptions in the OData library.
	/// </summary>
	// Token: 0x0200004F RID: 79
	[DebuggerDisplay("{Message}")]
	[Serializable]
	public class ODataException : InvalidOperationException
	{
		/// <summary>Creates a new instance of the <see cref="T:Microsoft.Data.OData.ODataException" /> class with default values.</summary>
		/// <remarks>
		/// The Message property is initialized to a system-supplied message
		/// that describes the error. This message takes into account the
		/// current system culture.
		/// </remarks>
		// Token: 0x06000217 RID: 535 RVA: 0x000081AD File Offset: 0x000063AD
		public ODataException()
			: this(Strings.ODataException_GeneralError)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:Microsoft.Data.OData.ODataException" /> class with an error message.</summary>
		/// <param name="message">The plain text error message for this exception.</param>
		// Token: 0x06000218 RID: 536 RVA: 0x000081BA File Offset: 0x000063BA
		public ODataException(string message)
			: this(message, null)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:Microsoft.Data.OData.ODataException" /> class with an error message and an inner exception.</summary>
		/// <param name="message">The plain text error message for this exception.</param>
		/// <param name="innerException">The inner exception that is the cause of this exception to be thrown.</param>
		// Token: 0x06000219 RID: 537 RVA: 0x000081C4 File Offset: 0x000063C4
		public ODataException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:Microsoft.Data.OData.ODataException" /> class from the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> instances.</summary>
		/// <param name="info"> A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> containing the information required to serialize  the new <see cref="T:Microsoft.Data.OData.ODataException" />. </param>
		/// <param name="context"> A <see cref="T:System.Runtime.Serialization.StreamingContext" /> containing the source of the serialized stream  associated with the new <see cref="T:Microsoft.Data.OData.ODataException" />. </param>
		// Token: 0x0600021A RID: 538 RVA: 0x000081CE File Offset: 0x000063CE
		protected ODataException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
