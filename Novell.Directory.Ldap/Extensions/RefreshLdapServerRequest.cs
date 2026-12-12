using System;

namespace Novell.Directory.Ldap.Extensions
{
	// Token: 0x020000AE RID: 174
	public class RefreshLdapServerRequest : LdapExtendedOperation
	{
		// Token: 0x060004C9 RID: 1225 RVA: 0x000170B0 File Offset: 0x000160B0
		public RefreshLdapServerRequest()
			: base("2.16.840.1.113719.1.27.100.9", null)
		{
		}
	}
}
