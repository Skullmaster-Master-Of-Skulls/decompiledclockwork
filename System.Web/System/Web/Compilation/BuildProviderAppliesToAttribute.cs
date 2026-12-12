using System;

namespace System.Web.Compilation
{
	/// <summary>Defines an attribute that specifies the scope where a build provider will be applied when a resource is located. This class cannot be inherited.</summary>
	// Token: 0x0200080C RID: 2060
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public sealed class BuildProviderAppliesToAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.BuildProviderAppliesToAttribute" /> class that applies to the specified resource location. </summary>
		/// <param name="appliesTo">One of the <see cref="T:System.Web.Compilation.BuildProviderAppliesTo" /> values.</param>
		// Token: 0x060062CB RID: 25291 RVA: 0x0015A134 File Offset: 0x00158334
		public BuildProviderAppliesToAttribute(BuildProviderAppliesTo appliesTo)
		{
			this._appliesTo = appliesTo;
		}

		/// <summary>Gets a value that indicates where the specified <see cref="T:System.Web.Compilation.BuildProvider" /> class will be applied when a resource with the appropriate extension is found.</summary>
		/// <returns>A <see cref="T:System.Web.Compilation.BuildProviderAppliesTo" /> value that indicates where the specified <see cref="T:System.Web.Compilation.BuildProvider" /> class will be applied when a resource with the appropriate extension is found.</returns>
		// Token: 0x17001BF9 RID: 7161
		// (get) Token: 0x060062CC RID: 25292 RVA: 0x0015A143 File Offset: 0x00158343
		public BuildProviderAppliesTo AppliesTo
		{
			get
			{
				return this._appliesTo;
			}
		}

		// Token: 0x04003342 RID: 13122
		private BuildProviderAppliesTo _appliesTo;
	}
}
