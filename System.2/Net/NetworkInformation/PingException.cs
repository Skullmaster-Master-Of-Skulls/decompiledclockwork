using System;
using System.Runtime.Serialization;

namespace System.Net.NetworkInformation
{
	/// <summary>The exception that is thrown when a <see cref="Overload:System.Net.NetworkInformation.Ping.Send" /> or <see cref="Overload:System.Net.NetworkInformation.Ping.SendAsync" /> method calls a method that throws an exception.</summary>
	// Token: 0x020002EB RID: 747
	[Serializable]
	public class PingException : InvalidOperationException
	{
		// Token: 0x06001A3D RID: 6717 RVA: 0x0007F8D1 File Offset: 0x0007DAD1
		internal PingException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.NetworkInformation.PingException" /> class with serialized data.</summary>
		/// <param name="serializationInfo">The object that holds the serialized object data.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that specifies the contextual information about the source or destination for this serialization.</param>
		// Token: 0x06001A3E RID: 6718 RVA: 0x0007F8D9 File Offset: 0x0007DAD9
		protected PingException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.NetworkInformation.PingException" /> class using the specified message.</summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error.</param>
		// Token: 0x06001A3F RID: 6719 RVA: 0x0007F8E3 File Offset: 0x0007DAE3
		public PingException(string message)
			: base(message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.NetworkInformation.PingException" /> class using the specified message and inner exception.</summary>
		/// <param name="message">A <see cref="T:System.String" /> that describes the error.</param>
		/// <param name="innerException">The exception that causes the current exception.</param>
		// Token: 0x06001A40 RID: 6720 RVA: 0x0007F8EC File Offset: 0x0007DAEC
		public PingException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
