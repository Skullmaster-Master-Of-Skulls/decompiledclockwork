using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Defines the string value to use as a ToolTip for a property of a Web Parts control.</summary>
	// Token: 0x02000574 RID: 1396
	[AttributeUsage(AttributeTargets.Property)]
	public class WebDescriptionAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebDescriptionAttribute" /> class. </summary>
		// Token: 0x060046C2 RID: 18114 RVA: 0x000E9C75 File Offset: 0x000E7E75
		public WebDescriptionAttribute()
			: this(string.Empty)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebDescriptionAttribute" /> class with the specified description.</summary>
		/// <param name="description">The ToolTip to use in a <see cref="T:System.Web.UI.WebControls.WebParts.PropertyGridEditorPart" />. </param>
		// Token: 0x060046C3 RID: 18115 RVA: 0x000E9C82 File Offset: 0x000E7E82
		public WebDescriptionAttribute(string description)
		{
			this._description = description;
		}

		/// <summary>Gets the ToolTip for a property to display in a <see cref="T:System.Web.UI.WebControls.WebParts.PropertyGridEditorPart" /> control.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the value to display in a <see cref="T:System.Web.UI.WebControls.WebParts.PropertyGridEditorPart" />.</returns>
		// Token: 0x170014CE RID: 5326
		// (get) Token: 0x060046C4 RID: 18116 RVA: 0x000E9C91 File Offset: 0x000E7E91
		public virtual string Description
		{
			get
			{
				return this.DescriptionValue;
			}
		}

		/// <summary>Gets or sets the ToolTip to display in the <see cref="T:System.Web.UI.WebControls.WebParts.PropertyGridEditorPart" /> control.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the value to display in a <see cref="T:System.Web.UI.WebControls.WebParts.PropertyGridEditorPart" />.</returns>
		// Token: 0x170014CF RID: 5327
		// (get) Token: 0x060046C5 RID: 18117 RVA: 0x000E9C99 File Offset: 0x000E7E99
		// (set) Token: 0x060046C6 RID: 18118 RVA: 0x000E9CA1 File Offset: 0x000E7EA1
		protected string DescriptionValue
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value;
			}
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> to compare with this instance, or <see langword="null" />. </param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060046C7 RID: 18119 RVA: 0x000E9CAC File Offset: 0x000E7EAC
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			WebDescriptionAttribute webDescriptionAttribute = obj as WebDescriptionAttribute;
			return webDescriptionAttribute != null && webDescriptionAttribute.Description == this.Description;
		}

		/// <summary>Returns the hash code for the display name value.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060046C8 RID: 18120 RVA: 0x000E9CDC File Offset: 0x000E7EDC
		public override int GetHashCode()
		{
			return this.Description.GetHashCode();
		}

		/// <summary>Determines whether the current instance is set to the default value.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.WebParts.WebDescriptionAttribute" /> equals <see cref="F:System.Web.UI.WebControls.WebParts.WebDescriptionAttribute.Default" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060046C9 RID: 18121 RVA: 0x000E9CE9 File Offset: 0x000E7EE9
		public override bool IsDefaultAttribute()
		{
			return this.Equals(WebDescriptionAttribute.Default);
		}

		/// <summary>Represents an instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebDescriptionAttribute" /> class with the <see cref="P:System.Web.UI.WebControls.WebParts.WebDescriptionAttribute.Description" /> property set to an empty string ("").</summary>
		// Token: 0x040026BD RID: 9917
		public static readonly WebDescriptionAttribute Default = new WebDescriptionAttribute();

		// Token: 0x040026BE RID: 9918
		private string _description;
	}
}
