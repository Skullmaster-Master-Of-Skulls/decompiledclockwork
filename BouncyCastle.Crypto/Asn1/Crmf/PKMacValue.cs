using System;
using Org.BouncyCastle.Asn1.Cmp;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x02000074 RID: 116
	public class PKMacValue : Asn1Encodable
	{
		// Token: 0x0600032D RID: 813 RVA: 0x0000CA78 File Offset: 0x0000BA78
		private PKMacValue(Asn1Sequence seq)
		{
			this.algID = AlgorithmIdentifier.GetInstance(seq[0]);
			this.macValue = DerBitString.GetInstance(seq[1]);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0000CAB0 File Offset: 0x0000BAB0
		public static PKMacValue GetInstance(object obj)
		{
			if (obj is PKMacValue)
			{
				return (PKMacValue)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PKMacValue((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0000CAFC File Offset: 0x0000BAFC
		public static PKMacValue GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return PKMacValue.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000CB18 File Offset: 0x0000BB18
		public PKMacValue(PbmParameter pbmParams, DerBitString macValue)
			: this(new AlgorithmIdentifier(CmpObjectIdentifiers.passwordBasedMac, pbmParams), macValue)
		{
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0000CB38 File Offset: 0x0000BB38
		public PKMacValue(AlgorithmIdentifier algID, DerBitString macValue)
		{
			this.algID = algID;
			this.macValue = macValue;
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0000CB5C File Offset: 0x0000BB5C
		public virtual AlgorithmIdentifier AlgID
		{
			get
			{
				return this.algID;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000333 RID: 819 RVA: 0x0000CB70 File Offset: 0x0000BB70
		public virtual DerBitString MacValue
		{
			get
			{
				return this.macValue;
			}
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000CB84 File Offset: 0x0000BB84
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.algID, this.macValue });
		}

		// Token: 0x040001C3 RID: 451
		private readonly AlgorithmIdentifier algID;

		// Token: 0x040001C4 RID: 452
		private readonly DerBitString macValue;
	}
}
