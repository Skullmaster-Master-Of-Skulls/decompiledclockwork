using System;

namespace System.Security.Permissions
{
	/// <summary>Defines permission settings for type descriptors.</summary>
	// Token: 0x02000485 RID: 1157
	[Flags]
	[Serializable]
	public enum TypeDescriptorPermissionFlags
	{
		/// <summary>No permission flags are set on the type descriptor.</summary>
		// Token: 0x0400264D RID: 9805
		NoFlags = 0,
		/// <summary>The type descriptor may be called from partially trusted code.</summary>
		// Token: 0x0400264E RID: 9806
		RestrictedRegistrationAccess = 1
	}
}
