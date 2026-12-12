using System;
using System.Text;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000164 RID: 356
	public class IssuingDistributionPoint : Asn1Encodable
	{
		// Token: 0x060008E4 RID: 2276 RVA: 0x000240D8 File Offset: 0x000230D8
		public static IssuingDistributionPoint GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return IssuingDistributionPoint.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x000240F4 File Offset: 0x000230F4
		public static IssuingDistributionPoint GetInstance(object obj)
		{
			if (obj == null || obj is IssuingDistributionPoint)
			{
				return (IssuingDistributionPoint)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new IssuingDistributionPoint((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x00024144 File Offset: 0x00023144
		public IssuingDistributionPoint(DistributionPointName distributionPoint, bool onlyContainsUserCerts, bool onlyContainsCACerts, ReasonFlags onlySomeReasons, bool indirectCRL, bool onlyContainsAttributeCerts)
		{
			this._distributionPoint = distributionPoint;
			this._indirectCRL = indirectCRL;
			this._onlyContainsAttributeCerts = onlyContainsAttributeCerts;
			this._onlyContainsCACerts = onlyContainsCACerts;
			this._onlyContainsUserCerts = onlyContainsUserCerts;
			this._onlySomeReasons = onlySomeReasons;
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (distributionPoint != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 0, distributionPoint)
				});
			}
			if (onlyContainsUserCerts)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, DerBoolean.True)
				});
			}
			if (onlyContainsCACerts)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 2, DerBoolean.True)
				});
			}
			if (onlySomeReasons != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 3, onlySomeReasons)
				});
			}
			if (indirectCRL)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 4, DerBoolean.True)
				});
			}
			if (onlyContainsAttributeCerts)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 5, DerBoolean.True)
				});
			}
			this.seq = new DerSequence(asn1EncodableVector);
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x00024258 File Offset: 0x00023258
		private IssuingDistributionPoint(Asn1Sequence seq)
		{
			this.seq = seq;
			for (int num = 0; num != seq.Count; num++)
			{
				Asn1TaggedObject instance = Asn1TaggedObject.GetInstance(seq[num]);
				switch (instance.TagNo)
				{
				case 0:
					this._distributionPoint = DistributionPointName.GetInstance(instance, true);
					break;
				case 1:
					this._onlyContainsUserCerts = DerBoolean.GetInstance(instance, false).IsTrue;
					break;
				case 2:
					this._onlyContainsCACerts = DerBoolean.GetInstance(instance, false).IsTrue;
					break;
				case 3:
					this._onlySomeReasons = new ReasonFlags(DerBitString.GetInstance(instance, false));
					break;
				case 4:
					this._indirectCRL = DerBoolean.GetInstance(instance, false).IsTrue;
					break;
				case 5:
					this._onlyContainsAttributeCerts = DerBoolean.GetInstance(instance, false).IsTrue;
					break;
				default:
					throw new ArgumentException("unknown tag in IssuingDistributionPoint");
				}
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x0002433C File Offset: 0x0002333C
		public bool OnlyContainsUserCerts
		{
			get
			{
				return this._onlyContainsUserCerts;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x00024350 File Offset: 0x00023350
		public bool OnlyContainsCACerts
		{
			get
			{
				return this._onlyContainsCACerts;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060008EA RID: 2282 RVA: 0x00024364 File Offset: 0x00023364
		public bool IsIndirectCrl
		{
			get
			{
				return this._indirectCRL;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x00024378 File Offset: 0x00023378
		public bool OnlyContainsAttributeCerts
		{
			get
			{
				return this._onlyContainsAttributeCerts;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060008EC RID: 2284 RVA: 0x0002438C File Offset: 0x0002338C
		public DistributionPointName DistributionPoint
		{
			get
			{
				return this._distributionPoint;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x000243A0 File Offset: 0x000233A0
		public ReasonFlags OnlySomeReasons
		{
			get
			{
				return this._onlySomeReasons;
			}
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x000243B4 File Offset: 0x000233B4
		public override Asn1Object ToAsn1Object()
		{
			return this.seq;
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x000243C8 File Offset: 0x000233C8
		public override string ToString()
		{
			string newLine = Platform.NewLine;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("IssuingDistributionPoint: [");
			stringBuilder.Append(newLine);
			if (this._distributionPoint != null)
			{
				this.appendObject(stringBuilder, newLine, "distributionPoint", this._distributionPoint.ToString());
			}
			if (this._onlyContainsUserCerts)
			{
				this.appendObject(stringBuilder, newLine, "onlyContainsUserCerts", this._onlyContainsUserCerts.ToString());
			}
			if (this._onlyContainsCACerts)
			{
				this.appendObject(stringBuilder, newLine, "onlyContainsCACerts", this._onlyContainsCACerts.ToString());
			}
			if (this._onlySomeReasons != null)
			{
				this.appendObject(stringBuilder, newLine, "onlySomeReasons", this._onlySomeReasons.ToString());
			}
			if (this._onlyContainsAttributeCerts)
			{
				this.appendObject(stringBuilder, newLine, "onlyContainsAttributeCerts", this._onlyContainsAttributeCerts.ToString());
			}
			if (this._indirectCRL)
			{
				this.appendObject(stringBuilder, newLine, "indirectCRL", this._indirectCRL.ToString());
			}
			stringBuilder.Append("]");
			stringBuilder.Append(newLine);
			return stringBuilder.ToString();
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x000244DC File Offset: 0x000234DC
		private void appendObject(StringBuilder buf, string sep, string name, string val)
		{
			string text = "    ";
			buf.Append(text);
			buf.Append(name);
			buf.Append(":");
			buf.Append(sep);
			buf.Append(text);
			buf.Append(text);
			buf.Append(val);
			buf.Append(sep);
		}

		// Token: 0x040005F2 RID: 1522
		private readonly DistributionPointName _distributionPoint;

		// Token: 0x040005F3 RID: 1523
		private readonly bool _onlyContainsUserCerts;

		// Token: 0x040005F4 RID: 1524
		private readonly bool _onlyContainsCACerts;

		// Token: 0x040005F5 RID: 1525
		private readonly ReasonFlags _onlySomeReasons;

		// Token: 0x040005F6 RID: 1526
		private readonly bool _indirectCRL;

		// Token: 0x040005F7 RID: 1527
		private readonly bool _onlyContainsAttributeCerts;

		// Token: 0x040005F8 RID: 1528
		private readonly Asn1Sequence seq;
	}
}
