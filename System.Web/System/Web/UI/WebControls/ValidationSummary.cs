using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Web.ModelBinding;
using System.Web.Util;

namespace System.Web.UI.WebControls
{
	/// <summary>Displays a summary of all validation errors inline on a Web page, in a message box, or both. </summary>
	// Token: 0x0200050B RID: 1291
	[Designer("System.Web.UI.Design.WebControls.ValidationSummaryDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class ValidationSummary : WebControl
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.ValidationSummary" /> class.</summary>
		// Token: 0x060040F4 RID: 16628 RVA: 0x000D456E File Offset: 0x000D276E
		public ValidationSummary()
			: base(HtmlTextWriterTag.Div)
		{
			this.renderUplevel = false;
		}

		// Token: 0x17001300 RID: 4864
		// (get) Token: 0x060040F5 RID: 16629 RVA: 0x00085AF1 File Offset: 0x00083CF1
		private bool IsUnobtrusive
		{
			get
			{
				return this.Page != null && this.Page.UnobtrusiveValidationMode > UnobtrusiveValidationMode.None;
			}
		}

		/// <summary>Gets or sets the display mode of the validation summary.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ValidationSummaryDisplayMode" /> values. The default is <see langword="BulletList" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The display mode is not one of the <see cref="T:System.Web.UI.WebControls.ValidationSummaryDisplayMode" /> values. </exception>
		// Token: 0x17001301 RID: 4865
		// (get) Token: 0x060040F6 RID: 16630 RVA: 0x000D4580 File Offset: 0x000D2780
		// (set) Token: 0x060040F7 RID: 16631 RVA: 0x000D45A9 File Offset: 0x000D27A9
		[WebCategory("Appearance")]
		[DefaultValue(ValidationSummaryDisplayMode.BulletList)]
		[WebSysDescription("ValidationSummary_DisplayMode")]
		public ValidationSummaryDisplayMode DisplayMode
		{
			get
			{
				object obj = this.ViewState["DisplayMode"];
				if (obj != null)
				{
					return (ValidationSummaryDisplayMode)obj;
				}
				return ValidationSummaryDisplayMode.BulletList;
			}
			set
			{
				if (value < ValidationSummaryDisplayMode.List || value > ValidationSummaryDisplayMode.SingleParagraph)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["DisplayMode"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Web.UI.WebControls.ValidationSummary" /> control updates itself using client-side script.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.UI.WebControls.ValidationSummary" /> control updates itself using client-side script; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001302 RID: 4866
		// (get) Token: 0x060040F8 RID: 16632 RVA: 0x000D45D4 File Offset: 0x000D27D4
		// (set) Token: 0x060040F9 RID: 16633 RVA: 0x00085BF9 File Offset: 0x00083DF9
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(true)]
		[WebSysDescription("ValidationSummary_EnableClientScript")]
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

		/// <summary>Gets or sets a value that specifies whether the validation summary from validator controls should be displayed.</summary>
		/// <returns>
		///     <see langword="true" /> if the validation summary from validator controls should be displayed; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001303 RID: 4867
		// (get) Token: 0x060040FA RID: 16634 RVA: 0x000D4600 File Offset: 0x000D2800
		// (set) Token: 0x060040FB RID: 16635 RVA: 0x000D4629 File Offset: 0x000D2829
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(true)]
		[WebSysDescription("ValidationSummary_ShowValidationErrors")]
		public bool ShowValidationErrors
		{
			get
			{
				object obj = this.ViewState["ShowValidationErrors"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowValidationErrors"] = value;
			}
		}

		/// <summary>Gets or sets a value that specifies whether model-state errors should be displayed.</summary>
		/// <returns>
		///     <see langword="true" /> if model state errors should be displayed; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001304 RID: 4868
		// (get) Token: 0x060040FC RID: 16636 RVA: 0x000D4644 File Offset: 0x000D2844
		// (set) Token: 0x060040FD RID: 16637 RVA: 0x000D466D File Offset: 0x000D286D
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue(true)]
		[WebSysDescription("ValidationSummary_ShowModelStateErrors")]
		public bool ShowModelStateErrors
		{
			get
			{
				object obj = this.ViewState["ShowModelStateErrors"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowModelStateErrors"] = value;
			}
		}

		/// <summary>Gets or sets the foreground color of the control.</summary>
		/// <returns>A <see cref="T:System.Drawing.Color" /> that represents the foreground color of the control. The default is <see langword="Red" />.</returns>
		// Token: 0x17001305 RID: 4869
		// (get) Token: 0x060040FE RID: 16638 RVA: 0x00085B38 File Offset: 0x00083D38
		// (set) Token: 0x060040FF RID: 16639 RVA: 0x000D4685 File Offset: 0x000D2885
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

		/// <summary>Gets or sets the header text displayed at the top of the summary.</summary>
		/// <returns>The header text displayed at the top of the summary. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17001306 RID: 4870
		// (get) Token: 0x06004100 RID: 16640 RVA: 0x000D4698 File Offset: 0x000D2898
		// (set) Token: 0x06004101 RID: 16641 RVA: 0x0009A82D File Offset: 0x00098A2D
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("ValidationSummary_HeaderText")]
		public string HeaderText
		{
			get
			{
				object obj = this.ViewState["HeaderText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["HeaderText"] = value;
			}
		}

		/// <summary>Gets a value that indicates whether the control should set the <see langword="disabled" /> attribute of the rendered HTML element to "disabled" when the control's <see cref="P:System.Web.UI.WebControls.WebControl.IsEnabled" /> property is <see langword="false" />.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="P:System.Web.UI.Control.RenderingCompatibility" /> property indicates an ASP.NET version lower than 4.0; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001307 RID: 4871
		// (get) Token: 0x06004102 RID: 16642 RVA: 0x00085070 File Offset: 0x00083270
		public override bool SupportsDisabledAttribute
		{
			get
			{
				return this.RenderingCompatibility < VersionUtil.Framework40;
			}
		}

		/// <summary>Gets or sets a value indicating whether the validation summary is displayed in a message box.</summary>
		/// <returns>
		///     <see langword="true" /> if the validation summary is to be displayed in a message box; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17001308 RID: 4872
		// (get) Token: 0x06004103 RID: 16643 RVA: 0x000D46C8 File Offset: 0x000D28C8
		// (set) Token: 0x06004104 RID: 16644 RVA: 0x000D46F1 File Offset: 0x000D28F1
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		[WebSysDescription("ValidationSummary_ShowMessageBox")]
		public bool ShowMessageBox
		{
			get
			{
				object obj = this.ViewState["ShowMessageBox"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["ShowMessageBox"] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the validation summary is displayed inline.</summary>
		/// <returns>
		///     <see langword="true" /> if the validation summary is displayed inline; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x17001309 RID: 4873
		// (get) Token: 0x06004105 RID: 16645 RVA: 0x000D470C File Offset: 0x000D290C
		// (set) Token: 0x06004106 RID: 16646 RVA: 0x000D4735 File Offset: 0x000D2935
		[WebCategory("Behavior")]
		[DefaultValue(true)]
		[WebSysDescription("ValidationSummary_ShowSummary")]
		public bool ShowSummary
		{
			get
			{
				object obj = this.ViewState["ShowSummary"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["ShowSummary"] = value;
			}
		}

		/// <summary>Gets or sets the group of controls for which the <see cref="T:System.Web.UI.WebControls.ValidationSummary" /> object displays validation messages.</summary>
		/// <returns>The group of controls for which the <see cref="T:System.Web.UI.WebControls.ValidationSummary" /> object displays validation messages.</returns>
		// Token: 0x1700130A RID: 4874
		// (get) Token: 0x06004107 RID: 16647 RVA: 0x000D4750 File Offset: 0x000D2950
		// (set) Token: 0x06004108 RID: 16648 RVA: 0x0007E02D File Offset: 0x0007C22D
		[WebCategory("Behavior")]
		[Themeable(false)]
		[DefaultValue("")]
		[WebSysDescription("ValidationSummary_ValidationGroup")]
		public virtual string ValidationGroup
		{
			get
			{
				string text = (string)this.ViewState["ValidationGroup"];
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["ValidationGroup"] = value;
			}
		}

		/// <summary>Adds attributes to the HTML tags generated for this control.</summary>
		/// <param name="writer">The output stream that renders HTML content to the client. </param>
		// Token: 0x06004109 RID: 16649 RVA: 0x000D4780 File Offset: 0x000D2980
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			if (this.renderUplevel)
			{
				base.EnsureID();
				string clientID = this.ClientID;
				HtmlTextWriter htmlTextWriter = ((base.EnableLegacyRendering || this.IsUnobtrusive) ? writer : null);
				if (this.IsUnobtrusive)
				{
					base.Attributes["data-valsummary"] = "true";
				}
				if (this.HeaderText.Length > 0)
				{
					BaseValidator.AddExpandoAttribute(this, htmlTextWriter, clientID, "headertext", this.HeaderText, true);
				}
				if (this.ShowMessageBox)
				{
					BaseValidator.AddExpandoAttribute(this, htmlTextWriter, clientID, "showmessagebox", "True", false);
				}
				if (!this.ShowSummary)
				{
					BaseValidator.AddExpandoAttribute(this, htmlTextWriter, clientID, "showsummary", "False", false);
				}
				if (this.DisplayMode != ValidationSummaryDisplayMode.BulletList)
				{
					BaseValidator.AddExpandoAttribute(this, htmlTextWriter, clientID, "displaymode", PropertyConverter.EnumToString(typeof(ValidationSummaryDisplayMode), this.DisplayMode), false);
				}
				if (this.ValidationGroup.Length > 0)
				{
					BaseValidator.AddExpandoAttribute(this, htmlTextWriter, clientID, "validationGroup", this.ValidationGroup, true);
				}
			}
			base.AddAttributesToRender(writer);
		}

		// Token: 0x0600410A RID: 16650 RVA: 0x000D488C File Offset: 0x000D2A8C
		internal string[] GetErrorMessages(out bool inError)
		{
			List<string> list = new List<string>();
			inError = false;
			if (this.ShowValidationErrors)
			{
				ValidatorCollection validators = this.Page.GetValidators(this.ValidationGroup);
				for (int i = 0; i < validators.Count; i++)
				{
					IValidator validator = validators[i];
					if (!validator.IsValid)
					{
						inError = true;
						if (!string.IsNullOrEmpty(validator.ErrorMessage))
						{
							list.Add(string.Copy(validator.ErrorMessage));
						}
					}
				}
			}
			if (this.ShowModelStateErrors)
			{
				ModelStateDictionary modelState = this.Page.ModelState;
				if (!modelState.IsValid)
				{
					inError = true;
					foreach (KeyValuePair<string, ModelState> keyValuePair in modelState)
					{
						foreach (ModelError modelError in keyValuePair.Value.Errors)
						{
							if (!string.IsNullOrEmpty(modelError.ErrorMessage))
							{
								list.Add(modelError.ErrorMessage);
							}
						}
					}
				}
			}
			return list.ToArray();
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.Init" /> event.</summary>
		/// <param name="e">The event data.</param>
		// Token: 0x0600410B RID: 16651 RVA: 0x000D49C0 File Offset: 0x000D2BC0
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (!this.wasForeColorSet && this.RenderingCompatibility < VersionUtil.Framework40)
			{
				this.ForeColor = Color.Red;
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.Control.PreRender" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data.</param>
		// Token: 0x0600410C RID: 16652 RVA: 0x000D49F0 File Offset: 0x000D2BF0
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (!this.Enabled)
			{
				return;
			}
			Page page = this.Page;
			if (page != null && page.RequestInternal != null)
			{
				this.renderUplevel = this.EnableClientScript && this.ShowValidationErrors && page.Request.Browser.W3CDomVersion.Major >= 1 && page.Request.Browser.EcmaScriptVersion.CompareTo(new Version(1, 2)) >= 0;
			}
			if (this.renderUplevel && !this.IsUnobtrusive)
			{
				string text = "document.getElementById(\"" + this.ClientID + "\")";
				if (!this.Page.IsPartialRenderingSupported)
				{
					this.Page.ClientScript.RegisterArrayDeclaration("Page_ValidationSummaries", text);
					return;
				}
				ValidatorCompatibilityHelper.RegisterArrayDeclaration(this, "Page_ValidationSummaries", text);
				ValidatorCompatibilityHelper.RegisterStartupScript(this, typeof(ValidationSummary), this.ClientID + "_DisposeScript", string.Format(CultureInfo.InvariantCulture, "\r\n(function(id) {{\r\n    var e = document.getElementById(id);\r\n    if (e) {{\r\n        e.dispose = function() {{\r\n            Array.remove({1}, document.getElementById(id));\r\n        }}\r\n        e = null;\r\n    }}\r\n}})('{0}');\r\n", new object[] { this.ClientID, "Page_ValidationSummaries" }), true);
			}
		}

		/// <summary>Sends server control content to a provided <see cref="T:System.Web.UI.HtmlTextWriter" /> object, which writes the content to be rendered on the client.</summary>
		/// <param name="writer">The output stream that renders HTML content to the client.</param>
		// Token: 0x0600410D RID: 16653 RVA: 0x000D4B18 File Offset: 0x000D2D18
		protected internal override void Render(HtmlTextWriter writer)
		{
			string[] array;
			bool flag;
			if (base.DesignMode)
			{
				array = new string[]
				{
					SR.GetString("ValSummary_error_message_1"),
					SR.GetString("ValSummary_error_message_2")
				};
				flag = true;
				this.renderUplevel = false;
			}
			else
			{
				if (!this.Enabled)
				{
					return;
				}
				bool flag2;
				array = this.GetErrorMessages(out flag2);
				flag = this.ShowSummary && flag2;
				if (!flag && this.renderUplevel)
				{
					base.Style["display"] = "none";
				}
			}
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			bool flag3 = this.renderUplevel || flag;
			if (flag3)
			{
				this.RenderBeginTag(writer);
			}
			if (flag)
			{
				string text;
				string text2;
				string text3;
				string text4;
				string text5;
				switch (this.DisplayMode)
				{
				case ValidationSummaryDisplayMode.List:
					text = "b";
					text2 = string.Empty;
					text3 = string.Empty;
					text4 = "b";
					text5 = string.Empty;
					goto IL_012A;
				case ValidationSummaryDisplayMode.SingleParagraph:
					text = " ";
					text2 = string.Empty;
					text3 = string.Empty;
					text4 = " ";
					text5 = "b";
					goto IL_012A;
				}
				text = string.Empty;
				text2 = "<ul>";
				text3 = "<li>";
				text4 = "</li>";
				text5 = "</ul>";
				IL_012A:
				if (this.HeaderText.Length > 0)
				{
					writer.Write(this.HeaderText);
					this.WriteBreakIfPresent(writer, text);
				}
				if (array != null)
				{
					writer.Write(text2);
					for (int i = 0; i < array.Length; i++)
					{
						writer.Write(text3);
						writer.Write(array[i]);
						this.WriteBreakIfPresent(writer, text4);
					}
					this.WriteBreakIfPresent(writer, text5);
				}
			}
			if (flag3)
			{
				this.RenderEndTag(writer);
			}
		}

		// Token: 0x0600410E RID: 16654 RVA: 0x000D4CC0 File Offset: 0x000D2EC0
		internal bool ShouldSerializeForeColor()
		{
			Color color = ((this.RenderingCompatibility < VersionUtil.Framework40) ? Color.Red : Color.Empty);
			return color != this.ForeColor;
		}

		// Token: 0x0600410F RID: 16655 RVA: 0x000D4CF8 File Offset: 0x000D2EF8
		private void WriteBreakIfPresent(HtmlTextWriter writer, string text)
		{
			if (!(text == "b"))
			{
				writer.Write(text);
				return;
			}
			if (base.EnableLegacyRendering)
			{
				writer.WriteObsoleteBreak();
				return;
			}
			writer.WriteBreak();
		}

		// Token: 0x040024F0 RID: 9456
		private const string breakTag = "b";

		// Token: 0x040024F1 RID: 9457
		private bool renderUplevel;

		// Token: 0x040024F2 RID: 9458
		private bool wasForeColorSet;
	}
}
