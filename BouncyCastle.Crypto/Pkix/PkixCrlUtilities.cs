using System;
using System.Collections;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x020005E2 RID: 1506
	public class PkixCrlUtilities
	{
		// Token: 0x06002F59 RID: 12121 RVA: 0x000FB798 File Offset: 0x000FA798
		public virtual ISet FindCrls(X509CrlStoreSelector crlselect, PkixParameters paramsPkix, DateTime currentDate)
		{
			ISet set = new HashSet();
			try
			{
				set.AddAll(this.FindCrls(crlselect, paramsPkix.GetAdditionalStores()));
				set.AddAll(this.FindCrls(crlselect, paramsPkix.GetStores()));
			}
			catch (Exception ex)
			{
				throw new Exception("Exception obtaining complete CRLs.", ex);
			}
			ISet set2 = new HashSet();
			DateTime dateTime = currentDate;
			if (paramsPkix.Date != null)
			{
				dateTime = paramsPkix.Date.Value;
			}
			foreach (object obj in set)
			{
				X509Crl x509Crl = (X509Crl)obj;
				if (x509Crl.NextUpdate.Value.CompareTo(dateTime) > 0)
				{
					X509Certificate certificateChecking = crlselect.CertificateChecking;
					if (certificateChecking != null)
					{
						if (x509Crl.ThisUpdate.CompareTo(certificateChecking.NotAfter) < 0)
						{
							set2.Add(x509Crl);
						}
					}
					else
					{
						set2.Add(x509Crl);
					}
				}
			}
			return set2;
		}

		// Token: 0x06002F5A RID: 12122 RVA: 0x000FB8C4 File Offset: 0x000FA8C4
		public virtual ISet FindCrls(X509CrlStoreSelector crlselect, PkixParameters paramsPkix)
		{
			ISet set = new HashSet();
			try
			{
				set.AddAll(this.FindCrls(crlselect, paramsPkix.GetStores()));
			}
			catch (Exception ex)
			{
				throw new Exception("Exception obtaining complete CRLs.", ex);
			}
			return set;
		}

		// Token: 0x06002F5B RID: 12123 RVA: 0x000FB918 File Offset: 0x000FA918
		private ICollection FindCrls(X509CrlStoreSelector crlSelect, IList crlStores)
		{
			ISet set = new HashSet();
			Exception ex = null;
			bool flag = false;
			foreach (object obj in crlStores)
			{
				IX509Store ix509Store = (IX509Store)obj;
				try
				{
					set.AddAll(ix509Store.GetMatches(crlSelect));
					flag = true;
				}
				catch (X509StoreException ex2)
				{
					ex = new Exception("Exception searching in X.509 CRL store.", ex2);
				}
			}
			if (!flag && ex != null)
			{
				throw ex;
			}
			return set;
		}
	}
}
