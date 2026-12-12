using System;
using System.Runtime.Serialization;
using a;

namespace MailBee
{
	/// <summary>
	/// An abstract parent for all exceptions which indicate that the authentication process cannot
	/// proceed under current conditions.
	/// </summary>
	/// <remarks>This kind of exception can be thought of as "nothing to try". For instance, the
	/// account name is not specified, the authentication methods requested by the application
	/// are missing in the server capabilities list, etc.</remarks>
	// Token: 0x0200006A RID: 106
	public abstract class MailBeeLoginNotPossibleException : MailBeeEmailProtocolException, IMailBeeLoginException
	{
		// Token: 0x060003A3 RID: 931 RVA: 0x00008FE1 File Offset: 0x00007FE1
		internal MailBeeLoginNotPossibleException(int A_0, ai A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00008FEB File Offset: 0x00007FEB
		protected MailBeeLoginNotPossibleException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
