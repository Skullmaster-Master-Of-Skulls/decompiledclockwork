using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Defines the friendly name for a property of a Web Parts control.</summary>
	// Token: 0x02000575 RID: 1397
	[AttributeUsage(AttributeTargets.Property)]
	public class WebDisplayNameAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebDisplayNameAttribute" /> class without a specified name. </summary>
		// Token: 0x060046CB RID: 18123 RVA: 0x000E9D02 File Offset: 0x000E7F02
		public WebDisplayNameAttribute()
			: this(string.Empty)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebDisplayNameAttribute" /> class with a specified display name.</summary>
		/// <param name="displayName">The friendly name to use in a <see cref="T:System.Web.UI.WebControls.WebParts.PropertyGridEditorPart" />.  </param>
		// Token: 0x060046CC RID: 18124 RVA: 0x000E9D0F File Offset: 0x000E7F0F
		public WebDisplayNameAttribute(string displayName)
		{
			this._displayName = displayName;
		}

		/// <summary>Gets the name of a property to display in a <see cref="T:System.Web.UI.WebControls.WebParts.PropertyGridEditorPart" /> control.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the value to display in a <see cref="T:System.Web.UI.WebControls.WebParts.PropertyGridEditorPart" />.</returns>
		// Token: 0x170014D0 RID: 5328
		// (get) Token: 0x060046CD RID: 18125 RVA: 0x000E9D1E File Offset: 0x000E7F1E
		public virtual string DisplayName
		{
			get
			{
				return this.DisplayNameValue;
			}
		}

		/// <summary>Gets or sets the name to display in the <see cref="T:System.Web.UI.WebControls.WebParts.PropertyGridEditorPart" /> control.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the value to display in a <see cref="T:System.Web.UI.WebControls.WebParts.PropertyGridEditorPart" />.</returns>
		// Token: 0x170014D1 RID: 5329
		// (get) Token: 0x060046CE RID: 18126 RVA: 0x000E9D26 File Offset: 0x000E7F26
		// (set) Token: 0x060046CF RID: 18127 RVA: 0x000E9D2E File Offset: 0x000E7F2E
		protected string DisplayNameValue
		{
			get
			{
				return this._displayName;
			}
			set
			{
				this._displayName = value;
			}
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> to compare with this instance, or <see langword="null" />. </param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060046D0 RID: 18128 RVA: 0x000E9D38 File Offset: 0x000E7F38
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			WebDisplayNameAttribute webDisplayNameAttribute = obj as WebDisplayNameAttribute;
			return webDisplayNameAttribute != null && webDisplayNameAttribute.DisplayName == this.DisplayName;
		}

		/// <summary>Returns the hash code for the display name value.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060046D1 RID: 18129 RVA: 0x000E9D68 File Offset: 0x000E7F68
		public override int GetHashCode()
		{
			return this.DisplayName.GetHashCode();
		}

		/// <summary>Determines whether the current instance is set to the default value.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.WebParts.WebDisplayNameAttribute" /> equals <see cref="F:System.Web.UI.WebControls.WebParts.WebDisplayNameAttribute.Default" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060046D2 RID: 18130 RVA: 0x000E9D75 File Offset: 0x000E7F75
		public override bool IsDefaultAttribute()
		{
			return this.Equals(WebDisplayNameAttribute.Default);
		}

		/// <summary>Represents an instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebDisplayNameAttribute" /> class with the <see cref="P:System.Web.UI.WebControls.WebParts.WebDisplayNameAttribute.DisplayName" /> property set to an empty string ("").</summary>
		// Token: 0x040026BF RID: 9919
		public static readonly WebDisplayNameAttribute Default = new WebDisplayNameAttribute();

		// Token: 0x040026C0 RID: 9920
		private string _displayName;
	}
}
