using System;
using System.Collections;
using Org.BouncyCastle.Asn1.Anssi;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Sec;
using Org.BouncyCastle.Asn1.TeleTrust;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Asn1.X9
{
	// Token: 0x02000192 RID: 402
	public class ECNamedCurveTable
	{
		// Token: 0x06000A53 RID: 2643 RVA: 0x0002A36C File Offset: 0x0002936C
		public static X9ECParameters GetByName(string name)
		{
			X9ECParameters x9ECParameters = X962NamedCurves.GetByName(name);
			if (x9ECParameters == null)
			{
				x9ECParameters = SecNamedCurves.GetByName(name);
			}
			if (x9ECParameters == null)
			{
				x9ECParameters = NistNamedCurves.GetByName(name);
			}
			if (x9ECParameters == null)
			{
				x9ECParameters = TeleTrusTNamedCurves.GetByName(name);
			}
			if (x9ECParameters == null)
			{
				x9ECParameters = AnssiNamedCurves.GetByName(name);
			}
			return x9ECParameters;
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x0002A3AC File Offset: 0x000293AC
		public static string GetName(DerObjectIdentifier oid)
		{
			string text = X962NamedCurves.GetName(oid);
			if (text == null)
			{
				text = SecNamedCurves.GetName(oid);
			}
			if (text == null)
			{
				text = NistNamedCurves.GetName(oid);
			}
			if (text == null)
			{
				text = TeleTrusTNamedCurves.GetName(oid);
			}
			if (text == null)
			{
				text = AnssiNamedCurves.GetName(oid);
			}
			return text;
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x0002A3EC File Offset: 0x000293EC
		public static DerObjectIdentifier GetOid(string name)
		{
			DerObjectIdentifier derObjectIdentifier = X962NamedCurves.GetOid(name);
			if (derObjectIdentifier == null)
			{
				derObjectIdentifier = SecNamedCurves.GetOid(name);
			}
			if (derObjectIdentifier == null)
			{
				derObjectIdentifier = NistNamedCurves.GetOid(name);
			}
			if (derObjectIdentifier == null)
			{
				derObjectIdentifier = TeleTrusTNamedCurves.GetOid(name);
			}
			if (derObjectIdentifier == null)
			{
				derObjectIdentifier = AnssiNamedCurves.GetOid(name);
			}
			return derObjectIdentifier;
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x0002A42C File Offset: 0x0002942C
		public static X9ECParameters GetByOid(DerObjectIdentifier oid)
		{
			X9ECParameters x9ECParameters = X962NamedCurves.GetByOid(oid);
			if (x9ECParameters == null)
			{
				x9ECParameters = SecNamedCurves.GetByOid(oid);
			}
			if (x9ECParameters == null)
			{
				x9ECParameters = TeleTrusTNamedCurves.GetByOid(oid);
			}
			if (x9ECParameters == null)
			{
				x9ECParameters = AnssiNamedCurves.GetByOid(oid);
			}
			return x9ECParameters;
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x0002A460 File Offset: 0x00029460
		public static IEnumerable Names
		{
			get
			{
				IList list = Platform.CreateArrayList();
				CollectionUtilities.AddRange(list, X962NamedCurves.Names);
				CollectionUtilities.AddRange(list, SecNamedCurves.Names);
				CollectionUtilities.AddRange(list, NistNamedCurves.Names);
				CollectionUtilities.AddRange(list, TeleTrusTNamedCurves.Names);
				CollectionUtilities.AddRange(list, AnssiNamedCurves.Names);
				return list;
			}
		}
	}
}
