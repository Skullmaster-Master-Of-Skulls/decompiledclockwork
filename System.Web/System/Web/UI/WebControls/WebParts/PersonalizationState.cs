using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Defines the basic functionality that represents the personalization data for a page.</summary>
	// Token: 0x0200055D RID: 1373
	public abstract class PersonalizationState
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationState" /> class. </summary>
		/// <param name="webPartManager">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> that manages Web Parts controls that have personalization data.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="webPartManager" /> parameter is <see langword="null" />.</exception>
		// Token: 0x060045C1 RID: 17857 RVA: 0x000E5F98 File Offset: 0x000E4198
		protected PersonalizationState(WebPartManager webPartManager)
		{
			if (webPartManager == null)
			{
				throw new ArgumentNullException("webPartManager");
			}
			this._webPartManager = webPartManager;
		}

		/// <summary>Gets a value that indicates whether any personalization information has changed.</summary>
		/// <returns>
		///     <see langword="true" /> if any personalization state instance has changed (is "dirty"); otherwise, <see langword="false" />.</returns>
		// Token: 0x1700148B RID: 5259
		// (get) Token: 0x060045C2 RID: 17858 RVA: 0x000E5FB5 File Offset: 0x000E41B5
		public bool IsDirty
		{
			get
			{
				return this._dirty;
			}
		}

		/// <summary>When overridden, gets a value that indicates whether any personalization state was extracted by a state instance.</summary>
		/// <returns>
		///     <see langword="true" /> if any personalization state was extracted by a state instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700148C RID: 5260
		// (get) Token: 0x060045C3 RID: 17859
		public abstract bool IsEmpty { get; }

		/// <summary>Gets a reference to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control currently associated with the personalization state instance.</summary>
		/// <returns>A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> associated with the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationState" />.</returns>
		// Token: 0x1700148D RID: 5261
		// (get) Token: 0x060045C4 RID: 17860 RVA: 0x000E5FBD File Offset: 0x000E41BD
		public WebPartManager WebPartManager
		{
			get
			{
				return this._webPartManager;
			}
		}

		/// <summary>When overridden, applies personalization data to the specified Web Parts control.</summary>
		/// <param name="webPart">The Web Parts control to which personalization data is applied.</param>
		// Token: 0x060045C5 RID: 17861
		public abstract void ApplyWebPartPersonalization(WebPart webPart);

		/// <summary>When overridden, applies personalization data to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control associated with the personalization state instance.</summary>
		// Token: 0x060045C6 RID: 17862
		public abstract void ApplyWebPartManagerPersonalization();

		/// <summary>When overridden, extracts personalization data from the specified Web Parts control.</summary>
		/// <param name="webPart">The Web Parts control from which personalization data is extracted.</param>
		// Token: 0x060045C7 RID: 17863
		public abstract void ExtractWebPartPersonalization(WebPart webPart);

		/// <summary>When overridden, extracts personalization information from the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control associated with the current personalization state.</summary>
		// Token: 0x060045C8 RID: 17864
		public abstract void ExtractWebPartManagerPersonalization();

		/// <summary>Retrieves the authorization filter for the specified Web Parts control.</summary>
		/// <param name="webPartID">The ID of the Web Parts control from which the <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.AuthorizationFilter" /> is retrieved.</param>
		/// <returns>The authorization filter string for a Web Parts control.</returns>
		// Token: 0x060045C9 RID: 17865
		public abstract string GetAuthorizationFilter(string webPartID);

		/// <summary>Marks the current personalization state as having changed.</summary>
		// Token: 0x060045CA RID: 17866 RVA: 0x000E5FC5 File Offset: 0x000E41C5
		protected void SetDirty()
		{
			this._dirty = true;
		}

		/// <summary>When overridden, marks a Web Parts control as having changed.</summary>
		/// <param name="webPart">The Web Parts control to be marked as having changed.</param>
		// Token: 0x060045CB RID: 17867
		public abstract void SetWebPartDirty(WebPart webPart);

		/// <summary>When overridden, marks the associated <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control as having changed.</summary>
		// Token: 0x060045CC RID: 17868
		public abstract void SetWebPartManagerDirty();

		/// <summary>Verifies that the specified Web Parts control is valid.</summary>
		/// <param name="webPart">The Web Parts control to be validated.</param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="webPart" /> is not currently managed by the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> associated with the <see cref="T:System.Web.UI.WebControls.WebParts.PersonalizationState" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPart " />is <see langword="null." /></exception>
		// Token: 0x060045CD RID: 17869 RVA: 0x000E5FCE File Offset: 0x000E41CE
		protected void ValidateWebPart(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (!this._webPartManager.WebParts.Contains(webPart))
			{
				throw new ArgumentException(SR.GetString("UnknownWebPart"), "webPart");
			}
		}

		// Token: 0x04002679 RID: 9849
		private WebPartManager _webPartManager;

		// Token: 0x0400267A RID: 9850
		private bool _dirty;
	}
}
