using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x0200001B RID: 27
	public class PbmParameter : Asn1Encodable
	{
		// Token: 0x06000084 RID: 132 RVA: 0x00003D64 File Offset: 0x00002D64
		private PbmParameter(Asn1Sequence seq)
		{
			this.salt = Asn1OctetString.GetInstance(seq[0]);
			this.owf = AlgorithmIdentifier.GetInstance(seq[1]);
			this.iterationCount = DerInteger.GetInstance(seq[2]);
			this.mac = AlgorithmIdentifier.GetInstance(seq[3]);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003DC0 File Offset: 0x00002DC0
		public static PbmParameter GetInstance(object obj)
		{
			if (obj is PbmParameter)
			{
				return (PbmParameter)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PbmParameter((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00003E0C File Offset: 0x00002E0C
		public PbmParameter(byte[] salt, AlgorithmIdentifier owf, int iterationCount, AlgorithmIdentifier mac)
			: this(new DerOctetString(salt), owf, new DerInteger(iterationCount), mac)
		{
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00003E30 File Offset: 0x00002E30
		public PbmParameter(Asn1OctetString salt, AlgorithmIdentifier owf, DerInteger iterationCount, AlgorithmIdentifier mac)
		{
			this.salt = salt;
			this.owf = owf;
			this.iterationCount = iterationCount;
			this.mac = mac;
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00003E60 File Offset: 0x00002E60
		public virtual Asn1OctetString Salt
		{
			get
			{
				return this.salt;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00003E74 File Offset: 0x00002E74
		public virtual AlgorithmIdentifier Owf
		{
			get
			{
				return this.owf;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00003E88 File Offset: 0x00002E88
		public virtual DerInteger IterationCount
		{
			get
			{
				return this.iterationCount;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00003E9C File Offset: 0x00002E9C
		public virtual AlgorithmIdentifier Mac
		{
			get
			{
				return this.mac;
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00003EB0 File Offset: 0x00002EB0
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.salt, this.owf, this.iterationCount, this.mac });
		}

		// Token: 0x0400005A RID: 90
		private Asn1OctetString salt;

		// Token: 0x0400005B RID: 91
		private AlgorithmIdentifier owf;

		// Token: 0x0400005C RID: 92
		private DerInteger iterationCount;

		// Token: 0x0400005D RID: 93
		private AlgorithmIdentifier mac;
	}
}
