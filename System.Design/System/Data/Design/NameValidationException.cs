using System;

namespace System.Data.Design
{
	// Token: 0x02000256 RID: 598
	[Serializable]
	internal sealed class NameValidationException : ApplicationException
	{
		// Token: 0x060016EE RID: 5870 RVA: 0x0007606C File Offset: 0x0007426C
		public NameValidationException(string message)
			: base(message)
		{
		}
	}
}
