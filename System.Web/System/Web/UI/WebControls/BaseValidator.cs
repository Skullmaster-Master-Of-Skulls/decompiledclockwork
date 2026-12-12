using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Serves as the abstract base class for validation controls.</summary>
	// Token: 0x0200037D RID: 893
	[DefaultProperty("ErrorMessage")]
	[Designer("System.Web.UI.Design.WebControls.BaseValidatorDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public abstract class BaseValidator : Label, IValidator
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.BaseValidator" /> class.</summary>
		// Token: 0x06002962 RID: 10594 RVA: 0x00085ACD File Offset: 0x00083CCD
		protected BaseValidator()
		{
			this.isValid = true;
			this.propertiesChecked = false;
			this.propertiesValid = true;
			this.renderUplevel = false;
		}

		/// <summary>Gets a value that indicates whether the control generates unobtrusive JavaScript.</summary>
		/// <returns>
		///     <see langword="true" /> if the control generates unobtrusive JavaScript; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x06002963 RID: 10595 RVA: 0x00085AF1 File Offset: 0x00083CF1
		protected bool IsUnobtrusive
		{
			get
			{
				return this.Page != null && this.Page.UnobtrusiveValidationMode > UnobtrusiveValidationMode.None;
			}
		}

		/// <summary>This property is not supported.</summary>
		/// <returns>This property is not supported and always throws a <see cref="T:System.NotSupportedException" />.</returns>
		/// <exception cref="T:System.NotSupportedException">An attempt was made to set this property.</exception>
		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06002964 RID: 10596 RVA: 0x00082774 File Offset: 0x00080974
		// (set) Token: 0x06002965 RID: 10597 RVA: 0x00085B0B File Offset: 0x00083D0B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string AssociatedControlID
		{
			get
			{
				return base.AssociatedControlID;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("Property_Not_Supported", new object[]
				{
					"AssociatedControlID",
					base.GetType().ToString()
				}));
			}
		}

		/// <summary>Gets or sets the color of the message displayed when validation fails.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that represents the color of the message displayed when validation fails. The default is <see cref="P:System.Drawing.Color.Red" />.</returns>
		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06002966 RID: 10598 RVA: 0x00085B38 File Offset: 0x00083D38
		// (set) Token: 0x06002967 RID: 10599 RVA: 0x00085B40 File Offset: 0x00083D40
		[DefaultValue(typeof(Color), "Red")]
		public override Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				this.wasForeColorSet = true;
				base.ForeColor = value;
			}
		}

		/// <summary>Gets or sets the input control to validate.</summary>
		/// <returns>The input control to validate. The default value is <see cref="F:System.String.Empty" />, which indicates that this property is not set.</returns>
		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06002968 RID: 10600 RVA: 0x00085B50 File Offset: 0x00083D50
		// (set) Token: 0x06002969 RID: 10601 RVA: 0x00085B7D File Offset: 0x00083D7D
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[IDReferenceProperty]
		[WebSysDescription("BaseValidator_ControlToValidate")]
		[TypeConverter(typeof(ValidatedControlConverter))]
		public string ControlToValidate
		{
			get
			{
				object obj = this.ViewState["ControlToValidate"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ControlToValidate"] = value;
			}
		}

		/// <summary>Gets or sets the text for the error message displayed in a <see cref="T:System.Web.UI.WebControls.ValidationSummary" /> control when validation fails.</summary>
		/// <returns>The error message displayed in a <see cref="T:System.Web.UI.WebControls.ValidationSummary" /> control when validation fails. The default value is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x0600296A RID: 10602 RVA: 0x00085B90 File Offset: 0x00083D90
		// (set) Token: 0x0600296B RID: 10603 RVA: 0x00085BBD File Offset: 0x00083DBD
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("BaseValidator_ErrorMessage")]
		public string ErrorMessage
		{
			get
			{
				object obj = this.ViewState["ErrorMessage"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ErrorMessage"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether client-side validation is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if client-side validation is enabled; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x0600296C RID: 10604 RVA: 0x00085BD0 File Offset: 0x00083DD0
		// (set) Token: 0x0600296D RID: 10605 RVA: 0x00085BF9 File Offset: 0x00083DF9
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(true)]
		[WebSysDescription("BaseValidator_EnableClientScript")]
		public bool EnableClientScript
		{
			get
			{
				object obj = this.ViewState["EnableClientScript"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["EnableClientScript"] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the validation control is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the validation control is enabled; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x0600296E RID: 10606 RVA: 0x00085C11 File Offset: 0x00083E11
		// (set) Token: 0x0600296F RID: 10607 RVA: 0x00085C19 File Offset: 0x00083E19
		public override bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				base.Enabled = value;
				if (!value)
				{
					this.isValid = true;
				}
			}
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06002970 RID: 10608 RVA: 0x000097B7 File Offset: 0x000079B7
		internal override bool IsReloadable
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the associated input control passes validation.</summary>
		/// <returns>
		///     <see langword="true" /> if the associated input control passes validation; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06002971 RID: 10609 RVA: 0x00085C2C File Offset: 0x00083E2C
		// (set) Token: 0x06002972 RID: 10610 RVA: 0x00085C34 File Offset: 0x00083E34
		[Browsable(false)]
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(true)]
		[WebSysDescription("BaseValidator_IsValid")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool IsValid
		{
			get
			{
				return this.isValid;
			}
			set
			{
				this.isValid = value;
			}
		}

		/// <summary>Gets a value that indicates whether the control specified by the <see cref="P:System.Web.UI.WebControls.BaseValidator.ControlToValidate" /> property is a valid control.</summary>
		/// <returns>
		///     <see langword="true" /> if the control specified by <see cref="P:System.Web.UI.WebControls.BaseValidator.ControlToValidate" /> is a valid control; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Web.HttpException">No value is specified in the <see cref="P:System.Web.UI.WebControls.BaseValidator.ControlToValidate" /> property.- or -The input control specified by the <see cref="P:System.Web.UI.WebControls.BaseValidator.ControlToValidate" /> property is not found on the page. </exception>
		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06002973 RID: 10611 RVA: 0x00085C3D File Offset: 0x00083E3D
		protected bool PropertiesValid
		{
			get
			{
				if (!this.propertiesChecked)
				{
					this.propertiesValid = this.ControlPropertiesValid();
					this.propertiesChecked = true;
				}
				return this.propertiesValid;
			}
		}

		/// <summary>Gets a value that indicates whether the client's browser supports "uplevel" rendering.</summary>
		/// <returns>
		///     <see langword="true" /> if the browser supports "uplevel" rendering; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06002974 RID: 10612 RVA: 0x00085C60 File Offset: 0x00083E60
		protected bool RenderUplevel
		{
			get
			{
				return this.renderUplevel;
			}
		}

		/// <summary>Gets or sets the display behavior of the error message in a validation control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ValidatorDisplay" /> values. The default value is <see langword="Static" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified value is not one of the <see cref="T:System.Web.UI.WebControls.ValidatorDisplay" /> values. </exception>
		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06002975 RID: 10613 RVA: 0x00085C68 File Offset: 0x00083E68
		// (set) Token: 0x06002976 RID: 10614 RVA: 0x00085C91 File Offset: 0x00083E91
		[WebCategory("Appearance")]
		[Themeable(true)]
		[DefaultValue(ValidatorDisplay.Static)]
		[WebSysDescription("BaseValidator_Display")]
		public ValidatorDisplay Display
		{
			get
			{
				object obj = this.ViewState["Display"];
				if (obj != null)
				{
					return (ValidatorDisplay)obj;
				}
				return ValidatorDisplay.Static;
			}
			set
			{
				if (value < ValidatorDisplay.None || value > ValidatorDisplay.Dynamic)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["Display"] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether focus is set to the control specified by the <see cref="P:System.Web.UI.WebControls.BaseValidator.ControlToValidate" /> property when validation fails.</summary>
		/// <returns>
		///     <see langword="true" /> to set focus on the control specified by <see cref="P:System.Web.UI.WebControls.BaseValidator.ControlToValidate" /> when validation fails; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06002977 RID: 10615 RVA: 0x00085CBC File Offset: 0x00083EBC
		// (set) Token: 0x06002978 RID: 10616 RVA: 0x000827B1 File Offset: 0x000809B1
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(false)]
		[WebSysDescription("BaseValidator_SetFocusOnError")]
		public bool SetFocusOnError
		{
			get
			{
				object obj = this.ViewState["SetFocusOnError"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["SetFocusOnError"] = value;
			}
		}

		/// <summary>Gets or sets the text displayed in the validation control when validation fails.</summary>
		/// <returns>The text displayed in the validation control when validation fails. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06002979 RID: 10617 RVA: 0x00085CE5 File Offset: 0x00083EE5
		// (set) Token: 0x0600297A RID: 10618 RVA: 0x00085CED File Offset: 0x00083EED
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("BaseValidator_Text")]
		[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
		public override string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		/// <summary>Gets or sets the name of the validation group to which this validation control belongs.</summary>
		/// <returns>The name of the validation group to which this validation control belongs. The default is an empty string (""), which indicates that this property is not set.</returns>
		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x0600297B RID: 10619 RVA: 0x00085CF8 File Offset: 0x00083EF8
		// (set) Token: 0x0600297C RID: 10620 RVA: 0x0007E02D File Offset: 0x0007C22D
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("BaseValidator_ValidationGroup")]
		public virtual string ValidationGroup
		{
			get
			{
				object obj = this.ViewState["ValidationGroup"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ValidationGroup"] = value;
			}
		}

		/// <summary>Adds the HTML attributes and styles that need to be rendered for the control to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that represents the output stream to render HTML content on the client.</param>
		// Token: 0x0600297D RID: 10621 RVA: 0x00085D28 File Offset: 0x00083F28
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			bool flag = !this.Enabled;
			if (flag)
			{
				this.Enabled = true;
			}
			try
			{
				if (this.RenderUplevel)
				{
					base.EnsureID();
					string clientID = this.ClientID;
					HtmlTextWriter htmlTextWriter = ((base.EnableLegacyRendering || this.IsUnobtrusive) ? writer : null);
					if (this.IsUnobtrusive)
					{
						base.Attributes["data-val"] = "true";
					}
					if (this.ControlToValidate.Length > 0)
					{
						this.AddExpandoAttribute(htmlTextWriter, clientID, "controltovalidate", this.GetControlRenderID(this.ControlToValidate));
					}
					if (this.SetFocusOnError)
					{
						this.AddExpandoAttribute(htmlTextWriter, clientID, "focusOnError", "t", false);
					}
					if (this.ErrorMessage.Length > 0)
					{
						this.AddExpandoAttribute(htmlTextWriter, clientID, "errormessage", this.ErrorMessage);
					}
					ValidatorDisplay display = this.Display;
					if (display != ValidatorDisplay.Static)
					{
						this.AddExpandoAttribute(htmlTextWriter, clientID, "display", PropertyConverter.EnumToString(typeof(ValidatorDisplay), display), false);
					}
					if (!this.IsValid)
					{
						this.AddExpandoAttribute(htmlTextWriter, clientID, "isvalid", "False", false);
					}
					if (flag)
					{
						this.AddExpandoAttribute(htmlTextWriter, clientID, "enabled", "False", false);
					}
					if (this.ValidationGroup.Length > 0)
					{
						this.AddExpandoAttribute(htmlTextWriter, clientID, "validationGroup", this.ValidationGroup);
					}
				}
				base.AddAttributesToRender(writer);
			}
			finally
			{
				if (flag)
				{
					this.Enabled = false;
				}
			}
		}

		// Token: 0x0600297E RID: 10622 RVA: 0x00085EA8 File Offset: 0x000840A8
		internal void AddExpandoAttribute(HtmlTextWriter writer, string controlId, string attributeName, string attributeValue)
		{
			this.AddExpandoAttribute(writer, controlId, attributeName, attributeValue, true);
		}

		// Token: 0x0600297F RID: 10623 RVA: 0x00085EB6 File Offset: 0x000840B6
		internal void AddExpandoAttribute(HtmlTextWriter writer, string controlId, string attributeName, string attributeValue, bool encode)
		{
			BaseValidator.AddExpandoAttribute(this, writer, controlId, attributeName, attributeValue, encode);
		}

		// Token: 0x06002980 RID: 10624 RVA: 0x00085EC8 File Offset: 0x000840C8
		internal static void AddExpandoAttribute(Control control, HtmlTextWriter writer, string controlId, string attributeName, string attributeValue, bool encode)
		{
			Page page = control.Page;
			if (writer != null)
			{
				if (page.UnobtrusiveValidationMode != UnobtrusiveValidationMode.None)
				{
					attributeName = "data-val-" + attributeName;
				}
				writer.AddAttribute(attributeName, attributeValue, encode);
				return;
			}
			if (!page.IsPartialRenderingSupported)
			{
				page.ClientScript.RegisterExpandoAttribute(controlId, attributeName, attributeValue, encode);
				return;
			}
			ValidatorCompatibilityHelper.RegisterExpandoAttribute(control, controlId, attributeName, attributeValue, encode);
		}

		/// <summary>Verifies whether the specified control is on the page and contains validation properties.</summary>
		/// <param name="name">The control to verify. </param>
		/// <param name="propertyName">Additional text to describe the source of the exception, if an exception is thrown from using this method. </param>
		/// <exception cref="T:System.Web.HttpException">The specified control is not found.- or -The specified control does not have a <see cref="T:System.Web.UI.ValidationPropertyAttribute" /> attribute associated with it; therefore, it cannot be validated with a validation control. </exception>
		// Token: 0x06002981 RID: 10625 RVA: 0x00085F28 File Offset: 0x00084128
		protected void CheckControlValidationProperty(string name, string propertyName)
		{
			Control control = this.NamingContainer.FindControl(name);
			if (control == null)
			{
				throw new HttpException(SR.GetString("Validator_control_not_found", new object[] { name, propertyName, this.ID }));
			}
			if (BaseValidator.GetValidationProperty(control) == null)
			{
				throw new HttpException(SR.GetString("Validator_bad_control_type", new object[] { name, propertyName, this.ID }));
			}
		}

		/// <summary>Determines whether the control specified by the <see cref="P:System.Web.UI.WebControls.BaseValidator.ControlToValidate" /> property is a valid control.</summary>
		/// <returns>
		///     <see langword="true" /> if the control specified by <see cref="P:System.Web.UI.WebControls.BaseValidator.ControlToValidate" /> is a valid control; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.Web.HttpException">No value is specified for the <see cref="P:System.Web.UI.WebControls.BaseValidator.ControlToValidate" /> property.- or -The input control specified by the <see cref="P:System.Web.UI.WebControls.BaseValidator.ControlToValidate" /> property is not found on the page.- or -The input control specified by the <see cref="P:System.Web.UI.WebControls.BaseValidator.ControlToValidate" /> property does not have a <see cref="T:System.Web.UI.ValidationPropertyAttribute" /> attribute associated with it; therefore, it cannot be validated with a validation control.</exception>
		// Token: 0x06002982 RID: 10626 RVA: 0x00085FA0 File Offset: 0x000841A0
		protected virtual bool ControlPropertiesValid()
		{
			string controlToValidate = this.ControlToValidate;
			if (controlToValidate.Length == 0)
			{
				throw new HttpException(SR.GetString("Validator_control_blank", new object[] { this.ID }));
			}
			this.CheckControlValidationProperty(controlToValidate, "ControlToValidate");
			return true;
		}

		/// <summary>Determines whether the validation control can perform client-side validation.</summary>
		/// <returns>
		///     <see langword="true" /> if the validation control can perform client-side validation; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002983 RID: 10627 RVA: 0x00085FE8 File Offset: 0x000841E8
		protected virtual bool DetermineRenderUplevel()
		{
			Page page = this.Page;
			return page != null && page.RequestInternal != null && (this.EnableClientScript && page.Request.Browser.W3CDomVersion.Major >= 1) && page.Request.Browser.EcmaScriptVersion.CompareTo(new Version(1, 2)) >= 0;
		}

		/// <summary>When overridden in a derived class, this method contains the code to determine whether the value in the input control is valid.</summary>
		/// <returns>
		///     <see langword="true" /> if the value in the input control is valid; otherwise, <see langword="false" />.</returns>
		// Token: 0x06002984 RID: 10628
		protected abstract bool EvaluateIsValid();

		/// <summary>Gets the client ID of the specified control.</summary>
		/// <param name="name">The name of the control to get the client ID from. </param>
		/// <returns>The client ID of the specified control.</returns>
		// Token: 0x06002985 RID: 10629 RVA: 0x00086050 File Offset: 0x00084250
		protected string GetControlRenderID(string name)
		{
			Control control = this.FindControl(name);
			if (control == null)
			{
				return string.Empty;
			}
			return control.ClientID;
		}

		/// <summary>Gets the value associated with the specified input control.</summary>
		/// <param name="name">The name of the input control to get the value from. </param>
		/// <returns>The value associated with the specified input control.</returns>
		// Token: 0x06002986 RID: 10630 RVA: 0x00086074 File Offset: 0x00084274
		protected string GetControlValidationValue(string name)
		{
			Control control = this.NamingContainer.FindControl(name);
			if (control == null)
			{
				return null;
			}
			PropertyDescriptor validationProperty = BaseValidator.GetValidationProperty(control);
			if (validationProperty == null)
			{
				return null;
			}
			object value = validationProperty.GetValue(control);
			if (value is ListItem)
			{
				return ((ListItem)value).Value;
			}
			if (value != null)
			{
				return value.ToString();
			}
			return string.Empty;
		}

		/// <summary>Determines the validation property of a control (if it exists).</summary>
		/// <param name="component">A <see cref="T:System.Object" /> that represents the control to get the validation property of. </param>
		/// <returns>A <see cref="T:System.ComponentModel.PropertyDescriptor" /> that contains the validation property of the control.</returns>
		// Token: 0x06002987 RID: 10631 RVA: 0x000860CC File Offset: 0x000842CC
		public static PropertyDescriptor GetValidationProperty(object component)
		{
			ValidationPropertyAttribute validationPropertyAttribute = (ValidationPropertyAttribute)TypeDescriptor.GetAttributes(component)[typeof(ValidationPropertyAttribute)];
			if (validationPropertyAttribute != null && validationPropertyAttribute.Name != null)
			{
				return TypeDescriptor.GetProperties(component, null)[validationPropertyAttribute.Name];
			}
			return null;
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Init" /> event.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06002988 RID: 10632 RVA: 0x00086113 File Offset: 0x00084313
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (!this.wasForeColorSet && this.RenderingCompatibility < VersionUtil.Framework40)
			{
				this.ForeColor = Color.Red;
			}
			this.Page.Validators.Add(this);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Unload" /> event.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x06002989 RID: 10633 RVA: 0x00086152 File Offset: 0x00084352
		protected internal override void OnUnload(EventArgs e)
		{
			if (this.Page != null)
			{
				this.Page.Validators.Remove(this);
			}
			base.OnUnload(e);
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">A <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x0600298A RID: 10634 RVA: 0x00086174 File Offset: 0x00084374
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.preRenderCalled = true;
			this.propertiesChecked = false;
			bool flag = this.PropertiesValid;
			this.renderUplevel = this.DetermineRenderUplevel();
			if (this.IsUnobtrusive && this.EnableClientScript)
			{
				this.RegisterUnobtrusiveScript();
			}
			if (this.renderUplevel)
			{
				this.RegisterValidatorCommonScript();
			}
		}

		/// <summary>Registers code on the page for client-side validation.</summary>
		// Token: 0x0600298B RID: 10635 RVA: 0x000861D0 File Offset: 0x000843D0
		protected void RegisterValidatorCommonScript()
		{
			if (!this.Page.IsPartialRenderingSupported)
			{
				if (this.Page.ClientScript.IsClientScriptBlockRegistered(typeof(BaseValidator), "ValidatorIncludeScript"))
				{
					return;
				}
				this.Page.ClientScript.RegisterClientScriptResource(typeof(BaseValidator), "WebUIValidation.js");
				this.Page.ClientScript.RegisterOnSubmitStatement(typeof(BaseValidator), "ValidatorOnSubmit", "if (typeof(ValidatorOnSubmit) == \"function\" && ValidatorOnSubmit() == false) return false;");
				if (!this.IsUnobtrusive)
				{
					this.Page.ClientScript.RegisterStartupScript(typeof(BaseValidator), "ValidatorIncludeScript", "\r\nvar Page_ValidationActive = false;\r\nif (typeof(ValidatorOnLoad) == \"function\") {\r\n    ValidatorOnLoad();\r\n}\r\n\r\nfunction ValidatorOnSubmit() {\r\n    if (Page_ValidationActive) {\r\n        return ValidatorCommonOnSubmit();\r\n    }\r\n    else {\r\n        return true;\r\n    }\r\n}\r\n        ", true);
					return;
				}
			}
			else
			{
				ValidatorCompatibilityHelper.RegisterClientScriptResource(this, typeof(BaseValidator), "WebUIValidation.js");
				ValidatorCompatibilityHelper.RegisterOnSubmitStatement(this, typeof(BaseValidator), "ValidatorOnSubmit", "if (typeof(ValidatorOnSubmit) == \"function\" && ValidatorOnSubmit() == false) return false;");
				if (!this.IsUnobtrusive)
				{
					ValidatorCompatibilityHelper.RegisterStartupScript(this, typeof(BaseValidator), "ValidatorIncludeScript", "\r\nvar Page_ValidationActive = false;\r\nif (typeof(ValidatorOnLoad) == \"function\") {\r\n    ValidatorOnLoad();\r\n}\r\n\r\nfunction ValidatorOnSubmit() {\r\n    if (Page_ValidationActive) {\r\n        return ValidatorCommonOnSubmit();\r\n    }\r\n    else {\r\n        return true;\r\n    }\r\n}\r\n        ", true);
				}
			}
		}

		// Token: 0x0600298C RID: 10636 RVA: 0x000862D2 File Offset: 0x000844D2
		internal void RegisterUnobtrusiveScript()
		{
			ClientScriptManager.EnsureJqueryRegistered();
			ValidatorCompatibilityHelper.RegisterClientScriptResource(this, "jquery");
		}

		/// <summary>Registers an ECMAScript array declaration using the array name <see langword="Page_Validators" />.</summary>
		// Token: 0x0600298D RID: 10637 RVA: 0x000862E4 File Offset: 0x000844E4
		protected virtual void RegisterValidatorDeclaration()
		{
			string text = "document.getElementById(\"" + this.ClientID + "\")";
			if (!this.Page.IsPartialRenderingSupported)
			{
				this.Page.ClientScript.RegisterArrayDeclaration("Page_Validators", text);
				return;
			}
			ValidatorCompatibilityHelper.RegisterArrayDeclaration(this, "Page_Validators", text);
			ValidatorCompatibilityHelper.RegisterStartupScript(this, typeof(BaseValidator), this.ClientID + "_DisposeScript", string.Format(CultureInfo.InvariantCulture, "\r\ndocument.getElementById('{0}').dispose = function() {{\r\n    Array.remove({1}, document.getElementById('{0}'));\r\n}}\r\n", new object[] { this.ClientID, "Page_Validators" }), true);
		}

		/// <summary>Displays the control on the client.</summary>
		/// <param name="writer">A <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the output stream for rendering on the client. </param>
		// Token: 0x0600298E RID: 10638 RVA: 0x00086380 File Offset: 0x00084580
		protected internal override void Render(HtmlTextWriter writer)
		{
			bool flag;
			if (base.DesignMode || (!this.preRenderCalled && this.Page == null))
			{
				this.propertiesChecked = true;
				this.propertiesValid = true;
				this.renderUplevel = false;
				flag = true;
			}
			else
			{
				flag = this.Enabled && !this.IsValid;
			}
			if (!this.PropertiesValid)
			{
				return;
			}
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			ValidatorDisplay display = this.Display;
			bool flag2;
			bool flag3;
			if (this.RenderUplevel)
			{
				flag2 = true;
				flag3 = display > ValidatorDisplay.None;
			}
			else
			{
				flag3 = display > ValidatorDisplay.None && flag;
				flag2 = flag3;
			}
			if (flag2 && this.RenderUplevel)
			{
				if (!this.IsUnobtrusive)
				{
					this.RegisterValidatorDeclaration();
				}
				if (display == ValidatorDisplay.None || (!flag && display == ValidatorDisplay.Dynamic))
				{
					base.Style["display"] = "none";
				}
				else if (!flag)
				{
					base.Style["visibility"] = "hidden";
				}
			}
			if (flag2)
			{
				this.RenderBeginTag(writer);
			}
			if (flag3)
			{
				if (this.Text.Trim().Length > 0)
				{
					this.RenderContents(writer);
				}
				else if (base.HasRenderingData())
				{
					base.RenderContents(writer);
				}
				else
				{
					writer.Write(this.ErrorMessage);
				}
			}
			else if (!this.RenderUplevel && display == ValidatorDisplay.Static)
			{
				writer.Write("&nbsp;");
			}
			if (flag2)
			{
				this.RenderEndTag(writer);
			}
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x000864CC File Offset: 0x000846CC
		internal bool ShouldSerializeForeColor()
		{
			Color color = ((this.RenderingCompatibility < VersionUtil.Framework40) ? Color.Red : Color.Empty);
			return color != this.ForeColor;
		}

		/// <summary>Performs validation on the associated input control and updates the <see cref="P:System.Web.UI.WebControls.BaseValidator.IsValid" /> property.</summary>
		// Token: 0x06002990 RID: 10640 RVA: 0x00086504 File Offset: 0x00084704
		public void Validate()
		{
			this.IsValid = true;
			if (!this.Visible || !this.Enabled)
			{
				return;
			}
			this.propertiesChecked = false;
			if (!this.PropertiesValid)
			{
				return;
			}
			this.IsValid = this.EvaluateIsValid();
			if (!this.IsValid)
			{
				Page page = this.Page;
				if (page != null && this.SetFocusOnError)
				{
					string text = this.ControlToValidate;
					Control control = this.NamingContainer.FindControl(text);
					if (control != null)
					{
						text = control.ClientID;
					}
					this.Page.SetValidatorInvalidControlFocus(text);
				}
			}
		}

		// Token: 0x04001E55 RID: 7765
		private const string UnobtrusivePrefix = "data-val-";

		// Token: 0x04001E56 RID: 7766
		private const string jqueryScriptKey = "jquery";

		// Token: 0x04001E57 RID: 7767
		private const string ValidatorFileName = "WebUIValidation.js";

		// Token: 0x04001E58 RID: 7768
		private const string ValidatorIncludeScriptKey = "ValidatorIncludeScript";

		// Token: 0x04001E59 RID: 7769
		private const string ValidatorStartupScript = "\r\nvar Page_ValidationActive = false;\r\nif (typeof(ValidatorOnLoad) == \"function\") {\r\n    ValidatorOnLoad();\r\n}\r\n\r\nfunction ValidatorOnSubmit() {\r\n    if (Page_ValidationActive) {\r\n        return ValidatorCommonOnSubmit();\r\n    }\r\n    else {\r\n        return true;\r\n    }\r\n}\r\n        ";

		// Token: 0x04001E5A RID: 7770
		private bool preRenderCalled;

		// Token: 0x04001E5B RID: 7771
		private bool isValid;

		// Token: 0x04001E5C RID: 7772
		private bool propertiesChecked;

		// Token: 0x04001E5D RID: 7773
		private bool propertiesValid;

		// Token: 0x04001E5E RID: 7774
		private bool renderUplevel;

		// Token: 0x04001E5F RID: 7775
		private bool wasForeColorSet;
	}
}
