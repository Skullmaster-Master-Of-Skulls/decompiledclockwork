using System;

namespace System.Web.Management
{
	/// <summary>Specifies the ASP.Net features to install or remove using the methods provided by the <see cref="T:System.Web.Management.SqlServices" /> class.</summary>
	// Token: 0x02000176 RID: 374
	[Flags]
	public enum SqlFeatures
	{
		/// <summary>No features.</summary>
		// Token: 0x04001570 RID: 5488
		None = 0,
		/// <summary>The membership feature.</summary>
		// Token: 0x04001571 RID: 5489
		Membership = 1,
		/// <summary>The profile feature.</summary>
		// Token: 0x04001572 RID: 5490
		Profile = 2,
		/// <summary>The role manager feature.</summary>
		// Token: 0x04001573 RID: 5491
		RoleManager = 4,
		/// <summary>The personalization feature.</summary>
		// Token: 0x04001574 RID: 5492
		Personalization = 8,
		/// <summary>The Web event provider feature.</summary>
		// Token: 0x04001575 RID: 5493
		SqlWebEventProvider = 16,
		/// <summary>All features.</summary>
		// Token: 0x04001576 RID: 5494
		All = 1073741855
	}
}
