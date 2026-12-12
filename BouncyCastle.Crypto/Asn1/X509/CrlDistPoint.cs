using System;
using System.Text;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000155 RID: 341
	public class CrlDistPoint : Asn1Encodable
	{
		// Token: 0x06000867 RID: 2151 RVA: 0x00021FDC File Offset: 0x00020FDC
		public static CrlDistPoint GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return CrlDistPoint.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000868 RID: 2152 RVA: 0x00021FF8 File Offset: 0x00020FF8
		public static CrlDistPoint GetInstance(object obj)
		{
			if (obj is CrlDistPoint || obj == null)
			{
				return (CrlDistPoint)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CrlDistPoint((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x00022048 File Offset: 0x00021048
		private CrlDistPoint(Asn1Sequence seq)
		{
			this.seq = seq;
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00022064 File Offset: 0x00021064
		public CrlDistPoint(DistributionPoint[] points)
		{
			this.seq = new DerSequence(points);
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00022084 File Offset: 0x00021084
		public DistributionPoint[] GetDistributionPoints()
		{
			DistributionPoint[] array = new DistributionPoint[this.seq.Count];
			for (int num = 0; num != this.seq.Count; num++)
			{
				array[num] = DistributionPoint.GetInstance(this.seq[num]);
			}
			return array;
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x000220D0 File Offset: 0x000210D0
		public override Asn1Object ToAsn1Object()
		{
			return this.seq;
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x000220E4 File Offset: 0x000210E4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string newLine = Platform.NewLine;
			stringBuilder.Append("CRLDistPoint:");
			stringBuilder.Append(newLine);
			DistributionPoint[] distributionPoints = this.GetDistributionPoints();
			for (int num = 0; num != distributionPoints.Length; num++)
			{
				stringBuilder.Append("    ");
				stringBuilder.Append(distributionPoints[num]);
				stringBuilder.Append(newLine);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040005B5 RID: 1461
		internal readonly Asn1Sequence seq;
	}
}
