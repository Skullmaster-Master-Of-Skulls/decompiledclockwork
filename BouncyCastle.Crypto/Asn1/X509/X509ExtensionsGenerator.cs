using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200018B RID: 395
	public class X509ExtensionsGenerator
	{
		// Token: 0x06000A11 RID: 2577 RVA: 0x00028434 File Offset: 0x00027434
		public void Reset()
		{
			this.extensions = Platform.CreateHashtable();
			this.extOrdering = Platform.CreateArrayList();
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00028458 File Offset: 0x00027458
		public void AddExtension(DerObjectIdentifier oid, bool critical, Asn1Encodable extValue)
		{
			byte[] derEncoded;
			try
			{
				derEncoded = extValue.GetDerEncoded();
			}
			catch (Exception ex)
			{
				throw new ArgumentException("error encoding value: " + ex);
			}
			this.AddExtension(oid, critical, derEncoded);
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x000284A8 File Offset: 0x000274A8
		public void AddExtension(DerObjectIdentifier oid, bool critical, byte[] extValue)
		{
			if (this.extensions.Contains(oid))
			{
				throw new ArgumentException("extension " + oid + " already added");
			}
			this.extOrdering.Add(oid);
			this.extensions.Add(oid, new X509Extension(critical, new DerOctetString(extValue)));
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000A14 RID: 2580 RVA: 0x00028500 File Offset: 0x00027500
		public bool IsEmpty
		{
			get
			{
				return this.extOrdering.Count < 1;
			}
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x0002851C File Offset: 0x0002751C
		public X509Extensions Generate()
		{
			return new X509Extensions(this.extOrdering, this.extensions);
		}

		// Token: 0x040006A7 RID: 1703
		private IDictionary extensions = Platform.CreateHashtable();

		// Token: 0x040006A8 RID: 1704
		private IList extOrdering = Platform.CreateArrayList();
	}
}
