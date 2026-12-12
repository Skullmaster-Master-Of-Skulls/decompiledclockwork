using System;
using System.Collections;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Smime
{
	// Token: 0x0200011D RID: 285
	public class SmimeCapabilities : Asn1Encodable
	{
		// Token: 0x06000702 RID: 1794 RVA: 0x0001C2B4 File Offset: 0x0001B2B4
		public static SmimeCapabilities GetInstance(object obj)
		{
			if (obj == null || obj is SmimeCapabilities)
			{
				return (SmimeCapabilities)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new SmimeCapabilities((Asn1Sequence)obj);
			}
			if (obj is AttributeX509)
			{
				return new SmimeCapabilities((Asn1Sequence)((AttributeX509)obj).AttrValues[0]);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0001C328 File Offset: 0x0001B328
		public SmimeCapabilities(Asn1Sequence seq)
		{
			this.capabilities = seq;
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x0001C344 File Offset: 0x0001B344
		[Obsolete("Use 'GetCapabilitiesForOid' instead")]
		public ArrayList GetCapabilities(DerObjectIdentifier capability)
		{
			ArrayList arrayList = new ArrayList();
			this.DoGetCapabilitiesForOid(capability, arrayList);
			return arrayList;
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0001C360 File Offset: 0x0001B360
		public IList GetCapabilitiesForOid(DerObjectIdentifier capability)
		{
			IList list = Platform.CreateArrayList();
			this.DoGetCapabilitiesForOid(capability, list);
			return list;
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0001C37C File Offset: 0x0001B37C
		private void DoGetCapabilitiesForOid(DerObjectIdentifier capability, IList list)
		{
			if (capability == null)
			{
				using (IEnumerator enumerator = this.capabilities.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						SmimeCapability instance = SmimeCapability.GetInstance(obj);
						list.Add(instance);
					}
					return;
				}
			}
			foreach (object obj2 in this.capabilities)
			{
				SmimeCapability instance2 = SmimeCapability.GetInstance(obj2);
				if (capability.Equals(instance2.CapabilityID))
				{
					list.Add(instance2);
				}
			}
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0001C45C File Offset: 0x0001B45C
		public override Asn1Object ToAsn1Object()
		{
			return this.capabilities;
		}

		// Token: 0x04000502 RID: 1282
		public static readonly DerObjectIdentifier PreferSignedData = PkcsObjectIdentifiers.PreferSignedData;

		// Token: 0x04000503 RID: 1283
		public static readonly DerObjectIdentifier CannotDecryptAny = PkcsObjectIdentifiers.CannotDecryptAny;

		// Token: 0x04000504 RID: 1284
		public static readonly DerObjectIdentifier SmimeCapabilitesVersions = PkcsObjectIdentifiers.SmimeCapabilitiesVersions;

		// Token: 0x04000505 RID: 1285
		public static readonly DerObjectIdentifier Aes256Cbc = NistObjectIdentifiers.IdAes256Cbc;

		// Token: 0x04000506 RID: 1286
		public static readonly DerObjectIdentifier Aes192Cbc = NistObjectIdentifiers.IdAes192Cbc;

		// Token: 0x04000507 RID: 1287
		public static readonly DerObjectIdentifier Aes128Cbc = NistObjectIdentifiers.IdAes128Cbc;

		// Token: 0x04000508 RID: 1288
		public static readonly DerObjectIdentifier IdeaCbc = new DerObjectIdentifier("1.3.6.1.4.1.188.7.1.1.2");

		// Token: 0x04000509 RID: 1289
		public static readonly DerObjectIdentifier Cast5Cbc = new DerObjectIdentifier("1.2.840.113533.7.66.10");

		// Token: 0x0400050A RID: 1290
		public static readonly DerObjectIdentifier DesCbc = new DerObjectIdentifier("1.3.14.3.2.7");

		// Token: 0x0400050B RID: 1291
		public static readonly DerObjectIdentifier DesEde3Cbc = PkcsObjectIdentifiers.DesEde3Cbc;

		// Token: 0x0400050C RID: 1292
		public static readonly DerObjectIdentifier RC2Cbc = PkcsObjectIdentifiers.RC2Cbc;

		// Token: 0x0400050D RID: 1293
		private Asn1Sequence capabilities;
	}
}
