using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Indicates whether the designated property of a Web Parts control is displayed in a <see cref="T:System.Web.UI.WebControls.WebParts.PropertyGridEditorPart" /> object.</summary>
	/// <exception cref="T:System.Web.AspNetHostingPermission">for operating in a hosted environment. Demand value: <see cref="F:System.Security.Permissions.SecurityAction.LinkDemand" />; Permission value: <see cref="F:System.Web.AspNetHostingPermissionLevel.Minimal" />.</exception>
	// Token: 0x02000573 RID: 1395
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class WebBrowsableAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebBrowsableAttribute" /> class with the <see cref="P:System.Web.UI.WebControls.WebParts.WebBrowsableAttribute.Browsable" /> property set to <see langword="true" />.</summary>
		// Token: 0x060046BB RID: 18107 RVA: 0x000E9BEC File Offset: 0x000E7DEC
		public WebBrowsableAttribute()
			: this(true)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebBrowsableAttribute" /> class with the specified value for the <see cref="P:System.Web.UI.WebControls.WebParts.WebBrowsableAttribute.Browsable" /> property.</summary>
		/// <param name="browsable">A Boolean value indicating whether the property should be displayed in a <see cref="T:System.Web.UI.WebControls.WebParts.PropertyGridEditorPart" />. </param>
		// Token: 0x060046BC RID: 18108 RVA: 0x000E9BF5 File Offset: 0x000E7DF5
		public WebBrowsableAttribute(bool browsable)
		{
			this._browsable = browsable;
		}

		/// <summary>Gets a value indicating whether a <see cref="T:System.Web.UI.WebControls.WebParts.PropertyGridEditorPart" /> control should display a specific property of a Web Parts control.</summary>
		/// <returns>
		///     <see langword="true" /> if <see cref="T:System.Web.UI.WebControls.WebParts.PropertyGridEditorPart" /> will display the property; otherwise, <see langword="false" />.</returns>
		// Token: 0x170014CD RID: 5325
		// (get) Token: 0x060046BD RID: 18109 RVA: 0x000E9C04 File Offset: 0x000E7E04
		public bool Browsable
		{
			get
			{
				return this._browsable;
			}
		}

		/// <summary>Returns a value that indicates whether this instance is equal to a specified object.</summary>
		/// <param name="obj">An <see cref="T:System.Object" /> to compare with this instance, or <see langword="null" />. </param>
		/// <returns>
		///     <see langword="true" /> if <paramref name="obj" /> equals the type and value of this instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x060046BE RID: 18110 RVA: 0x000E9C0C File Offset: 0x000E7E0C
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			WebBrowsableAttribute webBrowsableAttribute = obj as WebBrowsableAttribute;
			return webBrowsableAttribute != null && webBrowsableAttribute.Browsable == this.Browsable;
		}

		/// <summary>Returns the hash code for the display name value.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060046BF RID: 18111 RVA: 0x000E9C39 File Offset: 0x000E7E39
		public override int GetHashCode()
		{
			return this._browsable.GetHashCode();
		}

		/// <summary>Determines whether the current instance is set to the default value.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.WebParts.WebBrowsableAttribute" /> equals <see cref="F:System.Web.UI.WebControls.WebParts.WebBrowsableAttribute.Default" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060046C0 RID: 18112 RVA: 0x000E9C46 File Offset: 0x000E7E46
		public override bool IsDefaultAttribute()
		{
			return this.Equals(WebBrowsableAttribute.Default);
		}

		/// <summary>Represents an instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebBrowsableAttribute" /> class with the <see cref="P:System.Web.UI.WebControls.WebParts.WebBrowsableAttribute.Browsable" /> property set to <see langword="true" />.</summary>
		// Token: 0x040026B9 RID: 9913
		public static readonly WebBrowsableAttribute Yes = new WebBrowsableAttribute(true);

		/// <summary>Represents an instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebBrowsableAttribute" /> class with the <see cref="P:System.Web.UI.WebControls.WebParts.WebBrowsableAttribute.Browsable" /> property set to <see langword="false" />.</summary>
		// Token: 0x040026BA RID: 9914
		public static readonly WebBrowsableAttribute No = new WebBrowsableAttribute(false);

		/// <summary>Represents an instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebBrowsableAttribute" /> class with the <see cref="P:System.Web.UI.WebControls.WebParts.WebBrowsableAttribute.Browsable" /> property set to the default value, which is <see langword="false" />.</summary>
		// Token: 0x040026BB RID: 9915
		public static readonly WebBrowsableAttribute Default = WebBrowsableAttribute.No;

		// Token: 0x040026BC RID: 9916
		private bool _browsable;
	}
}
