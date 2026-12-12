using System;
using System.Runtime.Serialization;
using System.Security;

namespace System.Threading
{
	/// <summary>The exception that is thrown when the post-phase action of a <see cref="T:System.Threading.Barrier" /> fails</summary>
	// Token: 0x020003D4 RID: 980
	[global::__DynamicallyInvokable]
	[Serializable]
	public class BarrierPostPhaseException : Exception
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.BarrierPostPhaseException" /> class with a system-supplied message that describes the error.</summary>
		// Token: 0x060025AC RID: 9644 RVA: 0x000AF220 File Offset: 0x000AD420
		[global::__DynamicallyInvokable]
		public BarrierPostPhaseException()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.BarrierPostPhaseException" /> class with the specified inner exception.</summary>
		/// <param name="innerException">The exception that is the cause of the current exception.</param>
		// Token: 0x060025AD RID: 9645 RVA: 0x000AF229 File Offset: 0x000AD429
		[global::__DynamicallyInvokable]
		public BarrierPostPhaseException(Exception innerException)
			: this(null, innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.BarrierPostPhaseException" /> class with a specified message that describes the error.</summary>
		/// <param name="message">The message that describes the exception. The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		// Token: 0x060025AE RID: 9646 RVA: 0x000AF233 File Offset: 0x000AD433
		[global::__DynamicallyInvokable]
		public BarrierPostPhaseException(string message)
			: this(message, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.BarrierPostPhaseException" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The message that describes the exception. The caller of this constructor is required to ensure that this string has been localized for the current system culture.</param>
		/// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter is not <see langword="null" />, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x060025AF RID: 9647 RVA: 0x000AF23D File Offset: 0x000AD43D
		[global::__DynamicallyInvokable]
		public BarrierPostPhaseException(string message, Exception innerException)
			: base((message == null) ? SR.GetString("BarrierPostPhaseException") : message, innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Threading.BarrierPostPhaseException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x060025B0 RID: 9648 RVA: 0x000AF256 File Offset: 0x000AD456
		[SecurityCritical]
		protected BarrierPostPhaseException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
