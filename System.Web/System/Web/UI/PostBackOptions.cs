using System;
using System.ComponentModel;

namespace System.Web.UI
{
	/// <summary>Specifies how client-side JavaScript is generated to initiate a postback event.</summary>
	// Token: 0x020002F0 RID: 752
	public sealed class PostBackOptions
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.PostBackOptions" /> class with the specified target control data.</summary>
		/// <param name="targetControl">The <see cref="T:System.Web.UI.Control" /> that receives the postback event.</param>
		// Token: 0x060022DA RID: 8922 RVA: 0x00071A1C File Offset: 0x0006FC1C
		public PostBackOptions(Control targetControl)
			: this(targetControl, null, null, false, false, false, true, false, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.PostBackOptions" /> class with the specified target control and argument data.</summary>
		/// <param name="targetControl">The <see cref="T:System.Web.UI.Control" /> that receives the postback event.</param>
		/// <param name="argument">The optional parameter passed during the postback event.</param>
		// Token: 0x060022DB RID: 8923 RVA: 0x00071A38 File Offset: 0x0006FC38
		public PostBackOptions(Control targetControl, string argument)
			: this(targetControl, argument, null, false, false, false, true, false, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.PostBackOptions" /> class with the specified values for the instance's properties.</summary>
		/// <param name="targetControl">The <see cref="T:System.Web.UI.Control" /> that receives the postback event.</param>
		/// <param name="argument">The optional parameter passed during the postback event.</param>
		/// <param name="actionUrl">The target of the postback.</param>
		/// <param name="autoPostBack">
		///       <see langword="true" /> to automatically post the form back to the server in response to a user action; otherwise, <see langword="false" />.</param>
		/// <param name="requiresJavaScriptProtocol">
		///       <see langword="true" /> if the <see langword="javascript:" /> prefix is required; otherwise, <see langword="false" />.</param>
		/// <param name="trackFocus">
		///       <see langword="true" /> if the postback event should return the page to the current scroll position and return focus to the target control; otherwise, <see langword="false" />.</param>
		/// <param name="clientSubmit">
		///       <see langword="true" /> if the postback event can be raised by client script; otherwise, <see langword="false" />.</param>
		/// <param name="performValidation">
		///       <see langword="true" /> if client-side validation is required before the postback event occurs; otherwise, <see langword="false" />.</param>
		/// <param name="validationGroup">The group of controls for which <see cref="T:System.Web.UI.PostBackOptions" /> causes validation when it posts back to the server.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="targetControl" /> is <see langword="null" />.</exception>
		// Token: 0x060022DC RID: 8924 RVA: 0x00071A54 File Offset: 0x0006FC54
		public PostBackOptions(Control targetControl, string argument, string actionUrl, bool autoPostBack, bool requiresJavaScriptProtocol, bool trackFocus, bool clientSubmit, bool performValidation, string validationGroup)
		{
			if (targetControl == null)
			{
				throw new ArgumentNullException("targetControl");
			}
			this._actionUrl = actionUrl;
			this._argument = argument;
			this._autoPostBack = autoPostBack;
			this._clientSubmit = clientSubmit;
			this._requiresJavaScriptProtocol = requiresJavaScriptProtocol;
			this._performValidation = performValidation;
			this._trackFocus = trackFocus;
			this._targetControl = targetControl;
			this._validationGroup = validationGroup;
		}

		/// <summary>Gets or sets the target URL for the postback of a Web Forms page.</summary>
		/// <returns>The URL for the postback of a Web Forms page. The default value is an empty string ("").</returns>
		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x060022DD RID: 8925 RVA: 0x00071AC1 File Offset: 0x0006FCC1
		// (set) Token: 0x060022DE RID: 8926 RVA: 0x00071AC9 File Offset: 0x0006FCC9
		[DefaultValue("")]
		public string ActionUrl
		{
			get
			{
				return this._actionUrl;
			}
			set
			{
				this._actionUrl = value;
			}
		}

		/// <summary>Gets or sets an optional argument that is transferred in the postback event.</summary>
		/// <returns>The optional argument that is transferred in the postback event. The default value is an empty string ("").</returns>
		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x060022DF RID: 8927 RVA: 0x00071AD2 File Offset: 0x0006FCD2
		// (set) Token: 0x060022E0 RID: 8928 RVA: 0x00071ADA File Offset: 0x0006FCDA
		[DefaultValue("")]
		public string Argument
		{
			get
			{
				return this._argument;
			}
			set
			{
				this._argument = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the form will automatically post back to the server in response to a user action.</summary>
		/// <returns>
		///     <see langword="true" /> if the form will automatically post back in response to a user action; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x060022E1 RID: 8929 RVA: 0x00071AE3 File Offset: 0x0006FCE3
		// (set) Token: 0x060022E2 RID: 8930 RVA: 0x00071AEB File Offset: 0x0006FCEB
		[DefaultValue(false)]
		public bool AutoPostBack
		{
			get
			{
				return this._autoPostBack;
			}
			set
			{
				this._autoPostBack = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the postback event should occur from client-side script.</summary>
		/// <returns>
		///     <see langword="true" /> if the postback event should occur from client-side script; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x060022E3 RID: 8931 RVA: 0x00071AF4 File Offset: 0x0006FCF4
		// (set) Token: 0x060022E4 RID: 8932 RVA: 0x00071AFC File Offset: 0x0006FCFC
		[DefaultValue(true)]
		public bool ClientSubmit
		{
			get
			{
				return this._clientSubmit;
			}
			set
			{
				this._clientSubmit = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see langword="javascript:" /> prefix is generated for the client-side script. </summary>
		/// <returns>
		///     <see langword="true" /> if the <see langword="javascript:" /> prefix is generated for the client-side script; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x060022E5 RID: 8933 RVA: 0x00071B05 File Offset: 0x0006FD05
		// (set) Token: 0x060022E6 RID: 8934 RVA: 0x00071B0D File Offset: 0x0006FD0D
		[DefaultValue(true)]
		public bool RequiresJavaScriptProtocol
		{
			get
			{
				return this._requiresJavaScriptProtocol;
			}
			set
			{
				this._requiresJavaScriptProtocol = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether client-side validation is required before the postback event occurs.</summary>
		/// <returns>
		///     <see langword="true" /> if client-side validation is required before the postback event occurs; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x060022E7 RID: 8935 RVA: 0x00071B16 File Offset: 0x0006FD16
		// (set) Token: 0x060022E8 RID: 8936 RVA: 0x00071B1E File Offset: 0x0006FD1E
		[DefaultValue(false)]
		public bool PerformValidation
		{
			get
			{
				return this._performValidation;
			}
			set
			{
				this._performValidation = value;
			}
		}

		/// <summary>Gets or sets the group of controls for which the <see cref="T:System.Web.UI.PostBackOptions" /> object causes validation when it posts back to the server. </summary>
		/// <returns>The group of controls for which the <see cref="T:System.Web.UI.PostBackOptions" /> object causes validation when it posts back to the server. The default value is an empty string ("").</returns>
		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x060022E9 RID: 8937 RVA: 0x00071B27 File Offset: 0x0006FD27
		// (set) Token: 0x060022EA RID: 8938 RVA: 0x00071B2F File Offset: 0x0006FD2F
		[DefaultValue("")]
		public string ValidationGroup
		{
			get
			{
				return this._validationGroup;
			}
			set
			{
				this._validationGroup = value;
			}
		}

		/// <summary>Gets the control target that receives the postback event.</summary>
		/// <returns>A <see cref="T:System.Web.UI.Control" /> that represents the control that receives the postback event.</returns>
		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x060022EB RID: 8939 RVA: 0x00071B38 File Offset: 0x0006FD38
		[DefaultValue(null)]
		public Control TargetControl
		{
			get
			{
				return this._targetControl;
			}
		}

		/// <summary>Gets or sets a value indicating whether the postback event should return the page to the current scroll position and return focus to the current control.</summary>
		/// <returns>
		///     <see langword="true" /> if the postback event should return the page to the current scroll position and return focus to the target control; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x060022EC RID: 8940 RVA: 0x00071B40 File Offset: 0x0006FD40
		// (set) Token: 0x060022ED RID: 8941 RVA: 0x00071B48 File Offset: 0x0006FD48
		[DefaultValue(false)]
		public bool TrackFocus
		{
			get
			{
				return this._trackFocus;
			}
			set
			{
				this._trackFocus = value;
			}
		}

		// Token: 0x04001C83 RID: 7299
		private string _actionUrl;

		// Token: 0x04001C84 RID: 7300
		private string _argument;

		// Token: 0x04001C85 RID: 7301
		private string _validationGroup;

		// Token: 0x04001C86 RID: 7302
		private bool _autoPostBack;

		// Token: 0x04001C87 RID: 7303
		private bool _requiresJavaScriptProtocol;

		// Token: 0x04001C88 RID: 7304
		private bool _performValidation;

		// Token: 0x04001C89 RID: 7305
		private bool _trackFocus;

		// Token: 0x04001C8A RID: 7306
		private bool _clientSubmit = true;

		// Token: 0x04001C8B RID: 7307
		private Control _targetControl;
	}
}
