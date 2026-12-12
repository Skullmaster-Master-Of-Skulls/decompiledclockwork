using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides an editor control that enables end users to edit several user interface (UI) properties on an associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control. This class cannot be inherited.</summary>
	// Token: 0x02000527 RID: 1319
	public sealed class AppearanceEditorPart : EditorPart
	{
		/// <summary>Overrides the base property inherited from the <see cref="T:System.Web.UI.WebControls.Panel" /> control to hide the property from designers and prevent it from being affected by themes. Though it is public, this property is used for default rendering of this control and is not intended to be called from developer code.</summary>
		/// <returns>A string that contains the ID of the <see cref="T:System.Web.UI.WebControls.Button" /> control that receives the default focus in a <see cref="T:System.Web.UI.WebControls.Panel" /> control.</returns>
		// Token: 0x1700139A RID: 5018
		// (get) Token: 0x060042CE RID: 17102 RVA: 0x000D9AE6 File Offset: 0x000D7CE6
		// (set) Token: 0x060042CF RID: 17103 RVA: 0x000D9AEE File Offset: 0x000D7CEE
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Themeable(false)]
		public override string DefaultButton
		{
			get
			{
				return base.DefaultButton;
			}
			set
			{
				base.DefaultButton = value;
			}
		}

		// Token: 0x1700139B RID: 5019
		// (get) Token: 0x060042D0 RID: 17104 RVA: 0x000D9AF7 File Offset: 0x000D7CF7
		private bool HasError
		{
			get
			{
				return this._titleErrorMessage != null || this._heightErrorMessage != null || this._widthErrorMessage != null || this._chromeTypeErrorMessage != null || this._hiddenErrorMessage != null || this._directionErrorMessage != null;
			}
		}

		/// <summary>Gets or sets a title for the editor control.</summary>
		/// <returns>A string that is used as the title of the control. The default value is a calculated control name supplied by the Web Parts control set.</returns>
		// Token: 0x1700139C RID: 5020
		// (get) Token: 0x060042D1 RID: 17105 RVA: 0x000D9B2C File Offset: 0x000D7D2C
		// (set) Token: 0x060042D2 RID: 17106 RVA: 0x000D9B5E File Offset: 0x000D7D5E
		[WebSysDefaultValue("AppearanceEditorPart_PartTitle")]
		public override string Title
		{
			get
			{
				string text = (string)this.ViewState["Title"];
				if (text == null)
				{
					return SR.GetString("AppearanceEditorPart_PartTitle");
				}
				return text;
			}
			set
			{
				this.ViewState["Title"] = value;
			}
		}

		/// <summary>Saves the values from an <see cref="T:System.Web.UI.WebControls.WebParts.AppearanceEditorPart" /> control to the corresponding properties in the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <returns>
		///     <see langword="true" /> if the action of saving values from the <see cref="T:System.Web.UI.WebControls.WebParts.AppearanceEditorPart" /> control to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control is successful; otherwise (if an error occurs), <see langword="false" />.</returns>
		/// <exception cref="T:System.Exception">An error occurs when setting the value for any of the following properties on the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control that is being edited:
		///         <see cref="P:System.Web.UI.WebControls.WebParts.Part.Title" />
		///
		///         <see cref="P:System.Web.UI.WebControls.WebParts.Part.ChromeType" />
		///
		///         <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.Direction" />
		///
		///         <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.Height" />
		///
		///         <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.Width" />
		///
		///         <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.Hidden" />
		///       </exception>
		// Token: 0x060042D3 RID: 17107 RVA: 0x000D9B74 File Offset: 0x000D7D74
		public override bool ApplyChanges()
		{
			WebPart webPartToEdit = base.WebPartToEdit;
			if (webPartToEdit != null)
			{
				this.EnsureChildControls();
				bool allowLayoutChange = webPartToEdit.Zone.AllowLayoutChange;
				try
				{
					webPartToEdit.Title = this._title.Text;
				}
				catch (Exception ex)
				{
					this._titleErrorMessage = base.CreateErrorMessage(ex.Message);
				}
				if (allowLayoutChange)
				{
					try
					{
						TypeConverter converter = TypeDescriptor.GetConverter(typeof(PartChromeType));
						webPartToEdit.ChromeType = (PartChromeType)converter.ConvertFromString(this._chromeType.SelectedValue);
					}
					catch (Exception ex2)
					{
						this._chromeTypeErrorMessage = base.CreateErrorMessage(ex2.Message);
					}
				}
				try
				{
					TypeConverter converter2 = TypeDescriptor.GetConverter(typeof(ContentDirection));
					webPartToEdit.Direction = (ContentDirection)converter2.ConvertFromString(this._direction.SelectedValue);
				}
				catch (Exception ex3)
				{
					this._directionErrorMessage = base.CreateErrorMessage(ex3.Message);
				}
				if (allowLayoutChange)
				{
					Unit empty = Unit.Empty;
					string value = this._height.Value;
					if (!string.IsNullOrEmpty(value))
					{
						double num;
						if (double.TryParse(this._height.Value, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent, CultureInfo.CurrentCulture, out num))
						{
							if (num < 0.0)
							{
								this._heightErrorMessage = SR.GetString("EditorPart_PropertyMinValue", new object[] { 0.ToString(CultureInfo.CurrentCulture) });
							}
							else if (num > 32767.0)
							{
								this._heightErrorMessage = SR.GetString("EditorPart_PropertyMaxValue", new object[] { 32767.ToString(CultureInfo.CurrentCulture) });
							}
							else
							{
								empty = new Unit(num, this._height.Type);
							}
						}
						else
						{
							this._heightErrorMessage = SR.GetString("EditorPart_PropertyMustBeDecimal");
						}
					}
					if (this._heightErrorMessage == null)
					{
						try
						{
							webPartToEdit.Height = empty;
						}
						catch (Exception ex4)
						{
							this._heightErrorMessage = base.CreateErrorMessage(ex4.Message);
						}
					}
				}
				if (allowLayoutChange)
				{
					Unit empty2 = Unit.Empty;
					string value2 = this._width.Value;
					if (!string.IsNullOrEmpty(value2))
					{
						double num2;
						if (double.TryParse(this._width.Value, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent, CultureInfo.CurrentCulture, out num2))
						{
							if (num2 < 0.0)
							{
								this._widthErrorMessage = SR.GetString("EditorPart_PropertyMinValue", new object[] { 0.ToString(CultureInfo.CurrentCulture) });
							}
							else if (num2 > 32767.0)
							{
								this._widthErrorMessage = SR.GetString("EditorPart_PropertyMaxValue", new object[] { 32767.ToString(CultureInfo.CurrentCulture) });
							}
							else
							{
								empty2 = new Unit(num2, this._width.Type);
							}
						}
						else
						{
							this._widthErrorMessage = SR.GetString("EditorPart_PropertyMustBeDecimal");
						}
					}
					if (this._widthErrorMessage == null)
					{
						try
						{
							webPartToEdit.Width = empty2;
						}
						catch (Exception ex5)
						{
							this._widthErrorMessage = base.CreateErrorMessage(ex5.Message);
						}
					}
				}
				if (allowLayoutChange && webPartToEdit.AllowHide)
				{
					try
					{
						webPartToEdit.Hidden = this._hidden.Checked;
					}
					catch (Exception ex6)
					{
						this._hiddenErrorMessage = base.CreateErrorMessage(ex6.Message);
					}
				}
			}
			return !this.HasError;
		}

		// Token: 0x060042D4 RID: 17108 RVA: 0x000D9EF4 File Offset: 0x000D80F4
		protected internal override void CreateChildControls()
		{
			ControlCollection controls = this.Controls;
			controls.Clear();
			this._title = new TextBox();
			this._title.Columns = 30;
			controls.Add(this._title);
			TypeConverter converter = TypeDescriptor.GetConverter(typeof(PartChromeType));
			this._chromeType = new DropDownList();
			this._chromeType.Items.Add(new ListItem(SR.GetString("PartChromeType_Default"), converter.ConvertToString(PartChromeType.Default)));
			this._chromeType.Items.Add(new ListItem(SR.GetString("PartChromeType_TitleAndBorder"), converter.ConvertToString(PartChromeType.TitleAndBorder)));
			this._chromeType.Items.Add(new ListItem(SR.GetString("PartChromeType_TitleOnly"), converter.ConvertToString(PartChromeType.TitleOnly)));
			this._chromeType.Items.Add(new ListItem(SR.GetString("PartChromeType_BorderOnly"), converter.ConvertToString(PartChromeType.BorderOnly)));
			this._chromeType.Items.Add(new ListItem(SR.GetString("PartChromeType_None"), converter.ConvertToString(PartChromeType.None)));
			controls.Add(this._chromeType);
			TypeConverter converter2 = TypeDescriptor.GetConverter(typeof(ContentDirection));
			this._direction = new DropDownList();
			this._direction.Items.Add(new ListItem(SR.GetString("ContentDirection_NotSet"), converter2.ConvertToString(ContentDirection.NotSet)));
			this._direction.Items.Add(new ListItem(SR.GetString("ContentDirection_LeftToRight"), converter2.ConvertToString(ContentDirection.LeftToRight)));
			this._direction.Items.Add(new ListItem(SR.GetString("ContentDirection_RightToLeft"), converter2.ConvertToString(ContentDirection.RightToLeft)));
			controls.Add(this._direction);
			this._height = new AppearanceEditorPart.UnitInput();
			controls.Add(this._height);
			this._width = new AppearanceEditorPart.UnitInput();
			controls.Add(this._width);
			this._hidden = new CheckBox();
			controls.Add(this._hidden);
			foreach (object obj in controls)
			{
				Control control = (Control)obj;
				control.EnableViewState = false;
			}
		}

		// Token: 0x060042D5 RID: 17109 RVA: 0x000DA16C File Offset: 0x000D836C
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Display && this.Visible && !this.HasError)
			{
				this.SyncChanges();
			}
		}

		// Token: 0x060042D6 RID: 17110 RVA: 0x000DA194 File Offset: 0x000D8394
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			this.EnsureChildControls();
			string[] array = new string[]
			{
				SR.GetString("AppearanceEditorPart_Title"),
				SR.GetString("AppearanceEditorPart_ChromeType"),
				SR.GetString("AppearanceEditorPart_Direction"),
				SR.GetString("AppearanceEditorPart_Height"),
				SR.GetString("AppearanceEditorPart_Width"),
				SR.GetString("AppearanceEditorPart_Hidden")
			};
			WebControl[] array2 = new WebControl[] { this._title, this._chromeType, this._direction, this._height, this._width, this._hidden };
			string[] array3 = new string[] { this._titleErrorMessage, this._chromeTypeErrorMessage, this._directionErrorMessage, this._heightErrorMessage, this._widthErrorMessage, this._hiddenErrorMessage };
			base.RenderPropertyEditors(writer, array, null, array2, array3);
		}

		/// <summary>Retrieves the property values from a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control and assigns them to the associated <see cref="T:System.Web.UI.WebControls.WebParts.AppearanceEditorPart" /> control.</summary>
		// Token: 0x060042D7 RID: 17111 RVA: 0x000DA298 File Offset: 0x000D8498
		public override void SyncChanges()
		{
			WebPart webPartToEdit = base.WebPartToEdit;
			if (webPartToEdit != null)
			{
				bool allowLayoutChange = webPartToEdit.Zone.AllowLayoutChange;
				this.EnsureChildControls();
				this._title.Text = webPartToEdit.Title;
				TypeConverter converter = TypeDescriptor.GetConverter(typeof(PartChromeType));
				this._chromeType.SelectedValue = converter.ConvertToString(webPartToEdit.ChromeType);
				this._chromeType.Enabled = allowLayoutChange;
				TypeConverter converter2 = TypeDescriptor.GetConverter(typeof(ContentDirection));
				this._direction.SelectedValue = converter2.ConvertToString(webPartToEdit.Direction);
				this._height.Unit = webPartToEdit.Height;
				this._height.Enabled = allowLayoutChange;
				this._width.Unit = webPartToEdit.Width;
				this._width.Enabled = allowLayoutChange;
				this._hidden.Checked = webPartToEdit.Hidden;
				this._hidden.Enabled = allowLayoutChange && webPartToEdit.AllowHide;
			}
		}

		// Token: 0x04002584 RID: 9604
		private TextBox _title;

		// Token: 0x04002585 RID: 9605
		private AppearanceEditorPart.UnitInput _height;

		// Token: 0x04002586 RID: 9606
		private AppearanceEditorPart.UnitInput _width;

		// Token: 0x04002587 RID: 9607
		private DropDownList _chromeType;

		// Token: 0x04002588 RID: 9608
		private CheckBox _hidden;

		// Token: 0x04002589 RID: 9609
		private DropDownList _direction;

		// Token: 0x0400258A RID: 9610
		private string _titleErrorMessage;

		// Token: 0x0400258B RID: 9611
		private string _heightErrorMessage;

		// Token: 0x0400258C RID: 9612
		private string _widthErrorMessage;

		// Token: 0x0400258D RID: 9613
		private string _chromeTypeErrorMessage;

		// Token: 0x0400258E RID: 9614
		private string _hiddenErrorMessage;

		// Token: 0x0400258F RID: 9615
		private string _directionErrorMessage;

		// Token: 0x04002590 RID: 9616
		private const int TextBoxColumns = 30;

		// Token: 0x04002591 RID: 9617
		private const int MinUnitValue = 0;

		// Token: 0x04002592 RID: 9618
		private const int MaxUnitValue = 32767;

		// Token: 0x020009E1 RID: 2529
		private sealed class UnitInput : CompositeControl
		{
			// Token: 0x17001E00 RID: 7680
			// (get) Token: 0x06006CF5 RID: 27893 RVA: 0x00185EAE File Offset: 0x001840AE
			public string Value
			{
				get
				{
					if (this._value == null)
					{
						return string.Empty;
					}
					return this._value.Text;
				}
			}

			// Token: 0x17001E01 RID: 7681
			// (get) Token: 0x06006CF6 RID: 27894 RVA: 0x00185EC9 File Offset: 0x001840C9
			public UnitType Type
			{
				get
				{
					if (this._type == null)
					{
						return (UnitType)0;
					}
					return (UnitType)int.Parse(this._type.SelectedValue, CultureInfo.InvariantCulture);
				}
			}

			// Token: 0x17001E02 RID: 7682
			// (set) Token: 0x06006CF7 RID: 27895 RVA: 0x00185EEC File Offset: 0x001840EC
			public Unit Unit
			{
				set
				{
					this.EnsureChildControls();
					if (value == Unit.Empty)
					{
						this._value.Text = string.Empty;
						this._type.SelectedIndex = 0;
						return;
					}
					this._value.Text = value.Value.ToString(CultureInfo.CurrentCulture);
					this._type.SelectedValue = ((int)value.Type).ToString(CultureInfo.InvariantCulture);
				}
			}

			// Token: 0x06006CF8 RID: 27896 RVA: 0x00185F68 File Offset: 0x00184168
			protected internal override void CreateChildControls()
			{
				this.Controls.Clear();
				this._value = new TextBox();
				this._value.Columns = 2;
				this.Controls.Add(this._value);
				this._type = new DropDownList();
				this._type.Items.Add(new ListItem(SR.GetString("AppearanceEditorPart_Pixels"), 1.ToString(CultureInfo.InvariantCulture)));
				this._type.Items.Add(new ListItem(SR.GetString("AppearanceEditorPart_Points"), 2.ToString(CultureInfo.InvariantCulture)));
				this._type.Items.Add(new ListItem(SR.GetString("AppearanceEditorPart_Picas"), 3.ToString(CultureInfo.InvariantCulture)));
				this._type.Items.Add(new ListItem(SR.GetString("AppearanceEditorPart_Inches"), 4.ToString(CultureInfo.InvariantCulture)));
				this._type.Items.Add(new ListItem(SR.GetString("AppearanceEditorPart_Millimeters"), 5.ToString(CultureInfo.InvariantCulture)));
				this._type.Items.Add(new ListItem(SR.GetString("AppearanceEditorPart_Centimeters"), 6.ToString(CultureInfo.InvariantCulture)));
				this._type.Items.Add(new ListItem(SR.GetString("AppearanceEditorPart_Percent"), 7.ToString(CultureInfo.InvariantCulture)));
				this._type.Items.Add(new ListItem(SR.GetString("AppearanceEditorPart_Em"), 8.ToString(CultureInfo.InvariantCulture)));
				this._type.Items.Add(new ListItem(SR.GetString("AppearanceEditorPart_Ex"), 9.ToString(CultureInfo.InvariantCulture)));
				this.Controls.Add(this._type);
			}

			// Token: 0x06006CF9 RID: 27897 RVA: 0x0018615C File Offset: 0x0018435C
			protected internal override void Render(HtmlTextWriter writer)
			{
				this.EnsureChildControls();
				this._value.ApplyStyle(base.ControlStyle);
				this._value.RenderControl(writer);
				writer.Write("&nbsp;");
				this._type.ApplyStyle(base.ControlStyle);
				this._type.RenderControl(writer);
			}

			// Token: 0x040039F8 RID: 14840
			private TextBox _value;

			// Token: 0x040039F9 RID: 14841
			private DropDownList _type;

			// Token: 0x040039FA RID: 14842
			private const int TextBoxColumns = 2;
		}
	}
}
