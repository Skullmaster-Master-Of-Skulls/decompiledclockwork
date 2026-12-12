using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200015D RID: 349
	public class ExtendedKeyUsage : Asn1Encodable
	{
		// Token: 0x0600089E RID: 2206 RVA: 0x00022B9C File Offset: 0x00021B9C
		public static ExtendedKeyUsage GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return ExtendedKeyUsage.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x00022BB8 File Offset: 0x00021BB8
		public static ExtendedKeyUsage GetInstance(object obj)
		{
			if (obj is ExtendedKeyUsage)
			{
				return (ExtendedKeyUsage)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new ExtendedKeyUsage((Asn1Sequence)obj);
			}
			if (obj is X509Extension)
			{
				return ExtendedKeyUsage.GetInstance(X509Extension.ConvertValueToObject((X509Extension)obj));
			}
			throw new ArgumentException("Invalid ExtendedKeyUsage: " + Platform.GetTypeName(obj));
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x00022C18 File Offset: 0x00021C18
		private ExtendedKeyUsage(Asn1Sequence seq)
		{
			this.seq = seq;
			foreach (object obj in seq)
			{
				if (!(obj is DerObjectIdentifier))
				{
					throw new ArgumentException("Only DerObjectIdentifier instances allowed in ExtendedKeyUsage.");
				}
				this.usageTable[obj] = obj;
			}
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x00022CA4 File Offset: 0x00021CA4
		public ExtendedKeyUsage(params KeyPurposeID[] usages)
		{
			this.seq = new DerSequence(usages);
			foreach (KeyPurposeID keyPurposeID in usages)
			{
				this.usageTable[keyPurposeID] = keyPurposeID;
			}
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00022CF0 File Offset: 0x00021CF0
		[Obsolete]
		public ExtendedKeyUsage(ArrayList usages)
			: this(usages)
		{
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00022D04 File Offset: 0x00021D04
		public ExtendedKeyUsage(IEnumerable usages)
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			foreach (object obj in usages)
			{
				Asn1Encodable instance = DerObjectIdentifier.GetInstance(obj);
				asn1EncodableVector.Add(new Asn1Encodable[] { instance });
				this.usageTable[instance] = instance;
			}
			this.seq = new DerSequence(asn1EncodableVector);
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x00022DB0 File Offset: 0x00021DB0
		public bool HasKeyPurposeId(KeyPurposeID keyPurposeId)
		{
			return this.usageTable.Contains(keyPurposeId);
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00022DCC File Offset: 0x00021DCC
		[Obsolete("Use 'GetAllUsages'")]
		public ArrayList GetUsages()
		{
			return new ArrayList(this.usageTable.Values);
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00022DEC File Offset: 0x00021DEC
		public IList GetAllUsages()
		{
			return Platform.CreateArrayList(this.usageTable.Values);
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x00022E0C File Offset: 0x00021E0C
		public int Count
		{
			get
			{
				return this.usageTable.Count;
			}
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x00022E24 File Offset: 0x00021E24
		public override Asn1Object ToAsn1Object()
		{
			return this.seq;
		}

		// Token: 0x040005D4 RID: 1492
		internal readonly IDictionary usageTable = Platform.CreateHashtable();

		// Token: 0x040005D5 RID: 1493
		internal readonly Asn1Sequence seq;
	}
}
