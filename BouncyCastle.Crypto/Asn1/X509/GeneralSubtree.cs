using System;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000160 RID: 352
	public class GeneralSubtree : Asn1Encodable
	{
		// Token: 0x060008C1 RID: 2241 RVA: 0x000236B4 File Offset: 0x000226B4
		private GeneralSubtree(Asn1Sequence seq)
		{
			this.baseName = GeneralName.GetInstance(seq[0]);
			switch (seq.Count)
			{
			case 1:
				return;
			case 2:
			{
				Asn1TaggedObject instance = Asn1TaggedObject.GetInstance(seq[1]);
				switch (instance.TagNo)
				{
				case 0:
					this.minimum = DerInteger.GetInstance(instance, false);
					return;
				case 1:
					this.maximum = DerInteger.GetInstance(instance, false);
					return;
				default:
					throw new ArgumentException("Bad tag number: " + instance.TagNo);
				}
				break;
			}
			case 3:
			{
				Asn1TaggedObject instance2 = Asn1TaggedObject.GetInstance(seq[1]);
				if (instance2.TagNo != 0)
				{
					throw new ArgumentException("Bad tag number for 'minimum': " + instance2.TagNo);
				}
				this.minimum = DerInteger.GetInstance(instance2, false);
				Asn1TaggedObject instance3 = Asn1TaggedObject.GetInstance(seq[2]);
				if (instance3.TagNo != 1)
				{
					throw new ArgumentException("Bad tag number for 'maximum': " + instance3.TagNo);
				}
				this.maximum = DerInteger.GetInstance(instance3, false);
				return;
			}
			default:
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x000237EC File Offset: 0x000227EC
		public GeneralSubtree(GeneralName baseName, BigInteger minimum, BigInteger maximum)
		{
			this.baseName = baseName;
			if (minimum != null)
			{
				this.minimum = new DerInteger(minimum);
			}
			if (maximum != null)
			{
				this.maximum = new DerInteger(maximum);
			}
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x00023824 File Offset: 0x00022824
		public GeneralSubtree(GeneralName baseName)
			: this(baseName, null, null)
		{
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x0002383C File Offset: 0x0002283C
		public static GeneralSubtree GetInstance(Asn1TaggedObject o, bool isExplicit)
		{
			return new GeneralSubtree(Asn1Sequence.GetInstance(o, isExplicit));
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x00023858 File Offset: 0x00022858
		public static GeneralSubtree GetInstance(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			if (obj is GeneralSubtree)
			{
				return (GeneralSubtree)obj;
			}
			return new GeneralSubtree(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060008C6 RID: 2246 RVA: 0x00023884 File Offset: 0x00022884
		public GeneralName Base
		{
			get
			{
				return this.baseName;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x00023898 File Offset: 0x00022898
		public BigInteger Minimum
		{
			get
			{
				if (this.minimum != null)
				{
					return this.minimum.Value;
				}
				return BigInteger.Zero;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x000238C0 File Offset: 0x000228C0
		public BigInteger Maximum
		{
			get
			{
				if (this.maximum != null)
				{
					return this.maximum.Value;
				}
				return null;
			}
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x000238E4 File Offset: 0x000228E4
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.baseName });
			if (this.minimum != null && this.minimum.Value.SignValue != 0)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.minimum)
				});
			}
			if (this.maximum != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, this.maximum)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040005E2 RID: 1506
		private readonly GeneralName baseName;

		// Token: 0x040005E3 RID: 1507
		private readonly DerInteger minimum;

		// Token: 0x040005E4 RID: 1508
		private readonly DerInteger maximum;
	}
}
