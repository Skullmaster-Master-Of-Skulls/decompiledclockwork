using System;

namespace Hangfire.Annotations
{
	/// <summary>
	/// Specify what is considered used implicitly
	/// when marked with <see cref="T:Hangfire.Annotations.MeansImplicitUseAttribute" />
	/// or <see cref="T:Hangfire.Annotations.UsedImplicitlyAttribute" />
	/// </summary>
	// Token: 0x0200009D RID: 157
	[Flags]
	public enum ImplicitUseTargetFlags
	{
		// Token: 0x04000169 RID: 361
		Default = 1,
		// Token: 0x0400016A RID: 362
		Itself = 1,
		/// <summary>Members of entity marked with attribute are considered used</summary>
		// Token: 0x0400016B RID: 363
		Members = 2,
		/// <summary>Entity marked with attribute and all its members considered used</summary>
		// Token: 0x0400016C RID: 364
		WithMembers = 3
	}
}
