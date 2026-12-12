using System;
using System.Collections;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509;

namespace Org.BouncyCastle.Pkcs
{
	// Token: 0x020005D1 RID: 1489
	public class X509CertificateEntry : Pkcs12Entry
	{
		// Token: 0x06002EC3 RID: 11971 RVA: 0x000F7DD4 File Offset: 0x000F6DD4
		public X509CertificateEntry(X509Certificate cert)
			: base(Platform.CreateHashtable())
		{
			this.cert = cert;
		}

		// Token: 0x06002EC4 RID: 11972 RVA: 0x000F7DF4 File Offset: 0x000F6DF4
		[Obsolete]
		public X509CertificateEntry(X509Certificate cert, Hashtable attributes)
			: base(attributes)
		{
			this.cert = cert;
		}

		// Token: 0x06002EC5 RID: 11973 RVA: 0x000F7E10 File Offset: 0x000F6E10
		public X509CertificateEntry(X509Certificate cert, IDictionary attributes)
			: base(attributes)
		{
			this.cert = cert;
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06002EC6 RID: 11974 RVA: 0x000F7E2C File Offset: 0x000F6E2C
		public X509Certificate Certificate
		{
			get
			{
				return this.cert;
			}
		}

		// Token: 0x06002EC7 RID: 11975 RVA: 0x000F7E40 File Offset: 0x000F6E40
		public override bool Equals(object obj)
		{
			X509CertificateEntry x509CertificateEntry = obj as X509CertificateEntry;
			return x509CertificateEntry != null && this.cert.Equals(x509CertificateEntry.cert);
		}

		// Token: 0x06002EC8 RID: 11976 RVA: 0x000F7E6C File Offset: 0x000F6E6C
		public override int GetHashCode()
		{
			return ~this.cert.GetHashCode();
		}

		// Token: 0x0400171A RID: 5914
		private readonly X509Certificate cert;
	}
}
