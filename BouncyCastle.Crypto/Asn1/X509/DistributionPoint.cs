using System;
using System.Text;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200015A RID: 346
	public class DistributionPoint : Asn1Encodable
	{
		// Token: 0x06000882 RID: 2178 RVA: 0x00022528 File Offset: 0x00021528
		public static DistributionPoint GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return DistributionPoint.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00022544 File Offset: 0x00021544
		public static DistributionPoint GetInstance(object obj)
		{
			if (obj == null || obj is DistributionPoint)
			{
				return (DistributionPoint)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new DistributionPoint((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid DistributionPoint: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0002258C File Offset: 0x0002158C
		private DistributionPoint(Asn1Sequence seq)
		{
			for (int num = 0; num != seq.Count; num++)
			{
				Asn1TaggedObject instance = Asn1TaggedObject.GetInstance(seq[num]);
				switch (instance.TagNo)
				{
				case 0:
					this.distributionPoint = DistributionPointName.GetInstance(instance, true);
					break;
				case 1:
					this.reasons = new ReasonFlags(DerBitString.GetInstance(instance, false));
					break;
				case 2:
					this.cRLIssuer = GeneralNames.GetInstance(instance, false);
					break;
				}
			}
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x00022608 File Offset: 0x00021608
		public DistributionPoint(DistributionPointName distributionPointName, ReasonFlags reasons, GeneralNames crlIssuer)
		{
			this.distributionPoint = distributionPointName;
			this.reasons = reasons;
			this.cRLIssuer = crlIssuer;
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x00022630 File Offset: 0x00021630
		public DistributionPointName DistributionPointName
		{
			get
			{
				return this.distributionPoint;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x00022644 File Offset: 0x00021644
		public ReasonFlags Reasons
		{
			get
			{
				return this.reasons;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x00022658 File Offset: 0x00021658
		public GeneralNames CrlIssuer
		{
			get
			{
				return this.cRLIssuer;
			}
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0002266C File Offset: 0x0002166C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.distributionPoint != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(0, this.distributionPoint)
				});
			}
			if (this.reasons != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 1, this.reasons)
				});
			}
			if (this.cRLIssuer != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 2, this.cRLIssuer)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x000226FC File Offset: 0x000216FC
		public override string ToString()
		{
			string newLine = Platform.NewLine;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DistributionPoint: [");
			stringBuilder.Append(newLine);
			if (this.distributionPoint != null)
			{
				this.appendObject(stringBuilder, newLine, "distributionPoint", this.distributionPoint.ToString());
			}
			if (this.reasons != null)
			{
				this.appendObject(stringBuilder, newLine, "reasons", this.reasons.ToString());
			}
			if (this.cRLIssuer != null)
			{
				this.appendObject(stringBuilder, newLine, "cRLIssuer", this.cRLIssuer.ToString());
			}
			stringBuilder.Append("]");
			stringBuilder.Append(newLine);
			return stringBuilder.ToString();
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x000227A4 File Offset: 0x000217A4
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

		// Token: 0x040005CA RID: 1482
		internal readonly DistributionPointName distributionPoint;

		// Token: 0x040005CB RID: 1483
		internal readonly ReasonFlags reasons;

		// Token: 0x040005CC RID: 1484
		internal readonly GeneralNames cRLIssuer;
	}
}
