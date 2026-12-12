using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x02000191 RID: 401
	public class DHValidationParms : Asn1Encodable
	{
		// Token: 0x06000A4C RID: 2636 RVA: 0x0002A20C File Offset: 0x0002920C
		public static DHValidationParms GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return DHValidationParms.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0002A228 File Offset: 0x00029228
		public static DHValidationParms GetInstance(object obj)
		{
			if (obj == null || obj is DHDomainParameters)
			{
				return (DHValidationParms)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new DHValidationParms((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid DHValidationParms: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0002A278 File Offset: 0x00029278
		public DHValidationParms(DerBitString seed, DerInteger pgenCounter)
		{
			if (seed == null)
			{
				throw new ArgumentNullException("seed");
			}
			if (pgenCounter == null)
			{
				throw new ArgumentNullException("pgenCounter");
			}
			this.seed = seed;
			this.pgenCounter = pgenCounter;
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0002A2B8 File Offset: 0x000292B8
		private DHValidationParms(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count, "seq");
			}
			this.seed = DerBitString.GetInstance(seq[0]);
			this.pgenCounter = DerInteger.GetInstance(seq[1]);
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x0002A318 File Offset: 0x00029318
		public DerBitString Seed
		{
			get
			{
				return this.seed;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000A51 RID: 2641 RVA: 0x0002A32C File Offset: 0x0002932C
		public DerInteger PgenCounter
		{
			get
			{
				return this.pgenCounter;
			}
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x0002A340 File Offset: 0x00029340
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.seed, this.pgenCounter });
		}

		// Token: 0x040006F3 RID: 1779
		private readonly DerBitString seed;

		// Token: 0x040006F4 RID: 1780
		private readonly DerInteger pgenCounter;
	}
}
