using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002C3 RID: 707
	internal sealed class DbConnectionPoolAuthenticationContextKey
	{
		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06002AE7 RID: 10983 RVA: 0x0011A15C File Offset: 0x0011955C
		internal string StsAuthority
		{
			get
			{
				return this._stsAuthority;
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06002AE8 RID: 10984 RVA: 0x0011A170 File Offset: 0x00119570
		internal string ServicePrincipalName
		{
			get
			{
				return this._servicePrincipalName;
			}
		}

		// Token: 0x06002AE9 RID: 10985 RVA: 0x0011A184 File Offset: 0x00119584
		internal DbConnectionPoolAuthenticationContextKey(string stsAuthority, string servicePrincipalName)
		{
			this._stsAuthority = stsAuthority;
			this._servicePrincipalName = servicePrincipalName;
			this._hashCode = this.ComputeHashCode();
		}

		// Token: 0x06002AEA RID: 10986 RVA: 0x0011A1B4 File Offset: 0x001195B4
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			DbConnectionPoolAuthenticationContextKey dbConnectionPoolAuthenticationContextKey = obj as DbConnectionPoolAuthenticationContextKey;
			return dbConnectionPoolAuthenticationContextKey != null && string.Equals(this.StsAuthority, dbConnectionPoolAuthenticationContextKey.StsAuthority, StringComparison.InvariantCultureIgnoreCase) && string.Equals(this.ServicePrincipalName, dbConnectionPoolAuthenticationContextKey.ServicePrincipalName, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x06002AEB RID: 10987 RVA: 0x0011A1FC File Offset: 0x001195FC
		public override int GetHashCode()
		{
			return this._hashCode;
		}

		// Token: 0x06002AEC RID: 10988 RVA: 0x0011A210 File Offset: 0x00119610
		private int ComputeHashCode()
		{
			int num = 33;
			num = num * 17 + this.StsAuthority.GetHashCode();
			return num * 17 + this.ServicePrincipalName.GetHashCode();
		}

		// Token: 0x04001B62 RID: 7010
		private readonly string _stsAuthority;

		// Token: 0x04001B63 RID: 7011
		private readonly string _servicePrincipalName;

		// Token: 0x04001B64 RID: 7012
		private readonly int _hashCode;
	}
}
