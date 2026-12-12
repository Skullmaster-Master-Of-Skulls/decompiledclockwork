using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Permissions;
using System.Web.Security;

namespace System.Web.UI.WebControls
{
	/// <summary>Provides user interface (UI) elements that enable a user to recover or reset a lost password and receive it in e-mail.</summary>
	// Token: 0x0200049D RID: 1181
	[Bindable(false)]
	[DefaultEvent("SendingMail")]
	[Designer("System.Web.UI.Design.WebControls.PasswordRecoveryDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	public class PasswordRecovery : CompositeControl, IBorderPaddingControl, IRenderOuterTableControl
	{
		/// <summary>Gets the answer to the password recovery confirmation question entered by the user.</summary>
		/// <returns>The answer to the password recovery confirmation question entered by the user.</returns>
		// Token: 0x1700112C RID: 4396
		// (get) Token: 0x06003AEA RID: 15082 RVA: 0x000BEE2B File Offset: 0x000BD02B
		[Browsable(false)]
		[Filterable(false)]
		[Themeable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string Answer
		{
			get
			{
				if (this._answer != null)
				{
					return this._answer;
				}
				return string.Empty;
			}
		}

		// Token: 0x1700112D RID: 4397
		// (get) Token: 0x06003AEB RID: 15083 RVA: 0x000BEE44 File Offset: 0x000BD044
		private string AnswerInternal
		{
			get
			{
				string answer = this.Answer;
				if (string.IsNullOrEmpty(answer) && this._questionContainer != null)
				{
					ITextControl textControl = (ITextControl)this._questionContainer.AnswerTextBox;
					if (textControl != null && textControl.Text != null)
					{
						return textControl.Text;
					}
				}
				return answer;
			}
		}

		/// <summary>Gets or sets the label text for the password confirmation answer text box.</summary>
		/// <returns>The label for the password confirmation answer text box. The default is "Answer:" </returns>
		// Token: 0x1700112E RID: 4398
		// (get) Token: 0x06003AEC RID: 15084 RVA: 0x000BEE8C File Offset: 0x000BD08C
		// (set) Token: 0x06003AED RID: 15085 RVA: 0x00090EFE File Offset: 0x0008F0FE
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("PasswordRecovery_DefaultAnswerLabelText")]
		[WebSysDescription("PasswordRecovery_AnswerLabelText")]
		public virtual string AnswerLabelText
		{
			get
			{
				object obj = this.ViewState["AnswerLabelText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("PasswordRecovery_DefaultAnswerLabelText");
			}
			set
			{
				this.ViewState["AnswerLabelText"] = value;
			}
		}

		/// <summary>Gets or sets the error message displayed to the user when the Answer text box is blank.</summary>
		/// <returns>The error message displayed when the Answer text box is empty. The default is "Answer." </returns>
		// Token: 0x1700112F RID: 4399
		// (get) Token: 0x06003AEE RID: 15086 RVA: 0x000BEEC0 File Offset: 0x000BD0C0
		// (set) Token: 0x06003AEF RID: 15087 RVA: 0x00090F46 File Offset: 0x0008F146
		[Localizable(true)]
		[WebCategory("Validation")]
		[WebSysDefaultValue("PasswordRecovery_DefaultAnswerRequiredErrorMessage")]
		[WebSysDescription("LoginControls_AnswerRequiredErrorMessage")]
		public virtual string AnswerRequiredErrorMessage
		{
			get
			{
				object obj = this.ViewState["AnswerRequiredErrorMessage"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("PasswordRecovery_DefaultAnswerRequiredErrorMessage");
			}
			set
			{
				this.ViewState["AnswerRequiredErrorMessage"] = value;
			}
		}

		/// <summary>Gets or sets the amount of padding inside the borders of the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		/// <returns>The amount of space (in pixels) between the contents of a <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control and the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control's border. The default value is 1.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of the <see cref="P:System.Web.UI.WebControls.PasswordRecovery.BorderPadding" /> property is set to less than -1.</exception>
		// Token: 0x17001130 RID: 4400
		// (get) Token: 0x06003AF0 RID: 15088 RVA: 0x000BEEF4 File Offset: 0x000BD0F4
		// (set) Token: 0x06003AF1 RID: 15089 RVA: 0x000BEF1D File Offset: 0x000BD11D
		[WebCategory("Appearance")]
		[DefaultValue(1)]
		[WebSysDescription("Login_BorderPadding")]
		public virtual int BorderPadding
		{
			get
			{
				object obj = this.ViewState["BorderPadding"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 1;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value", SR.GetString("PasswordRecovery_InvalidBorderPadding"));
				}
				this.ViewState["BorderPadding"] = value;
			}
		}

		/// <summary>Gets a reference to a collection of properties that define the appearance of Submit buttons in the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.Style" /> that contains properties that define the appearance of the Submit buttons.</returns>
		// Token: 0x17001131 RID: 4401
		// (get) Token: 0x06003AF2 RID: 15090 RVA: 0x000BEF4E File Offset: 0x000BD14E
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("PasswordRecovery_SubmitButtonStyle")]
		public Style SubmitButtonStyle
		{
			get
			{
				if (this._submitButtonStyle == null)
				{
					this._submitButtonStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._submitButtonStyle).TrackViewState();
					}
				}
				return this._submitButtonStyle;
			}
		}

		/// <summary>Gets or sets the type of Submit button to use when rendering the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.ButtonType" /> values. The default is <see cref="F:System.Web.UI.WebControls.ButtonType.Button" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.WebControls.PasswordRecovery.SubmitButtonType" /> property is not set to a valid <see cref="T:System.Web.UI.WebControls.ButtonType" /> value. </exception>
		// Token: 0x17001132 RID: 4402
		// (get) Token: 0x06003AF3 RID: 15091 RVA: 0x000BEF7C File Offset: 0x000BD17C
		// (set) Token: 0x06003AF4 RID: 15092 RVA: 0x000BEFA5 File Offset: 0x000BD1A5
		[WebCategory("Appearance")]
		[DefaultValue(ButtonType.Button)]
		[WebSysDescription("PasswordRecovery_SubmitButtonType")]
		public virtual ButtonType SubmitButtonType
		{
			get
			{
				object obj = this.ViewState["SubmitButtonType"];
				if (obj != null)
				{
					return (ButtonType)obj;
				}
				return ButtonType.Button;
			}
			set
			{
				if (value < ButtonType.Button || value > ButtonType.Link)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["SubmitButtonType"] = value;
			}
		}

		// Token: 0x17001133 RID: 4403
		// (get) Token: 0x06003AF5 RID: 15093 RVA: 0x000BEFD0 File Offset: 0x000BD1D0
		private bool ConvertingToTemplate
		{
			get
			{
				return base.DesignMode && this._convertingToTemplate;
			}
		}

		// Token: 0x17001134 RID: 4404
		// (get) Token: 0x06003AF6 RID: 15094 RVA: 0x000BEFE2 File Offset: 0x000BD1E2
		// (set) Token: 0x06003AF7 RID: 15095 RVA: 0x000BEFEA File Offset: 0x000BD1EA
		internal PasswordRecovery.View CurrentView
		{
			get
			{
				return this._currentView;
			}
			set
			{
				if (value < PasswordRecovery.View.UserName || value > PasswordRecovery.View.Success)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (value != this.CurrentView)
				{
					this._currentView = value;
					this.UpdateValidators();
				}
			}
		}

		/// <summary>Gets a reference to a collection of properties that define the appearance of error text in the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains properties that define the appearance of error text.</returns>
		// Token: 0x17001135 RID: 4405
		// (get) Token: 0x06003AF8 RID: 15096 RVA: 0x000BF015 File Offset: 0x000BD215
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("WebControl_FailureTextStyle")]
		public TableItemStyle FailureTextStyle
		{
			get
			{
				if (this._failureTextStyle == null)
				{
					this._failureTextStyle = new ErrorTableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._failureTextStyle).TrackViewState();
					}
				}
				return this._failureTextStyle;
			}
		}

		/// <summary>Gets or sets the error message to display when there is a problem with the membership provider for the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		/// <returns>The error message displayed when the user's password will not be sent by e-mail because of a problem with the membership provider. The default is "Your attempt to retrieve your password has failed. Please try again." </returns>
		// Token: 0x17001136 RID: 4406
		// (get) Token: 0x06003AF9 RID: 15097 RVA: 0x000BF044 File Offset: 0x000BD244
		// (set) Token: 0x06003AFA RID: 15098 RVA: 0x000BF076 File Offset: 0x000BD276
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("PasswordRecovery_DefaultGeneralFailureText")]
		[WebSysDescription("PasswordRecovery_GeneralFailureText")]
		public virtual string GeneralFailureText
		{
			get
			{
				object obj = this.ViewState["GeneralFailureText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("PasswordRecovery_DefaultGeneralFailureText");
			}
			set
			{
				this.ViewState["GeneralFailureText"] = value;
			}
		}

		/// <summary>Gets or sets the text of the link to the password recovery Help page.</summary>
		/// <returns>The text of the link to the password recovery Help page. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17001137 RID: 4407
		// (get) Token: 0x06003AFB RID: 15099 RVA: 0x000BF08C File Offset: 0x000BD28C
		// (set) Token: 0x06003AFC RID: 15100 RVA: 0x0008B431 File Offset: 0x00089631
		[Localizable(true)]
		[WebCategory("Links")]
		[DefaultValue("")]
		[WebSysDescription("ChangePassword_HelpPageText")]
		public virtual string HelpPageText
		{
			get
			{
				object obj = this.ViewState["HelpPageText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["HelpPageText"] = value;
			}
		}

		/// <summary>Gets or sets the URL of an image to display next to the link to the Help page.</summary>
		/// <returns>The URL of an image to display next to the link to the Help page. The default value is an empty string ("").</returns>
		// Token: 0x17001138 RID: 4408
		// (get) Token: 0x06003AFD RID: 15101 RVA: 0x000BF0BC File Offset: 0x000BD2BC
		// (set) Token: 0x06003AFE RID: 15102 RVA: 0x0008B3F1 File Offset: 0x000895F1
		[WebCategory("Links")]
		[DefaultValue("")]
		[WebSysDescription("LoginControls_HelpPageIconUrl")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		public virtual string HelpPageIconUrl
		{
			get
			{
				object obj = this.ViewState["HelpPageIconUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["HelpPageIconUrl"] = value;
			}
		}

		/// <summary>Gets or sets the URL of the password recovery Help page.</summary>
		/// <returns>The URL of the password recovery Help page. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17001139 RID: 4409
		// (get) Token: 0x06003AFF RID: 15103 RVA: 0x000BF0EC File Offset: 0x000BD2EC
		// (set) Token: 0x06003B00 RID: 15104 RVA: 0x0008B471 File Offset: 0x00089671
		[WebCategory("Links")]
		[DefaultValue("")]
		[WebSysDescription("LoginControls_HelpPageUrl")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		public virtual string HelpPageUrl
		{
			get
			{
				object obj = this.ViewState["HelpPageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["HelpPageUrl"] = value;
			}
		}

		/// <summary>Gets a reference to a collection of properties that define the appearance of hyperlinks on the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains the settings that define the appearance of hyperlinks.</returns>
		// Token: 0x1700113A RID: 4410
		// (get) Token: 0x06003B01 RID: 15105 RVA: 0x000BF119 File Offset: 0x000BD319
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("WebControl_HyperLinkStyle")]
		public TableItemStyle HyperLinkStyle
		{
			get
			{
				if (this._hyperLinkStyle == null)
				{
					this._hyperLinkStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._hyperLinkStyle).TrackViewState();
					}
				}
				return this._hyperLinkStyle;
			}
		}

		/// <summary>Gets a reference to a collection of style properties that define the appearance of explanatory text in the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		/// <returns>A reference to a <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains properties that define the appearance of explanatory text.</returns>
		// Token: 0x1700113B RID: 4411
		// (get) Token: 0x06003B02 RID: 15106 RVA: 0x000BF147 File Offset: 0x000BD347
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("WebControl_InstructionTextStyle")]
		public TableItemStyle InstructionTextStyle
		{
			get
			{
				if (this._instructionTextStyle == null)
				{
					this._instructionTextStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._instructionTextStyle).TrackViewState();
					}
				}
				return this._instructionTextStyle;
			}
		}

		/// <summary>Gets a reference to a collection of style properties that define the appearance of text box labels in the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		/// <returns>A reference to a <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains properties that define the appearance of text box labels.</returns>
		// Token: 0x1700113C RID: 4412
		// (get) Token: 0x06003B03 RID: 15107 RVA: 0x000BF175 File Offset: 0x000BD375
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("LoginControls_LabelStyle")]
		public TableItemStyle LabelStyle
		{
			get
			{
				if (this._labelStyle == null)
				{
					this._labelStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._labelStyle).TrackViewState();
					}
				}
				return this._labelStyle;
			}
		}

		/// <summary>Gets a reference to a collection of properties that define the characteristics of e-mail messages used to send new or recovered passwords to users.</summary>
		/// <returns>A reference to a <see cref="T:System.Web.UI.WebControls.MailDefinition" /> that contains properties that define the characteristics of e-mail messages used to send users their passwords.</returns>
		// Token: 0x1700113D RID: 4413
		// (get) Token: 0x06003B04 RID: 15108 RVA: 0x000BF1A3 File Offset: 0x000BD3A3
		[WebCategory("Behavior")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Themeable(false)]
		[WebSysDescription("PasswordRecovery_MailDefinition")]
		public MailDefinition MailDefinition
		{
			get
			{
				if (this._mailDefinition == null)
				{
					this._mailDefinition = new MailDefinition();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._mailDefinition).TrackViewState();
					}
				}
				return this._mailDefinition;
			}
		}

		/// <summary>Gets or sets the membership provider used to look up user information.</summary>
		/// <returns>The membership provider used to look up user information. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x1700113E RID: 4414
		// (get) Token: 0x06003B05 RID: 15109 RVA: 0x000BF1D4 File Offset: 0x000BD3D4
		// (set) Token: 0x06003B06 RID: 15110 RVA: 0x0008B57D File Offset: 0x0008977D
		[WebCategory("Data")]
		[DefaultValue("")]
		[Themeable(false)]
		[WebSysDescription("MembershipProvider_Name")]
		public virtual string MembershipProvider
		{
			get
			{
				object obj = this.ViewState["MembershipProvider"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["MembershipProvider"] = value;
			}
		}

		/// <summary>Gets the password recovery confirmation question established by the user on the Web site.</summary>
		/// <returns>The password recovery confirmation question. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x1700113F RID: 4415
		// (get) Token: 0x06003B07 RID: 15111 RVA: 0x000BF201 File Offset: 0x000BD401
		// (set) Token: 0x06003B08 RID: 15112 RVA: 0x000BF217 File Offset: 0x000BD417
		[Browsable(false)]
		[Filterable(false)]
		[Themeable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string Question
		{
			get
			{
				if (this._question == null)
				{
					return string.Empty;
				}
				return this._question;
			}
			private set
			{
				this._question = value;
			}
		}

		/// <summary>Gets or sets the text to display when the user's answer to the password recovery confirmation question does not match the answer stored in the Web site data store.</summary>
		/// <returns>The text to display when the user's answer to the password recovery confirmation question does not match the answer stored in the Web site data store. The default value is "Your answer could not be verified. Please try again." </returns>
		// Token: 0x17001140 RID: 4416
		// (get) Token: 0x06003B09 RID: 15113 RVA: 0x000BF220 File Offset: 0x000BD420
		// (set) Token: 0x06003B0A RID: 15114 RVA: 0x000BF252 File Offset: 0x000BD452
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("PasswordRecovery_DefaultQuestionFailureText")]
		[WebSysDescription("PasswordRecovery_QuestionFailureText")]
		public virtual string QuestionFailureText
		{
			get
			{
				object obj = this.ViewState["QuestionFailureText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("PasswordRecovery_DefaultQuestionFailureText");
			}
			set
			{
				this.ViewState["QuestionFailureText"] = value;
			}
		}

		/// <summary>Gets or sets the text to display in the Question view to instruct the user to answer the password recovery confirmation question.</summary>
		/// <returns>The instruction text to display in the Question view. The default is "Answer the following question to receive your password." </returns>
		// Token: 0x17001141 RID: 4417
		// (get) Token: 0x06003B0B RID: 15115 RVA: 0x000BF268 File Offset: 0x000BD468
		// (set) Token: 0x06003B0C RID: 15116 RVA: 0x000BF29A File Offset: 0x000BD49A
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("PasswordRecovery_DefaultQuestionInstructionText")]
		[WebSysDescription("PasswordRecovery_QuestionInstructionText")]
		public virtual string QuestionInstructionText
		{
			get
			{
				object obj = this.ViewState["QuestionInstructionText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("PasswordRecovery_DefaultQuestionInstructionText");
			}
			set
			{
				this.ViewState["QuestionInstructionText"] = value;
			}
		}

		/// <summary>Gets or sets the text of the label for the <see cref="P:System.Web.UI.WebControls.PasswordRecovery.Question" /> text box.</summary>
		/// <returns>The label for the <see cref="P:System.Web.UI.WebControls.PasswordRecovery.Question" /> text box. The default is "Question:" </returns>
		// Token: 0x17001142 RID: 4418
		// (get) Token: 0x06003B0D RID: 15117 RVA: 0x000BF2B0 File Offset: 0x000BD4B0
		// (set) Token: 0x06003B0E RID: 15118 RVA: 0x00091CE2 File Offset: 0x0008FEE2
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("PasswordRecovery_DefaultQuestionLabelText")]
		[WebSysDescription("PasswordRecovery_QuestionLabelText")]
		public virtual string QuestionLabelText
		{
			get
			{
				object obj = this.ViewState["QuestionLabelText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("PasswordRecovery_DefaultQuestionLabelText");
			}
			set
			{
				this.ViewState["QuestionLabelText"] = value;
			}
		}

		/// <summary>Gets or sets the title for the Question view of the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		/// <returns>The title for the Question view. The default is "Identity Confirmation".</returns>
		// Token: 0x17001143 RID: 4419
		// (get) Token: 0x06003B0F RID: 15119 RVA: 0x000BF2E4 File Offset: 0x000BD4E4
		// (set) Token: 0x06003B10 RID: 15120 RVA: 0x000BF316 File Offset: 0x000BD516
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("PasswordRecovery_DefaultQuestionTitleText")]
		[WebSysDescription("PasswordRecovery_QuestionTitleText")]
		public virtual string QuestionTitleText
		{
			get
			{
				object obj = this.ViewState["QuestionTitleText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("PasswordRecovery_DefaultQuestionTitleText");
			}
			set
			{
				this.ViewState["QuestionTitleText"] = value;
			}
		}

		/// <summary>Gets or sets the template used to display the Question view of the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> that contains the template for displaying the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control in Question view. The default is <see langword="null" />.</returns>
		// Token: 0x17001144 RID: 4420
		// (get) Token: 0x06003B11 RID: 15121 RVA: 0x000BF329 File Offset: 0x000BD529
		// (set) Token: 0x06003B12 RID: 15122 RVA: 0x000BF331 File Offset: 0x000BD531
		[Browsable(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(PasswordRecovery))]
		[WebSysDescription("PasswordRecovery_QuestionTemplate")]
		public virtual ITemplate QuestionTemplate
		{
			get
			{
				return this._questionTemplate;
			}
			set
			{
				this._questionTemplate = value;
				base.ChildControlsCreated = false;
			}
		}

		/// <summary>Gets the container that a <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control used to create an instance of the <see cref="P:System.Web.UI.WebControls.PasswordRecovery.QuestionTemplate" /> template. This property provides programmatic access to child controls.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Control" /> that contains a <see cref="P:System.Web.UI.WebControls.PasswordRecovery.QuestionTemplate" /> template.</returns>
		// Token: 0x17001145 RID: 4421
		// (get) Token: 0x06003B13 RID: 15123 RVA: 0x000BF341 File Offset: 0x000BD541
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("PasswordRecovery_QuestionTemplateContainer")]
		public Control QuestionTemplateContainer
		{
			get
			{
				this.EnsureChildControls();
				return this._questionContainer;
			}
		}

		/// <summary>Gets or sets the URL of an image to use as the Submit button.</summary>
		/// <returns>The URL of the image to use as the Submit button. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17001146 RID: 4422
		// (get) Token: 0x06003B14 RID: 15124 RVA: 0x000BF350 File Offset: 0x000BD550
		// (set) Token: 0x06003B15 RID: 15125 RVA: 0x000BF37D File Offset: 0x000BD57D
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("ChangePassword_ChangePasswordButtonImageUrl")]
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[UrlProperty]
		public virtual string SubmitButtonImageUrl
		{
			get
			{
				object obj = this.ViewState["SubmitButtonImageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["SubmitButtonImageUrl"] = value;
			}
		}

		/// <summary>Gets or sets the text of the button that submits the form.</summary>
		/// <returns>The text of the button. The default is "Submit".</returns>
		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x06003B16 RID: 15126 RVA: 0x000BF390 File Offset: 0x000BD590
		// (set) Token: 0x06003B17 RID: 15127 RVA: 0x000BF3C2 File Offset: 0x000BD5C2
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("PasswordRecovery_DefaultSubmitButtonText")]
		[WebSysDescription("ChangePassword_ChangePasswordButtonText")]
		public virtual string SubmitButtonText
		{
			get
			{
				object obj = this.ViewState["SubmitButtonText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("PasswordRecovery_DefaultSubmitButtonText");
			}
			set
			{
				this.ViewState["SubmitButtonText"] = value;
			}
		}

		/// <summary>Gets or sets the URL of the page to display after sending a password successfully.</summary>
		/// <returns>The URL of the password success page. The default is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x06003B18 RID: 15128 RVA: 0x000BF3D8 File Offset: 0x000BD5D8
		// (set) Token: 0x06003B19 RID: 15129 RVA: 0x0008B97D File Offset: 0x00089B7D
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[WebSysDescription("LoginControls_SuccessPageUrl")]
		[Editor("System.Web.UI.Design.UrlEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Themeable(false)]
		[UrlProperty]
		public virtual string SuccessPageUrl
		{
			get
			{
				object obj = this.ViewState["SuccessPageUrl"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["SuccessPageUrl"] = value;
			}
		}

		/// <summary>Gets or sets the template used to display the Success view of the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> that contains the template for displaying the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control in Success view. The default is <see langword="null" />.</returns>
		// Token: 0x17001149 RID: 4425
		// (get) Token: 0x06003B1A RID: 15130 RVA: 0x000BF405 File Offset: 0x000BD605
		// (set) Token: 0x06003B1B RID: 15131 RVA: 0x000BF40D File Offset: 0x000BD60D
		[Browsable(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("PasswordRecovery_SuccessTemplate")]
		[TemplateContainer(typeof(PasswordRecovery))]
		public virtual ITemplate SuccessTemplate
		{
			get
			{
				return this._successTemplate;
			}
			set
			{
				this._successTemplate = value;
				base.ChildControlsCreated = false;
			}
		}

		/// <summary>Gets the container that a <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control used to create an instance of the <see cref="P:System.Web.UI.WebControls.PasswordRecovery.SuccessTemplate" /> template. This property provides programmatic access to child controls.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Control" /> that contains a <see cref="P:System.Web.UI.WebControls.PasswordRecovery.SuccessTemplate" />.</returns>
		// Token: 0x1700114A RID: 4426
		// (get) Token: 0x06003B1C RID: 15132 RVA: 0x000BF41D File Offset: 0x000BD61D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("PasswordRecovery_SuccessTemplateContainer")]
		public Control SuccessTemplateContainer
		{
			get
			{
				this.EnsureChildControls();
				return this._successContainer;
			}
		}

		/// <summary>Gets or sets the text to display after sending a password successfully.</summary>
		/// <returns>The text to display when a password has been successfully sent. The default is "Your password has been sent to you." </returns>
		// Token: 0x1700114B RID: 4427
		// (get) Token: 0x06003B1D RID: 15133 RVA: 0x000BF42C File Offset: 0x000BD62C
		// (set) Token: 0x06003B1E RID: 15134 RVA: 0x0008B9EA File Offset: 0x00089BEA
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("PasswordRecovery_DefaultSuccessText")]
		[WebSysDescription("PasswordRecovery_SuccessText")]
		public virtual string SuccessText
		{
			get
			{
				object obj = this.ViewState["SuccessText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("PasswordRecovery_DefaultSuccessText");
			}
			set
			{
				this.ViewState["SuccessText"] = value;
			}
		}

		/// <summary>Gets a reference to a collection of style properties that define the appearance of text displayed in the Success view of the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		/// <returns>A reference to a <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains properties that define the appearance of text displayed in the Success view.</returns>
		// Token: 0x1700114C RID: 4428
		// (get) Token: 0x06003B1F RID: 15135 RVA: 0x000BF45E File Offset: 0x000BD65E
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("PasswordRecovery_SuccessTextStyle")]
		public TableItemStyle SuccessTextStyle
		{
			get
			{
				if (this._successTextStyle == null)
				{
					this._successTextStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._successTextStyle).TrackViewState();
					}
				}
				return this._successTextStyle;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the control encloses rendered HTML in a <see langword="table" /> element in order to apply inline styles.</summary>
		/// <returns>
		///     <see langword="true" /> if the control encloses rendered HTML in a <see langword="table" /> element; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x1700114D RID: 4429
		// (get) Token: 0x06003B20 RID: 15136 RVA: 0x000BF48C File Offset: 0x000BD68C
		// (set) Token: 0x06003B21 RID: 15137 RVA: 0x0008B935 File Offset: 0x00089B35
		[WebCategory("Layout")]
		[DefaultValue(true)]
		[WebSysDescription("LoginControls_RenderOuterTable")]
		public virtual bool RenderOuterTable
		{
			get
			{
				object obj = this.ViewState["RenderOuterTable"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["RenderOuterTable"] = value;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value that corresponds to a <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control. </summary>
		/// <returns>The <see cref="T:System.Web.UI.HtmlTextWriterTag" /> value for the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control. Always returns <see langword="HtmlTextWriterTag.Table." /></returns>
		// Token: 0x1700114E RID: 4430
		// (get) Token: 0x06003B22 RID: 15138 RVA: 0x0008BA71 File Offset: 0x00089C71
		protected override HtmlTextWriterTag TagKey
		{
			get
			{
				return HtmlTextWriterTag.Table;
			}
		}

		/// <summary>Gets a reference to a collection of style properties that define the appearance of text boxes in the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		/// <returns>A reference to a <see cref="T:System.Web.UI.WebControls.Style" /> that contains properties that define the appearance of text boxes in the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</returns>
		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x06003B23 RID: 15139 RVA: 0x000BF4B5 File Offset: 0x000BD6B5
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("LoginControls_TextBoxStyle")]
		public Style TextBoxStyle
		{
			get
			{
				if (this._textBoxStyle == null)
				{
					this._textBoxStyle = new Style();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._textBoxStyle).TrackViewState();
					}
				}
				return this._textBoxStyle;
			}
		}

		/// <summary>Gets or sets a value that specifies whether to display the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control in a horizontal or vertical layout.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.WebControls.LoginTextLayout" /> enumeration values. The default is <see cref="F:System.Web.UI.WebControls.LoginTextLayout.TextOnLeft" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <see cref="P:System.Web.UI.WebControls.PasswordRecovery.TextLayout" /> property is not set to a valid <see cref="T:System.Web.UI.WebControls.LoginTextLayout" /> enumeration value. </exception>
		// Token: 0x17001150 RID: 4432
		// (get) Token: 0x06003B24 RID: 15140 RVA: 0x000BF4E4 File Offset: 0x000BD6E4
		// (set) Token: 0x06003B25 RID: 15141 RVA: 0x000AF055 File Offset: 0x000AD255
		[WebCategory("Layout")]
		[DefaultValue(LoginTextLayout.TextOnLeft)]
		[WebSysDescription("LoginControls_TextLayout")]
		public virtual LoginTextLayout TextLayout
		{
			get
			{
				object obj = this.ViewState["TextLayout"];
				if (obj != null)
				{
					return (LoginTextLayout)obj;
				}
				return LoginTextLayout.TextOnLeft;
			}
			set
			{
				if (value < LoginTextLayout.TextOnLeft || value > LoginTextLayout.TextOnTop)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["TextLayout"] = value;
				base.ChildControlsCreated = false;
			}
		}

		/// <summary>Gets a reference to a collection of style properties that define the appearance of title text that appears in the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		/// <returns>A reference to a <see cref="T:System.Web.UI.WebControls.TableItemStyle" /> that contains properties that define the appearance of title text in the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</returns>
		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x06003B26 RID: 15142 RVA: 0x000BF50D File Offset: 0x000BD70D
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("LoginControls_TitleTextStyle")]
		public TableItemStyle TitleTextStyle
		{
			get
			{
				if (this._titleTextStyle == null)
				{
					this._titleTextStyle = new TableItemStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._titleTextStyle).TrackViewState();
					}
				}
				return this._titleTextStyle;
			}
		}

		/// <summary>Gets or sets the text that appears in the User Name text box.</summary>
		/// <returns>The user name entered by the user. The default value is <see cref="F:System.String.Empty" />.</returns>
		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x06003B27 RID: 15143 RVA: 0x000BF53B File Offset: 0x000BD73B
		// (set) Token: 0x06003B28 RID: 15144 RVA: 0x000BF551 File Offset: 0x000BD751
		[Localizable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("UserName_InitialValue")]
		public virtual string UserName
		{
			get
			{
				if (this._userName != null)
				{
					return this._userName;
				}
				return string.Empty;
			}
			set
			{
				this._userName = value;
			}
		}

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x06003B29 RID: 15145 RVA: 0x000BF55C File Offset: 0x000BD75C
		internal string UserNameInternal
		{
			get
			{
				string userName = this.UserName;
				if (string.IsNullOrEmpty(userName) && this._userNameContainer != null)
				{
					ITextControl textControl = this._userNameContainer.UserNameTextBox as ITextControl;
					if (textControl != null)
					{
						return textControl.Text;
					}
				}
				return userName;
			}
		}

		/// <summary>Gets or sets the text displayed when the user name entered by the user is not a valid user name for the Web site.</summary>
		/// <returns>The text displayed when the user name entered by the user is not a valid user name for the Web site. The default is "We were unable to access your information. Please try again." </returns>
		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x06003B2A RID: 15146 RVA: 0x000BF59C File Offset: 0x000BD79C
		// (set) Token: 0x06003B2B RID: 15147 RVA: 0x000BF5CE File Offset: 0x000BD7CE
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("PasswordRecovery_DefaultUserNameFailureText")]
		[WebSysDescription("PasswordRecovery_UserNameFailureText")]
		public virtual string UserNameFailureText
		{
			get
			{
				object obj = this.ViewState["UserNameFailureText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("PasswordRecovery_DefaultUserNameFailureText");
			}
			set
			{
				this.ViewState["UserNameFailureText"] = value;
			}
		}

		/// <summary>Gets or sets the text to display in the UserName view of the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control to instruct the user to enter a user name.</summary>
		/// <returns>The instruction text to display in the UserName view. The default is "Enter your user name to receive your password." </returns>
		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x06003B2C RID: 15148 RVA: 0x000BF5E4 File Offset: 0x000BD7E4
		// (set) Token: 0x06003B2D RID: 15149 RVA: 0x000BF616 File Offset: 0x000BD816
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("PasswordRecovery_DefaultUserNameInstructionText")]
		[WebSysDescription("PasswordRecovery_UserNameInstructionText")]
		public virtual string UserNameInstructionText
		{
			get
			{
				object obj = this.ViewState["UserNameInstructionText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("PasswordRecovery_DefaultUserNameInstructionText");
			}
			set
			{
				this.ViewState["UserNameInstructionText"] = value;
			}
		}

		/// <summary>Gets or sets the text of the label for the User Name text box.</summary>
		/// <returns>The label for the User Name text box. The default is "User Name:".</returns>
		// Token: 0x17001156 RID: 4438
		// (get) Token: 0x06003B2E RID: 15150 RVA: 0x000BF62C File Offset: 0x000BD82C
		// (set) Token: 0x06003B2F RID: 15151 RVA: 0x0008BB6A File Offset: 0x00089D6A
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("PasswordRecovery_DefaultUserNameLabelText")]
		[WebSysDescription("PasswordRecovery_UserNameLabelText")]
		public virtual string UserNameLabelText
		{
			get
			{
				object obj = this.ViewState["UserNameLabelText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("PasswordRecovery_DefaultUserNameLabelText");
			}
			set
			{
				this.ViewState["UserNameLabelText"] = value;
			}
		}

		/// <summary>Gets or sets the error message displayed when a user leaves the User Name text box empty.</summary>
		/// <returns>The error message displayed when the User Name text box is empty. The default is "User Name".</returns>
		// Token: 0x17001157 RID: 4439
		// (get) Token: 0x06003B30 RID: 15152 RVA: 0x000BF660 File Offset: 0x000BD860
		// (set) Token: 0x06003B31 RID: 15153 RVA: 0x0008BBB2 File Offset: 0x00089DB2
		[Localizable(true)]
		[WebCategory("Validation")]
		[WebSysDefaultValue("PasswordRecovery_DefaultUserNameRequiredErrorMessage")]
		[WebSysDescription("ChangePassword_UserNameRequiredErrorMessage")]
		public virtual string UserNameRequiredErrorMessage
		{
			get
			{
				object obj = this.ViewState["UserNameRequiredErrorMessage"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("PasswordRecovery_DefaultUserNameRequiredErrorMessage");
			}
			set
			{
				this.ViewState["UserNameRequiredErrorMessage"] = value;
			}
		}

		/// <summary>Gets or sets the template used to display the UserName view of the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		/// <returns>An <see cref="T:System.Web.UI.ITemplate" /> that contains the template for displaying the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control in UserName view. The default is <see langword="null" />.</returns>
		// Token: 0x17001158 RID: 4440
		// (get) Token: 0x06003B32 RID: 15154 RVA: 0x000BF692 File Offset: 0x000BD892
		// (set) Token: 0x06003B33 RID: 15155 RVA: 0x000BF69A File Offset: 0x000BD89A
		[Browsable(false)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(PasswordRecovery))]
		[WebSysDescription("PasswordRecovery_UserNameTemplate")]
		public virtual ITemplate UserNameTemplate
		{
			get
			{
				return this._userNameTemplate;
			}
			set
			{
				this._userNameTemplate = value;
				base.ChildControlsCreated = false;
			}
		}

		/// <summary>Gets the container that a <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control used to create an instance of the <see cref="P:System.Web.UI.WebControls.PasswordRecovery.UserNameTemplate" /> template. This property provides programmatic access to child controls.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Control" /> that contains a <see cref="P:System.Web.UI.WebControls.PasswordRecovery.UserNameTemplate" />.</returns>
		// Token: 0x17001159 RID: 4441
		// (get) Token: 0x06003B34 RID: 15156 RVA: 0x000BF6AA File Offset: 0x000BD8AA
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebSysDescription("PasswordRecovery_UserNameTemplateContainer")]
		public Control UserNameTemplateContainer
		{
			get
			{
				this.EnsureChildControls();
				return this._userNameContainer;
			}
		}

		/// <summary>Gets or sets the title for the UserName view of the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		/// <returns>The title for the UserName view. The default is "Forgot Your Password?" </returns>
		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x06003B35 RID: 15157 RVA: 0x000BF6B8 File Offset: 0x000BD8B8
		// (set) Token: 0x06003B36 RID: 15158 RVA: 0x000BF6EA File Offset: 0x000BD8EA
		[Localizable(true)]
		[WebCategory("Appearance")]
		[WebSysDefaultValue("PasswordRecovery_DefaultUserNameTitleText")]
		[WebSysDescription("PasswordRecovery_UserNameTitleText")]
		public virtual string UserNameTitleText
		{
			get
			{
				object obj = this.ViewState["UserNameTitleText"];
				if (obj != null)
				{
					return (string)obj;
				}
				return SR.GetString("PasswordRecovery_DefaultUserNameTitleText");
			}
			set
			{
				this.ViewState["UserNameTitleText"] = value;
			}
		}

		/// <summary>Gets a reference to a collection of <see cref="T:System.Web.UI.WebControls.Style" /> properties that define the appearance of error messages that are associated with any input validation used by the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		/// <returns>A reference to the <see cref="T:System.Web.UI.WebControls.Style" /> that defines the appearance of error messages that are associated with any input validation used by the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control. The default is <see langword="null" />.</returns>
		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x06003B37 RID: 15159 RVA: 0x000BF6FD File Offset: 0x000BD8FD
		[WebCategory("Styles")]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebSysDescription("ChangePassword_ValidatorTextStyle")]
		public Style ValidatorTextStyle
		{
			get
			{
				if (this._validatorTextStyle == null)
				{
					this._validatorTextStyle = new ErrorStyle();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._validatorTextStyle).TrackViewState();
					}
				}
				return this._validatorTextStyle;
			}
		}

		/// <summary>Occurs when the user enters an incorrect answer to the password recovery confirmation question.</summary>
		// Token: 0x140000DB RID: 219
		// (add) Token: 0x06003B38 RID: 15160 RVA: 0x000BF72B File Offset: 0x000BD92B
		// (remove) Token: 0x06003B39 RID: 15161 RVA: 0x000BF73E File Offset: 0x000BD93E
		[WebCategory("Action")]
		[WebSysDescription("PasswordRecovery_AnswerLookupError")]
		public event EventHandler AnswerLookupError
		{
			add
			{
				base.Events.AddHandler(PasswordRecovery.EventAnswerLookupError, value);
			}
			remove
			{
				base.Events.RemoveHandler(PasswordRecovery.EventAnswerLookupError, value);
			}
		}

		/// <summary>Occurs when the user has submitted an answer to the password recovery confirmation question.</summary>
		// Token: 0x140000DC RID: 220
		// (add) Token: 0x06003B3A RID: 15162 RVA: 0x000BF751 File Offset: 0x000BD951
		// (remove) Token: 0x06003B3B RID: 15163 RVA: 0x000BF764 File Offset: 0x000BD964
		[WebCategory("Action")]
		[WebSysDescription("PasswordRecovery_VerifyingAnswer")]
		public event LoginCancelEventHandler VerifyingAnswer
		{
			add
			{
				base.Events.AddHandler(PasswordRecovery.EventVerifyingAnswer, value);
			}
			remove
			{
				base.Events.RemoveHandler(PasswordRecovery.EventVerifyingAnswer, value);
			}
		}

		/// <summary>Occurs before the user is sent a password in e-mail.</summary>
		// Token: 0x140000DD RID: 221
		// (add) Token: 0x06003B3C RID: 15164 RVA: 0x000BF777 File Offset: 0x000BD977
		// (remove) Token: 0x06003B3D RID: 15165 RVA: 0x000BF78A File Offset: 0x000BD98A
		[WebCategory("Action")]
		[WebSysDescription("PasswordRecovery_SendingMail")]
		public event MailMessageEventHandler SendingMail
		{
			add
			{
				base.Events.AddHandler(PasswordRecovery.EventSendingMail, value);
			}
			remove
			{
				base.Events.RemoveHandler(PasswordRecovery.EventSendingMail, value);
			}
		}

		/// <summary>Occurs when the SMTP Mail system throws an error while attempting to send an e-mail message.</summary>
		// Token: 0x140000DE RID: 222
		// (add) Token: 0x06003B3E RID: 15166 RVA: 0x000BF79D File Offset: 0x000BD99D
		// (remove) Token: 0x06003B3F RID: 15167 RVA: 0x000BF7B0 File Offset: 0x000BD9B0
		[WebCategory("Action")]
		[WebSysDescription("CreateUserWizard_SendMailError")]
		public event SendMailErrorEventHandler SendMailError
		{
			add
			{
				base.Events.AddHandler(PasswordRecovery.EventSendMailError, value);
			}
			remove
			{
				base.Events.RemoveHandler(PasswordRecovery.EventSendMailError, value);
			}
		}

		/// <summary>Occurs before the user name is validated by the membership provider.</summary>
		// Token: 0x140000DF RID: 223
		// (add) Token: 0x06003B40 RID: 15168 RVA: 0x000BF7C3 File Offset: 0x000BD9C3
		// (remove) Token: 0x06003B41 RID: 15169 RVA: 0x000BF7D6 File Offset: 0x000BD9D6
		[WebCategory("Action")]
		[WebSysDescription("PasswordRecovery_VerifyingUser")]
		public event LoginCancelEventHandler VerifyingUser
		{
			add
			{
				base.Events.AddHandler(PasswordRecovery.EventVerifyingUser, value);
			}
			remove
			{
				base.Events.RemoveHandler(PasswordRecovery.EventVerifyingUser, value);
			}
		}

		/// <summary>Occurs when the membership provider cannot find the user name entered by the user.</summary>
		// Token: 0x140000E0 RID: 224
		// (add) Token: 0x06003B42 RID: 15170 RVA: 0x000BF7E9 File Offset: 0x000BD9E9
		// (remove) Token: 0x06003B43 RID: 15171 RVA: 0x000BF7FC File Offset: 0x000BD9FC
		[WebCategory("Action")]
		[WebSysDescription("PasswordRecovery_UserLookupError")]
		public event EventHandler UserLookupError
		{
			add
			{
				base.Events.AddHandler(PasswordRecovery.EventUserLookupError, value);
			}
			remove
			{
				base.Events.RemoveHandler(PasswordRecovery.EventUserLookupError, value);
			}
		}

		// Token: 0x06003B44 RID: 15172 RVA: 0x000BF80F File Offset: 0x000BDA0F
		private void AnswerTextChanged(object source, EventArgs e)
		{
			this._answer = ((ITextControl)source).Text;
		}

		// Token: 0x06003B45 RID: 15173 RVA: 0x000BF822 File Offset: 0x000BDA22
		private void AttemptSendPassword()
		{
			if (this.Page != null && !this.Page.IsValid)
			{
				return;
			}
			if (this.CurrentView == PasswordRecovery.View.UserName)
			{
				this.AttemptSendPasswordUserNameView();
				return;
			}
			if (this.CurrentView == PasswordRecovery.View.Question)
			{
				this.AttemptSendPasswordQuestionView();
			}
		}

		// Token: 0x06003B46 RID: 15174 RVA: 0x000BF858 File Offset: 0x000BDA58
		private void AttemptSendPasswordQuestionView()
		{
			MembershipProvider provider = LoginUtil.GetProvider(this.MembershipProvider);
			MembershipUser user = provider.GetUser(this.UserNameInternal, false, false);
			if (user == null)
			{
				this.SetFailureTextLabel(this._questionContainer, this.GeneralFailureText);
				return;
			}
			if (user.IsLockedOut)
			{
				this.SetFailureTextLabel(this._questionContainer, this.GeneralFailureText);
				return;
			}
			this.Question = user.PasswordQuestion;
			if (string.IsNullOrEmpty(this.Question))
			{
				this.SetFailureTextLabel(this._questionContainer, this.GeneralFailureText);
				return;
			}
			LoginCancelEventArgs e = new LoginCancelEventArgs();
			this.OnVerifyingAnswer(e);
			if (e.Cancel)
			{
				return;
			}
			string answerInternal = this.AnswerInternal;
			string email = user.Email;
			if (string.IsNullOrEmpty(email))
			{
				this.SetFailureTextLabel(this._questionContainer, this.GeneralFailureText);
				return;
			}
			string text;
			if (provider.EnablePasswordRetrieval)
			{
				text = user.GetPassword(answerInternal, false);
			}
			else
			{
				if (!provider.EnablePasswordReset)
				{
					throw new HttpException(SR.GetString("PasswordRecovery_RecoveryNotSupported"));
				}
				text = user.ResetPassword(answerInternal, false);
			}
			if (text != null)
			{
				LoginUtil.SendPasswordMail(email, user.UserName, text, this.MailDefinition, SR.GetString("PasswordRecovery_DefaultSubject"), SR.GetString("PasswordRecovery_DefaultBody"), new LoginUtil.OnSendingMailDelegate(this.OnSendingMail), new LoginUtil.OnSendMailErrorDelegate(this.OnSendMailError), this);
				this.PerformSuccessAction();
				return;
			}
			this.OnAnswerLookupError(EventArgs.Empty);
			this.SetFailureTextLabel(this._questionContainer, this.QuestionFailureText);
		}

		// Token: 0x06003B47 RID: 15175 RVA: 0x000BF9C8 File Offset: 0x000BDBC8
		private void AttemptSendPasswordUserNameView()
		{
			LoginCancelEventArgs e = new LoginCancelEventArgs();
			this.OnVerifyingUser(e);
			if (e.Cancel)
			{
				return;
			}
			MembershipProvider provider = LoginUtil.GetProvider(this.MembershipProvider);
			MembershipUser user = provider.GetUser(this.UserNameInternal, false, false);
			if (user == null)
			{
				this.OnUserLookupError(EventArgs.Empty);
				this.SetFailureTextLabel(this._userNameContainer, this.UserNameFailureText);
				return;
			}
			if (user.IsLockedOut)
			{
				this.SetFailureTextLabel(this._userNameContainer, this.UserNameFailureText);
				return;
			}
			if (provider.RequiresQuestionAndAnswer)
			{
				this.Question = user.PasswordQuestion;
				if (string.IsNullOrEmpty(this.Question))
				{
					this.SetFailureTextLabel(this._userNameContainer, this.GeneralFailureText);
					return;
				}
				this.CurrentView = PasswordRecovery.View.Question;
				return;
			}
			else
			{
				string email = user.Email;
				if (string.IsNullOrEmpty(email))
				{
					this.SetFailureTextLabel(this._userNameContainer, this.GeneralFailureText);
					return;
				}
				string text;
				if (provider.EnablePasswordRetrieval)
				{
					text = user.GetPassword(false);
				}
				else
				{
					if (!provider.EnablePasswordReset)
					{
						throw new HttpException(SR.GetString("PasswordRecovery_RecoveryNotSupported"));
					}
					text = user.ResetPassword(false);
				}
				if (text != null)
				{
					LoginUtil.SendPasswordMail(email, user.UserName, text, this.MailDefinition, SR.GetString("PasswordRecovery_DefaultSubject"), SR.GetString("PasswordRecovery_DefaultBody"), new LoginUtil.OnSendingMailDelegate(this.OnSendingMail), new LoginUtil.OnSendMailErrorDelegate(this.OnSendMailError), this);
					this.PerformSuccessAction();
					return;
				}
				this.SetFailureTextLabel(this._userNameContainer, this.GeneralFailureText);
				return;
			}
		}

		/// <summary>Creates the individual controls that make up the <see cref="T:System.Web.UI.WebControls.PasswordRecovery" /> control.</summary>
		// Token: 0x06003B48 RID: 15176 RVA: 0x000BFB3A File Offset: 0x000BDD3A
		protected internal override void CreateChildControls()
		{
			this.Controls.Clear();
			this.CreateUserView();
			this.CreateQuestionView();
			this.CreateSuccessView();
		}

		// Token: 0x06003B49 RID: 15177 RVA: 0x000BFB5C File Offset: 0x000BDD5C
		private void CreateQuestionView()
		{
			this._questionContainer = new PasswordRecovery.QuestionContainer(this);
			this._questionContainer.ID = "QuestionContainerID";
			this._questionContainer.RenderDesignerRegion = this._renderDesignerRegion;
			ITemplate template;
			if (this.QuestionTemplate != null)
			{
				template = this.QuestionTemplate;
			}
			else
			{
				template = new PasswordRecovery.DefaultQuestionTemplate(this);
				this._questionContainer.EnableViewState = false;
				this._questionContainer.EnableTheming = false;
			}
			template.InstantiateIn(this._questionContainer);
			this.Controls.Add(this._questionContainer);
			IEditableTextControl editableTextControl = this._questionContainer.AnswerTextBox as IEditableTextControl;
			if (editableTextControl != null)
			{
				editableTextControl.TextChanged += this.AnswerTextChanged;
			}
		}

		// Token: 0x06003B4A RID: 15178 RVA: 0x000BFC0C File Offset: 0x000BDE0C
		private void CreateSuccessView()
		{
			this._successContainer = new PasswordRecovery.SuccessContainer(this);
			this._successContainer.ID = "SuccessContainerID";
			this._successContainer.RenderDesignerRegion = this._renderDesignerRegion;
			ITemplate template;
			if (this.SuccessTemplate != null)
			{
				template = this.SuccessTemplate;
			}
			else
			{
				template = new PasswordRecovery.DefaultSuccessTemplate(this);
				this._successContainer.EnableViewState = false;
				this._successContainer.EnableTheming = false;
			}
			template.InstantiateIn(this._successContainer);
			this.Controls.Add(this._successContainer);
		}

		// Token: 0x06003B4B RID: 15179 RVA: 0x000BFC98 File Offset: 0x000BDE98
		private void CreateUserView()
		{
			this._userNameContainer = new PasswordRecovery.UserNameContainer(this);
			this._userNameContainer.ID = "UserNameContainerID";
			this._userNameContainer.RenderDesignerRegion = this._renderDesignerRegion;
			ITemplate template;
			if (this.UserNameTemplate != null)
			{
				template = this.UserNameTemplate;
			}
			else
			{
				template = new PasswordRecovery.DefaultUserNameTemplate(this);
				this._userNameContainer.EnableViewState = false;
				this._userNameContainer.EnableTheming = false;
			}
			template.InstantiateIn(this._userNameContainer);
			this.Controls.Add(this._userNameContainer);
			this.SetUserNameEditableChildProperties();
			IEditableTextControl editableTextControl = this._userNameContainer.UserNameTextBox as IEditableTextControl;
			if (editableTextControl != null)
			{
				editableTextControl.TextChanged += this.UserNameTextChanged;
			}
		}

		/// <summary>Implements the base <see cref="M:System.Web.UI.Control.LoadControlState(System.Object)" /> method.</summary>
		/// <param name="savedState">An object that represents the control state to be restored.</param>
		// Token: 0x06003B4C RID: 15180 RVA: 0x000BFD50 File Offset: 0x000BDF50
		protected internal override void LoadControlState(object savedState)
		{
			if (savedState != null)
			{
				Triplet triplet = (Triplet)savedState;
				if (triplet.First != null)
				{
					base.LoadControlState(triplet.First);
				}
				if (triplet.Second != null)
				{
					this.CurrentView = (PasswordRecovery.View)((int)triplet.Second);
				}
				if (triplet.Third != null)
				{
					this._userName = (string)triplet.Third;
				}
			}
		}

		/// <summary>Implements the base <see cref="M:System.Web.UI.Control.LoadViewState(System.Object)" /> method.</summary>
		/// <param name="savedState">An object that represents the control state to restore.</param>
		/// <exception cref="T:System.ArgumentException">The view state is invalid.</exception>
		// Token: 0x06003B4D RID: 15181 RVA: 0x000BFDB0 File Offset: 0x000BDFB0
		protected override void LoadViewState(object savedState)
		{
			if (savedState == null)
			{
				base.LoadViewState(null);
				return;
			}
			object[] array = (object[])savedState;
			if (array.Length != 11)
			{
				throw new ArgumentException(SR.GetString("ViewState_InvalidViewState"));
			}
			base.LoadViewState(array[0]);
			if (array[1] != null)
			{
				((IStateManager)this.SubmitButtonStyle).LoadViewState(array[1]);
			}
			if (array[2] != null)
			{
				((IStateManager)this.LabelStyle).LoadViewState(array[2]);
			}
			if (array[3] != null)
			{
				((IStateManager)this.TextBoxStyle).LoadViewState(array[3]);
			}
			if (array[4] != null)
			{
				((IStateManager)this.HyperLinkStyle).LoadViewState(array[4]);
			}
			if (array[5] != null)
			{
				((IStateManager)this.InstructionTextStyle).LoadViewState(array[5]);
			}
			if (array[6] != null)
			{
				((IStateManager)this.TitleTextStyle).LoadViewState(array[6]);
			}
			if (array[7] != null)
			{
				((IStateManager)this.FailureTextStyle).LoadViewState(array[7]);
			}
			if (array[8] != null)
			{
				((IStateManager)this.SuccessTextStyle).LoadViewState(array[8]);
			}
			if (array[9] != null)
			{
				((IStateManager)this.MailDefinition).LoadViewState(array[9]);
			}
			if (array[10] != null)
			{
				((IStateManager)this.ValidatorTextStyle).LoadViewState(array[10]);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.PasswordRecovery.AnswerLookupError" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06003B4E RID: 15182 RVA: 0x000BFEB4 File Offset: 0x000BE0B4
		protected virtual void OnAnswerLookupError(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[PasswordRecovery.EventAnswerLookupError];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.PasswordRecovery.VerifyingAnswer" /> event.</summary>
		/// <param name="e">A <see cref="T:System.ComponentModel.CancelEventArgs" /> that contains the event data. </param>
		// Token: 0x06003B4F RID: 15183 RVA: 0x000BFEE4 File Offset: 0x000BE0E4
		protected virtual void OnVerifyingAnswer(LoginCancelEventArgs e)
		{
			LoginCancelEventHandler loginCancelEventHandler = (LoginCancelEventHandler)base.Events[PasswordRecovery.EventVerifyingAnswer];
			if (loginCancelEventHandler != null)
			{
				loginCancelEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.PasswordRecovery.SendingMail" /> event.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.MailMessageEventArgs" /> that contains the event data. </param>
		// Token: 0x06003B50 RID: 15184 RVA: 0x000BFF14 File Offset: 0x000BE114
		protected virtual void OnSendingMail(MailMessageEventArgs e)
		{
			MailMessageEventHandler mailMessageEventHandler = (MailMessageEventHandler)base.Events[PasswordRecovery.EventSendingMail];
			if (mailMessageEventHandler != null)
			{
				mailMessageEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.PasswordRecovery.SendMailError" /> event when an e-mail message cannot be sent to the user.</summary>
		/// <param name="e">A <see cref="T:System.Web.UI.WebControls.SendMailErrorEventArgs" /> that contains the event data.</param>
		// Token: 0x06003B51 RID: 15185 RVA: 0x000BFF44 File Offset: 0x000BE144
		protected virtual void OnSendMailError(SendMailErrorEventArgs e)
		{
			SendMailErrorEventHandler sendMailErrorEventHandler = (SendMailErrorEventHandler)base.Events[PasswordRecovery.EventSendMailError];
			if (sendMailErrorEventHandler != null)
			{
				sendMailErrorEventHandler(this, e);
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.PasswordRecovery.VerifyingUser" /> event.</summary>
		/// <param name="e">A <see cref="T:System.ComponentModel.CancelEventArgs" /> that contains the event data. </param>
		// Token: 0x06003B52 RID: 15186 RVA: 0x000BFF74 File Offset: 0x000BE174
		protected virtual void OnVerifyingUser(LoginCancelEventArgs e)
		{
			LoginCancelEventHandler loginCancelEventHandler = (LoginCancelEventHandler)base.Events[PasswordRecovery.EventVerifyingUser];
			if (loginCancelEventHandler != null)
			{
				loginCancelEventHandler(this, e);
			}
		}

		/// <summary>Determines whether the event for the server control is passed up the page's UI server control hierarchy.</summary>
		/// <param name="source">The source of the event. </param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data.</param>
		/// <returns>
		///     <see langword="true" /> if the event has been canceled; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x06003B53 RID: 15187 RVA: 0x000BFFA4 File Offset: 0x000BE1A4
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			bool flag = false;
			if (e is CommandEventArgs)
			{
				CommandEventArgs e2 = (CommandEventArgs)e;
				if (e2.CommandName.Equals(PasswordRecovery.SubmitButtonCommandName, StringComparison.CurrentCultureIgnoreCase))
				{
					this.AttemptSendPassword();
					flag = true;
				}
			}
			return flag;
		}

		/// <summary>Implements the base <see cref="M:System.Web.UI.Control.OnInit(System.EventArgs)" /> method.</summary>
		/// <param name="e">The event data.</param>
		// Token: 0x06003B54 RID: 15188 RVA: 0x000BFFDE File Offset: 0x000BE1DE
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.RegisterRequiresControlState(this);
			this.Page.LoadComplete += this.OnPageLoadComplete;
		}

		// Token: 0x06003B55 RID: 15189 RVA: 0x000C000C File Offset: 0x000BE20C
		private void OnPageLoadComplete(object sender, EventArgs e)
		{
			if (this.CurrentView == PasswordRecovery.View.Question && string.IsNullOrEmpty(this.Question))
			{
				MembershipProvider provider = LoginUtil.GetProvider(this.MembershipProvider);
				MembershipUser user = provider.GetUser(this.UserNameInternal, false, false);
				if (user != null)
				{
					this.Question = user.PasswordQuestion;
					if (string.IsNullOrEmpty(this.Question))
					{
						this.SetFailureTextLabel(this._questionContainer, this.GeneralFailureText);
						return;
					}
				}
				else
				{
					this.SetFailureTextLabel(this._questionContainer, this.GeneralFailureText);
				}
			}
		}

		/// <summary>Implements the base <see cref="M:System.Web.UI.Control.OnPreRender(System.EventArgs)" /> method.</summary>
		/// <param name="e">The event data.</param>
		// Token: 0x06003B56 RID: 15190 RVA: 0x000C008C File Offset: 0x000BE28C
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this._userNameContainer.Visible = false;
			this._questionContainer.Visible = false;
			this._successContainer.Visible = false;
			switch (this.CurrentView)
			{
			case PasswordRecovery.View.UserName:
				this._userNameContainer.Visible = true;
				this.SetUserNameEditableChildProperties();
				return;
			case PasswordRecovery.View.Question:
				this._questionContainer.Visible = true;
				return;
			case PasswordRecovery.View.Success:
				this._successContainer.Visible = true;
				return;
			default:
				return;
			}
		}

		/// <summary>Raises the <see cref="E:System.Web.UI.WebControls.PasswordRecovery.UserLookupError" /> event.</summary>
		/// <param name="e">An <see cref="T:System.EventArgs" /> that contains the event data. </param>
		// Token: 0x06003B57 RID: 15191 RVA: 0x000C010C File Offset: 0x000BE30C
		protected virtual void OnUserLookupError(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[PasswordRecovery.EventUserLookupError];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x06003B58 RID: 15192 RVA: 0x000C013C File Offset: 0x000BE33C
		private void PerformSuccessAction()
		{
			string successPageUrl = this.SuccessPageUrl;
			if (!string.IsNullOrEmpty(successPageUrl))
			{
				this.Page.Response.Redirect(base.ResolveClientUrl(successPageUrl), false);
				return;
			}
			this.CurrentView = PasswordRecovery.View.Success;
		}

		/// <summary>Writes the <see cref="T:System.Web.UI.WebControls.CompositeControl" /> content to the specified <see cref="T:System.Web.UI.HtmlTextWriter" /> object, for display on the client.</summary>
		/// <param name="writer">The <see cref="T:System.Web.UI.HtmlTextWriter" /> that receives the rendered output.</param>
		// Token: 0x06003B59 RID: 15193 RVA: 0x000C0178 File Offset: 0x000BE378
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			this.EnsureChildControls();
			if (base.DesignMode)
			{
				this._userNameContainer.Visible = false;
				this._questionContainer.Visible = false;
				this._successContainer.Visible = false;
				switch (this.CurrentView)
				{
				case PasswordRecovery.View.UserName:
					this._userNameContainer.Visible = true;
					break;
				case PasswordRecovery.View.Question:
					this._questionContainer.Visible = true;
					break;
				case PasswordRecovery.View.Success:
					this._successContainer.Visible = true;
					break;
				}
			}
			switch (this.CurrentView)
			{
			case PasswordRecovery.View.UserName:
				this.SetUserNameChildProperties();
				break;
			case PasswordRecovery.View.Question:
				this.SetQuestionChildProperties();
				break;
			case PasswordRecovery.View.Success:
				this.SetSuccessChildProperties();
				break;
			}
			this.RenderContents(writer);
		}

		/// <summary>Saves any server control state changes that have occurred since the time the page was posted back to the server.</summary>
		/// <returns>Returns the server control's current state. If there is no state associated with the control, this method returns <see langword="null" />.</returns>
		// Token: 0x06003B5A RID: 15194 RVA: 0x000C0248 File Offset: 0x000BE448
		protected internal override object SaveControlState()
		{
			object obj = base.SaveControlState();
			if (obj != null || this._currentView != PasswordRecovery.View.UserName || this._userName != null)
			{
				object obj2 = null;
				object obj3 = null;
				if (this._currentView != PasswordRecovery.View.UserName)
				{
					obj2 = (int)this._currentView;
				}
				if (this._userName != null && this._currentView != PasswordRecovery.View.Success)
				{
					obj3 = this._userName;
				}
				return new Triplet(obj, obj2, obj3);
			}
			return null;
		}

		/// <summary>Saves any state that was modified after the <see cref="M:System.Web.UI.WebControls.Style.TrackViewState" /> method was invoked.</summary>
		/// <returns>An object that contains the current view state of the control; otherwise, if there is no view state associated with the control, <see langword="null" />.</returns>
		// Token: 0x06003B5B RID: 15195 RVA: 0x000C02AC File Offset: 0x000BE4AC
		protected override object SaveViewState()
		{
			object[] array = new object[]
			{
				base.SaveViewState(),
				(this._submitButtonStyle != null) ? ((IStateManager)this._submitButtonStyle).SaveViewState() : null,
				(this._labelStyle != null) ? ((IStateManager)this._labelStyle).SaveViewState() : null,
				(this._textBoxStyle != null) ? ((IStateManager)this._textBoxStyle).SaveViewState() : null,
				(this._hyperLinkStyle != null) ? ((IStateManager)this._hyperLinkStyle).SaveViewState() : null,
				(this._instructionTextStyle != null) ? ((IStateManager)this._instructionTextStyle).SaveViewState() : null,
				(this._titleTextStyle != null) ? ((IStateManager)this._titleTextStyle).SaveViewState() : null,
				(this._failureTextStyle != null) ? ((IStateManager)this._failureTextStyle).SaveViewState() : null,
				(this._successTextStyle != null) ? ((IStateManager)this._successTextStyle).SaveViewState() : null,
				(this._mailDefinition != null) ? ((IStateManager)this._mailDefinition).SaveViewState() : null,
				(this._validatorTextStyle != null) ? ((IStateManager)this._validatorTextStyle).SaveViewState() : null
			};
			for (int i = 0; i < 11; i++)
			{
				if (array[i] != null)
				{
					return array;
				}
			}
			return null;
		}

		/// <summary>Implements the base <see cref="M:System.Web.UI.Control.System#Web#UI#IControlDesignerAccessor#SetDesignModeState(System.Collections.IDictionary)" /> method.</summary>
		/// <param name="data">The design-time data for the control.</param>
		// Token: 0x06003B5C RID: 15196 RVA: 0x000C03DC File Offset: 0x000BE5DC
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		protected override void SetDesignModeState(IDictionary data)
		{
			if (data != null)
			{
				object obj = data["CurrentView"];
				if (obj != null)
				{
					this.CurrentView = (PasswordRecovery.View)obj;
				}
				obj = data["ConvertToTemplate"];
				if (obj != null)
				{
					this._convertingToTemplate = (bool)obj;
				}
				obj = data["RegionEditing"];
				if (obj != null)
				{
					this._renderDesignerRegion = (bool)obj;
				}
			}
		}

		// Token: 0x06003B5D RID: 15197 RVA: 0x000C0440 File Offset: 0x000BE640
		private void SetFailureTextLabel(PasswordRecovery.QuestionContainer container, string failureText)
		{
			ITextControl textControl = (ITextControl)container.FailureTextLabel;
			if (textControl != null)
			{
				textControl.Text = failureText;
			}
		}

		// Token: 0x06003B5E RID: 15198 RVA: 0x000C0464 File Offset: 0x000BE664
		private void SetFailureTextLabel(PasswordRecovery.UserNameContainer container, string failureText)
		{
			ITextControl textControl = (ITextControl)container.FailureTextLabel;
			if (textControl != null)
			{
				textControl.Text = failureText;
			}
		}

		// Token: 0x06003B5F RID: 15199 RVA: 0x000C0487 File Offset: 0x000BE687
		internal void SetQuestionChildProperties()
		{
			this.SetQuestionCommonChildProperties();
			if (this.QuestionTemplate == null)
			{
				this.SetQuestionDefaultChildProperties();
			}
		}

		// Token: 0x06003B60 RID: 15200 RVA: 0x000C04A0 File Offset: 0x000BE6A0
		private void SetQuestionCommonChildProperties()
		{
			PasswordRecovery.QuestionContainer questionContainer = this._questionContainer;
			Util.CopyBaseAttributesToInnerControl(this, questionContainer);
			questionContainer.ApplyStyle(base.ControlStyle);
			ITextControl textControl = (ITextControl)questionContainer.UserName;
			if (textControl != null)
			{
				textControl.Text = HttpUtility.HtmlEncode(this.UserNameInternal);
			}
			ITextControl textControl2 = (ITextControl)questionContainer.Question;
			if (textControl2 != null)
			{
				textControl2.Text = HttpUtility.HtmlEncode(this.Question);
			}
			ITextControl textControl3 = (ITextControl)questionContainer.AnswerTextBox;
			if (textControl3 != null)
			{
				textControl3.Text = string.Empty;
			}
		}

		// Token: 0x06003B61 RID: 15201 RVA: 0x000C0524 File Offset: 0x000BE724
		private void SetQuestionDefaultChildProperties()
		{
			PasswordRecovery.QuestionContainer questionContainer = this._questionContainer;
			questionContainer.BorderTable.CellPadding = this.BorderPadding;
			questionContainer.BorderTable.CellSpacing = 0;
			Literal title = questionContainer.Title;
			string questionTitleText = this.QuestionTitleText;
			if (questionTitleText.Length > 0)
			{
				title.Text = questionTitleText;
				if (this._titleTextStyle != null)
				{
					LoginUtil.SetTableCellStyle(title, this.TitleTextStyle);
				}
				LoginUtil.SetTableCellVisible(title, true);
			}
			else
			{
				LoginUtil.SetTableCellVisible(title, false);
			}
			Literal instruction = questionContainer.Instruction;
			string questionInstructionText = this.QuestionInstructionText;
			if (questionInstructionText.Length > 0)
			{
				instruction.Text = questionInstructionText;
				if (this._instructionTextStyle != null)
				{
					LoginUtil.SetTableCellStyle(instruction, this.InstructionTextStyle);
				}
				LoginUtil.SetTableCellVisible(instruction, true);
			}
			else
			{
				LoginUtil.SetTableCellVisible(instruction, false);
			}
			Literal userNameLabel = questionContainer.UserNameLabel;
			string userNameLabelText = this.UserNameLabelText;
			if (userNameLabelText.Length > 0)
			{
				userNameLabel.Text = userNameLabelText;
				if (this._labelStyle != null)
				{
					LoginUtil.SetTableCellStyle(userNameLabel, this.LabelStyle);
				}
				userNameLabel.Visible = true;
			}
			else
			{
				userNameLabel.Visible = false;
			}
			Control userName = questionContainer.UserName;
			if (this.UserNameInternal.Length > 0)
			{
				userName.Visible = true;
			}
			else
			{
				userName.Visible = false;
			}
			if (userName is WebControl)
			{
				((WebControl)userName).TabIndex = this.TabIndex;
			}
			Literal questionLabel = questionContainer.QuestionLabel;
			string questionLabelText = this.QuestionLabelText;
			if (questionLabelText.Length > 0)
			{
				questionLabel.Text = questionLabelText;
				if (this._labelStyle != null)
				{
					LoginUtil.SetTableCellStyle(questionLabel, this.LabelStyle);
				}
				questionLabel.Visible = true;
			}
			else
			{
				questionLabel.Visible = false;
			}
			Control question = questionContainer.Question;
			if (this.Question.Length > 0)
			{
				question.Visible = true;
			}
			else
			{
				question.Visible = false;
			}
			Literal answerLabel = questionContainer.AnswerLabel;
			string answerLabelText = this.AnswerLabelText;
			if (answerLabelText.Length > 0)
			{
				answerLabel.Text = answerLabelText;
				if (this._labelStyle != null)
				{
					LoginUtil.SetTableCellStyle(answerLabel, this.LabelStyle);
				}
				answerLabel.Visible = true;
			}
			else
			{
				answerLabel.Visible = false;
			}
			WebControl webControl = (WebControl)questionContainer.AnswerTextBox;
			if (this._textBoxStyle != null)
			{
				webControl.ApplyStyle(this.TextBoxStyle);
			}
			webControl.TabIndex = this.TabIndex;
			webControl.AccessKey = this.AccessKey;
			bool flag = this.CurrentView == PasswordRecovery.View.Question;
			RequiredFieldValidator answerRequired = questionContainer.AnswerRequired;
			answerRequired.ErrorMessage = this.AnswerRequiredErrorMessage;
			answerRequired.ToolTip = this.AnswerRequiredErrorMessage;
			answerRequired.Enabled = flag;
			answerRequired.Visible = flag;
			if (this._validatorTextStyle != null)
			{
				answerRequired.ApplyStyle(this._validatorTextStyle);
			}
			LinkButton linkButton = questionContainer.LinkButton;
			ImageButton imageButton = questionContainer.ImageButton;
			Button pushButton = questionContainer.PushButton;
			WebControl webControl2 = null;
			switch (this.SubmitButtonType)
			{
			case ButtonType.Button:
				pushButton.Text = this.SubmitButtonText;
				webControl2 = pushButton;
				break;
			case ButtonType.Image:
				imageButton.ImageUrl = this.SubmitButtonImageUrl;
				imageButton.AlternateText = this.SubmitButtonText;
				webControl2 = imageButton;
				break;
			case ButtonType.Link:
				linkButton.Text = this.SubmitButtonText;
				webControl2 = linkButton;
				break;
			}
			linkButton.Visible = false;
			imageButton.Visible = false;
			pushButton.Visible = false;
			webControl2.Visible = true;
			webControl2.TabIndex = this.TabIndex;
			if (this._submitButtonStyle != null)
			{
				webControl2.ApplyStyle(this.SubmitButtonStyle);
			}
			HyperLink helpPageLink = questionContainer.HelpPageLink;
			string helpPageText = this.HelpPageText;
			Image helpPageIcon = questionContainer.HelpPageIcon;
			if (helpPageText.Length > 0)
			{
				helpPageLink.Text = helpPageText;
				helpPageLink.NavigateUrl = this.HelpPageUrl;
				helpPageLink.TabIndex = this.TabIndex;
				helpPageLink.Visible = true;
			}
			else
			{
				helpPageLink.Visible = false;
			}
			string helpPageIconUrl = this.HelpPageIconUrl;
			bool flag2 = helpPageIconUrl.Length > 0;
			helpPageIcon.Visible = flag2;
			if (flag2)
			{
				helpPageIcon.ImageUrl = helpPageIconUrl;
				helpPageIcon.AlternateText = helpPageText;
			}
			if (helpPageLink.Visible || helpPageIcon.Visible)
			{
				if (this._hyperLinkStyle != null)
				{
					TableItemStyle tableItemStyle = new TableItemStyle();
					tableItemStyle.CopyFrom(this.HyperLinkStyle);
					tableItemStyle.Font.Reset();
					LoginUtil.SetTableCellStyle(helpPageLink, tableItemStyle);
					helpPageLink.Font.CopyFrom(this.HyperLinkStyle.Font);
					helpPageLink.ForeColor = this.HyperLinkStyle.ForeColor;
				}
				LoginUtil.SetTableCellVisible(helpPageLink, true);
			}
			else
			{
				LoginUtil.SetTableCellVisible(helpPageLink, false);
			}
			Control failureTextLabel = questionContainer.FailureTextLabel;
			if (((ITextControl)failureTextLabel).Text.Length > 0)
			{
				LoginUtil.SetTableCellStyle(failureTextLabel, this.FailureTextStyle);
				LoginUtil.SetTableCellVisible(failureTextLabel, true);
				return;
			}
			LoginUtil.SetTableCellVisible(failureTextLabel, false);
		}

		// Token: 0x06003B62 RID: 15202 RVA: 0x000C09B8 File Offset: 0x000BEBB8
		internal void SetSuccessChildProperties()
		{
			PasswordRecovery.SuccessContainer successContainer = this._successContainer;
			Util.CopyBaseAttributesToInnerControl(this, successContainer);
			successContainer.ApplyStyle(base.ControlStyle);
			if (this.SuccessTemplate == null)
			{
				successContainer.BorderTable.CellPadding = this.BorderPadding;
				successContainer.BorderTable.CellSpacing = 0;
				Literal successTextLabel = successContainer.SuccessTextLabel;
				string successText = this.SuccessText;
				if (successText.Length > 0)
				{
					successTextLabel.Text = successText;
					if (this._successTextStyle != null)
					{
						LoginUtil.SetTableCellStyle(successTextLabel, this._successTextStyle);
					}
					LoginUtil.SetTableCellVisible(successTextLabel, true);
					return;
				}
				LoginUtil.SetTableCellVisible(successTextLabel, false);
			}
		}

		// Token: 0x06003B63 RID: 15203 RVA: 0x000C0A45 File Offset: 0x000BEC45
		internal void SetUserNameChildProperties()
		{
			this.SetUserNameCommonChildProperties();
			if (this.UserNameTemplate == null)
			{
				this.SetUserNameDefaultChildProperties();
			}
		}

		// Token: 0x06003B64 RID: 15204 RVA: 0x000C0A5B File Offset: 0x000BEC5B
		private void SetUserNameCommonChildProperties()
		{
			Util.CopyBaseAttributesToInnerControl(this, this._userNameContainer);
			this._userNameContainer.ApplyStyle(base.ControlStyle);
		}

		// Token: 0x06003B65 RID: 15205 RVA: 0x000C0A7C File Offset: 0x000BEC7C
		private void SetUserNameDefaultChildProperties()
		{
			PasswordRecovery.UserNameContainer userNameContainer = this._userNameContainer;
			if (this.UserNameTemplate == null)
			{
				this._userNameContainer.BorderTable.CellPadding = this.BorderPadding;
				this._userNameContainer.BorderTable.CellSpacing = 0;
				Literal title = userNameContainer.Title;
				string userNameTitleText = this.UserNameTitleText;
				if (userNameTitleText.Length > 0)
				{
					title.Text = userNameTitleText;
					if (this._titleTextStyle != null)
					{
						LoginUtil.SetTableCellStyle(title, this.TitleTextStyle);
					}
					LoginUtil.SetTableCellVisible(title, true);
				}
				else
				{
					LoginUtil.SetTableCellVisible(title, false);
				}
				Literal instruction = userNameContainer.Instruction;
				string userNameInstructionText = this.UserNameInstructionText;
				if (userNameInstructionText.Length > 0)
				{
					instruction.Text = userNameInstructionText;
					if (this._instructionTextStyle != null)
					{
						LoginUtil.SetTableCellStyle(instruction, this.InstructionTextStyle);
					}
					LoginUtil.SetTableCellVisible(instruction, true);
				}
				else
				{
					LoginUtil.SetTableCellVisible(instruction, false);
				}
				Literal userNameLabel = userNameContainer.UserNameLabel;
				string userNameLabelText = this.UserNameLabelText;
				if (userNameLabelText.Length > 0)
				{
					userNameLabel.Text = userNameLabelText;
					if (this._labelStyle != null)
					{
						LoginUtil.SetTableCellStyle(userNameLabel, this.LabelStyle);
					}
					userNameLabel.Visible = true;
				}
				else
				{
					userNameLabel.Visible = false;
				}
				WebControl webControl = (WebControl)userNameContainer.UserNameTextBox;
				if (this._textBoxStyle != null)
				{
					webControl.ApplyStyle(this.TextBoxStyle);
				}
				webControl.TabIndex = this.TabIndex;
				webControl.AccessKey = this.AccessKey;
				bool flag = this.CurrentView == PasswordRecovery.View.UserName;
				RequiredFieldValidator userNameRequired = userNameContainer.UserNameRequired;
				userNameRequired.ErrorMessage = this.UserNameRequiredErrorMessage;
				userNameRequired.ToolTip = this.UserNameRequiredErrorMessage;
				userNameRequired.Enabled = flag;
				userNameRequired.Visible = flag;
				if (this._validatorTextStyle != null)
				{
					userNameRequired.ApplyStyle(this._validatorTextStyle);
				}
				LinkButton linkButton = userNameContainer.LinkButton;
				ImageButton imageButton = userNameContainer.ImageButton;
				Button pushButton = userNameContainer.PushButton;
				WebControl webControl2 = null;
				switch (this.SubmitButtonType)
				{
				case ButtonType.Button:
					pushButton.Text = this.SubmitButtonText;
					webControl2 = pushButton;
					break;
				case ButtonType.Image:
					imageButton.ImageUrl = this.SubmitButtonImageUrl;
					imageButton.AlternateText = this.SubmitButtonText;
					webControl2 = imageButton;
					break;
				case ButtonType.Link:
					linkButton.Text = this.SubmitButtonText;
					webControl2 = linkButton;
					break;
				}
				linkButton.Visible = false;
				imageButton.Visible = false;
				pushButton.Visible = false;
				webControl2.Visible = true;
				webControl2.TabIndex = this.TabIndex;
				if (this._submitButtonStyle != null)
				{
					webControl2.ApplyStyle(this.SubmitButtonStyle);
				}
				HyperLink helpPageLink = userNameContainer.HelpPageLink;
				string helpPageText = this.HelpPageText;
				Image helpPageIcon = userNameContainer.HelpPageIcon;
				if (helpPageText.Length > 0)
				{
					helpPageLink.Text = helpPageText;
					helpPageLink.NavigateUrl = this.HelpPageUrl;
					helpPageLink.Visible = true;
					helpPageLink.TabIndex = this.TabIndex;
				}
				else
				{
					helpPageLink.Visible = false;
				}
				string helpPageIconUrl = this.HelpPageIconUrl;
				bool flag2 = helpPageIconUrl.Length > 0;
				helpPageIcon.Visible = flag2;
				if (flag2)
				{
					helpPageIcon.ImageUrl = helpPageIconUrl;
					helpPageIcon.AlternateText = helpPageText;
				}
				if (helpPageLink.Visible || helpPageIcon.Visible)
				{
					if (this._hyperLinkStyle != null)
					{
						Style style = new TableItemStyle();
						style.CopyFrom(this.HyperLinkStyle);
						style.Font.Reset();
						LoginUtil.SetTableCellStyle(helpPageLink, style);
						helpPageLink.Font.CopyFrom(this.HyperLinkStyle.Font);
						helpPageLink.ForeColor = this.HyperLinkStyle.ForeColor;
					}
					LoginUtil.SetTableCellVisible(helpPageLink, true);
				}
				else
				{
					LoginUtil.SetTableCellVisible(helpPageLink, false);
				}
				Control failureTextLabel = userNameContainer.FailureTextLabel;
				if (((ITextControl)failureTextLabel).Text.Length > 0)
				{
					LoginUtil.SetTableCellStyle(failureTextLabel, this.FailureTextStyle);
					LoginUtil.SetTableCellVisible(failureTextLabel, true);
					return;
				}
				LoginUtil.SetTableCellVisible(failureTextLabel, false);
			}
		}

		// Token: 0x06003B66 RID: 15206 RVA: 0x000C0E24 File Offset: 0x000BF024
		private void SetUserNameEditableChildProperties()
		{
			string userNameInternal = this.UserNameInternal;
			if (userNameInternal.Length > 0)
			{
				ITextControl textControl = (ITextControl)this._userNameContainer.UserNameTextBox;
				if (textControl != null)
				{
					textControl.Text = userNameInternal;
				}
			}
		}

		/// <summary>Implements the base <see cref="M:System.Web.UI.Control.TrackViewState" /> method.</summary>
		// Token: 0x06003B67 RID: 15207 RVA: 0x000C0E5C File Offset: 0x000BF05C
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._submitButtonStyle != null)
			{
				((IStateManager)this._submitButtonStyle).TrackViewState();
			}
			if (this._labelStyle != null)
			{
				((IStateManager)this._labelStyle).TrackViewState();
			}
			if (this._textBoxStyle != null)
			{
				((IStateManager)this._textBoxStyle).TrackViewState();
			}
			if (this._hyperLinkStyle != null)
			{
				((IStateManager)this._hyperLinkStyle).TrackViewState();
			}
			if (this._instructionTextStyle != null)
			{
				((IStateManager)this._instructionTextStyle).TrackViewState();
			}
			if (this._titleTextStyle != null)
			{
				((IStateManager)this._titleTextStyle).TrackViewState();
			}
			if (this._failureTextStyle != null)
			{
				((IStateManager)this._failureTextStyle).TrackViewState();
			}
			if (this._successTextStyle != null)
			{
				((IStateManager)this._successTextStyle).TrackViewState();
			}
			if (this._mailDefinition != null)
			{
				((IStateManager)this._mailDefinition).TrackViewState();
			}
			if (this._validatorTextStyle != null)
			{
				((IStateManager)this._validatorTextStyle).TrackViewState();
			}
		}

		// Token: 0x06003B68 RID: 15208 RVA: 0x000C0F30 File Offset: 0x000BF130
		private void UpdateValidators()
		{
			if (this.UserNameTemplate == null && this._userNameContainer != null)
			{
				bool flag = this.CurrentView == PasswordRecovery.View.UserName;
				this._userNameContainer.UserNameRequired.Enabled = flag;
				this._userNameContainer.UserNameRequired.Visible = flag;
			}
			if (this.QuestionTemplate == null && this._questionContainer != null)
			{
				bool flag2 = this.CurrentView == PasswordRecovery.View.Question;
				this._questionContainer.AnswerRequired.Enabled = flag2;
				this._questionContainer.AnswerRequired.Visible = flag2;
			}
		}

		// Token: 0x06003B69 RID: 15209 RVA: 0x000C0FB5 File Offset: 0x000BF1B5
		private void UserNameTextChanged(object source, EventArgs e)
		{
			this.UserName = ((ITextControl)source).Text;
		}

		/// <summary>Represents the command to perform when the Submit button is clicked.</summary>
		// Token: 0x0400230E RID: 8974
		public static readonly string SubmitButtonCommandName = "Submit";

		// Token: 0x0400230F RID: 8975
		private const string _userNameID = "UserName";

		// Token: 0x04002310 RID: 8976
		private const string _questionID = "Question";

		// Token: 0x04002311 RID: 8977
		private const string _answerID = "Answer";

		// Token: 0x04002312 RID: 8978
		private const string _failureTextID = "FailureText";

		// Token: 0x04002313 RID: 8979
		private const string _userNameRequiredID = "UserNameRequired";

		// Token: 0x04002314 RID: 8980
		private const string _answerRequiredID = "AnswerRequired";

		// Token: 0x04002315 RID: 8981
		private const string _pushButtonID = "SubmitButton";

		// Token: 0x04002316 RID: 8982
		private const string _imageButtonID = "SubmitImageButton";

		// Token: 0x04002317 RID: 8983
		private const string _linkButtonID = "SubmitLinkButton";

		// Token: 0x04002318 RID: 8984
		private const string _helpLinkID = "HelpLink";

		// Token: 0x04002319 RID: 8985
		private const string _userNameContainerID = "UserNameContainerID";

		// Token: 0x0400231A RID: 8986
		private const string _questionContainerID = "QuestionContainerID";

		// Token: 0x0400231B RID: 8987
		private const string _successContainerID = "SuccessContainerID";

		// Token: 0x0400231C RID: 8988
		private const ValidatorDisplay _requiredFieldValidatorDisplay = ValidatorDisplay.Static;

		// Token: 0x0400231D RID: 8989
		private const string _userNameReplacementKey = "<%\\s*UserName\\s*%>";

		// Token: 0x0400231E RID: 8990
		private const string _passwordReplacementKey = "<%\\s*Password\\s*%>";

		// Token: 0x0400231F RID: 8991
		private string _answer;

		// Token: 0x04002320 RID: 8992
		private PasswordRecovery.View _currentView;

		// Token: 0x04002321 RID: 8993
		private string _question;

		// Token: 0x04002322 RID: 8994
		private string _userName;

		// Token: 0x04002323 RID: 8995
		private bool _convertingToTemplate;

		// Token: 0x04002324 RID: 8996
		private bool _renderDesignerRegion;

		// Token: 0x04002325 RID: 8997
		private ITemplate _userNameTemplate;

		// Token: 0x04002326 RID: 8998
		private PasswordRecovery.UserNameContainer _userNameContainer;

		// Token: 0x04002327 RID: 8999
		private ITemplate _questionTemplate;

		// Token: 0x04002328 RID: 9000
		private PasswordRecovery.QuestionContainer _questionContainer;

		// Token: 0x04002329 RID: 9001
		private ITemplate _successTemplate;

		// Token: 0x0400232A RID: 9002
		private PasswordRecovery.SuccessContainer _successContainer;

		// Token: 0x0400232B RID: 9003
		private const int _viewStateArrayLength = 11;

		// Token: 0x0400232C RID: 9004
		private Style _submitButtonStyle;

		// Token: 0x0400232D RID: 9005
		private TableItemStyle _labelStyle;

		// Token: 0x0400232E RID: 9006
		private Style _textBoxStyle;

		// Token: 0x0400232F RID: 9007
		private TableItemStyle _hyperLinkStyle;

		// Token: 0x04002330 RID: 9008
		private TableItemStyle _instructionTextStyle;

		// Token: 0x04002331 RID: 9009
		private TableItemStyle _titleTextStyle;

		// Token: 0x04002332 RID: 9010
		private TableItemStyle _failureTextStyle;

		// Token: 0x04002333 RID: 9011
		private TableItemStyle _successTextStyle;

		// Token: 0x04002334 RID: 9012
		private MailDefinition _mailDefinition;

		// Token: 0x04002335 RID: 9013
		private Style _validatorTextStyle;

		// Token: 0x04002336 RID: 9014
		private static readonly object EventVerifyingUser = new object();

		// Token: 0x04002337 RID: 9015
		private static readonly object EventUserLookupError = new object();

		// Token: 0x04002338 RID: 9016
		private static readonly object EventVerifyingAnswer = new object();

		// Token: 0x04002339 RID: 9017
		private static readonly object EventAnswerLookupError = new object();

		// Token: 0x0400233A RID: 9018
		private static readonly object EventSendMailError = new object();

		// Token: 0x0400233B RID: 9019
		private static readonly object EventSendingMail = new object();

		// Token: 0x020009BD RID: 2493
		private sealed class DefaultQuestionTemplate : ITemplate
		{
			// Token: 0x06006C03 RID: 27651 RVA: 0x0018220E File Offset: 0x0018040E
			public DefaultQuestionTemplate(PasswordRecovery owner)
			{
				this._owner = owner;
			}

			// Token: 0x06006C04 RID: 27652 RVA: 0x00182220 File Offset: 0x00180420
			private void CreateControls(PasswordRecovery.QuestionContainer questionContainer)
			{
				string uniqueID = this._owner.UniqueID;
				questionContainer.Title = new Literal();
				questionContainer.Instruction = new Literal();
				questionContainer.UserNameLabel = new Literal();
				questionContainer.UserName = new Literal();
				questionContainer.QuestionLabel = new Literal();
				questionContainer.Question = new Literal();
				questionContainer.UserName.ID = "UserName";
				questionContainer.Question.ID = "Question";
				TextBox textBox = new TextBox();
				textBox.ID = "Answer";
				questionContainer.AnswerTextBox = textBox;
				questionContainer.AnswerLabel = new LabelLiteral(textBox);
				bool flag = this._owner.CurrentView == PasswordRecovery.View.Question;
				questionContainer.AnswerRequired = new RequiredFieldValidator
				{
					ID = "AnswerRequired",
					ValidationGroup = uniqueID,
					ControlToValidate = textBox.ID,
					Display = ValidatorDisplay.Static,
					Text = SR.GetString("LoginControls_DefaultRequiredFieldValidatorText"),
					Enabled = flag,
					Visible = flag
				};
				questionContainer.LinkButton = new LinkButton
				{
					ID = "SubmitLinkButton",
					ValidationGroup = uniqueID,
					CommandName = PasswordRecovery.SubmitButtonCommandName
				};
				questionContainer.ImageButton = new ImageButton
				{
					ID = "SubmitImageButton",
					ValidationGroup = uniqueID,
					CommandName = PasswordRecovery.SubmitButtonCommandName
				};
				questionContainer.PushButton = new Button
				{
					ID = "SubmitButton",
					ValidationGroup = uniqueID,
					CommandName = PasswordRecovery.SubmitButtonCommandName
				};
				questionContainer.HelpPageLink = new HyperLink();
				questionContainer.HelpPageLink.ID = "HelpLink";
				questionContainer.HelpPageIcon = new Image();
				questionContainer.FailureTextLabel = new Literal
				{
					ID = "FailureText"
				};
			}

			// Token: 0x06006C05 RID: 27653 RVA: 0x001823EC File Offset: 0x001805EC
			private void LayoutControls(PasswordRecovery.QuestionContainer questionContainer)
			{
				if (this._owner.TextLayout == LoginTextLayout.TextOnLeft)
				{
					this.LayoutTextOnLeft(questionContainer);
					return;
				}
				this.LayoutTextOnTop(questionContainer);
			}

			// Token: 0x06006C06 RID: 27654 RVA: 0x00182418 File Offset: 0x00180618
			private void LayoutTextOnLeft(PasswordRecovery.QuestionContainer questionContainer)
			{
				Table table = new Table();
				table.CellPadding = 0;
				TableRow tableRow = new LoginUtil.DisappearingTableRow();
				TableCell tableCell = new TableCell();
				tableCell.ColumnSpan = 2;
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(questionContainer.Title);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 2;
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(questionContainer.Instruction);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Right;
				tableCell.Controls.Add(questionContainer.UserNameLabel);
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableCell.Controls.Add(questionContainer.UserName);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Right;
				tableCell.Controls.Add(questionContainer.QuestionLabel);
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableCell.Controls.Add(questionContainer.Question);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Right;
				tableCell.Controls.Add(questionContainer.AnswerLabel);
				if (this._owner.ConvertingToTemplate)
				{
					questionContainer.AnswerLabel.RenderAsLabel = true;
				}
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableCell.Controls.Add(questionContainer.AnswerTextBox);
				tableCell.Controls.Add(questionContainer.AnswerRequired);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 2;
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(questionContainer.FailureTextLabel);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 2;
				tableCell.HorizontalAlign = HorizontalAlign.Right;
				tableCell.Controls.Add(questionContainer.LinkButton);
				tableCell.Controls.Add(questionContainer.ImageButton);
				tableCell.Controls.Add(questionContainer.PushButton);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 2;
				tableCell.Controls.Add(questionContainer.HelpPageIcon);
				tableCell.Controls.Add(questionContainer.HelpPageLink);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				Table table2 = LoginUtil.CreateChildTable(this._owner.ConvertingToTemplate);
				tableRow = new TableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(table);
				tableRow.Cells.Add(tableCell);
				table2.Rows.Add(tableRow);
				questionContainer.LayoutTable = table;
				questionContainer.BorderTable = table2;
				questionContainer.Controls.Add(table2);
			}

			// Token: 0x06006C07 RID: 27655 RVA: 0x00182764 File Offset: 0x00180964
			private void LayoutTextOnTop(PasswordRecovery.QuestionContainer questionContainer)
			{
				Table table = new Table();
				table.CellPadding = 0;
				TableRow tableRow = new LoginUtil.DisappearingTableRow();
				TableCell tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(questionContainer.Title);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(questionContainer.Instruction);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(questionContainer.UserNameLabel);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(questionContainer.UserName);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(questionContainer.QuestionLabel);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(questionContainer.Question);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(questionContainer.AnswerLabel);
				if (this._owner.ConvertingToTemplate)
				{
					questionContainer.AnswerLabel.RenderAsLabel = true;
				}
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(questionContainer.AnswerTextBox);
				tableCell.Controls.Add(questionContainer.AnswerRequired);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(questionContainer.FailureTextLabel);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Right;
				tableCell.Controls.Add(questionContainer.LinkButton);
				tableCell.Controls.Add(questionContainer.ImageButton);
				tableCell.Controls.Add(questionContainer.PushButton);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(questionContainer.HelpPageIcon);
				tableCell.Controls.Add(questionContainer.HelpPageLink);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				Table table2 = LoginUtil.CreateChildTable(this._owner.ConvertingToTemplate);
				tableRow = new TableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(table);
				tableRow.Cells.Add(tableCell);
				table2.Rows.Add(tableRow);
				questionContainer.LayoutTable = table;
				questionContainer.BorderTable = table2;
				questionContainer.Controls.Add(table2);
			}

			// Token: 0x06006C08 RID: 27656 RVA: 0x00182AB4 File Offset: 0x00180CB4
			void ITemplate.InstantiateIn(Control container)
			{
				PasswordRecovery.QuestionContainer questionContainer = (PasswordRecovery.QuestionContainer)container;
				this.CreateControls(questionContainer);
				this.LayoutControls(questionContainer);
			}

			// Token: 0x04003986 RID: 14726
			private PasswordRecovery _owner;
		}

		// Token: 0x020009BE RID: 2494
		private sealed class DefaultSuccessTemplate : ITemplate
		{
			// Token: 0x06006C09 RID: 27657 RVA: 0x00182AD6 File Offset: 0x00180CD6
			public DefaultSuccessTemplate(PasswordRecovery owner)
			{
				this._owner = owner;
			}

			// Token: 0x06006C0A RID: 27658 RVA: 0x00182AE5 File Offset: 0x00180CE5
			private void CreateControls(PasswordRecovery.SuccessContainer successContainer)
			{
				successContainer.SuccessTextLabel = new Literal();
			}

			// Token: 0x06006C0B RID: 27659 RVA: 0x00182AF4 File Offset: 0x00180CF4
			private void LayoutControls(PasswordRecovery.SuccessContainer successContainer)
			{
				Table table = new Table();
				table.CellPadding = 0;
				TableRow tableRow = new LoginUtil.DisappearingTableRow();
				TableCell tableCell = new TableCell();
				tableCell.Controls.Add(successContainer.SuccessTextLabel);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				Table table2 = LoginUtil.CreateChildTable(this._owner.ConvertingToTemplate);
				tableRow = new TableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(table);
				tableRow.Cells.Add(tableCell);
				table2.Rows.Add(tableRow);
				successContainer.LayoutTable = table;
				successContainer.BorderTable = table2;
				successContainer.Controls.Add(table2);
			}

			// Token: 0x06006C0C RID: 27660 RVA: 0x00182BA4 File Offset: 0x00180DA4
			void ITemplate.InstantiateIn(Control container)
			{
				PasswordRecovery.SuccessContainer successContainer = (PasswordRecovery.SuccessContainer)container;
				this.CreateControls(successContainer);
				this.LayoutControls(successContainer);
			}

			// Token: 0x04003987 RID: 14727
			private PasswordRecovery _owner;
		}

		// Token: 0x020009BF RID: 2495
		private sealed class DefaultUserNameTemplate : ITemplate
		{
			// Token: 0x06006C0D RID: 27661 RVA: 0x00182BC6 File Offset: 0x00180DC6
			public DefaultUserNameTemplate(PasswordRecovery owner)
			{
				this._owner = owner;
			}

			// Token: 0x06006C0E RID: 27662 RVA: 0x00182BD8 File Offset: 0x00180DD8
			private void CreateControls(PasswordRecovery.UserNameContainer userNameContainer)
			{
				string uniqueID = this._owner.UniqueID;
				userNameContainer.Title = new Literal();
				userNameContainer.Instruction = new Literal();
				TextBox textBox = new TextBox();
				textBox.ID = "UserName";
				userNameContainer.UserNameTextBox = textBox;
				userNameContainer.UserNameLabel = new LabelLiteral(textBox);
				bool flag = this._owner.CurrentView == PasswordRecovery.View.UserName;
				userNameContainer.UserNameRequired = new RequiredFieldValidator
				{
					ID = "UserNameRequired",
					ValidationGroup = uniqueID,
					ControlToValidate = textBox.ID,
					Display = ValidatorDisplay.Static,
					Text = SR.GetString("LoginControls_DefaultRequiredFieldValidatorText"),
					Enabled = flag,
					Visible = flag
				};
				userNameContainer.LinkButton = new LinkButton
				{
					ID = "SubmitLinkButton",
					ValidationGroup = uniqueID,
					CommandName = PasswordRecovery.SubmitButtonCommandName
				};
				userNameContainer.ImageButton = new ImageButton
				{
					ID = "SubmitImageButton",
					ValidationGroup = uniqueID,
					CommandName = PasswordRecovery.SubmitButtonCommandName
				};
				userNameContainer.PushButton = new Button
				{
					ID = "SubmitButton",
					ValidationGroup = uniqueID,
					CommandName = PasswordRecovery.SubmitButtonCommandName
				};
				userNameContainer.HelpPageLink = new HyperLink();
				userNameContainer.HelpPageLink.ID = "HelpLink";
				userNameContainer.HelpPageIcon = new Image();
				userNameContainer.FailureTextLabel = new Literal
				{
					ID = "FailureText"
				};
			}

			// Token: 0x06006C0F RID: 27663 RVA: 0x00182D58 File Offset: 0x00180F58
			private void LayoutControls(PasswordRecovery.UserNameContainer userNameContainer)
			{
				if (this._owner.TextLayout == LoginTextLayout.TextOnLeft)
				{
					this.LayoutTextOnLeft(userNameContainer);
					return;
				}
				this.LayoutTextOnTop(userNameContainer);
			}

			// Token: 0x06006C10 RID: 27664 RVA: 0x00182D84 File Offset: 0x00180F84
			private void LayoutTextOnLeft(PasswordRecovery.UserNameContainer userNameContainer)
			{
				Table table = new Table();
				table.CellPadding = 0;
				TableRow tableRow = new LoginUtil.DisappearingTableRow();
				TableCell tableCell = new TableCell();
				tableCell.ColumnSpan = 2;
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(userNameContainer.Title);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 2;
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(userNameContainer.Instruction);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Right;
				tableCell.Controls.Add(userNameContainer.UserNameLabel);
				if (this._owner.ConvertingToTemplate)
				{
					userNameContainer.UserNameLabel.RenderAsLabel = true;
				}
				tableRow.Cells.Add(tableCell);
				tableCell = new TableCell();
				tableCell.Controls.Add(userNameContainer.UserNameTextBox);
				tableCell.Controls.Add(userNameContainer.UserNameRequired);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 2;
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(userNameContainer.FailureTextLabel);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 2;
				tableCell.HorizontalAlign = HorizontalAlign.Right;
				tableCell.Controls.Add(userNameContainer.LinkButton);
				tableCell.Controls.Add(userNameContainer.ImageButton);
				tableCell.Controls.Add(userNameContainer.PushButton);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.ColumnSpan = 2;
				tableCell.Controls.Add(userNameContainer.HelpPageIcon);
				tableCell.Controls.Add(userNameContainer.HelpPageLink);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				Table table2 = LoginUtil.CreateChildTable(this._owner.ConvertingToTemplate);
				tableRow = new TableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(table);
				tableRow.Cells.Add(tableCell);
				table2.Rows.Add(tableRow);
				userNameContainer.LayoutTable = table;
				userNameContainer.BorderTable = table2;
				userNameContainer.Controls.Add(table2);
			}

			// Token: 0x06006C11 RID: 27665 RVA: 0x0018300C File Offset: 0x0018120C
			private void LayoutTextOnTop(PasswordRecovery.UserNameContainer userNameContainer)
			{
				Table table = new Table();
				table.CellPadding = 0;
				TableRow tableRow = new LoginUtil.DisappearingTableRow();
				TableCell tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(userNameContainer.Title);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(userNameContainer.Instruction);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(userNameContainer.UserNameLabel);
				if (this._owner.ConvertingToTemplate)
				{
					userNameContainer.UserNameLabel.RenderAsLabel = true;
				}
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(userNameContainer.UserNameTextBox);
				tableCell.Controls.Add(userNameContainer.UserNameRequired);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Center;
				tableCell.Controls.Add(userNameContainer.FailureTextLabel);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.HorizontalAlign = HorizontalAlign.Right;
				tableCell.Controls.Add(userNameContainer.LinkButton);
				tableCell.Controls.Add(userNameContainer.ImageButton);
				tableCell.Controls.Add(userNameContainer.PushButton);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				tableRow = new LoginUtil.DisappearingTableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(userNameContainer.HelpPageIcon);
				tableCell.Controls.Add(userNameContainer.HelpPageLink);
				tableRow.Cells.Add(tableCell);
				table.Rows.Add(tableRow);
				Table table2 = LoginUtil.CreateChildTable(this._owner.ConvertingToTemplate);
				tableRow = new TableRow();
				tableCell = new TableCell();
				tableCell.Controls.Add(table);
				tableRow.Cells.Add(tableCell);
				table2.Rows.Add(tableRow);
				userNameContainer.LayoutTable = table;
				userNameContainer.BorderTable = table2;
				userNameContainer.Controls.Add(table2);
			}

			// Token: 0x06006C12 RID: 27666 RVA: 0x00183280 File Offset: 0x00181480
			void ITemplate.InstantiateIn(Control container)
			{
				PasswordRecovery.UserNameContainer userNameContainer = (PasswordRecovery.UserNameContainer)container;
				this.CreateControls(userNameContainer);
				this.LayoutControls(userNameContainer);
			}

			// Token: 0x04003988 RID: 14728
			private PasswordRecovery _owner;
		}

		// Token: 0x020009C0 RID: 2496
		internal sealed class QuestionContainer : LoginUtil.GenericContainer<PasswordRecovery>, INonBindingContainer, INamingContainer
		{
			// Token: 0x06006C13 RID: 27667 RVA: 0x001832A2 File Offset: 0x001814A2
			public QuestionContainer(PasswordRecovery owner)
				: base(owner)
			{
			}

			// Token: 0x17001DC3 RID: 7619
			// (get) Token: 0x06006C14 RID: 27668 RVA: 0x001832AB File Offset: 0x001814AB
			// (set) Token: 0x06006C15 RID: 27669 RVA: 0x001832B3 File Offset: 0x001814B3
			public LabelLiteral AnswerLabel
			{
				get
				{
					return this._answerLabel;
				}
				set
				{
					this._answerLabel = value;
				}
			}

			// Token: 0x17001DC4 RID: 7620
			// (get) Token: 0x06006C16 RID: 27670 RVA: 0x001832BC File Offset: 0x001814BC
			// (set) Token: 0x06006C17 RID: 27671 RVA: 0x001832C4 File Offset: 0x001814C4
			public RequiredFieldValidator AnswerRequired
			{
				get
				{
					return this._answerRequired;
				}
				set
				{
					this._answerRequired = value;
				}
			}

			// Token: 0x17001DC5 RID: 7621
			// (get) Token: 0x06006C18 RID: 27672 RVA: 0x001832CD File Offset: 0x001814CD
			// (set) Token: 0x06006C19 RID: 27673 RVA: 0x001832EE File Offset: 0x001814EE
			public Control AnswerTextBox
			{
				get
				{
					if (this._answerTextBox != null)
					{
						return this._answerTextBox;
					}
					return base.FindRequiredControl<IEditableTextControl>("Answer", "PasswordRecovery_NoAnswerTextBox");
				}
				set
				{
					this._answerTextBox = value;
				}
			}

			// Token: 0x17001DC6 RID: 7622
			// (get) Token: 0x06006C1A RID: 27674 RVA: 0x001832F7 File Offset: 0x001814F7
			protected override bool ConvertingToTemplate
			{
				get
				{
					return base.Owner.ConvertingToTemplate;
				}
			}

			// Token: 0x17001DC7 RID: 7623
			// (get) Token: 0x06006C1B RID: 27675 RVA: 0x00183304 File Offset: 0x00181504
			// (set) Token: 0x06006C1C RID: 27676 RVA: 0x00183320 File Offset: 0x00181520
			public Control FailureTextLabel
			{
				get
				{
					if (this._failureTextLabel != null)
					{
						return this._failureTextLabel;
					}
					return base.FindOptionalControl<ITextControl>("FailureText");
				}
				set
				{
					this._failureTextLabel = value;
				}
			}

			// Token: 0x17001DC8 RID: 7624
			// (get) Token: 0x06006C1D RID: 27677 RVA: 0x00183329 File Offset: 0x00181529
			// (set) Token: 0x06006C1E RID: 27678 RVA: 0x00183331 File Offset: 0x00181531
			public Image HelpPageIcon
			{
				get
				{
					return this._helpPageIcon;
				}
				set
				{
					this._helpPageIcon = value;
				}
			}

			// Token: 0x17001DC9 RID: 7625
			// (get) Token: 0x06006C1F RID: 27679 RVA: 0x0018333A File Offset: 0x0018153A
			// (set) Token: 0x06006C20 RID: 27680 RVA: 0x00183342 File Offset: 0x00181542
			public HyperLink HelpPageLink
			{
				get
				{
					return this._helpPageLink;
				}
				set
				{
					this._helpPageLink = value;
				}
			}

			// Token: 0x17001DCA RID: 7626
			// (get) Token: 0x06006C21 RID: 27681 RVA: 0x0018334B File Offset: 0x0018154B
			// (set) Token: 0x06006C22 RID: 27682 RVA: 0x00183353 File Offset: 0x00181553
			public ImageButton ImageButton
			{
				get
				{
					return this._imageButton;
				}
				set
				{
					this._imageButton = value;
				}
			}

			// Token: 0x17001DCB RID: 7627
			// (get) Token: 0x06006C23 RID: 27683 RVA: 0x0018335C File Offset: 0x0018155C
			// (set) Token: 0x06006C24 RID: 27684 RVA: 0x00183364 File Offset: 0x00181564
			public Literal Instruction
			{
				get
				{
					return this._instruction;
				}
				set
				{
					this._instruction = value;
				}
			}

			// Token: 0x17001DCC RID: 7628
			// (get) Token: 0x06006C25 RID: 27685 RVA: 0x0018336D File Offset: 0x0018156D
			// (set) Token: 0x06006C26 RID: 27686 RVA: 0x00183375 File Offset: 0x00181575
			public LinkButton LinkButton
			{
				get
				{
					return this._linkButton;
				}
				set
				{
					this._linkButton = value;
				}
			}

			// Token: 0x17001DCD RID: 7629
			// (get) Token: 0x06006C27 RID: 27687 RVA: 0x0018337E File Offset: 0x0018157E
			// (set) Token: 0x06006C28 RID: 27688 RVA: 0x00183386 File Offset: 0x00181586
			public Button PushButton
			{
				get
				{
					return this._pushButton;
				}
				set
				{
					this._pushButton = value;
				}
			}

			// Token: 0x17001DCE RID: 7630
			// (get) Token: 0x06006C29 RID: 27689 RVA: 0x0018338F File Offset: 0x0018158F
			// (set) Token: 0x06006C2A RID: 27690 RVA: 0x001833AB File Offset: 0x001815AB
			public Control Question
			{
				get
				{
					if (this._question != null)
					{
						return this._question;
					}
					return base.FindOptionalControl<ITextControl>("Question");
				}
				set
				{
					this._question = value;
				}
			}

			// Token: 0x17001DCF RID: 7631
			// (get) Token: 0x06006C2B RID: 27691 RVA: 0x001833B4 File Offset: 0x001815B4
			// (set) Token: 0x06006C2C RID: 27692 RVA: 0x001833BC File Offset: 0x001815BC
			public Literal QuestionLabel
			{
				get
				{
					return this._questionLabel;
				}
				set
				{
					this._questionLabel = value;
				}
			}

			// Token: 0x17001DD0 RID: 7632
			// (get) Token: 0x06006C2D RID: 27693 RVA: 0x001833C5 File Offset: 0x001815C5
			// (set) Token: 0x06006C2E RID: 27694 RVA: 0x001833CD File Offset: 0x001815CD
			public Literal Title
			{
				get
				{
					return this._title;
				}
				set
				{
					this._title = value;
				}
			}

			// Token: 0x17001DD1 RID: 7633
			// (get) Token: 0x06006C2F RID: 27695 RVA: 0x001833D6 File Offset: 0x001815D6
			// (set) Token: 0x06006C30 RID: 27696 RVA: 0x001833F2 File Offset: 0x001815F2
			public Control UserName
			{
				get
				{
					if (this._userName != null)
					{
						return this._userName;
					}
					return base.FindOptionalControl<ITextControl>("UserName");
				}
				set
				{
					this._userName = value;
				}
			}

			// Token: 0x17001DD2 RID: 7634
			// (get) Token: 0x06006C31 RID: 27697 RVA: 0x001833FB File Offset: 0x001815FB
			// (set) Token: 0x06006C32 RID: 27698 RVA: 0x00183403 File Offset: 0x00181603
			public Literal UserNameLabel
			{
				get
				{
					return this._userNameLabel;
				}
				set
				{
					this._userNameLabel = value;
				}
			}

			// Token: 0x04003989 RID: 14729
			private LabelLiteral _answerLabel;

			// Token: 0x0400398A RID: 14730
			private RequiredFieldValidator _answerRequired;

			// Token: 0x0400398B RID: 14731
			private Control _answerTextBox;

			// Token: 0x0400398C RID: 14732
			private Control _failureTextLabel;

			// Token: 0x0400398D RID: 14733
			private HyperLink _helpPageLink;

			// Token: 0x0400398E RID: 14734
			private Image _helpPageIcon;

			// Token: 0x0400398F RID: 14735
			private ImageButton _imageButton;

			// Token: 0x04003990 RID: 14736
			private Literal _instruction;

			// Token: 0x04003991 RID: 14737
			private LinkButton _linkButton;

			// Token: 0x04003992 RID: 14738
			private Button _pushButton;

			// Token: 0x04003993 RID: 14739
			private Control _question;

			// Token: 0x04003994 RID: 14740
			private Literal _questionLabel;

			// Token: 0x04003995 RID: 14741
			private Literal _title;

			// Token: 0x04003996 RID: 14742
			private Literal _userNameLabel;

			// Token: 0x04003997 RID: 14743
			private Control _userName;
		}

		// Token: 0x020009C1 RID: 2497
		internal sealed class SuccessContainer : LoginUtil.GenericContainer<PasswordRecovery>, INonBindingContainer, INamingContainer
		{
			// Token: 0x06006C33 RID: 27699 RVA: 0x001832A2 File Offset: 0x001814A2
			public SuccessContainer(PasswordRecovery owner)
				: base(owner)
			{
			}

			// Token: 0x17001DD3 RID: 7635
			// (get) Token: 0x06006C34 RID: 27700 RVA: 0x001832F7 File Offset: 0x001814F7
			protected override bool ConvertingToTemplate
			{
				get
				{
					return base.Owner.ConvertingToTemplate;
				}
			}

			// Token: 0x17001DD4 RID: 7636
			// (get) Token: 0x06006C35 RID: 27701 RVA: 0x0018340C File Offset: 0x0018160C
			// (set) Token: 0x06006C36 RID: 27702 RVA: 0x00183414 File Offset: 0x00181614
			public Literal SuccessTextLabel
			{
				get
				{
					return this._successTextLabel;
				}
				set
				{
					this._successTextLabel = value;
				}
			}

			// Token: 0x04003998 RID: 14744
			private Literal _successTextLabel;
		}

		// Token: 0x020009C2 RID: 2498
		internal sealed class UserNameContainer : LoginUtil.GenericContainer<PasswordRecovery>, INonBindingContainer, INamingContainer
		{
			// Token: 0x06006C37 RID: 27703 RVA: 0x001832A2 File Offset: 0x001814A2
			public UserNameContainer(PasswordRecovery owner)
				: base(owner)
			{
			}

			// Token: 0x17001DD5 RID: 7637
			// (get) Token: 0x06006C38 RID: 27704 RVA: 0x001832F7 File Offset: 0x001814F7
			protected override bool ConvertingToTemplate
			{
				get
				{
					return base.Owner.ConvertingToTemplate;
				}
			}

			// Token: 0x17001DD6 RID: 7638
			// (get) Token: 0x06006C39 RID: 27705 RVA: 0x0018341D File Offset: 0x0018161D
			// (set) Token: 0x06006C3A RID: 27706 RVA: 0x00183439 File Offset: 0x00181639
			public Control FailureTextLabel
			{
				get
				{
					if (this._failureTextLabel != null)
					{
						return this._failureTextLabel;
					}
					return base.FindOptionalControl<ITextControl>("FailureText");
				}
				set
				{
					this._failureTextLabel = value;
				}
			}

			// Token: 0x17001DD7 RID: 7639
			// (get) Token: 0x06006C3B RID: 27707 RVA: 0x00183442 File Offset: 0x00181642
			// (set) Token: 0x06006C3C RID: 27708 RVA: 0x0018344A File Offset: 0x0018164A
			public Image HelpPageIcon
			{
				get
				{
					return this._helpPageIcon;
				}
				set
				{
					this._helpPageIcon = value;
				}
			}

			// Token: 0x17001DD8 RID: 7640
			// (get) Token: 0x06006C3D RID: 27709 RVA: 0x00183453 File Offset: 0x00181653
			// (set) Token: 0x06006C3E RID: 27710 RVA: 0x0018345B File Offset: 0x0018165B
			public HyperLink HelpPageLink
			{
				get
				{
					return this._helpPageLink;
				}
				set
				{
					this._helpPageLink = value;
				}
			}

			// Token: 0x17001DD9 RID: 7641
			// (get) Token: 0x06006C3F RID: 27711 RVA: 0x00183464 File Offset: 0x00181664
			// (set) Token: 0x06006C40 RID: 27712 RVA: 0x0018346C File Offset: 0x0018166C
			public ImageButton ImageButton
			{
				get
				{
					return this._imageButton;
				}
				set
				{
					this._imageButton = value;
				}
			}

			// Token: 0x17001DDA RID: 7642
			// (get) Token: 0x06006C41 RID: 27713 RVA: 0x00183475 File Offset: 0x00181675
			// (set) Token: 0x06006C42 RID: 27714 RVA: 0x0018347D File Offset: 0x0018167D
			public Literal Instruction
			{
				get
				{
					return this._instruction;
				}
				set
				{
					this._instruction = value;
				}
			}

			// Token: 0x17001DDB RID: 7643
			// (get) Token: 0x06006C43 RID: 27715 RVA: 0x00183486 File Offset: 0x00181686
			// (set) Token: 0x06006C44 RID: 27716 RVA: 0x0018348E File Offset: 0x0018168E
			public LinkButton LinkButton
			{
				get
				{
					return this._linkButton;
				}
				set
				{
					this._linkButton = value;
				}
			}

			// Token: 0x17001DDC RID: 7644
			// (get) Token: 0x06006C45 RID: 27717 RVA: 0x00183497 File Offset: 0x00181697
			// (set) Token: 0x06006C46 RID: 27718 RVA: 0x0018349F File Offset: 0x0018169F
			public Button PushButton
			{
				get
				{
					return this._pushButton;
				}
				set
				{
					this._pushButton = value;
				}
			}

			// Token: 0x17001DDD RID: 7645
			// (get) Token: 0x06006C47 RID: 27719 RVA: 0x001834A8 File Offset: 0x001816A8
			// (set) Token: 0x06006C48 RID: 27720 RVA: 0x001834B0 File Offset: 0x001816B0
			public Literal Title
			{
				get
				{
					return this._title;
				}
				set
				{
					this._title = value;
				}
			}

			// Token: 0x17001DDE RID: 7646
			// (get) Token: 0x06006C49 RID: 27721 RVA: 0x001834B9 File Offset: 0x001816B9
			// (set) Token: 0x06006C4A RID: 27722 RVA: 0x001834C1 File Offset: 0x001816C1
			public LabelLiteral UserNameLabel
			{
				get
				{
					return this._userNameLabel;
				}
				set
				{
					this._userNameLabel = value;
				}
			}

			// Token: 0x17001DDF RID: 7647
			// (get) Token: 0x06006C4B RID: 27723 RVA: 0x001834CA File Offset: 0x001816CA
			// (set) Token: 0x06006C4C RID: 27724 RVA: 0x001834D2 File Offset: 0x001816D2
			public RequiredFieldValidator UserNameRequired
			{
				get
				{
					return this._userNameRequired;
				}
				set
				{
					this._userNameRequired = value;
				}
			}

			// Token: 0x17001DE0 RID: 7648
			// (get) Token: 0x06006C4D RID: 27725 RVA: 0x001834DB File Offset: 0x001816DB
			// (set) Token: 0x06006C4E RID: 27726 RVA: 0x001834FC File Offset: 0x001816FC
			public Control UserNameTextBox
			{
				get
				{
					if (this._userNameTextBox != null)
					{
						return this._userNameTextBox;
					}
					return base.FindRequiredControl<IEditableTextControl>("UserName", "PasswordRecovery_NoUserNameTextBox");
				}
				set
				{
					this._userNameTextBox = value;
				}
			}

			// Token: 0x04003999 RID: 14745
			private Control _failureTextLabel;

			// Token: 0x0400399A RID: 14746
			private Image _helpPageIcon;

			// Token: 0x0400399B RID: 14747
			private HyperLink _helpPageLink;

			// Token: 0x0400399C RID: 14748
			private ImageButton _imageButton;

			// Token: 0x0400399D RID: 14749
			private Literal _instruction;

			// Token: 0x0400399E RID: 14750
			private LinkButton _linkButton;

			// Token: 0x0400399F RID: 14751
			private Button _pushButton;

			// Token: 0x040039A0 RID: 14752
			private Literal _title;

			// Token: 0x040039A1 RID: 14753
			private LabelLiteral _userNameLabel;

			// Token: 0x040039A2 RID: 14754
			private RequiredFieldValidator _userNameRequired;

			// Token: 0x040039A3 RID: 14755
			private Control _userNameTextBox;
		}

		// Token: 0x020009C3 RID: 2499
		internal enum View
		{
			// Token: 0x040039A5 RID: 14757
			UserName,
			// Token: 0x040039A6 RID: 14758
			Question,
			// Token: 0x040039A7 RID: 14759
			Success
		}
	}
}
