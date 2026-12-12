using System;

namespace System.Web.Compilation
{
	/// <summary>Defines an attribute that specifies the scope where a <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object should be applied when a resource is located. </summary>
	// Token: 0x0200083E RID: 2110
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class FolderLevelBuildProviderAppliesToAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.FolderLevelBuildProviderAppliesToAttribute" /> class.</summary>
		/// <param name="appliesTo">The target directory that a <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object applies to.</param>
		// Token: 0x0600648A RID: 25738 RVA: 0x00160487 File Offset: 0x0015E687
		public FolderLevelBuildProviderAppliesToAttribute(FolderLevelBuildProviderAppliesTo appliesTo)
		{
			this._appliesTo = appliesTo;
		}

		/// <summary>Gets or sets the target directory that a <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object applies to.</summary>
		/// <returns>The directory that a <see cref="T:System.Web.Configuration.FolderLevelBuildProvider" /> object applies to.</returns>
		// Token: 0x17001C53 RID: 7251
		// (get) Token: 0x0600648B RID: 25739 RVA: 0x00160496 File Offset: 0x0015E696
		public FolderLevelBuildProviderAppliesTo AppliesTo
		{
			get
			{
				return this._appliesTo;
			}
		}

		// Token: 0x040033E9 RID: 13289
		private FolderLevelBuildProviderAppliesTo _appliesTo;
	}
}
