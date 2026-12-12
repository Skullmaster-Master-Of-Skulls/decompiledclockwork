using System;
using System.Runtime.Serialization;

namespace System.Data
{
	// Token: 0x020001B0 RID: 432
	[Serializable]
	public class SyntaxErrorException : InvalidExpressionException
	{
		// Token: 0x060018BC RID: 6332 RVA: 0x002561B8 File Offset: 0x002555B8
		protected SyntaxErrorException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060018BD RID: 6333 RVA: 0x002561D8 File Offset: 0x002555D8
		public SyntaxErrorException()
		{
		}

		// Token: 0x060018BE RID: 6334 RVA: 0x002561F8 File Offset: 0x002555F8
		public SyntaxErrorException(string s)
			: base(s)
		{
		}

		// Token: 0x060018BF RID: 6335 RVA: 0x00256218 File Offset: 0x00255618
		public SyntaxErrorException(string message, Exception innerException)
			: base(message, innerException)
		{
		}
	}
}
