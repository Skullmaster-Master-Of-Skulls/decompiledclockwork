using System;

namespace System.ComponentModel
{
	/// <summary>Specifies whether a property should be localized. This class cannot be inherited.</summary>
	// Token: 0x02000589 RID: 1417
	[AttributeUsage(AttributeTargets.All)]
	public sealed class LocalizableAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.LocalizableAttribute" /> class.</summary>
		/// <param name="isLocalizable">
		///   <see langword="true" /> if a property should be localized; otherwise, <see langword="false" />.</param>
		// Token: 0x0600343A RID: 13370 RVA: 0x000E4402 File Offset: 0x000E2602
		public LocalizableAttribute(bool isLocalizable)
		{
			this.isLocalizable = isLocalizable;
		}

		/// <summary>Gets a value indicating whether a property should be localized.</summary>
		/// <returns>
		///   <see langword="true" /> if a property should be localized; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x0600343B RID: 13371 RVA: 0x000E4411 File Offset: 0x000E2611
		public bool IsLocalizable
		{
			get
			{
				return this.isLocalizable;
			}
		}

		/// <summary>Determines if this attribute is the default.</summary>
		/// <returns>
		///   <see langword="true" /> if the attribute is the default value for this attribute class; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600343C RID: 13372 RVA: 0x000E4419 File Offset: 0x000E2619
		public override bool IsDefaultAttribute()
		{
			return this.IsLocalizable == LocalizableAttribute.Default.IsLocalizable;
		}

		/// <summary>Returns whether the value of the given object is equal to the current <see cref="T:System.ComponentModel.LocalizableAttribute" />.</summary>
		/// <param name="obj">The object to test the value equality of.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the given object is equal to that of the current; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600343D RID: 13373 RVA: 0x000E4430 File Offset: 0x000E2630
		public override bool Equals(object obj)
		{
			LocalizableAttribute localizableAttribute = obj as LocalizableAttribute;
			return localizableAttribute != null && localizableAttribute.IsLocalizable == this.isLocalizable;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A hash code for the current <see cref="T:System.ComponentModel.LocalizableAttribute" />.</returns>
		// Token: 0x0600343E RID: 13374 RVA: 0x000E4457 File Offset: 0x000E2657
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x040029CF RID: 10703
		private bool isLocalizable;

		/// <summary>Specifies that a property should be localized. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x040029D0 RID: 10704
		public static readonly LocalizableAttribute Yes = new LocalizableAttribute(true);

		/// <summary>Specifies that a property should not be localized. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x040029D1 RID: 10705
		public static readonly LocalizableAttribute No = new LocalizableAttribute(false);

		/// <summary>Specifies the default value, which is <see cref="F:System.ComponentModel.LocalizableAttribute.No" />. This <see langword="static" /> field is read-only.</summary>
		// Token: 0x040029D2 RID: 10706
		public static readonly LocalizableAttribute Default = LocalizableAttribute.No;
	}
}
