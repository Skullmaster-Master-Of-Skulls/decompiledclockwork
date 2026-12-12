using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x02000095 RID: 149
	public class OtherRevRefs : Asn1Encodable
	{
		// Token: 0x060003FC RID: 1020 RVA: 0x0000FEEC File Offset: 0x0000EEEC
		public static OtherRevRefs GetInstance(object obj)
		{
			if (obj == null || obj is OtherRevRefs)
			{
				return (OtherRevRefs)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new OtherRevRefs((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'OtherRevRefs' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0000FF3C File Offset: 0x0000EF3C
		private OtherRevRefs(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			if (seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.otherRevRefType = (DerObjectIdentifier)seq[0].ToAsn1Object();
			this.otherRevRefs = seq[1].ToAsn1Object();
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0000FFB0 File Offset: 0x0000EFB0
		public OtherRevRefs(DerObjectIdentifier otherRevRefType, Asn1Encodable otherRevRefs)
		{
			if (otherRevRefType == null)
			{
				throw new ArgumentNullException("otherRevRefType");
			}
			if (otherRevRefs == null)
			{
				throw new ArgumentNullException("otherRevRefs");
			}
			this.otherRevRefType = otherRevRefType;
			this.otherRevRefs = otherRevRefs.ToAsn1Object();
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x0000FFF4 File Offset: 0x0000EFF4
		public DerObjectIdentifier OtherRevRefType
		{
			get
			{
				return this.otherRevRefType;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x00010008 File Offset: 0x0000F008
		public Asn1Object OtherRevRefsObject
		{
			get
			{
				return this.otherRevRefs;
			}
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0001001C File Offset: 0x0000F01C
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.otherRevRefType, this.otherRevRefs });
		}

		// Token: 0x04000250 RID: 592
		private readonly DerObjectIdentifier otherRevRefType;

		// Token: 0x04000251 RID: 593
		private readonly Asn1Object otherRevRefs;
	}
}
