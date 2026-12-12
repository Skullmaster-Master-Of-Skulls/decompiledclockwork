using System;

namespace System.Security.Permissions
{
	/// <summary>Specifies the access permissions for encrypting data and memory.</summary>
	// Token: 0x0200000B RID: 11
	[Flags]
	[Serializable]
	public enum DataProtectionPermissionFlags
	{
		/// <summary>No protection abilities.</summary>
		// Token: 0x04000061 RID: 97
		NoFlags = 0,
		/// <summary>The ability to encrypt data.</summary>
		// Token: 0x04000062 RID: 98
		ProtectData = 1,
		/// <summary>The ability to unencrypt data.</summary>
		// Token: 0x04000063 RID: 99
		UnprotectData = 2,
		/// <summary>The ability to encrypt memory.</summary>
		// Token: 0x04000064 RID: 100
		ProtectMemory = 4,
		/// <summary>The ability to unencrypt memory.</summary>
		// Token: 0x04000065 RID: 101
		UnprotectMemory = 8,
		/// <summary>The ability to encrypt data, encrypt memory, unencrypt data, and unencrypt memory.</summary>
		// Token: 0x04000066 RID: 102
		AllFlags = 15
	}
}
