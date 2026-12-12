using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x020000CA RID: 202
	public class CertStatus : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x06000537 RID: 1335 RVA: 0x000154D0 File Offset: 0x000144D0
		public CertStatus()
		{
			this.tagNo = 0;
			this.value = DerNull.Instance;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x000154F8 File Offset: 0x000144F8
		public CertStatus(RevokedInfo info)
		{
			this.tagNo = 1;
			this.value = info;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0001551C File Offset: 0x0001451C
		public CertStatus(int tagNo, Asn1Encodable value)
		{
			this.tagNo = tagNo;
			this.value = value;
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00015540 File Offset: 0x00014540
		public CertStatus(Asn1TaggedObject choice)
		{
			this.tagNo = choice.TagNo;
			switch (choice.TagNo)
			{
			case 0:
			case 2:
				this.value = DerNull.Instance;
				return;
			case 1:
				this.value = RevokedInfo.GetInstance(choice, false);
				return;
			default:
				return;
			}
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00015594 File Offset: 0x00014594
		public static CertStatus GetInstance(object obj)
		{
			if (obj == null || obj is CertStatus)
			{
				return (CertStatus)obj;
			}
			if (obj is Asn1TaggedObject)
			{
				return new CertStatus((Asn1TaggedObject)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x000155E4 File Offset: 0x000145E4
		public int TagNo
		{
			get
			{
				return this.tagNo;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x000155F8 File Offset: 0x000145F8
		public Asn1Encodable Status
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0001560C File Offset: 0x0001460C
		public override Asn1Object ToAsn1Object()
		{
			return new DerTaggedObject(false, this.tagNo, this.value);
		}

		// Token: 0x04000363 RID: 867
		private readonly int tagNo;

		// Token: 0x04000364 RID: 868
		private readonly Asn1Encodable value;
	}
}
