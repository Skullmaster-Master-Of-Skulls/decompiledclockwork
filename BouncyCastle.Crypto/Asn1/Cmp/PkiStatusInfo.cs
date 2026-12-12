using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x0200002A RID: 42
	public class PkiStatusInfo : Asn1Encodable
	{
		// Token: 0x06000100 RID: 256 RVA: 0x000054BC File Offset: 0x000044BC
		public static PkiStatusInfo GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return PkiStatusInfo.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000054D8 File Offset: 0x000044D8
		public static PkiStatusInfo GetInstance(object obj)
		{
			if (obj is PkiStatusInfo)
			{
				return (PkiStatusInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PkiStatusInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00005524 File Offset: 0x00004524
		public PkiStatusInfo(Asn1Sequence seq)
		{
			this.status = DerInteger.GetInstance(seq[0]);
			this.statusString = null;
			this.failInfo = null;
			if (seq.Count > 2)
			{
				this.statusString = PkiFreeText.GetInstance(seq[1]);
				this.failInfo = DerBitString.GetInstance(seq[2]);
				return;
			}
			if (seq.Count > 1)
			{
				object obj = seq[1];
				if (obj is DerBitString)
				{
					this.failInfo = DerBitString.GetInstance(obj);
					return;
				}
				this.statusString = PkiFreeText.GetInstance(obj);
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000055B8 File Offset: 0x000045B8
		public PkiStatusInfo(int status)
		{
			this.status = new DerInteger(status);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000055D8 File Offset: 0x000045D8
		public PkiStatusInfo(int status, PkiFreeText statusString)
		{
			this.status = new DerInteger(status);
			this.statusString = statusString;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00005600 File Offset: 0x00004600
		public PkiStatusInfo(int status, PkiFreeText statusString, PkiFailureInfo failInfo)
		{
			this.status = new DerInteger(status);
			this.statusString = statusString;
			this.failInfo = failInfo;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00005630 File Offset: 0x00004630
		public BigInteger Status
		{
			get
			{
				return this.status.Value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00005648 File Offset: 0x00004648
		public PkiFreeText StatusString
		{
			get
			{
				return this.statusString;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000108 RID: 264 RVA: 0x0000565C File Offset: 0x0000465C
		public DerBitString FailInfo
		{
			get
			{
				return this.failInfo;
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00005670 File Offset: 0x00004670
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.status });
			if (this.statusString != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.statusString });
			}
			if (this.failInfo != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.failInfo });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x040000CA RID: 202
		private DerInteger status;

		// Token: 0x040000CB RID: 203
		private PkiFreeText statusString;

		// Token: 0x040000CC RID: 204
		private DerBitString failInfo;
	}
}
