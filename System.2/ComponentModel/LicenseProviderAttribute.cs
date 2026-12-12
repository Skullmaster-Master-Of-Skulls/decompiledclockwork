using System;

namespace System.ComponentModel
{
	/// <summary>Specifies the <see cref="T:System.ComponentModel.LicenseProvider" /> to use with a class. This class cannot be inherited.</summary>
	// Token: 0x0200057F RID: 1407
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
	public sealed class LicenseProviderAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.LicenseProviderAttribute" /> class without a license provider.</summary>
		// Token: 0x06003402 RID: 13314 RVA: 0x000E3F46 File Offset: 0x000E2146
		public LicenseProviderAttribute()
			: this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.LicenseProviderAttribute" /> class with the specified type.</summary>
		/// <param name="typeName">The fully qualified name of the license provider class.</param>
		// Token: 0x06003403 RID: 13315 RVA: 0x000E3F4F File Offset: 0x000E214F
		public LicenseProviderAttribute(string typeName)
		{
			this.licenseProviderName = typeName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.LicenseProviderAttribute" /> class with the specified type of license provider.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> that represents the type of the license provider class.</param>
		// Token: 0x06003404 RID: 13316 RVA: 0x000E3F5E File Offset: 0x000E215E
		public LicenseProviderAttribute(Type type)
		{
			this.licenseProviderType = type;
		}

		/// <summary>Gets the license provider that must be used with the associated class.</summary>
		/// <returns>A <see cref="T:System.Type" /> that represents the type of the license provider. The default value is <see langword="null" />.</returns>
		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x06003405 RID: 13317 RVA: 0x000E3F6D File Offset: 0x000E216D
		public Type LicenseProvider
		{
			get
			{
				if (this.licenseProviderType == null && this.licenseProviderName != null)
				{
					this.licenseProviderType = Type.GetType(this.licenseProviderName);
				}
				return this.licenseProviderType;
			}
		}

		/// <summary>Indicates a unique ID for this attribute type.</summary>
		/// <returns>A unique ID for this attribute type.</returns>
		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x06003406 RID: 13318 RVA: 0x000E3F9C File Offset: 0x000E219C
		public override object TypeId
		{
			get
			{
				string fullName = this.licenseProviderName;
				if (fullName == null && this.licenseProviderType != null)
				{
					fullName = this.licenseProviderType.FullName;
				}
				return base.GetType().FullName + fullName;
			}
		}

		/// <summary>Indicates whether this instance and a specified object are equal.</summary>
		/// <param name="value">Another object to compare to.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is equal to this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003407 RID: 13319 RVA: 0x000E3FE0 File Offset: 0x000E21E0
		public override bool Equals(object value)
		{
			if (value is LicenseProviderAttribute && value != null)
			{
				Type licenseProvider = ((LicenseProviderAttribute)value).LicenseProvider;
				if (licenseProvider == this.LicenseProvider)
				{
					return true;
				}
				if (licenseProvider != null && licenseProvider.Equals(this.LicenseProvider))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A hash code for the current <see cref="T:System.ComponentModel.LicenseProviderAttribute" />.</returns>
		// Token: 0x06003408 RID: 13320 RVA: 0x000E402E File Offset: 0x000E222E
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>Specifies the default value, which is no provider. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x040029B1 RID: 10673
		public static readonly LicenseProviderAttribute Default = new LicenseProviderAttribute();

		// Token: 0x040029B2 RID: 10674
		private Type licenseProviderType;

		// Token: 0x040029B3 RID: 10675
		private string licenseProviderName;
	}
}
