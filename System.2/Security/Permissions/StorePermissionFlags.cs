using System;

namespace System.Security.Permissions
{
	/// <summary>Specifies the permitted access to X.509 certificate stores.</summary>
	// Token: 0x02000484 RID: 1156
	[Flags]
	[Serializable]
	public enum StorePermissionFlags
	{
		/// <summary>Permission is not given to perform any certificate or store operations.</summary>
		// Token: 0x04002643 RID: 9795
		NoFlags = 0,
		/// <summary>The ability to create a new store.</summary>
		// Token: 0x04002644 RID: 9796
		CreateStore = 1,
		/// <summary>The ability to delete a store.</summary>
		// Token: 0x04002645 RID: 9797
		DeleteStore = 2,
		/// <summary>The ability to enumerate the stores on a computer.</summary>
		// Token: 0x04002646 RID: 9798
		EnumerateStores = 4,
		/// <summary>The ability to open a store.</summary>
		// Token: 0x04002647 RID: 9799
		OpenStore = 16,
		/// <summary>The ability to add a certificate to a store.</summary>
		// Token: 0x04002648 RID: 9800
		AddToStore = 32,
		/// <summary>The ability to remove a certificate from a store.</summary>
		// Token: 0x04002649 RID: 9801
		RemoveFromStore = 64,
		/// <summary>The ability to enumerate the certificates in a store.</summary>
		// Token: 0x0400264A RID: 9802
		EnumerateCertificates = 128,
		/// <summary>The ability to perform all certificate and store operations.</summary>
		// Token: 0x0400264B RID: 9803
		AllFlags = 247
	}
}
