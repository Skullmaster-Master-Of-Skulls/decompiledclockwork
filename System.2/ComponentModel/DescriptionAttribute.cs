using System;

namespace System.ComponentModel
{
	/// <summary>Specifies a description for a property or event.</summary>
	// Token: 0x0200053E RID: 1342
	[AttributeUsage(AttributeTargets.All)]
	public class DescriptionAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DescriptionAttribute" /> class with no parameters.</summary>
		// Token: 0x0600328B RID: 12939 RVA: 0x000E1CCB File Offset: 0x000DFECB
		public DescriptionAttribute()
			: this(string.Empty)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.DescriptionAttribute" /> class with a description.</summary>
		/// <param name="description">The description text.</param>
		// Token: 0x0600328C RID: 12940 RVA: 0x000E1CD8 File Offset: 0x000DFED8
		public DescriptionAttribute(string description)
		{
			this.description = description;
		}

		/// <summary>Gets the description stored in this attribute.</summary>
		/// <returns>The description stored in this attribute.</returns>
		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x0600328D RID: 12941 RVA: 0x000E1CE7 File Offset: 0x000DFEE7
		public virtual string Description
		{
			get
			{
				return this.DescriptionValue;
			}
		}

		/// <summary>Gets or sets the string stored as the description.</summary>
		/// <returns>The string stored as the description. The default value is an empty string ("").</returns>
		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x0600328E RID: 12942 RVA: 0x000E1CEF File Offset: 0x000DFEEF
		// (set) Token: 0x0600328F RID: 12943 RVA: 0x000E1CF7 File Offset: 0x000DFEF7
		protected string DescriptionValue
		{
			get
			{
				return this.description;
			}
			set
			{
				this.description = value;
			}
		}

		/// <summary>Returns whether the value of the given object is equal to the current <see cref="T:System.ComponentModel.DescriptionAttribute" />.</summary>
		/// <param name="obj">The object to test the value equality of.</param>
		/// <returns>
		///   <see langword="true" /> if the value of the given object is equal to that of the current; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003290 RID: 12944 RVA: 0x000E1D00 File Offset: 0x000DFF00
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DescriptionAttribute descriptionAttribute = obj as DescriptionAttribute;
			return descriptionAttribute != null && descriptionAttribute.Description == this.Description;
		}

		/// <summary>Returns the hash code for this instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06003291 RID: 12945 RVA: 0x000E1D30 File Offset: 0x000DFF30
		public override int GetHashCode()
		{
			return this.Description.GetHashCode();
		}

		/// <summary>Returns a value indicating whether this is the default <see cref="T:System.ComponentModel.DescriptionAttribute" /> instance.</summary>
		/// <returns>
		///   <see langword="true" />, if this is the default <see cref="T:System.ComponentModel.DescriptionAttribute" /> instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003292 RID: 12946 RVA: 0x000E1D3D File Offset: 0x000DFF3D
		public override bool IsDefaultAttribute()
		{
			return this.Equals(DescriptionAttribute.Default);
		}

		/// <summary>Specifies the default value for the <see cref="T:System.ComponentModel.DescriptionAttribute" />, which is an empty string (""). This <see langword="static" /> field is read-only.</summary>
		// Token: 0x04002967 RID: 10599
		public static readonly DescriptionAttribute Default = new DescriptionAttribute();

		// Token: 0x04002968 RID: 10600
		private string description;
	}
}
