using System;
using System.Runtime.Serialization;

namespace System.IO
{
	/// <summary>The exception thrown when the internal buffer overflows.</summary>
	// Token: 0x02000400 RID: 1024
	[Serializable]
	public class InternalBufferOverflowException : SystemException
	{
		/// <summary>Initializes a new default instance of the <see cref="T:System.IO.InternalBufferOverflowException" /> class.</summary>
		// Token: 0x06002686 RID: 9862 RVA: 0x000B17B0 File Offset: 0x000AF9B0
		public InternalBufferOverflowException()
		{
			base.HResult = -2146232059;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.InternalBufferOverflowException" /> class with the error message to be displayed specified.</summary>
		/// <param name="message">The message to be given for the exception.</param>
		// Token: 0x06002687 RID: 9863 RVA: 0x000B17C3 File Offset: 0x000AF9C3
		public InternalBufferOverflowException(string message)
			: base(message)
		{
			base.HResult = -2146232059;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.IO.InternalBufferOverflowException" /> class with the message to be displayed and the generated inner exception specified.</summary>
		/// <param name="message">The message to be given for the exception.</param>
		/// <param name="inner">The inner exception.</param>
		// Token: 0x06002688 RID: 9864 RVA: 0x000B17D7 File Offset: 0x000AF9D7
		public InternalBufferOverflowException(string message, Exception inner)
			: base(message, inner)
		{
			base.HResult = -2146232059;
		}

		/// <summary>Initializes a new, empty instance of the <see cref="T:System.IO.InternalBufferOverflowException" /> class that is serializable using the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> objects.</summary>
		/// <param name="info">The information required to serialize the T:System.IO.InternalBufferOverflowException object.</param>
		/// <param name="context">The source and destination of the serialized stream associated with the T:System.IO.InternalBufferOverflowException object.</param>
		// Token: 0x06002689 RID: 9865 RVA: 0x000B17EC File Offset: 0x000AF9EC
		protected InternalBufferOverflowException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
