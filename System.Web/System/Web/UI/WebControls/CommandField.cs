using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	/// <summary>Represents a special field that displays command buttons to perform selecting, editing, inserting, or deleting operations in a data-bound control.</summary>
	// Token: 0x02000399 RID: 921
	public class CommandField : ButtonFieldBase
	{
		/// <summary>Gets or sets the URL to an image to display for the Cancel button in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>The URL to an image to display for the Cancel button in a <see cref="T:System.Web.UI.WebControls.CommandField" />. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06002BF5 RID: 11253 RVA: 0x0008F390 File Offset: 0x0008D590
		// (set) Token: 0x06002BF6 RID: 11254 RVA: 0x0008F3BD File Offset: 0x0008D5BD
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebSysDescription("CommandField_CancelImageUrl")]
		[UrlProperty]
		public virtual string CancelImageUrl
		{
			get
			{
				object obj = base.ViewState["CancelImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["CancelImageUrl"]))
				{
					base.ViewState["CancelImageUrl"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the caption for the Cancel button displayed in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>The caption for the Cancel button in a <see cref="T:System.Web.UI.WebControls.CommandField" />. The default is "Cancel".</returns>
		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06002BF7 RID: 11255 RVA: 0x0008F3F0 File Offset: 0x0008D5F0
		// (set) Token: 0x06002BF8 RID: 11256 RVA: 0x0008F422 File Offset: 0x0008D622
		[WebCategory("Appearance")]
		[Localizable(true)]
		[WebSysDefaultValue("CommandField_DefaultCancelCaption")]
		[WebSysDescription("CommandField_CancelText")]
		public virtual string CancelText
		{
			get
			{
				object obj = base.ViewState["CancelText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("CommandField_DefaultCancelCaption");
			}
			set
			{
				if (!object.Equals(value, base.ViewState["CancelText"]))
				{
					base.ViewState["CancelText"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether validation is performed when the user clicks a button in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>
		///     <see langword="true" /> to perform validation when the user clicks a button in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06002BF9 RID: 11257 RVA: 0x0008F454 File Offset: 0x0008D654
		// (set) Token: 0x06002BFA RID: 11258 RVA: 0x0008F47D File Offset: 0x0008D67D
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("ButtonFieldBase_CausesValidation")]
		public override bool CausesValidation
		{
			get
			{
				object obj = base.ViewState["CausesValidation"];
				return obj == null || (bool)obj;
			}
			set
			{
				base.CausesValidation = value;
			}
		}

		/// <summary>Gets or sets the URL to an image to display for a Delete button in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>The URL to an image to display for a Delete button in a <see cref="T:System.Web.UI.WebControls.CommandField" />. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06002BFB RID: 11259 RVA: 0x0008F488 File Offset: 0x0008D688
		// (set) Token: 0x06002BFC RID: 11260 RVA: 0x0008F4B5 File Offset: 0x0008D6B5
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebSysDescription("CommandField_DeleteImageUrl")]
		[UrlProperty]
		public virtual string DeleteImageUrl
		{
			get
			{
				object obj = base.ViewState["DeleteImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["DeleteImageUrl"]))
				{
					base.ViewState["DeleteImageUrl"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the caption for a Delete button in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>The caption for a Delete button in a <see cref="T:System.Web.UI.WebControls.CommandField" />. The default is "Delete".</returns>
		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06002BFD RID: 11261 RVA: 0x0008F4E8 File Offset: 0x0008D6E8
		// (set) Token: 0x06002BFE RID: 11262 RVA: 0x0008F51A File Offset: 0x0008D71A
		[WebCategory("Appearance")]
		[Localizable(true)]
		[WebSysDefaultValue("CommandField_DefaultDeleteCaption")]
		[WebSysDescription("CommandField_DeleteText")]
		public virtual string DeleteText
		{
			get
			{
				object obj = base.ViewState["DeleteText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("CommandField_DefaultDeleteCaption");
			}
			set
			{
				if (!object.Equals(value, base.ViewState["DeleteText"]))
				{
					base.ViewState["DeleteText"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the URL to an image to display for an Edit button in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>The URL to an image to display for an Edit button in a <see cref="T:System.Web.UI.WebControls.CommandField" />. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06002BFF RID: 11263 RVA: 0x0008F54C File Offset: 0x0008D74C
		// (set) Token: 0x06002C00 RID: 11264 RVA: 0x0008F579 File Offset: 0x0008D779
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebSysDescription("CommandField_EditImageUrl")]
		[UrlProperty]
		public virtual string EditImageUrl
		{
			get
			{
				object obj = base.ViewState["EditImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["EditImageUrl"]))
				{
					base.ViewState["EditImageUrl"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the caption for an Edit button in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>The caption for an Edit button in a <see cref="T:System.Web.UI.WebControls.CommandField" />. The default is "Edit".</returns>
		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06002C01 RID: 11265 RVA: 0x0008F5AC File Offset: 0x0008D7AC
		// (set) Token: 0x06002C02 RID: 11266 RVA: 0x0008F5DE File Offset: 0x0008D7DE
		[WebCategory("Appearance")]
		[Localizable(true)]
		[WebSysDefaultValue("CommandField_DefaultEditCaption")]
		[WebSysDescription("CommandField_EditText")]
		public virtual string EditText
		{
			get
			{
				object obj = base.ViewState["EditText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("CommandField_DefaultEditCaption");
			}
			set
			{
				if (!object.Equals(value, base.ViewState["EditText"]))
				{
					base.ViewState["EditText"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the URL to an image to display for the Insert button in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>The URL to an image to display for the Insert button in a <see cref="T:System.Web.UI.WebControls.CommandField" />. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x06002C03 RID: 11267 RVA: 0x0008F610 File Offset: 0x0008D810
		// (set) Token: 0x06002C04 RID: 11268 RVA: 0x0008F63D File Offset: 0x0008D83D
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebSysDescription("CommandField_InsertImageUrl")]
		[UrlProperty]
		public virtual string InsertImageUrl
		{
			get
			{
				object obj = base.ViewState["InsertImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["InsertImageUrl"]))
				{
					base.ViewState["InsertImageUrl"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the caption for the Insert button in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>The caption for the Insert button in a <see cref="T:System.Web.UI.WebControls.CommandField" />. The default is "Insert".</returns>
		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x06002C05 RID: 11269 RVA: 0x0008F670 File Offset: 0x0008D870
		// (set) Token: 0x06002C06 RID: 11270 RVA: 0x0008F6A2 File Offset: 0x0008D8A2
		[WebCategory("Appearance")]
		[Localizable(true)]
		[WebSysDefaultValue("CommandField_DefaultInsertCaption")]
		[WebSysDescription("CommandField_InsertText")]
		public virtual string InsertText
		{
			get
			{
				object obj = base.ViewState["InsertText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("CommandField_DefaultInsertCaption");
			}
			set
			{
				if (!object.Equals(value, base.ViewState["InsertText"]))
				{
					base.ViewState["InsertText"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the URL to an image to display for the New button in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>The URL to an image to display for the New button in a <see cref="T:System.Web.UI.WebControls.CommandField" />. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x06002C07 RID: 11271 RVA: 0x0008F6D4 File Offset: 0x0008D8D4
		// (set) Token: 0x06002C08 RID: 11272 RVA: 0x0008F701 File Offset: 0x0008D901
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebSysDescription("CommandField_NewImageUrl")]
		[UrlProperty]
		public virtual string NewImageUrl
		{
			get
			{
				object obj = base.ViewState["NewImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["NewImageUrl"]))
				{
					base.ViewState["NewImageUrl"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the caption for the New button in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>The caption for the New button in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field. The default is "New".</returns>
		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x06002C09 RID: 11273 RVA: 0x0008F734 File Offset: 0x0008D934
		// (set) Token: 0x06002C0A RID: 11274 RVA: 0x0008F766 File Offset: 0x0008D966
		[WebCategory("Appearance")]
		[Localizable(true)]
		[WebSysDefaultValue("CommandField_DefaultNewCaption")]
		[WebSysDescription("CommandField_NewText")]
		public virtual string NewText
		{
			get
			{
				object obj = base.ViewState["NewText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("CommandField_DefaultNewCaption");
			}
			set
			{
				if (!object.Equals(value, base.ViewState["NewText"]))
				{
					base.ViewState["NewText"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the URL to an image to display for a Select button in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>The URL to an image to display for a Select button in a <see cref="T:System.Web.UI.WebControls.CommandField" />. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x06002C0B RID: 11275 RVA: 0x0008F798 File Offset: 0x0008D998
		// (set) Token: 0x06002C0C RID: 11276 RVA: 0x0008F7C5 File Offset: 0x0008D9C5
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebSysDescription("CommandField_SelectImageUrl")]
		[UrlProperty]
		public virtual string SelectImageUrl
		{
			get
			{
				object obj = base.ViewState["SelectImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["SelectImageUrl"]))
				{
					base.ViewState["SelectImageUrl"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the caption for a Select button in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>The caption for a Select button in a <see cref="T:System.Web.UI.WebControls.CommandField" />. The default is "Select".</returns>
		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x06002C0D RID: 11277 RVA: 0x0008F7F8 File Offset: 0x0008D9F8
		// (set) Token: 0x06002C0E RID: 11278 RVA: 0x0008F82A File Offset: 0x0008DA2A
		[WebCategory("Appearance")]
		[Localizable(true)]
		[WebSysDefaultValue("CommandField_DefaultSelectCaption")]
		[WebSysDescription("CommandField_SelectText")]
		public virtual string SelectText
		{
			get
			{
				object obj = base.ViewState["SelectText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("CommandField_DefaultSelectCaption");
			}
			set
			{
				if (!object.Equals(value, base.ViewState["SelectText"]))
				{
					base.ViewState["SelectText"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether a Cancel button is displayed in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>
		///     <see langword="true" /> to display a Cancel button in a <see cref="T:System.Web.UI.WebControls.CommandField" />; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x06002C0F RID: 11279 RVA: 0x0008F85C File Offset: 0x0008DA5C
		// (set) Token: 0x06002C10 RID: 11280 RVA: 0x0008F888 File Offset: 0x0008DA88
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("CommandField_ShowCancelButton")]
		public virtual bool ShowCancelButton
		{
			get
			{
				object obj = base.ViewState["ShowCancelButton"];
				return obj == null || (bool)obj;
			}
			set
			{
				object obj = base.ViewState["ShowCancelButton"];
				if (obj == null || (bool)obj != value)
				{
					base.ViewState["ShowCancelButton"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether a Delete button is displayed in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>
		///     <see langword="true" /> to display a Delete button in a <see cref="T:System.Web.UI.WebControls.CommandField" />; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06002C11 RID: 11281 RVA: 0x0008F8D0 File Offset: 0x0008DAD0
		// (set) Token: 0x06002C12 RID: 11282 RVA: 0x0008F8FC File Offset: 0x0008DAFC
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("CommandField_ShowDeleteButton")]
		public virtual bool ShowDeleteButton
		{
			get
			{
				object obj = base.ViewState["ShowDeleteButton"];
				return obj != null && (bool)obj;
			}
			set
			{
				object obj = base.ViewState["ShowDeleteButton"];
				if (obj == null || (bool)obj != value)
				{
					base.ViewState["ShowDeleteButton"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether an Edit button is displayed in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>
		///     <see langword="true" /> to display an Edit button in a <see cref="T:System.Web.UI.WebControls.CommandField" />; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x06002C13 RID: 11283 RVA: 0x0008F944 File Offset: 0x0008DB44
		// (set) Token: 0x06002C14 RID: 11284 RVA: 0x0008F970 File Offset: 0x0008DB70
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("CommandField_ShowEditButton")]
		public virtual bool ShowEditButton
		{
			get
			{
				object obj = base.ViewState["ShowEditButton"];
				return obj != null && (bool)obj;
			}
			set
			{
				object obj = base.ViewState["ShowEditButton"];
				if (obj == null || (bool)obj != value)
				{
					base.ViewState["ShowEditButton"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether a Select button is displayed in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>
		///     <see langword="true" /> to display a Select button in a <see cref="T:System.Web.UI.WebControls.CommandField" />; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x06002C15 RID: 11285 RVA: 0x0008F9B8 File Offset: 0x0008DBB8
		// (set) Token: 0x06002C16 RID: 11286 RVA: 0x0008F9E4 File Offset: 0x0008DBE4
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("CommandField_ShowSelectButton")]
		public virtual bool ShowSelectButton
		{
			get
			{
				object obj = base.ViewState["ShowSelectButton"];
				return obj != null && (bool)obj;
			}
			set
			{
				object obj = base.ViewState["ShowSelectButton"];
				if (obj == null || (bool)obj != value)
				{
					base.ViewState["ShowSelectButton"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether a New button is displayed in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>
		///     <see langword="true" /> to display a New button in a <see cref="T:System.Web.UI.WebControls.CommandField" />; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x06002C17 RID: 11287 RVA: 0x0008FA2C File Offset: 0x0008DC2C
		// (set) Token: 0x06002C18 RID: 11288 RVA: 0x0008FA58 File Offset: 0x0008DC58
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("CommandField_ShowInsertButton")]
		public virtual bool ShowInsertButton
		{
			get
			{
				object obj = base.ViewState["ShowInsertButton"];
				return obj != null && (bool)obj;
			}
			set
			{
				object obj = base.ViewState["ShowInsertButton"];
				if (obj == null || (bool)obj != value)
				{
					base.ViewState["ShowInsertButton"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the URL to an image to display for an Update button in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>The URL for an image to display for an Update button in a <see cref="T:System.Web.UI.WebControls.CommandField" />. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x06002C19 RID: 11289 RVA: 0x0008FAA0 File Offset: 0x0008DCA0
		// (set) Token: 0x06002C1A RID: 11290 RVA: 0x0008FACD File Offset: 0x0008DCCD
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[WebSysDescription("CommandField_UpdateImageUrl")]
		[UrlProperty]
		public virtual string UpdateImageUrl
		{
			get
			{
				object obj = base.ViewState["UpdateImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				if (!object.Equals(value, base.ViewState["UpdateImageUrl"]))
				{
					base.ViewState["UpdateImageUrl"] = value;
					this.OnFieldChanged();
				}
			}
		}

		/// <summary>Gets or sets the caption for an Update button in a <see cref="T:System.Web.UI.WebControls.CommandField" /> field.</summary>
		/// <returns>The caption for an Update button in a <see cref="T:System.Web.UI.WebControls.CommandField" />. The default is "Update".</returns>
		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x06002C1B RID: 11291 RVA: 0x0008FB00 File Offset: 0x0008DD00
		// (set) Token: 0x06002C1C RID: 11292 RVA: 0x0008FB32 File Offset: 0x0008DD32
		[WebCategory("Appearance")]
		[Localizable(true)]
		[WebSysDefaultValue("CommandField_DefaultUpdateCaption")]
		[WebSysDescription("CommandField_UpdateText")]
		public virtual string UpdateText
		{
			get
			{
				object obj = base.ViewState["UpdateText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("CommandField_DefaultUpdateCaption");
			}
			set
			{
				if (!object.Equals(value, base.ViewState["UpdateText"]))
				{
					base.ViewState["UpdateText"] = value;
					this.OnFieldChanged();
				}
			}
		}

		// Token: 0x06002C1D RID: 11293 RVA: 0x0008FB64 File Offset: 0x0008DD64
		private void AddButtonToCell(DataControlFieldCell cell, string commandName, string buttonText, bool causesValidation, string validationGroup, int rowIndex, string imageUrl)
		{
			IPostBackContainer postBackContainer = base.Control as IPostBackContainer;
			bool flag = true;
			IButtonControl buttonControl;
			switch (this.ButtonType)
			{
			case ButtonType.Button:
				if (postBackContainer != null && !causesValidation)
				{
					buttonControl = new DataControlButton(postBackContainer);
					flag = false;
					goto IL_0083;
				}
				buttonControl = new Button();
				goto IL_0083;
			case ButtonType.Link:
				if (postBackContainer != null && !causesValidation)
				{
					buttonControl = new DataControlLinkButton(postBackContainer);
					flag = false;
					goto IL_0083;
				}
				buttonControl = new DataControlLinkButton(null);
				goto IL_0083;
			}
			if (postBackContainer != null && !causesValidation)
			{
				buttonControl = new DataControlImageButton(postBackContainer);
				flag = false;
			}
			else
			{
				buttonControl = new ImageButton();
			}
			((ImageButton)buttonControl).ImageUrl = imageUrl;
			IL_0083:
			buttonControl.Text = buttonText;
			buttonControl.CommandName = commandName;
			buttonControl.CommandArgument = rowIndex.ToString(CultureInfo.InvariantCulture);
			if (flag)
			{
				buttonControl.CausesValidation = causesValidation;
			}
			buttonControl.ValidationGroup = validationGroup;
			cell.Controls.Add((WebControl)buttonControl);
		}

		/// <summary>Copies the properties of the current <see cref="T:System.Web.UI.WebControls.CommandField" /> object to the specified <see cref="T:System.Web.UI.WebControls.DataControlField" /> object.</summary>
		/// <param name="newField">The <see cref="T:System.Web.UI.WebControls.DataControlField" /> to copy the properties of the current <see cref="T:System.Web.UI.WebControls.CommandField" /> to.</param>
		// Token: 0x06002C1E RID: 11294 RVA: 0x0008FC38 File Offset: 0x0008DE38
		protected override void CopyProperties(DataControlField newField)
		{
			((CommandField)newField).CancelImageUrl = this.CancelImageUrl;
			((CommandField)newField).CancelText = this.CancelText;
			((CommandField)newField).DeleteImageUrl = this.DeleteImageUrl;
			((CommandField)newField).DeleteText = this.DeleteText;
			((CommandField)newField).EditImageUrl = this.EditImageUrl;
			((CommandField)newField).EditText = this.EditText;
			((CommandField)newField).InsertImageUrl = this.InsertImageUrl;
			((CommandField)newField).InsertText = this.InsertText;
			((CommandField)newField).NewImageUrl = this.NewImageUrl;
			((CommandField)newField).NewText = this.NewText;
			((CommandField)newField).SelectImageUrl = this.SelectImageUrl;
			((CommandField)newField).SelectText = this.SelectText;
			((CommandField)newField).UpdateImageUrl = this.UpdateImageUrl;
			((CommandField)newField).UpdateText = this.UpdateText;
			((CommandField)newField).ShowCancelButton = this.ShowCancelButton;
			((CommandField)newField).ShowDeleteButton = this.ShowDeleteButton;
			((CommandField)newField).ShowEditButton = this.ShowEditButton;
			((CommandField)newField).ShowSelectButton = this.ShowSelectButton;
			((CommandField)newField).ShowInsertButton = this.ShowInsertButton;
			base.CopyProperties(newField);
		}

		/// <summary>Creates an empty <see cref="T:System.Web.UI.WebControls.CommandField" /> object.</summary>
		/// <returns>An empty <see cref="T:System.Web.UI.WebControls.CommandField" />.</returns>
		// Token: 0x06002C1F RID: 11295 RVA: 0x0008FD8F File Offset: 0x0008DF8F
		protected override DataControlField CreateField()
		{
			return new CommandField();
		}

		/// <summary>Initializes the specified <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> object to the specified row state.</summary>
		/// <param name="cell">The <see cref="T:System.Web.UI.WebControls.DataControlFieldCell" /> to initialize.</param>
		/// <param name="cellType">One of the <see cref="T:System.Web.UI.WebControls.DataControlCellType" /> values.</param>
		/// <param name="rowState">One of the <see cref="T:System.Web.UI.WebControls.DataControlRowState" /> values.</param>
		/// <param name="rowIndex">The zero-based index of the row that contains the cell.</param>
		// Token: 0x06002C20 RID: 11296 RVA: 0x0008FD98 File Offset: 0x0008DF98
		public override void InitializeCell(DataControlFieldCell cell, DataControlCellType cellType, DataControlRowState rowState, int rowIndex)
		{
			base.InitializeCell(cell, cellType, rowState, rowIndex);
			bool showEditButton = this.ShowEditButton;
			bool showDeleteButton = this.ShowDeleteButton;
			bool showInsertButton = this.ShowInsertButton;
			bool showSelectButton = this.ShowSelectButton;
			bool showCancelButton = this.ShowCancelButton;
			bool flag = true;
			bool causesValidation = this.CausesValidation;
			string validationGroup = this.ValidationGroup;
			if (cellType == DataControlCellType.DataCell)
			{
				if ((rowState & (DataControlRowState.Edit | DataControlRowState.Insert)) != DataControlRowState.Normal)
				{
					if ((rowState & DataControlRowState.Edit) > DataControlRowState.Normal && showEditButton)
					{
						this.AddButtonToCell(cell, "Update", this.UpdateText, causesValidation, validationGroup, rowIndex, this.UpdateImageUrl);
						if (showCancelButton)
						{
							LiteralControl literalControl = new LiteralControl("&nbsp;");
							cell.Controls.Add(literalControl);
							this.AddButtonToCell(cell, "Cancel", this.CancelText, false, string.Empty, rowIndex, this.CancelImageUrl);
						}
					}
					if ((rowState & DataControlRowState.Insert) > DataControlRowState.Normal && showInsertButton)
					{
						this.AddButtonToCell(cell, "Insert", this.InsertText, causesValidation, validationGroup, rowIndex, this.InsertImageUrl);
						if (showCancelButton)
						{
							LiteralControl literalControl = new LiteralControl("&nbsp;");
							cell.Controls.Add(literalControl);
							this.AddButtonToCell(cell, "Cancel", this.CancelText, false, string.Empty, rowIndex, this.CancelImageUrl);
							return;
						}
					}
				}
				else
				{
					if (showEditButton)
					{
						this.AddButtonToCell(cell, "Edit", this.EditText, false, string.Empty, rowIndex, this.EditImageUrl);
						flag = false;
					}
					if (showDeleteButton)
					{
						if (!flag)
						{
							LiteralControl literalControl = new LiteralControl("&nbsp;");
							cell.Controls.Add(literalControl);
						}
						this.AddButtonToCell(cell, "Delete", this.DeleteText, false, string.Empty, rowIndex, this.DeleteImageUrl);
						flag = false;
					}
					if (showInsertButton)
					{
						if (!flag)
						{
							LiteralControl literalControl = new LiteralControl("&nbsp;");
							cell.Controls.Add(literalControl);
						}
						this.AddButtonToCell(cell, "New", this.NewText, false, string.Empty, rowIndex, this.NewImageUrl);
						flag = false;
					}
					if (showSelectButton)
					{
						if (!flag)
						{
							LiteralControl literalControl = new LiteralControl("&nbsp;");
							cell.Controls.Add(literalControl);
						}
						this.AddButtonToCell(cell, "Select", this.SelectText, false, string.Empty, rowIndex, this.SelectImageUrl);
					}
				}
			}
		}

		/// <summary>Determines whether the controls contained in a <see cref="T:System.Web.UI.WebControls.CommandField" /> object support callbacks.</summary>
		/// <exception cref="T:System.NotSupportedException">The Select button is displayed in the <see cref="T:System.Web.UI.WebControls.CommandField" /> object. The <see cref="T:System.Web.UI.WebControls.CommandField" />  class does support callbacks when the Select button is displayed.</exception>
		// Token: 0x06002C21 RID: 11297 RVA: 0x0008FFB7 File Offset: 0x0008E1B7
		public override void ValidateSupportsCallback()
		{
			if (this.ShowSelectButton)
			{
				throw new NotSupportedException(SR.GetString("CommandField_CallbacksNotSupported", new object[] { base.Control.ID }));
			}
		}
	}
}
