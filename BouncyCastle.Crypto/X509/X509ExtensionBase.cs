using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.X509
{
	// Token: 0x0200056F RID: 1391
	public abstract class X509ExtensionBase : IX509Extension
	{
		// Token: 0x06002B95 RID: 11157
		protected abstract X509Extensions GetX509Extensions();

		// Token: 0x06002B96 RID: 11158 RVA: 0x000E5B34 File Offset: 0x000E4B34
		protected virtual ISet GetExtensionOids(bool critical)
		{
			X509Extensions x509Extensions = this.GetX509Extensions();
			if (x509Extensions != null)
			{
				HashSet hashSet = new HashSet();
				foreach (object obj in x509Extensions.ExtensionOids)
				{
					DerObjectIdentifier derObjectIdentifier = (DerObjectIdentifier)obj;
					X509Extension extension = x509Extensions.GetExtension(derObjectIdentifier);
					if (extension.IsCritical == critical)
					{
						hashSet.Add(derObjectIdentifier.Id);
					}
				}
				return hashSet;
			}
			return null;
		}

		// Token: 0x06002B97 RID: 11159 RVA: 0x000E5BCC File Offset: 0x000E4BCC
		public virtual ISet GetNonCriticalExtensionOids()
		{
			return this.GetExtensionOids(false);
		}

		// Token: 0x06002B98 RID: 11160 RVA: 0x000E5BE0 File Offset: 0x000E4BE0
		public virtual ISet GetCriticalExtensionOids()
		{
			return this.GetExtensionOids(true);
		}

		// Token: 0x06002B99 RID: 11161 RVA: 0x000E5BF4 File Offset: 0x000E4BF4
		[Obsolete("Use version taking a DerObjectIdentifier instead")]
		public Asn1OctetString GetExtensionValue(string oid)
		{
			return this.GetExtensionValue(new DerObjectIdentifier(oid));
		}

		// Token: 0x06002B9A RID: 11162 RVA: 0x000E5C10 File Offset: 0x000E4C10
		public virtual Asn1OctetString GetExtensionValue(DerObjectIdentifier oid)
		{
			X509Extensions x509Extensions = this.GetX509Extensions();
			if (x509Extensions != null)
			{
				X509Extension extension = x509Extensions.GetExtension(oid);
				if (extension != null)
				{
					return extension.Value;
				}
			}
			return null;
		}
	}
}
