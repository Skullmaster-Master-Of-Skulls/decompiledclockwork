using System;
using System.Runtime.Serialization;

namespace System.IO
{
	/// <summary>The exception that is thrown when a data stream is in an invalid format.</summary>
	// Token: 0x020003F8 RID: 1016
	[global::__DynamicallyInvokable]
	[Serializable]
	public sealed class InvalidDataException : SystemException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.IO.InvalidDataException" /> class.</summary>
		// Token: 0x0600263F RID: 9791 RVA: 0x000B0827 File Offset: 0x000AEA27
		[global::__DynamicallyInvokable]
		public InvalidDataException()
			: base(SR.GetString("GenericInvalidData"))
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.InvalidDataException" /> class with a specified error message.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		// Token: 0x06002640 RID: 9792 RVA: 0x000B0839 File Offset: 0x000AEA39
		[global::__DynamicallyInvokable]
		public InvalidDataException(string message)
			: base(message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.InvalidDataException" /> class with a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="innerException">The exception that is the cause of the current exception. If the <paramref name="innerException" /> parameter is not <see langword="null" />, the current exception is raised in a <see langword="catch" /> block that handles the inner exception.</param>
		// Token: 0x06002641 RID: 9793 RVA: 0x000B0842 File Offset: 0x000AEA42
		[global::__DynamicallyInvokable]
		public InvalidDataException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x06002642 RID: 9794 RVA: 0x000B084C File Offset: 0x000AEA4C
		internal InvalidDataException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
