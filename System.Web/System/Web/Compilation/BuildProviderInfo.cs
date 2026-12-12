using System;

namespace System.Web.Compilation
{
	// Token: 0x0200080A RID: 2058
	internal abstract class BuildProviderInfo
	{
		// Token: 0x17001BF7 RID: 7159
		// (get) Token: 0x060062C8 RID: 25288
		internal abstract Type Type { get; }

		// Token: 0x17001BF8 RID: 7160
		// (get) Token: 0x060062C9 RID: 25289 RVA: 0x0015A0D8 File Offset: 0x001582D8
		internal BuildProviderAppliesTo AppliesTo
		{
			get
			{
				if (this._appliesTo != (BuildProviderAppliesTo)0)
				{
					return this._appliesTo;
				}
				object[] customAttributes = this.Type.GetCustomAttributes(typeof(BuildProviderAppliesToAttribute), true);
				if (customAttributes != null && customAttributes.Length != 0)
				{
					this._appliesTo = ((BuildProviderAppliesToAttribute)customAttributes[0]).AppliesTo;
				}
				else
				{
					this._appliesTo = BuildProviderAppliesTo.All;
				}
				return this._appliesTo;
			}
		}

		// Token: 0x0400333C RID: 13116
		private BuildProviderAppliesTo _appliesTo;
	}
}
