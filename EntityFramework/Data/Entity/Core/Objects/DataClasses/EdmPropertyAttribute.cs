using System;

namespace System.Data.Entity.Core.Objects.DataClasses
{
	/// <summary>
	/// Base attribute for properties mapped to store elements.
	/// Implied default AttributeUsage properties Inherited=True, AllowMultiple=False,
	/// The metadata system expects this and will only look at the first of each of these attributes, even if there are more.
	/// </summary>
	// Token: 0x02000530 RID: 1328
	[AttributeUsage(AttributeTargets.Property)]
	public abstract class EdmPropertyAttribute : Attribute
	{
		// Token: 0x060032D6 RID: 13014 RVA: 0x000F067F File Offset: 0x000EE87F
		internal EdmPropertyAttribute()
		{
		}
	}
}
