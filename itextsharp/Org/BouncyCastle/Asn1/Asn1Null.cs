using System;

namespace Org.BouncyCastle.Asn1
{
	/// A Null object.
	// Token: 0x020000B4 RID: 180
	public abstract class Asn1Null : Asn1Object
	{
		// Token: 0x0600059D RID: 1437 RVA: 0x0001CF85 File Offset: 0x0001BF85
		internal Asn1Null()
		{
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0001CF8D File Offset: 0x0001BF8D
		public override string ToString()
		{
			return "NULL";
		}
	}
}
