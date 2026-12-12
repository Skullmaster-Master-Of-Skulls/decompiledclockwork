using System;

namespace JetBrains.Annotations
{
	/// <summary>
	/// Specify what is considered used implicitly
	/// when marked with <see cref="T:JetBrains.Annotations.MeansImplicitUseAttribute" />
	/// or <see cref="T:JetBrains.Annotations.UsedImplicitlyAttribute" />
	/// </summary>
	// Token: 0x0200000E RID: 14
	[Flags]
	internal enum ImplicitUseTargetFlags
	{
		// Token: 0x04000012 RID: 18
		Default = 1,
		// Token: 0x04000013 RID: 19
		Itself = 1,
		/// <summary>Members of entity marked with attribute are considered used</summary>
		// Token: 0x04000014 RID: 20
		Members = 2,
		/// <summary>Entity marked with attribute and all its members considered used</summary>
		// Token: 0x04000015 RID: 21
		WithMembers = 3
	}
}
