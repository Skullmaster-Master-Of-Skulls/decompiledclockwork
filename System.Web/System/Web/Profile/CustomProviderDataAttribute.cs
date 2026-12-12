using System;

namespace System.Web.Profile
{
	/// <summary>Provides a string of custom data to the provider for a profile property.</summary>
	// Token: 0x02000159 RID: 345
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class CustomProviderDataAttribute : Attribute
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Web.Profile.CustomProviderDataAttribute" /> class and specifies a string of custom data.</summary>
		/// <param name="customProviderData">The string of custom data to supply to the provider.</param>
		// Token: 0x060013B7 RID: 5047 RVA: 0x00038EC9 File Offset: 0x000370C9
		public CustomProviderDataAttribute(string customProviderData)
		{
			this._CustomProviderData = customProviderData;
		}

		/// <summary>Gets a string of custom data for the profile property provider.</summary>
		/// <returns>A string of custom data for the profile property provider. The default is <see langword="null" />.</returns>
		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x060013B8 RID: 5048 RVA: 0x00038ED8 File Offset: 0x000370D8
		public string CustomProviderData
		{
			get
			{
				return this._CustomProviderData;
			}
		}

		/// <summary>Gets a value indicating whether the <see cref="P:System.Web.Profile.CustomProviderDataAttribute.CustomProviderData" /> property is set to the default value.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.Profile.CustomProviderDataAttribute.CustomProviderData" /> property is set to the default value; otherwise, <see langword="false" />.</returns>
		// Token: 0x060013B9 RID: 5049 RVA: 0x00038EE0 File Offset: 0x000370E0
		public override bool IsDefaultAttribute()
		{
			return string.IsNullOrEmpty(this._CustomProviderData);
		}

		// Token: 0x040014ED RID: 5357
		private string _CustomProviderData;
	}
}
