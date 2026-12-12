using System;

namespace Org.BouncyCastle.Asn1.Misc
{
	// Token: 0x020000C3 RID: 195
	public class VerisignCzagExtension : DerIA5String
	{
		// Token: 0x0600050D RID: 1293 RVA: 0x000149DC File Offset: 0x000139DC
		public VerisignCzagExtension(DerIA5String str)
			: base(str.GetString())
		{
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x000149F8 File Offset: 0x000139F8
		public override string ToString()
		{
			return "VerisignCzagExtension: " + this.GetString();
		}
	}
}
