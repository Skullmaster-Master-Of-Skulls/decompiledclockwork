using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x0200002F RID: 47
	public class ProtectedPart : Asn1Encodable
	{
		// Token: 0x0600011D RID: 285 RVA: 0x00005A7C File Offset: 0x00004A7C
		private ProtectedPart(Asn1Sequence seq)
		{
			this.header = PkiHeader.GetInstance(seq[0]);
			this.body = PkiBody.GetInstance(seq[1]);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00005AB4 File Offset: 0x00004AB4
		public static ProtectedPart GetInstance(object obj)
		{
			if (obj is ProtectedPart)
			{
				return (ProtectedPart)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new ProtectedPart((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00005B00 File Offset: 0x00004B00
		public ProtectedPart(PkiHeader header, PkiBody body)
		{
			this.header = header;
			this.body = body;
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00005B24 File Offset: 0x00004B24
		public virtual PkiHeader Header
		{
			get
			{
				return this.header;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00005B38 File Offset: 0x00004B38
		public virtual PkiBody Body
		{
			get
			{
				return this.body;
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00005B4C File Offset: 0x00004B4C
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.header, this.body });
		}

		// Token: 0x040000D3 RID: 211
		private readonly PkiHeader header;

		// Token: 0x040000D4 RID: 212
		private readonly PkiBody body;
	}
}
