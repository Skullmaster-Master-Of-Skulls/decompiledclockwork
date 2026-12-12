using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides data for the <see cref="E:System.Web.UI.WebControls.WebParts.WebPartManager.AuthorizeWebPart" /> event. </summary>
	// Token: 0x0200057A RID: 1402
	public class WebPartAuthorizationEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartAuthorizationEventArgs" /> class. </summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the control being checked for authorization. </param>
		/// <param name="path">The relative application path to the source file for the control being authorized, if the control is a user control. </param>
		/// <param name="authorizationFilter">An arbitrary string value assigned to the <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.AuthorizationFilter" /> property of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control, used for authorizing whether a control can be added to a page. </param>
		/// <param name="isShared">Indicates whether the control being checked for authorization is a shared control, meaning that it is visible to many or all users of the application, and its <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.IsShared" /> property value is set to <see langword="true" />. </param>
		// Token: 0x06004734 RID: 18228 RVA: 0x000EA45B File Offset: 0x000E865B
		public WebPartAuthorizationEventArgs(Type type, string path, string authorizationFilter, bool isShared)
		{
			this._type = type;
			this._path = path;
			this._authorizationFilter = authorizationFilter;
			this._isShared = isShared;
			this._isAuthorized = true;
		}

		/// <summary>Gets the string value assigned to the <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.AuthorizationFilter" /> property of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control, used for authorizing whether a control can be added to a page.</summary>
		/// <returns>A <see cref="T:System.String" /> used in determining whether a control is authorized to be added to a page.</returns>
		// Token: 0x170014FE RID: 5374
		// (get) Token: 0x06004735 RID: 18229 RVA: 0x000EA487 File Offset: 0x000E8687
		public string AuthorizationFilter
		{
			get
			{
				return this._authorizationFilter;
			}
		}

		/// <summary>Gets or sets the value indicating whether a Web Parts control can be added to a page.</summary>
		/// <returns>
		///     <see langword="true" /> if the Web Parts control can be added to the page; otherwise, <see langword="false" />.</returns>
		// Token: 0x170014FF RID: 5375
		// (get) Token: 0x06004736 RID: 18230 RVA: 0x000EA48F File Offset: 0x000E868F
		// (set) Token: 0x06004737 RID: 18231 RVA: 0x000EA497 File Offset: 0x000E8697
		public bool IsAuthorized
		{
			get
			{
				return this._isAuthorized;
			}
			set
			{
				this._isAuthorized = value;
			}
		}

		/// <summary>Gets a value that indicates whether a Web Parts control is visible to all users of a Web Parts page.</summary>
		/// <returns>
		///     <see langword="true" /> if the Web Parts control is visible to all users of the page; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001500 RID: 5376
		// (get) Token: 0x06004738 RID: 18232 RVA: 0x000EA4A0 File Offset: 0x000E86A0
		public bool IsShared
		{
			get
			{
				return this._isShared;
			}
		}

		/// <summary>Gets the relative application path to the source file for the control being authorized, if the control is a user control.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the relative application path.</returns>
		// Token: 0x17001501 RID: 5377
		// (get) Token: 0x06004739 RID: 18233 RVA: 0x000EA4A8 File Offset: 0x000E86A8
		public string Path
		{
			get
			{
				return this._path;
			}
		}

		/// <summary>Gets the <see cref="T:System.Type" /> of the Web Parts control being checked for authorization.</summary>
		/// <returns>The <see cref="T:System.Type" /> of the control being checked for authorization.</returns>
		// Token: 0x17001502 RID: 5378
		// (get) Token: 0x0600473A RID: 18234 RVA: 0x000EA4B0 File Offset: 0x000E86B0
		public Type Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x040026E1 RID: 9953
		private Type _type;

		// Token: 0x040026E2 RID: 9954
		private string _path;

		// Token: 0x040026E3 RID: 9955
		private string _authorizationFilter;

		// Token: 0x040026E4 RID: 9956
		private bool _isShared;

		// Token: 0x040026E5 RID: 9957
		private bool _isAuthorized;
	}
}
