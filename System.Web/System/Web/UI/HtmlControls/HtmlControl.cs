using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.HtmlControls
{
	/// <summary>Defines the methods, properties, and events common to all HTML server controls in the ASP.NET page framework.</summary>
	// Token: 0x02000344 RID: 836
	[Designer("System.Web.UI.Design.HtmlIntrinsicControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ToolboxItem(false)]
	public abstract class HtmlControl : Control, IAttributeAccessor
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlControl" /> class using default values.</summary>
		// Token: 0x06002687 RID: 9863 RVA: 0x0007E536 File Offset: 0x0007C736
		protected HtmlControl()
			: this("span")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.HtmlControls.HtmlControl" /> class using the specified tag.</summary>
		/// <param name="tag">A string that specifies the tag name of the control. </param>
		// Token: 0x06002688 RID: 9864 RVA: 0x0007E543 File Offset: 0x0007C743
		protected HtmlControl(string tag)
		{
			this._tagName = tag;
		}

		/// <summary>Gets a collection of all attribute name and value pairs expressed on a server control tag within the ASP.NET page.</summary>
		/// <returns>A <see cref="T:System.Web.UI.AttributeCollection" /> object that contains all attribute name and value pairs expressed on a server control tag within the Web page.</returns>
		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06002689 RID: 9865 RVA: 0x0007E552 File Offset: 0x0007C752
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public AttributeCollection Attributes
		{
			get
			{
				if (this._attributes == null)
				{
					this._attributes = new AttributeCollection(this.ViewState);
				}
				return this._attributes;
			}
		}

		/// <summary>Gets a collection of all cascading style sheet (CSS) properties applied to a specified HTML server control in the ASP.NET file.</summary>
		/// <returns>A <see cref="T:System.Web.UI.CssStyleCollection" /> object that contains the style properties for the HTML server control.</returns>
		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x0600268A RID: 9866 RVA: 0x0007E573 File Offset: 0x0007C773
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public CssStyleCollection Style
		{
			get
			{
				return this.Attributes.CssStyle;
			}
		}

		/// <summary>Gets the element name of a tag that contains a <see langword="runat=server" /> attribute and value pair.</summary>
		/// <returns>The element name of the specified tag.</returns>
		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x0600268B RID: 9867 RVA: 0x0007E580 File Offset: 0x0007C780
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string TagName
		{
			get
			{
				return this._tagName;
			}
		}

		/// <summary>Gets or sets a value indicating whether the HTML server control is disabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the control is disabled; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x0600268C RID: 9868 RVA: 0x0007E588 File Offset: 0x0007C788
		// (set) Token: 0x0600268D RID: 9869 RVA: 0x0007E5B6 File Offset: 0x0007C7B6
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[TypeConverter(typeof(MinimizableAttributeTypeConverter))]
		public bool Disabled
		{
			get
			{
				string text = this.Attributes["disabled"];
				return text != null && text.Equals("disabled");
			}
			set
			{
				if (value)
				{
					this.Attributes["disabled"] = "disabled";
					return;
				}
				this.Attributes["disabled"] = null;
			}
		}

		/// <summary>Gets a value that indicates whether the <see cref="T:System.Web.UI.HtmlControls.HtmlControl" /> view state is case-sensitive.</summary>
		/// <returns>
		///     <see langword="true" /> in all cases.</returns>
		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x0600268E RID: 9870 RVA: 0x000097B7 File Offset: 0x000079B7
		protected override bool ViewStateIgnoresCase
		{
			get
			{
				return true;
			}
		}

		/// <summary>Creates a new <see cref="T:System.Web.UI.ControlCollection" /> object to hold the child controls (both literal and server) of the server control.</summary>
		/// <returns>A <see cref="T:System.Web.UI.ControlCollection" /> object to contain the current server control's child server controls.</returns>
		// Token: 0x0600268F RID: 9871 RVA: 0x0006080F File Offset: 0x0005EA0F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		/// <summary>Writes content to render on a client to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream to render on the client.</param>
		// Token: 0x06002690 RID: 9872 RVA: 0x0007E5E2 File Offset: 0x0007C7E2
		protected internal override void Render(HtmlTextWriter writer)
		{
			this.RenderBeginTag(writer);
		}

		/// <summary>Renders the <see cref="T:System.Web.UI.HtmlControls.HtmlControl" /> control's attributes into the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered content.</param>
		// Token: 0x06002691 RID: 9873 RVA: 0x0007E5EB File Offset: 0x0007C7EB
		protected virtual void RenderAttributes(HtmlTextWriter writer)
		{
			if (this.ID != null)
			{
				writer.WriteAttribute("id", this.ClientID);
			}
			this.Attributes.Render(writer);
		}

		/// <summary>Renders the opening HTML tag of the control into the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered content.</param>
		// Token: 0x06002692 RID: 9874 RVA: 0x0007E612 File Offset: 0x0007C812
		protected virtual void RenderBeginTag(HtmlTextWriter writer)
		{
			writer.WriteBeginTag(this.TagName);
			this.RenderAttributes(writer);
			writer.Write('>');
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IAttributeAccessor.GetAttribute(System.String)" />. </summary>
		/// <param name="name">The attribute name.</param>
		/// <returns>The value of this attribute on the element, as a <see cref="T:System.String" /> value. If the specified attribute does not exist on this element, returns an empty string ("").</returns>
		// Token: 0x06002693 RID: 9875 RVA: 0x0007E62F File Offset: 0x0007C82F
		string IAttributeAccessor.GetAttribute(string name)
		{
			return this.GetAttribute(name);
		}

		/// <summary>Gets the value of the named attribute on the <see cref="T:System.Web.UI.HtmlControls.HtmlControl" /> control.</summary>
		/// <param name="name">The name of the attribute. This argument is case-insensitive.</param>
		/// <returns>The value of this attribute on the element, as a <see cref="T:System.String" /> value. If the specified attribute does not exist on this element, returns an empty string ("").</returns>
		// Token: 0x06002694 RID: 9876 RVA: 0x0007E638 File Offset: 0x0007C838
		protected virtual string GetAttribute(string name)
		{
			return this.Attributes[name];
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IAttributeAccessor.SetAttribute(System.String,System.String)" />. </summary>
		/// <param name="name">The name of the attribute to set.</param>
		/// <param name="value">The value to set the attribute to.</param>
		// Token: 0x06002695 RID: 9877 RVA: 0x0007E646 File Offset: 0x0007C846
		void IAttributeAccessor.SetAttribute(string name, string value)
		{
			this.SetAttribute(name, value);
		}

		/// <summary>Sets the value of the named attribute on the <see cref="T:System.Web.UI.HtmlControls.HtmlControl" /> control.</summary>
		/// <param name="name">The name of the attribute to set.</param>
		/// <param name="value">The value to set the attribute to.</param>
		// Token: 0x06002696 RID: 9878 RVA: 0x0007E650 File Offset: 0x0007C850
		protected virtual void SetAttribute(string name, string value)
		{
			this.Attributes[name] = value;
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x0007E660 File Offset: 0x0007C860
		internal void PreProcessRelativeReferenceAttribute(HtmlTextWriter writer, string attribName)
		{
			string text = this.Attributes[attribName];
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			try
			{
				text = base.ResolveClientUrl(text);
			}
			catch (Exception ex)
			{
				throw new HttpException(SR.GetString("Property_Had_Malformed_Url", new object[] { attribName, ex.Message }));
			}
			writer.WriteAttribute(attribName, text);
			this.Attributes.Remove(attribName);
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x0007E6D8 File Offset: 0x0007C8D8
		internal static string MapStringAttributeToString(string s)
		{
			if (s != null && s.Length == 0)
			{
				return null;
			}
			return s;
		}

		// Token: 0x06002699 RID: 9881 RVA: 0x0007E6E8 File Offset: 0x0007C8E8
		internal static string MapIntegerAttributeToString(int n)
		{
			if (n == -1)
			{
				return null;
			}
			return n.ToString(NumberFormatInfo.InvariantInfo);
		}

		// Token: 0x04001DB6 RID: 7606
		internal string _tagName;

		// Token: 0x04001DB7 RID: 7607
		private AttributeCollection _attributes;
	}
}
