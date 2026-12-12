using System;
using System.Runtime.Serialization;
using a;

namespace MailBee.EwsMail
{
	/// <summary>
	/// The exception that is thrown when Managed EWS API layer throws an exception.
	/// </summary>
	/// <remarks>This is wrapper for exceptions thrown by EWS Managed API. You can access the original exception via <see cref="P:System.Exception.InnerException" /> property.
	/// <see cref="P:MailBee.MailBeeException.ErrorCode" /> can be either <see cref="F:MailBee.ErrorCodes.EwsLocalException" /> (denoting that exception is caused by a client) or 
	/// <see cref="F:MailBee.ErrorCodes.EwsRemoteException" /> (denoting an error reported by the MS Exchange server).</remarks>
	// Token: 0x02000523 RID: 1315
	[Serializable]
	public class MailBeeEwsException : MailBeeEmailProtocolException
	{
		// Token: 0x06002B42 RID: 11074 RVA: 0x000CC559 File Offset: 0x000CB559
		internal MailBeeEwsException(int A_0, Exception A_1, ai A_2)
			: base(A_0, A_1, A_2)
		{
		}

		// Token: 0x06002B43 RID: 11075 RVA: 0x000CC564 File Offset: 0x000CB564
		protected MailBeeEwsException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
