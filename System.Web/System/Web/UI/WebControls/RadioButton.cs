using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a radio button control.</summary>
	// Token: 0x020004A7 RID: 1191
	[Designer("System.Web.UI.Design.WebControls.CheckBoxDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SupportsEventValidation]
	public class RadioButton : CheckBox, IPostBackDataHandler
	{
		/// <summary>Gets or sets the name of the group that the radio button belongs to.</summary>
		/// <returns>The name of the group that the radio button belongs to. The default is an empty string ("").</returns>
		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x06003B9B RID: 15259 RVA: 0x000C18A0 File Offset: 0x000BFAA0
		// (set) Token: 0x06003B9C RID: 15260 RVA: 0x000C18CD File Offset: 0x000BFACD
		[DefaultValue("")]
		[WebCategory("Behavior")]
		[WebSysDescription("RadioButton_GroupName")]
		[Themeable(false)]
		public virtual string GroupName
		{
			get
			{
				string text = (string)this.ViewState["GroupName"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["GroupName"] = value;
			}
		}

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x06003B9D RID: 15261 RVA: 0x000C18E0 File Offset: 0x000BFAE0
		internal string UniqueGroupName
		{
			get
			{
				if (this._uniqueGroupName == null)
				{
					string text = this.GroupName;
					string uniqueID = this.UniqueID;
					if (uniqueID != null)
					{
						int num = uniqueID.LastIndexOf(base.IdSeparator);
						if (num >= 0)
						{
							if (text.Length > 0)
							{
								text = uniqueID.Substring(0, num + 1) + text;
							}
							else if (this.NamingContainer is RadioButtonList)
							{
								text = uniqueID.Substring(0, num);
							}
						}
						if (text.Length == 0)
						{
							text = uniqueID;
						}
					}
					this._uniqueGroupName = text;
				}
				return this._uniqueGroupName;
			}
		}

		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x06003B9E RID: 15262 RVA: 0x000C1960 File Offset: 0x000BFB60
		internal string ValueAttribute
		{
			get
			{
				string text = base.Attributes["value"];
				if (text == null)
				{
					base.EnsureID();
					if (this.ID != null)
					{
						text = this.ID;
					}
					else
					{
						text = this.UniqueID;
					}
				}
				return text;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IPostBackDataHandler.LoadPostData(System.String,System.Collections.Specialized.NameValueCollection)" />.</summary>
		/// <param name="postDataKey">A string.</param>
		/// <param name="postCollection">A name value collection that represents the posted collection of data. </param>
		/// <returns>
		///     <see langword="true" /> if <see cref="T:System.Web.UI.WebControls.RadioButton" /> is checked; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x06003B9F RID: 15263 RVA: 0x0008DE0A File Offset: 0x0008C00A
		bool IPostBackDataHandler.LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			return this.LoadPostData(postDataKey, postCollection);
		}

		/// <summary>Processes postback data for the <see cref="T:System.Web.UI.WebControls.RadioButton" /> control.</summary>
		/// <param name="postDataKey">The key identifier for the control.</param>
		/// <param name="postCollection">The collection of all incoming name values.</param>
		/// <returns>
		///     <see langword="true" /> if the data for the <see cref="T:System.Web.UI.WebControls.RadioButton" /> has changed; otherwise, <see langword="false" />.</returns>
		// Token: 0x06003BA0 RID: 15264 RVA: 0x000C19A0 File Offset: 0x000BFBA0
		protected override bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[this.UniqueGroupName];
			bool flag = false;
			if (text != null && text.Equals(this.ValueAttribute))
			{
				base.ValidateEvent(this.UniqueGroupName, text);
				if (!this.Checked)
				{
					this.Checked = true;
					flag = true;
				}
			}
			else if (this.Checked)
			{
				this.Checked = false;
			}
			return flag;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Web.UI.IPostBackDataHandler.RaisePostDataChangedEvent" />.</summary>
		// Token: 0x06003BA1 RID: 15265 RVA: 0x0008DE54 File Offset: 0x0008C054
		void IPostBackDataHandler.RaisePostDataChangedEvent()
		{
			this.RaisePostDataChangedEvent();
		}

		/// <summary>Raises the <see cref="E:System.Windows.Forms.RadioButton.CheckedChanged" /> event, if the <see cref="P:System.Windows.Forms.RadioButton.Checked" /> property has changed on postback.</summary>
		// Token: 0x06003BA2 RID: 15266 RVA: 0x000C1A00 File Offset: 0x000BFC00
		protected override void RaisePostDataChangedEvent()
		{
			if (this.AutoPostBack && !this.Page.IsPostBackEventControlRegistered)
			{
				this.Page.AutoPostBackControl = this;
				if (this.CausesValidation)
				{
					this.Page.Validate(this.ValidationGroup);
				}
			}
			this.OnCheckedChanged(EventArgs.Empty);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06003BA3 RID: 15267 RVA: 0x000C1A52 File Offset: 0x000BFC52
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page != null && !this.Checked && this.Enabled)
			{
				this.Page.RegisterRequiresPostBack(this);
			}
		}

		// Token: 0x06003BA4 RID: 15268 RVA: 0x000C1A80 File Offset: 0x000BFC80
		internal override void RenderInputTag(HtmlTextWriter writer, string clientID, string onClick)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Id, clientID);
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "radio");
			writer.AddAttribute(HtmlTextWriterAttribute.Name, this.UniqueGroupName);
			writer.AddAttribute(HtmlTextWriterAttribute.Value, this.ValueAttribute);
			if (this.Page != null)
			{
				this.Page.ClientScript.RegisterForEventValidation(this.UniqueGroupName, this.ValueAttribute);
			}
			if (this.Checked)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Checked, "checked");
			}
			if (!base.IsEnabled && this.SupportsDisabledAttribute)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
			}
			if (this.AutoPostBack && !this.Checked && this.Page != null)
			{
				PostBackOptions postBackOptions = new PostBackOptions(this, string.Empty);
				if (this.CausesValidation)
				{
					postBackOptions.PerformValidation = true;
					postBackOptions.ValidationGroup = this.ValidationGroup;
				}
				if (this.Page.Form != null)
				{
					postBackOptions.AutoPostBack = true;
				}
				onClick = Util.MergeScript(onClick, this.Page.ClientScript.GetPostBackEventReference(postBackOptions));
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, onClick);
				if (base.EnableLegacyRendering)
				{
					writer.AddAttribute("language", "javascript", false);
				}
			}
			else if (onClick != null)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Onclick, onClick);
			}
			string accessKey = this.AccessKey;
			if (accessKey.Length > 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, accessKey);
			}
			int tabIndex = (int)this.TabIndex;
			if (tabIndex != 0)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, tabIndex.ToString(NumberFormatInfo.InvariantInfo));
			}
			if (this._inputAttributes != null && this._inputAttributes.Count != 0)
			{
				this._inputAttributes.AddAttributes(writer);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
		}

		// Token: 0x04002345 RID: 9029
		private string _uniqueGroupName;
	}
}
