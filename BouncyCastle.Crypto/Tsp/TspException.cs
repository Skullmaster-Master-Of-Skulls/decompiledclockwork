using System;

namespace Org.BouncyCastle.Tsp
{
	// Token: 0x02000613 RID: 1555
	[Serializable]
	public class TspException : Exception
	{
		// Token: 0x06003102 RID: 12546 RVA: 0x0010A934 File Offset: 0x00109934
		public TspException()
		{
		}

		// Token: 0x06003103 RID: 12547 RVA: 0x0010A948 File Offset: 0x00109948
		public TspException(string message)
			: base(message)
		{
		}

		// Token: 0x06003104 RID: 12548 RVA: 0x0010A95C File Offset: 0x0010995C
		public TspException(string message, Exception e)
			: base(message, e)
		{
		}
	}
}
