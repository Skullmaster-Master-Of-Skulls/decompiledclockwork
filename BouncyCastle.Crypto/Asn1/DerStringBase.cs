using System;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x02000020 RID: 32
	public abstract class DerStringBase : Asn1Object, IAsn1String
	{
		// Token: 0x060000A2 RID: 162
		public abstract string GetString();

		// Token: 0x060000A3 RID: 163 RVA: 0x000042C0 File Offset: 0x000032C0
		public override string ToString()
		{
			return this.GetString();
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000042D4 File Offset: 0x000032D4
		protected override int Asn1GetHashCode()
		{
			return this.GetString().GetHashCode();
		}
	}
}
