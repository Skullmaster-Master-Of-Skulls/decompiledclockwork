using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Inserted into a Web page as a placeholder when the attempt to load or create a new instance of a dynamic <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control has failed. </summary>
	// Token: 0x0200053C RID: 1340
	[ToolboxItem(false)]
	public class ErrorWebPart : ProxyWebPart, ITrackingPersonalizable
	{
		/// <summary>Initializes a new instance of the control.</summary>
		/// <param name="originalID">A string that is the control ID (not the unique ID) of the failing control. If a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control is involved in the failure, the ID is the ID of its child server control. </param>
		/// <param name="originalTypeName">A string that is the name of the <see cref="T:System.Type" /> of the failed control. If a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control is involved in the failure, the type name is the type of its child server control. </param>
		/// <param name="originalPath">A string that contains the path to a user control, if a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control that contains a child user control is involved in the failure. </param>
		/// <param name="genericWebPartID">A string that returns the ID of a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control, if that type of control was involved in the failure to load or create a control. This is needed for controls that do not inherit from the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> base class.</param>
		// Token: 0x06004476 RID: 17526 RVA: 0x000E2CB4 File Offset: 0x000E0EB4
		public ErrorWebPart(string originalID, string originalTypeName, string originalPath, string genericWebPartID)
			: base(originalID, originalTypeName, originalPath, genericWebPartID)
		{
		}

		/// <summary>Gets or sets the error message that is displayed in a Web page in place of a control that could not be successfully added to the page.</summary>
		/// <returns>A string that contains the text of the error message. The default value is a culture-specific error message.</returns>
		// Token: 0x1700141D RID: 5149
		// (get) Token: 0x06004477 RID: 17527 RVA: 0x000E2CC1 File Offset: 0x000E0EC1
		// (set) Token: 0x06004478 RID: 17528 RVA: 0x000E2CD7 File Offset: 0x000E0ED7
		public string ErrorMessage
		{
			get
			{
				if (this._errorMessage == null)
				{
					return string.Empty;
				}
				return this._errorMessage;
			}
			set
			{
				this._errorMessage = value;
			}
		}

		/// <summary>Applies special error style attributes to an <see cref="T:System.Web.UI.WebControls.WebParts.ErrorWebPart" /> object that is inserted into a page in place of another control.</summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that contains the HTML output to be rendered. </param>
		// Token: 0x06004479 RID: 17529 RVA: 0x000E2CE0 File Offset: 0x000E0EE0
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			WebPartZoneBase zone = base.Zone;
			if (zone != null && !zone.ErrorStyle.IsEmpty)
			{
				zone.ErrorStyle.AddAttributesToRender(writer, this);
			}
			base.AddAttributesToRender(writer);
		}

		/// <summary>Sets several important properties on the <see cref="T:System.Web.UI.WebControls.WebParts.ErrorWebPart" /> control prior to rendering, to prevent users from being able to personalize the control.</summary>
		// Token: 0x0600447A RID: 17530 RVA: 0x000E2D18 File Offset: 0x000E0F18
		protected virtual void EndLoadPersonalization()
		{
			this.AllowEdit = false;
			this.ChromeState = PartChromeState.Normal;
			this.Hidden = false;
			this.AllowHide = false;
			this.AllowMinimize = false;
			this.ExportMode = WebPartExportMode.None;
			this.AuthorizationFilter = string.Empty;
		}

		/// <summary>Encodes the string value of the <see cref="P:System.Web.UI.WebControls.WebParts.ErrorWebPart.ErrorMessage" /> property. </summary>
		/// <param name="writer">An <see cref="T:System.Web.UI.HtmlTextWriter" /> that encodes the error message. </param>
		// Token: 0x0600447B RID: 17531 RVA: 0x000E2D50 File Offset: 0x000E0F50
		protected internal override void RenderContents(HtmlTextWriter writer)
		{
			string errorMessage = this.ErrorMessage;
			if (!string.IsNullOrEmpty(errorMessage))
			{
				writer.WriteEncodedText(SR.GetString("ErrorWebPart_ErrorText", new object[] { errorMessage }));
			}
		}

		/// <summary>Gets a value that indicates whether the control tracks the status of its changes. </summary>
		/// <returns>
		///     <see langword="true" /> if the Web Parts control is responsible for determining when the control is considered changed; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700141E RID: 5150
		// (get) Token: 0x0600447C RID: 17532 RVA: 0x000097B7 File Offset: 0x000079B7
		bool ITrackingPersonalizable.TracksChanges
		{
			get
			{
				return true;
			}
		}

		/// <summary>This method is added only to implement the <see cref="T:System.Web.UI.WebControls.WebParts.ITrackingPersonalizable" /> interface.</summary>
		// Token: 0x0600447D RID: 17533 RVA: 0x00006164 File Offset: 0x00004364
		void ITrackingPersonalizable.BeginLoad()
		{
		}

		/// <summary>This method is added only to implement the <see cref="T:System.Web.UI.WebControls.WebParts.ITrackingPersonalizable" /> interface.</summary>
		// Token: 0x0600447E RID: 17534 RVA: 0x00006164 File Offset: 0x00004364
		void ITrackingPersonalizable.BeginSave()
		{
		}

		/// <summary>Implements the <see cref="T:System.Web.UI.WebControls.WebParts.ITrackingPersonalizable" /> interface and calls the <see cref="M:System.Web.UI.WebControls.WebParts.ErrorWebPart.EndLoadPersonalization" /> method.</summary>
		// Token: 0x0600447F RID: 17535 RVA: 0x000E2D86 File Offset: 0x000E0F86
		void ITrackingPersonalizable.EndLoad()
		{
			this.EndLoadPersonalization();
		}

		/// <summary>This method is added only to implement the <see cref="T:System.Web.UI.WebControls.WebParts.ITrackingPersonalizable" /> interface.</summary>
		// Token: 0x06004480 RID: 17536 RVA: 0x00006164 File Offset: 0x00004364
		void ITrackingPersonalizable.EndSave()
		{
		}

		// Token: 0x04002632 RID: 9778
		private string _errorMessage;
	}
}
