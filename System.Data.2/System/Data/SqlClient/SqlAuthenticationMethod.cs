using System;

namespace System.Data.SqlClient
{
	/// <summary>Describes the different SQL authentication methods that can be used by a client connecting to Azure SQL Database. For details, see Connecting to SQL Database By Using Azure Active Directory Authentication.</summary>
	// Token: 0x0200020B RID: 523
	public enum SqlAuthenticationMethod
	{
		/// <summary>The authentication method is not specified.</summary>
		// Token: 0x040013B7 RID: 5047
		NotSpecified,
		/// <summary>The authentication method is Sql Password.</summary>
		// Token: 0x040013B8 RID: 5048
		SqlPassword,
		/// <summary>The authentication method uses Active Directory Password. Use Active Directory Password to connect to a SQL Database using an Azure AD principal name and password.</summary>
		// Token: 0x040013B9 RID: 5049
		ActiveDirectoryPassword,
		/// <summary>The authentication method uses Active Directory Integrated. Use Active Directory Integrated to connect to a SQL Database using integrated Windows authentication.</summary>
		// Token: 0x040013BA RID: 5050
		ActiveDirectoryIntegrated,
		/// <summary>The authentication method uses Active Directory Interactive. Available since the .NET Framework 4.7.2.</summary>
		// Token: 0x040013BB RID: 5051
		ActiveDirectoryInteractive
	}
}
