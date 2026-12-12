using System;

namespace Org.BouncyCastle.Security
{
	// Token: 0x02000602 RID: 1538
	[Serializable]
	public class SecurityUtilityException : Exception
	{
		// Token: 0x06003086 RID: 12422 RVA: 0x001076C0 File Offset: 0x001066C0
		public SecurityUtilityException()
		{
		}

		// Token: 0x06003087 RID: 12423 RVA: 0x001076D4 File Offset: 0x001066D4
		public SecurityUtilityException(string message)
			: base(message)
		{
		}

		// Token: 0x06003088 RID: 12424 RVA: 0x001076E8 File Offset: 0x001066E8
		public SecurityUtilityException(string message, Exception exception)
			: base(message, exception)
		{
		}
	}
}
