using System;

namespace Org.BouncyCastle.Security
{
	// Token: 0x020005FB RID: 1531
	[Serializable]
	public class InvalidParameterException : KeyException
	{
		// Token: 0x06003041 RID: 12353 RVA: 0x00104560 File Offset: 0x00103560
		public InvalidParameterException()
		{
		}

		// Token: 0x06003042 RID: 12354 RVA: 0x00104574 File Offset: 0x00103574
		public InvalidParameterException(string message)
			: base(message)
		{
		}

		// Token: 0x06003043 RID: 12355 RVA: 0x00104588 File Offset: 0x00103588
		public InvalidParameterException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
