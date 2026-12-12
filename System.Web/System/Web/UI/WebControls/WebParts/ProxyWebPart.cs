using System;
using System.ComponentModel;
using System.Web.Util;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Represents the base class for Web Parts controls that under certain conditions must replace other Web Parts controls on a page.</summary>
	// Token: 0x02000564 RID: 1380
	[ToolboxItem(false)]
	public abstract class ProxyWebPart : WebPart
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ProxyWebPart" /> class when a static Web Parts control (or server or user control) must be replaced.</summary>
		/// <param name="webPart">The Web Parts control to be replaced.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="webPart" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="webPart" /> has an empty <see cref="P:System.Web.UI.Control.ID" /> property- or -
		///         <paramref name="webPart" /> is an empty <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" />- or -
		///         <paramref name="webPart" /> is of type <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" />  and its child control has an empty <see cref="P:System.Web.UI.Control.ID" /> property</exception>
		// Token: 0x0600460B RID: 17931 RVA: 0x000E6EA4 File Offset: 0x000E50A4
		protected ProxyWebPart(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			GenericWebPart genericWebPart = webPart as GenericWebPart;
			if (genericWebPart != null)
			{
				Control childControl = genericWebPart.ChildControl;
				if (childControl == null)
				{
					throw new ArgumentException(SR.GetString("PropertyCannotBeNull", new object[] { "ChildControl" }), "webPart");
				}
				this._originalID = childControl.ID;
				if (string.IsNullOrEmpty(this._originalID))
				{
					throw new ArgumentException(SR.GetString("PropertyCannotBeNullOrEmptyString", new object[] { "ChildControl.ID" }), "webPart");
				}
				UserControl userControl = childControl as UserControl;
				Type type;
				if (userControl != null)
				{
					type = typeof(UserControl);
					this._originalPath = userControl.AppRelativeVirtualPath;
				}
				else
				{
					type = childControl.GetType();
				}
				this._originalTypeName = WebPartUtil.SerializeType(type);
				this._genericWebPartID = genericWebPart.ID;
				if (string.IsNullOrEmpty(this._genericWebPartID))
				{
					throw new ArgumentException(SR.GetString("PropertyCannotBeNullOrEmptyString", new object[] { "ID" }), "webPart");
				}
				this.ID = this._genericWebPartID;
				return;
			}
			else
			{
				this._originalID = webPart.ID;
				if (string.IsNullOrEmpty(this._originalID))
				{
					throw new ArgumentException(SR.GetString("PropertyCannotBeNullOrEmptyString", new object[] { "ID" }), "webPart");
				}
				this._originalTypeName = WebPartUtil.SerializeType(webPart.GetType());
				this.ID = this._originalID;
				return;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ProxyWebPart" /> class when a dynamic Web Parts control must be replaced.</summary>
		/// <param name="originalID">A string that is the control ID (not the unique ID) of the control to replace. If a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control is replaced, the ID is the ID of its child server control.</param>
		/// <param name="originalTypeName">A string that is the name of the <see cref="T:System.Type" /> of the control to replace. If a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control is replaced, the type name is the type of its child server control.</param>
		/// <param name="originalPath">A string that contains the path to the user control to replace.</param>
		/// <param name="genericWebPartID">A string that returns the ID of a <see cref="T:System.Web.UI.WebControls.WebParts.GenericWebPart" /> control, if that type of control is being replaced. This is needed for controls that do not inherit from the <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> base class. </param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="originalID" /> is <see langword="null" /> or an empty string.- or -
		///         <paramref name="originalTypeName" /> is <see langword="null" /> or an empty string.</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="originalPath" /> is specified but <paramref name="genericWebPartID" /> is <see langword="null" /> or an empty string.</exception>
		// Token: 0x0600460C RID: 17932 RVA: 0x000E7014 File Offset: 0x000E5214
		protected ProxyWebPart(string originalID, string originalTypeName, string originalPath, string genericWebPartID)
		{
			if (string.IsNullOrEmpty(originalID))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("originalID");
			}
			if (string.IsNullOrEmpty(originalTypeName))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("originalTypeName");
			}
			if (!string.IsNullOrEmpty(originalPath) && string.IsNullOrEmpty(genericWebPartID))
			{
				throw ExceptionUtil.ParameterNullOrEmpty("genericWebPartID");
			}
			this._originalID = originalID;
			this._originalTypeName = originalTypeName;
			this._originalPath = originalPath;
			this._genericWebPartID = genericWebPartID;
			if (!string.IsNullOrEmpty(genericWebPartID))
			{
				this.ID = this._genericWebPartID;
				return;
			}
			this.ID = this._originalID;
		}

		/// <summary>Gets the value of the <see cref="P:System.Web.UI.WebControls.WebParts.GenericWebPart.ID" /> property from the generic Web Parts control replaced by a proxy Web Parts control.</summary>
		/// <returns>A string containing the <see cref="P:System.Web.UI.WebControls.WebParts.GenericWebPart.ID" /> value.</returns>
		// Token: 0x170014A2 RID: 5282
		// (get) Token: 0x0600460D RID: 17933 RVA: 0x000E70A8 File Offset: 0x000E52A8
		public string GenericWebPartID
		{
			get
			{
				if (this._genericWebPartID == null)
				{
					return string.Empty;
				}
				return this._genericWebPartID;
			}
		}

		/// <summary>Gets or sets the programmatic identifier assigned to the Web Parts control.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the identifier.</returns>
		// Token: 0x170014A3 RID: 5283
		// (get) Token: 0x0600460E RID: 17934 RVA: 0x00069564 File Offset: 0x00067764
		// (set) Token: 0x0600460F RID: 17935 RVA: 0x0006956C File Offset: 0x0006776C
		public sealed override string ID
		{
			get
			{
				return base.ID;
			}
			set
			{
				base.ID = value;
			}
		}

		/// <summary>Gets the <see cref="P:System.Web.UI.Control.ID" /> of the Web Parts control replaced by the proxy Web Parts control.</summary>
		/// <returns>A string containing the <see cref="P:System.Web.UI.Control.ID" /> value of the Web Parts control replaced by the proxy Web Parts control.</returns>
		// Token: 0x170014A4 RID: 5284
		// (get) Token: 0x06004610 RID: 17936 RVA: 0x000E70BE File Offset: 0x000E52BE
		public string OriginalID
		{
			get
			{
				if (this._originalID == null)
				{
					return string.Empty;
				}
				return this._originalID;
			}
		}

		/// <summary>Gets the <see cref="T:System.Type" /> of the Web Parts control replaced by the proxy Web Parts control.</summary>
		/// <returns>A string containing the <see cref="T:System.Type" /> of the control replaced by the proxy Web Parts control.</returns>
		// Token: 0x170014A5 RID: 5285
		// (get) Token: 0x06004611 RID: 17937 RVA: 0x000E70D4 File Offset: 0x000E52D4
		public string OriginalTypeName
		{
			get
			{
				if (this._originalTypeName == null)
				{
					return string.Empty;
				}
				return this._originalTypeName;
			}
		}

		/// <summary>Gets the path to the user control being replaced.</summary>
		/// <returns>A string that contains the path to a user control being replaced.</returns>
		// Token: 0x170014A6 RID: 5286
		// (get) Token: 0x06004612 RID: 17938 RVA: 0x000E70EA File Offset: 0x000E52EA
		public string OriginalPath
		{
			get
			{
				if (this._originalPath == null)
				{
					return string.Empty;
				}
				return this._originalPath;
			}
		}

		/// <summary>Overrides <see cref="M:System.Web.UI.Control.LoadControlState(System.Object)" /> to prevent loading previously saved state for a <see cref="T:System.Web.UI.WebControls.WebParts.ProxyWebPart" /> object.</summary>
		/// <param name="savedState">The previously saved state data. </param>
		// Token: 0x06004613 RID: 17939 RVA: 0x00006164 File Offset: 0x00004364
		protected internal override void LoadControlState(object savedState)
		{
		}

		/// <summary>Overrides <see cref="M:System.Web.UI.Control.LoadViewState(System.Object)" /> to prevent loading previously saved view state for a <see cref="T:System.Web.UI.WebControls.WebParts.ProxyWebPart" /> object.</summary>
		/// <param name="savedState">The previously saved state data. </param>
		// Token: 0x06004614 RID: 17940 RVA: 0x00006164 File Offset: 0x00004364
		protected override void LoadViewState(object savedState)
		{
		}

		/// <summary>Saves any server control state changes that have occurred since the time the page was posted back to the server.</summary>
		/// <returns>Returns the server control's current state. If there is no state associated with the control, this method returns <see langword="null" />.</returns>
		// Token: 0x06004615 RID: 17941 RVA: 0x000E7100 File Offset: 0x000E5300
		protected internal override object SaveControlState()
		{
			base.SaveControlState();
			return null;
		}

		/// <summary>Saves any state that was modified after the <see cref="M:System.Web.UI.WebControls.Style.TrackViewState" /> method was invoked.</summary>
		/// <returns>An object that contains the current view state of the control; otherwise, if there is no view state associated with the control, <see langword="null" />.</returns>
		// Token: 0x06004616 RID: 17942 RVA: 0x000E710A File Offset: 0x000E530A
		protected override object SaveViewState()
		{
			base.SaveViewState();
			return null;
		}

		// Token: 0x0400268B RID: 9867
		private string _originalID;

		// Token: 0x0400268C RID: 9868
		private string _originalTypeName;

		// Token: 0x0400268D RID: 9869
		private string _originalPath;

		// Token: 0x0400268E RID: 9870
		private string _genericWebPartID;
	}
}
