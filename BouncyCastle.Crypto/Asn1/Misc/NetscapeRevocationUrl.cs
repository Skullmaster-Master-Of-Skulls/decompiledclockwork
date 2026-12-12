using System;

namespace Org.BouncyCastle.Asn1.Misc
{
	// Token: 0x020000C2 RID: 194
	public class NetscapeRevocationUrl : DerIA5String
	{
		// Token: 0x0600050B RID: 1291 RVA: 0x000149A0 File Offset: 0x000139A0
		public NetscapeRevocationUrl(DerIA5String str)
			: base(str.GetString())
		{
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x000149BC File Offset: 0x000139BC
		public override string ToString()
		{
			return "NetscapeRevocationUrl: " + this.GetString();
		}
	}
}
