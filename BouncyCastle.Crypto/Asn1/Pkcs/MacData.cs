using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000E9 RID: 233
	public class MacData : Asn1Encodable
	{
		// Token: 0x06000608 RID: 1544 RVA: 0x00017DFC File Offset: 0x00016DFC
		public static MacData GetInstance(object obj)
		{
			if (obj is MacData)
			{
				return (MacData)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new MacData((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00017E48 File Offset: 0x00016E48
		private MacData(Asn1Sequence seq)
		{
			this.digInfo = DigestInfo.GetInstance(seq[0]);
			this.salt = ((Asn1OctetString)seq[1]).GetOctets();
			if (seq.Count == 3)
			{
				this.iterationCount = ((DerInteger)seq[2]).Value;
				return;
			}
			this.iterationCount = BigInteger.One;
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00017EB0 File Offset: 0x00016EB0
		public MacData(DigestInfo digInfo, byte[] salt, int iterationCount)
		{
			this.digInfo = digInfo;
			this.salt = (byte[])salt.Clone();
			this.iterationCount = BigInteger.ValueOf((long)iterationCount);
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00017EE8 File Offset: 0x00016EE8
		public DigestInfo Mac
		{
			get
			{
				return this.digInfo;
			}
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00017EFC File Offset: 0x00016EFC
		public byte[] GetSalt()
		{
			return (byte[])this.salt.Clone();
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x00017F1C File Offset: 0x00016F1C
		public BigInteger IterationCount
		{
			get
			{
				return this.iterationCount;
			}
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00017F30 File Offset: 0x00016F30
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				this.digInfo,
				new DerOctetString(this.salt)
			});
			if (!this.iterationCount.Equals(BigInteger.One))
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerInteger(this.iterationCount)
				});
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040003C1 RID: 961
		internal DigestInfo digInfo;

		// Token: 0x040003C2 RID: 962
		internal byte[] salt;

		// Token: 0x040003C3 RID: 963
		internal BigInteger iterationCount;
	}
}
