using System;
using System.Collections;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Math;

namespace Org.BouncyCastle.Asn1.Icao
{
	// Token: 0x020000AB RID: 171
	public class LdsSecurityObject : Asn1Encodable
	{
		// Token: 0x06000488 RID: 1160 RVA: 0x0001242C File Offset: 0x0001142C
		public static LdsSecurityObject GetInstance(object obj)
		{
			if (obj is LdsSecurityObject)
			{
				return (LdsSecurityObject)obj;
			}
			if (obj != null)
			{
				return new LdsSecurityObject(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00012458 File Offset: 0x00011458
		private LdsSecurityObject(Asn1Sequence seq)
		{
			if (seq == null || seq.Count == 0)
			{
				throw new ArgumentException("null or empty sequence passed.");
			}
			IEnumerator enumerator = seq.GetEnumerator();
			enumerator.MoveNext();
			this.version = DerInteger.GetInstance(enumerator.Current);
			enumerator.MoveNext();
			this.digestAlgorithmIdentifier = AlgorithmIdentifier.GetInstance(enumerator.Current);
			enumerator.MoveNext();
			Asn1Sequence instance = Asn1Sequence.GetInstance(enumerator.Current);
			if (this.version.Value.Equals(BigInteger.One))
			{
				enumerator.MoveNext();
				this.versionInfo = LdsVersionInfo.GetInstance(enumerator.Current);
			}
			this.CheckDatagroupHashSeqSize(instance.Count);
			this.datagroupHash = new DataGroupHash[instance.Count];
			for (int i = 0; i < instance.Count; i++)
			{
				this.datagroupHash[i] = DataGroupHash.GetInstance(instance[i]);
			}
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00012548 File Offset: 0x00011548
		public LdsSecurityObject(AlgorithmIdentifier digestAlgorithmIdentifier, DataGroupHash[] datagroupHash)
		{
			this.version = new DerInteger(0);
			this.digestAlgorithmIdentifier = digestAlgorithmIdentifier;
			this.datagroupHash = datagroupHash;
			this.CheckDatagroupHashSeqSize(datagroupHash.Length);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0001258C File Offset: 0x0001158C
		public LdsSecurityObject(AlgorithmIdentifier digestAlgorithmIdentifier, DataGroupHash[] datagroupHash, LdsVersionInfo versionInfo)
		{
			this.version = new DerInteger(1);
			this.digestAlgorithmIdentifier = digestAlgorithmIdentifier;
			this.datagroupHash = datagroupHash;
			this.versionInfo = versionInfo;
			this.CheckDatagroupHashSeqSize(datagroupHash.Length);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x000125D8 File Offset: 0x000115D8
		private void CheckDatagroupHashSeqSize(int size)
		{
			if (size < 2 || size > 16)
			{
				throw new ArgumentException("wrong size in DataGroupHashValues : not in (2.." + 16 + ")");
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x0001260C File Offset: 0x0001160C
		public BigInteger Version
		{
			get
			{
				return this.version.Value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00012624 File Offset: 0x00011624
		public AlgorithmIdentifier DigestAlgorithmIdentifier
		{
			get
			{
				return this.digestAlgorithmIdentifier;
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00012638 File Offset: 0x00011638
		public DataGroupHash[] GetDatagroupHash()
		{
			return this.datagroupHash;
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x0001264C File Offset: 0x0001164C
		public LdsVersionInfo VersionInfo
		{
			get
			{
				return this.versionInfo;
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00012660 File Offset: 0x00011660
		public override Asn1Object ToAsn1Object()
		{
			DerSequence derSequence = new DerSequence(this.datagroupHash);
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.version, this.digestAlgorithmIdentifier, derSequence });
			if (this.versionInfo != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.versionInfo });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400029F RID: 671
		public const int UBDataGroups = 16;

		// Token: 0x040002A0 RID: 672
		private DerInteger version = new DerInteger(0);

		// Token: 0x040002A1 RID: 673
		private AlgorithmIdentifier digestAlgorithmIdentifier;

		// Token: 0x040002A2 RID: 674
		private DataGroupHash[] datagroupHash;

		// Token: 0x040002A3 RID: 675
		private LdsVersionInfo versionInfo;
	}
}
