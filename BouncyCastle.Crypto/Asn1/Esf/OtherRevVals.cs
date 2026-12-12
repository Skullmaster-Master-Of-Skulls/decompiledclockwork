using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Esf
{
	// Token: 0x02000096 RID: 150
	public class OtherRevVals : Asn1Encodable
	{
		// Token: 0x06000402 RID: 1026 RVA: 0x00010048 File Offset: 0x0000F048
		public static OtherRevVals GetInstance(object obj)
		{
			if (obj == null || obj is OtherRevVals)
			{
				return (OtherRevVals)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new OtherRevVals((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in 'OtherRevVals' factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00010098 File Offset: 0x0000F098
		private OtherRevVals(Asn1Sequence seq)
		{
			if (seq == null)
			{
				throw new ArgumentNullException("seq");
			}
			if (seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.otherRevValType = (DerObjectIdentifier)seq[0].ToAsn1Object();
			this.otherRevVals = seq[1].ToAsn1Object();
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0001010C File Offset: 0x0000F10C
		public OtherRevVals(DerObjectIdentifier otherRevValType, Asn1Encodable otherRevVals)
		{
			if (otherRevValType == null)
			{
				throw new ArgumentNullException("otherRevValType");
			}
			if (otherRevVals == null)
			{
				throw new ArgumentNullException("otherRevVals");
			}
			this.otherRevValType = otherRevValType;
			this.otherRevVals = otherRevVals.ToAsn1Object();
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00010150 File Offset: 0x0000F150
		public DerObjectIdentifier OtherRevValType
		{
			get
			{
				return this.otherRevValType;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x00010164 File Offset: 0x0000F164
		public Asn1Object OtherRevValsObject
		{
			get
			{
				return this.otherRevVals;
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00010178 File Offset: 0x0000F178
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.otherRevValType, this.otherRevVals });
		}

		// Token: 0x04000252 RID: 594
		private readonly DerObjectIdentifier otherRevValType;

		// Token: 0x04000253 RID: 595
		private readonly Asn1Object otherRevVals;
	}
}
