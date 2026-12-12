using System;

namespace System.ComponentModel
{
	/// <summary>Indicates whether the component associated with this attribute has been inherited from a base class. This class cannot be inherited.</summary>
	// Token: 0x020005BB RID: 1467
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event)]
	public sealed class InheritanceAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.InheritanceAttribute" /> class.</summary>
		// Token: 0x060036FB RID: 14075 RVA: 0x000EF07C File Offset: 0x000ED27C
		public InheritanceAttribute()
		{
			this.inheritanceLevel = InheritanceAttribute.Default.inheritanceLevel;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.InheritanceAttribute" /> class with the specified inheritance level.</summary>
		/// <param name="inheritanceLevel">An <see cref="T:System.ComponentModel.InheritanceLevel" /> that indicates the level of inheritance to set this attribute to.</param>
		// Token: 0x060036FC RID: 14076 RVA: 0x000EF094 File Offset: 0x000ED294
		public InheritanceAttribute(InheritanceLevel inheritanceLevel)
		{
			this.inheritanceLevel = inheritanceLevel;
		}

		/// <summary>Gets or sets the current inheritance level stored in this attribute.</summary>
		/// <returns>The <see cref="T:System.ComponentModel.InheritanceLevel" /> stored in this attribute.</returns>
		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x060036FD RID: 14077 RVA: 0x000EF0A3 File Offset: 0x000ED2A3
		public InheritanceLevel InheritanceLevel
		{
			get
			{
				return this.inheritanceLevel;
			}
		}

		/// <summary>Override to test for equality.</summary>
		/// <param name="value">The object to test.</param>
		/// <returns>
		///   <see langword="true" /> if the object is the same; otherwise, <see langword="false" />.</returns>
		// Token: 0x060036FE RID: 14078 RVA: 0x000EF0AC File Offset: 0x000ED2AC
		public override bool Equals(object value)
		{
			if (value == this)
			{
				return true;
			}
			if (!(value is InheritanceAttribute))
			{
				return false;
			}
			InheritanceLevel inheritanceLevel = ((InheritanceAttribute)value).InheritanceLevel;
			return inheritanceLevel == this.inheritanceLevel;
		}

		/// <summary>Returns the hashcode for this object.</summary>
		/// <returns>A hash code for the current <see cref="T:System.ComponentModel.InheritanceAttribute" />.</returns>
		// Token: 0x060036FF RID: 14079 RVA: 0x000EF0DE File Offset: 0x000ED2DE
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>Gets a value indicating whether the current value of the attribute is the default value for the attribute.</summary>
		/// <returns>
		///   <see langword="true" /> if the current value of the attribute is the default; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003700 RID: 14080 RVA: 0x000EF0E6 File Offset: 0x000ED2E6
		public override bool IsDefaultAttribute()
		{
			return this.Equals(InheritanceAttribute.Default);
		}

		/// <summary>Converts this attribute to a string.</summary>
		/// <returns>A string that represents this <see cref="T:System.ComponentModel.InheritanceAttribute" />.</returns>
		// Token: 0x06003701 RID: 14081 RVA: 0x000EF0F3 File Offset: 0x000ED2F3
		public override string ToString()
		{
			return TypeDescriptor.GetConverter(typeof(InheritanceLevel)).ConvertToString(this.InheritanceLevel);
		}

		// Token: 0x04002AA4 RID: 10916
		private readonly InheritanceLevel inheritanceLevel;

		/// <summary>Specifies that the component is inherited. This field is read-only.</summary>
		// Token: 0x04002AA5 RID: 10917
		public static readonly InheritanceAttribute Inherited = new InheritanceAttribute(InheritanceLevel.Inherited);

		/// <summary>Specifies that the component is inherited and is read-only. This field is read-only.</summary>
		// Token: 0x04002AA6 RID: 10918
		public static readonly InheritanceAttribute InheritedReadOnly = new InheritanceAttribute(InheritanceLevel.InheritedReadOnly);

		/// <summary>Specifies that the component is not inherited. This field is read-only.</summary>
		// Token: 0x04002AA7 RID: 10919
		public static readonly InheritanceAttribute NotInherited = new InheritanceAttribute(InheritanceLevel.NotInherited);

		/// <summary>Specifies that the default value for <see cref="T:System.ComponentModel.InheritanceAttribute" /> is <see cref="F:System.ComponentModel.InheritanceAttribute.NotInherited" />. This field is read-only.</summary>
		// Token: 0x04002AA8 RID: 10920
		public static readonly InheritanceAttribute Default = InheritanceAttribute.NotInherited;
	}
}
