using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x0200001D RID: 29
	public class PkiConfirmContent : Asn1Encodable
	{
		// Token: 0x06000094 RID: 148 RVA: 0x00004144 File Offset: 0x00003144
		public static PkiConfirmContent GetInstance(object obj)
		{
			if (obj is PkiConfirmContent)
			{
				return (PkiConfirmContent)obj;
			}
			if (obj is Asn1Null)
			{
				return new PkiConfirmContent();
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000096 RID: 150 RVA: 0x0000419C File Offset: 0x0000319C
		public override Asn1Object ToAsn1Object()
		{
			return DerNull.Instance;
		}
	}
}
