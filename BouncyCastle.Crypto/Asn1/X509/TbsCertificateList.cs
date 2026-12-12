using System;
using System.Collections;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200017B RID: 379
	public class TbsCertificateList : Asn1Encodable
	{
		// Token: 0x0600097D RID: 2429 RVA: 0x00026284 File Offset: 0x00025284
		public static TbsCertificateList GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return TbsCertificateList.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x000262A0 File Offset: 0x000252A0
		public static TbsCertificateList GetInstance(object obj)
		{
			TbsCertificateList tbsCertificateList = obj as TbsCertificateList;
			if (obj == null || tbsCertificateList != null)
			{
				return tbsCertificateList;
			}
			if (obj is Asn1Sequence)
			{
				return new TbsCertificateList((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x000262EC File Offset: 0x000252EC
		internal TbsCertificateList(Asn1Sequence seq)
		{
			if (seq.Count < 3 || seq.Count > 7)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			int num = 0;
			this.seq = seq;
			if (seq[num] is DerInteger)
			{
				this.version = DerInteger.GetInstance(seq[num++]);
			}
			else
			{
				this.version = new DerInteger(0);
			}
			this.signature = AlgorithmIdentifier.GetInstance(seq[num++]);
			this.issuer = X509Name.GetInstance(seq[num++]);
			this.thisUpdate = Time.GetInstance(seq[num++]);
			if (num < seq.Count && (seq[num] is DerUtcTime || seq[num] is DerGeneralizedTime || seq[num] is Time))
			{
				this.nextUpdate = Time.GetInstance(seq[num++]);
			}
			if (num < seq.Count && !(seq[num] is DerTaggedObject))
			{
				this.revokedCertificates = Asn1Sequence.GetInstance(seq[num++]);
			}
			if (num < seq.Count && seq[num] is DerTaggedObject)
			{
				this.crlExtensions = X509Extensions.GetInstance(seq[num]);
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x00026448 File Offset: 0x00025448
		public int Version
		{
			get
			{
				return this.version.Value.IntValue + 1;
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000981 RID: 2433 RVA: 0x00026468 File Offset: 0x00025468
		public DerInteger VersionNumber
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x0002647C File Offset: 0x0002547C
		public AlgorithmIdentifier Signature
		{
			get
			{
				return this.signature;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000983 RID: 2435 RVA: 0x00026490 File Offset: 0x00025490
		public X509Name Issuer
		{
			get
			{
				return this.issuer;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x000264A4 File Offset: 0x000254A4
		public Time ThisUpdate
		{
			get
			{
				return this.thisUpdate;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x000264B8 File Offset: 0x000254B8
		public Time NextUpdate
		{
			get
			{
				return this.nextUpdate;
			}
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x000264CC File Offset: 0x000254CC
		public CrlEntry[] GetRevokedCertificates()
		{
			if (this.revokedCertificates == null)
			{
				return new CrlEntry[0];
			}
			CrlEntry[] array = new CrlEntry[this.revokedCertificates.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new CrlEntry(Asn1Sequence.GetInstance(this.revokedCertificates[i]));
			}
			return array;
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00026524 File Offset: 0x00025524
		public IEnumerable GetRevokedCertificateEnumeration()
		{
			if (this.revokedCertificates == null)
			{
				return EmptyEnumerable.Instance;
			}
			return new TbsCertificateList.RevokedCertificatesEnumeration(this.revokedCertificates);
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x0002654C File Offset: 0x0002554C
		public X509Extensions Extensions
		{
			get
			{
				return this.crlExtensions;
			}
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00026560 File Offset: 0x00025560
		public override Asn1Object ToAsn1Object()
		{
			return this.seq;
		}

		// Token: 0x0400064B RID: 1611
		internal Asn1Sequence seq;

		// Token: 0x0400064C RID: 1612
		internal DerInteger version;

		// Token: 0x0400064D RID: 1613
		internal AlgorithmIdentifier signature;

		// Token: 0x0400064E RID: 1614
		internal X509Name issuer;

		// Token: 0x0400064F RID: 1615
		internal Time thisUpdate;

		// Token: 0x04000650 RID: 1616
		internal Time nextUpdate;

		// Token: 0x04000651 RID: 1617
		internal Asn1Sequence revokedCertificates;

		// Token: 0x04000652 RID: 1618
		internal X509Extensions crlExtensions;

		// Token: 0x0200017C RID: 380
		private class RevokedCertificatesEnumeration : IEnumerable
		{
			// Token: 0x0600098A RID: 2442 RVA: 0x00026574 File Offset: 0x00025574
			internal RevokedCertificatesEnumeration(IEnumerable en)
			{
				this.en = en;
			}

			// Token: 0x0600098B RID: 2443 RVA: 0x00026590 File Offset: 0x00025590
			public IEnumerator GetEnumerator()
			{
				return new TbsCertificateList.RevokedCertificatesEnumeration.RevokedCertificatesEnumerator(this.en.GetEnumerator());
			}

			// Token: 0x04000653 RID: 1619
			private readonly IEnumerable en;

			// Token: 0x0200017D RID: 381
			private class RevokedCertificatesEnumerator : IEnumerator
			{
				// Token: 0x0600098C RID: 2444 RVA: 0x000265B0 File Offset: 0x000255B0
				internal RevokedCertificatesEnumerator(IEnumerator e)
				{
					this.e = e;
				}

				// Token: 0x0600098D RID: 2445 RVA: 0x000265CC File Offset: 0x000255CC
				public bool MoveNext()
				{
					return this.e.MoveNext();
				}

				// Token: 0x0600098E RID: 2446 RVA: 0x000265E4 File Offset: 0x000255E4
				public void Reset()
				{
					this.e.Reset();
				}

				// Token: 0x1700026E RID: 622
				// (get) Token: 0x0600098F RID: 2447 RVA: 0x000265FC File Offset: 0x000255FC
				public object Current
				{
					get
					{
						return new CrlEntry(Asn1Sequence.GetInstance(this.e.Current));
					}
				}

				// Token: 0x04000654 RID: 1620
				private readonly IEnumerator e;
			}
		}
	}
}
