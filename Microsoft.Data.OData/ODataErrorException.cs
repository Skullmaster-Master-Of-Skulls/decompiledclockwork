using System;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Exception type representing an in-stream error parsed when reading a payload.
	/// </summary>
	// Token: 0x0200023E RID: 574
	[DebuggerDisplay("{Message}")]
	[Serializable]
	public sealed class ODataErrorException : ODataException
	{
		/// <summary>Creates a new instance of the <see cref="T:Microsoft.Data.OData.ODataErrorException" /> class with default values.</summary>
		/// <remarks>
		/// The Message property is initialized to a system-supplied message
		/// that describes the error. This message takes into account the
		/// current system culture. The Error property will be initialized with an empty <see cref="T:Microsoft.Data.OData.ODataError" /> instance.
		/// </remarks>
		// Token: 0x06001259 RID: 4697 RVA: 0x0004518B File Offset: 0x0004338B
		public ODataErrorException()
			: this(Strings.ODataErrorException_GeneralError)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:Microsoft.Data.OData.ODataErrorException" /> class with an error message.</summary>
		/// <param name="message">The plain text error message for this exception.</param>
		/// <remarks>
		/// The Error property will be initialized with an empty <see cref="T:Microsoft.Data.OData.ODataError" /> instance.
		/// </remarks>
		// Token: 0x0600125A RID: 4698 RVA: 0x00045198 File Offset: 0x00043398
		public ODataErrorException(string message)
			: this(message, null)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:Microsoft.Data.OData.ODataErrorException" /> class with an error message and an inner exception.</summary>
		/// <param name="message">The plain text error message for this exception.</param>
		/// <param name="innerException">The inner exception that is the cause of this exception to be thrown.</param>
		/// <remarks>
		/// The Error property will be initialized with an empty <see cref="T:Microsoft.Data.OData.ODataError" /> instance.
		/// </remarks>
		// Token: 0x0600125B RID: 4699 RVA: 0x000451A2 File Offset: 0x000433A2
		public ODataErrorException(string message, Exception innerException)
			: this(message, innerException, new ODataError())
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:Microsoft.Data.OData.ODataErrorException" /> class with an <see cref="T:Microsoft.Data.OData.ODataError" /> object.</summary>
		/// <param name="error">The <see cref="T:Microsoft.Data.OData.ODataError" /> instance representing the error read from the payload.</param>
		/// <remarks>
		/// The Message property is initialized to a system-supplied message
		/// that describes the error. This message takes into account the
		/// current system culture.
		/// </remarks>
		// Token: 0x0600125C RID: 4700 RVA: 0x000451B1 File Offset: 0x000433B1
		public ODataErrorException(ODataError error)
			: this(Strings.ODataErrorException_GeneralError, null, error)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:Microsoft.Data.OData.ODataErrorException" /> class with an error message and an <see cref="T:Microsoft.Data.OData.ODataError" /> object.</summary>
		/// <param name="message">The plain text error message for this exception.</param>
		/// <param name="error">The <see cref="T:Microsoft.Data.OData.ODataError" /> instance representing the error read from the payload.</param>
		// Token: 0x0600125D RID: 4701 RVA: 0x000451C0 File Offset: 0x000433C0
		public ODataErrorException(string message, ODataError error)
			: this(message, null, error)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:Microsoft.Data.OData.ODataErrorException" /> class with an error message, an inner exception, and an <see cref="T:Microsoft.Data.OData.ODataError" /> object.</summary>
		/// <param name="message">The plain text error message for this exception.</param>
		/// <param name="innerException">The inner exception that is the cause of this exception to be thrown.</param>
		/// <param name="error">The <see cref="T:Microsoft.Data.OData.ODataError" /> instance representing the error read from the payload.</param>
		// Token: 0x0600125E RID: 4702 RVA: 0x000451E0 File Offset: 0x000433E0
		public ODataErrorException(string message, Exception innerException, ODataError error)
			: base(message, innerException)
		{
			this.state.ODataError = error;
			base.SerializeObjectState += delegate(object exception, SafeSerializationEventArgs eventArgs)
			{
				eventArgs.AddSerializedState(this.state);
			};
		}

		/// <summary>Gets the <see cref="T:Microsoft.Data.OData.ODataError" /> instance representing the error read from the payload.</summary>
		/// <returns>The <see cref="T:Microsoft.Data.OData.ODataError" /> instance representing the error read from the payload.</returns>
		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x0600125F RID: 4703 RVA: 0x0004521A File Offset: 0x0004341A
		public ODataError Error
		{
			get
			{
				return this.state.ODataError;
			}
		}

		/// <summary>The <see cref="T:Microsoft.Data.OData.ODataErrorException.ODataErrorExceptionSafeSerializationState" /> value containing <see cref="T:Microsoft.Data.OData.ODataError" /> instance representing the error
		/// read from the payload.
		/// </summary>
		// Token: 0x040006A3 RID: 1699
		[NonSerialized]
		private ODataErrorException.ODataErrorExceptionSafeSerializationState state;

		/// <summary>
		/// Implement the ISafeSerializationData interface to contain custom exception data in a partially trusted assembly.
		/// Use this interface in post-ORCAS to replace the Exception.GetObjectData method, which is marked with the SecurityCriticalAttribute.
		/// </summary>
		// Token: 0x0200023F RID: 575
		[Serializable]
		private struct ODataErrorExceptionSafeSerializationState : ISafeSerializationData
		{
			/// <summary>
			/// Gets or sets the <see cref="P:Microsoft.Data.OData.ODataErrorException.ODataErrorExceptionSafeSerializationState.ODataError" /> object.
			/// </summary>
			// Token: 0x170003E8 RID: 1000
			// (get) Token: 0x06001261 RID: 4705 RVA: 0x00045227 File Offset: 0x00043427
			// (set) Token: 0x06001262 RID: 4706 RVA: 0x0004522F File Offset: 0x0004342F
			public ODataError ODataError { get; set; }

			/// <summary>
			/// This method is called when deserialization of the exception is complete.
			/// </summary>
			/// <param name="obj">The exception object.</param>
			// Token: 0x06001263 RID: 4707 RVA: 0x00045238 File Offset: 0x00043438
			void ISafeSerializationData.CompleteDeserialization(object obj)
			{
				ODataErrorException ex = obj as ODataErrorException;
				ex.state = this;
			}
		}
	}
}
