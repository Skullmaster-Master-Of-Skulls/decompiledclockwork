using System;

namespace System.Data.Common
{
	/// <summary>Identifies which provider-specific property in the strongly typed parameter classes is to be used when setting a provider-specific type.</summary>
	// Token: 0x020002FB RID: 763
	[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	[Serializable]
	public sealed class DbProviderSpecificTypePropertyAttribute : Attribute
	{
		/// <summary>Initializes a new instance of a <see cref="T:System.Data.Common.DbProviderSpecificTypePropertyAttribute" /> class.</summary>
		/// <param name="isProviderSpecificTypeProperty">Specifies whether this property is a provider-specific property.</param>
		// Token: 0x0600308D RID: 12429 RVA: 0x0012EE48 File Offset: 0x0012E248
		public DbProviderSpecificTypePropertyAttribute(bool isProviderSpecificTypeProperty)
		{
			this._isProviderSpecificTypeProperty = isProviderSpecificTypeProperty;
		}

		/// <summary>Indicates whether the attributed property is a provider-specific type.</summary>
		/// <returns>
		///   <see langword="true" /> if the property that this attribute is applied to is a provider-specific type property; otherwise <see langword="false" />.</returns>
		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x0600308E RID: 12430 RVA: 0x0012EE64 File Offset: 0x0012E264
		public bool IsProviderSpecificTypeProperty
		{
			get
			{
				return this._isProviderSpecificTypeProperty;
			}
		}

		// Token: 0x04001D4D RID: 7501
		private bool _isProviderSpecificTypeProperty;
	}
}
