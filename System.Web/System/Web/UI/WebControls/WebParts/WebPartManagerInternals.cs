using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Isolates into a separate class methods that are used by the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control and can be overridden by developers who extend the control, but are rarely needed by page developers.</summary>
	// Token: 0x020005A4 RID: 1444
	public sealed class WebPartManagerInternals
	{
		// Token: 0x06004913 RID: 18707 RVA: 0x000F2D05 File Offset: 0x000F0F05
		internal WebPartManagerInternals(WebPartManager manager)
		{
			this._manager = manager;
		}

		/// <summary>Adds a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or server control to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control's collection of <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls on a Web page.</summary>
		/// <param name="webPart">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> being added to the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control's collection of controls. </param>
		// Token: 0x06004914 RID: 18708 RVA: 0x000F2D14 File Offset: 0x000F0F14
		public void AddWebPart(WebPart webPart)
		{
			this._manager.AddWebPart(webPart);
		}

		/// <summary>Calls the <see cref="M:System.Web.UI.WebControls.WebParts.WebPart.OnClosing(System.EventArgs)" /> method of the specified control.</summary>
		/// <param name="webPart">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" />  that has been selected for closing. </param>
		// Token: 0x06004915 RID: 18709 RVA: 0x000F2D22 File Offset: 0x000F0F22
		public void CallOnClosing(WebPart webPart)
		{
			webPart.OnClosing(EventArgs.Empty);
		}

		/// <summary>Calls the <see cref="M:System.Web.UI.WebControls.WebParts.WebPart.OnConnectModeChanged(System.EventArgs)" /> method of the specified control.</summary>
		/// <param name="webPart">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" />  that has entered or exited the connect display mode. </param>
		// Token: 0x06004916 RID: 18710 RVA: 0x000F2D2F File Offset: 0x000F0F2F
		public void CallOnConnectModeChanged(WebPart webPart)
		{
			webPart.OnConnectModeChanged(EventArgs.Empty);
		}

		/// <summary>Calls the <see cref="M:System.Web.UI.WebControls.WebParts.WebPart.OnDeleting(System.EventArgs)" /> method of the specified control.</summary>
		/// <param name="webPart">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" />  that has been selected for deletion. </param>
		// Token: 0x06004917 RID: 18711 RVA: 0x000F2D3C File Offset: 0x000F0F3C
		public void CallOnDeleting(WebPart webPart)
		{
			webPart.OnDeleting(EventArgs.Empty);
		}

		/// <summary>Calls the <see cref="M:System.Web.UI.WebControls.WebParts.WebPart.OnEditModeChanged(System.EventArgs)" /> method of the specified control.</summary>
		/// <param name="webPart">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" />  that has entered or exited edit display mode. </param>
		// Token: 0x06004918 RID: 18712 RVA: 0x000F2D49 File Offset: 0x000F0F49
		public void CallOnEditModeChanged(WebPart webPart)
		{
			webPart.OnEditModeChanged(EventArgs.Empty);
		}

		/// <summary>Creates an object based on the parameter passed to the method.</summary>
		/// <param name="type">The <see cref="T:System.Type" /> of the object to create. </param>
		/// <returns>An <see cref="T:System.Object" /> of the same type as <paramref name="type" />.</returns>
		// Token: 0x06004919 RID: 18713 RVA: 0x000F2D56 File Offset: 0x000F0F56
		public object CreateObjectFromType(Type type)
		{
			return WebPartUtil.CreateObjectFromType(type);
		}

		/// <summary>Indicates whether the specified <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object has been deleted.</summary>
		/// <param name="connection">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> that has been selected for deletion.</param>
		/// <returns>A Boolean value that indicates whether the connection has been deleted.</returns>
		// Token: 0x0600491A RID: 18714 RVA: 0x000F2D5E File Offset: 0x000F0F5E
		public bool ConnectionDeleted(WebPartConnection connection)
		{
			return connection.Deleted;
		}

		/// <summary>Sets a property to indicate that the specified connection object has been deleted.</summary>
		/// <param name="connection">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> that has been selected for deletion.</param>
		// Token: 0x0600491B RID: 18715 RVA: 0x000F2D66 File Offset: 0x000F0F66
		public void DeleteConnection(WebPartConnection connection)
		{
			connection.Deleted = true;
		}

		/// <summary>Gets the ID of a zone that contains the specified <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or server control.</summary>
		/// <param name="webPart">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" />  that resides in a zone. </param>
		/// <returns>A string that represents the ID of the zone that contains <paramref name="webPart" />.</returns>
		// Token: 0x0600491C RID: 18716 RVA: 0x000F2D6F File Offset: 0x000F0F6F
		public string GetZoneID(WebPart webPart)
		{
			return webPart.ZoneID;
		}

		/// <summary>Loads previously saved state data for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> object that participates in a connection between controls.</summary>
		/// <param name="transformer">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> that is used to connect controls.</param>
		/// <param name="savedState">An <see cref="T:System.Object" /> that contains the previously saved state data.</param>
		// Token: 0x0600491D RID: 18717 RVA: 0x000F2D77 File Offset: 0x000F0F77
		public void LoadConfigurationState(WebPartTransformer transformer, object savedState)
		{
			transformer.LoadConfigurationState(savedState);
		}

		/// <summary>Removes a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or other server control from the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartManager" /> control's collection of controls.</summary>
		/// <param name="webPart">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or other server control to be removed. </param>
		// Token: 0x0600491E RID: 18718 RVA: 0x000F2D80 File Offset: 0x000F0F80
		public void RemoveWebPart(WebPart webPart)
		{
			this._manager.RemoveWebPart(webPart);
		}

		/// <summary>Saves state data for a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> object that participates in a connection between controls.</summary>
		/// <param name="transformer">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> that is used to connect controls.</param>
		/// <returns>An <see cref="T:System.Object" /> that contains the saved state data.</returns>
		// Token: 0x0600491F RID: 18719 RVA: 0x000F2D8E File Offset: 0x000F0F8E
		public object SaveConfigurationState(WebPartTransformer transformer)
		{
			return transformer.SaveConfigurationState();
		}

		/// <summary>Establishes an errors message, and causes the <see cref="T:System.Web.UI.WebControls.WebParts.WebPartChrome" /> object that is responsible for rendering a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control to render that message rather than the contents of the control.</summary>
		/// <param name="webPart">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> that participates in a connection with another control. </param>
		/// <param name="connectErrorMessage">A string that contains the text of the error message. </param>
		// Token: 0x06004920 RID: 18720 RVA: 0x000F2D96 File Offset: 0x000F0F96
		public void SetConnectErrorMessage(WebPart webPart, string connectErrorMessage)
		{
			webPart.SetConnectErrorMessage(connectErrorMessage);
		}

		/// <summary>Sets a property on a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or other server control indicating whether the control has user personalization data.</summary>
		/// <param name="webPart">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or other server control that can have user personalization data. </param>
		/// <param name="hasUserData">A Boolean value that indicates whether <paramref name="webPart" /> has shared data. </param>
		// Token: 0x06004921 RID: 18721 RVA: 0x000F2D9F File Offset: 0x000F0F9F
		public void SetHasUserData(WebPart webPart, bool hasUserData)
		{
			webPart.SetHasUserData(hasUserData);
		}

		/// <summary>Sets a property on a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or other server control indicating whether the control has shared personalization data.</summary>
		/// <param name="webPart">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or other server control that can have shared personalization data. </param>
		/// <param name="hasSharedData">A Boolean value that indicates whether <paramref name="webPart" /> has shared data. </param>
		// Token: 0x06004922 RID: 18722 RVA: 0x000F2DA8 File Offset: 0x000F0FA8
		public void SetHasSharedData(WebPart webPart, bool hasSharedData)
		{
			webPart.SetHasSharedData(hasSharedData);
		}

		/// <summary>Sets the <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.IsClosed" /> property of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <param name="webPart">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> for which this method sets the <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.IsClosed" /> property. </param>
		/// <param name="isClosed">A Boolean value that indicates whether a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> is closed on a page. </param>
		// Token: 0x06004923 RID: 18723 RVA: 0x000F2DB1 File Offset: 0x000F0FB1
		public void SetIsClosed(WebPart webPart, bool isClosed)
		{
			webPart.SetIsClosed(isClosed);
		}

		/// <summary>Sets the <see cref="P:System.Web.UI.WebControls.WebParts.WebPartConnection.IsShared" /> property of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object. </summary>
		/// <param name="connection">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> between two <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls.  </param>
		/// <param name="isShared">A Boolean value that indicates whether <paramref name="connection" /> is shared. </param>
		// Token: 0x06004924 RID: 18724 RVA: 0x000F2DBA File Offset: 0x000F0FBA
		public void SetIsShared(WebPartConnection connection, bool isShared)
		{
			connection.SetIsShared(isShared);
		}

		/// <summary>Sets the <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.IsShared" /> property of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <param name="webPart">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> for which this method sets the <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.IsShared" /> property. </param>
		/// <param name="isShared">A Boolean value that indicates whether <paramref name="webPart" /> is shared. </param>
		// Token: 0x06004925 RID: 18725 RVA: 0x000F2DC3 File Offset: 0x000F0FC3
		public void SetIsShared(WebPart webPart, bool isShared)
		{
			webPart.SetIsShared(isShared);
		}

		/// <summary>Sets the <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.IsStandalone" /> property of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <param name="webPart">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> for which this method sets the <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.IsStandalone" /> property.  </param>
		/// <param name="isStandalone">A Boolean value that indicates whether <paramref name="webPart" /> is a standalone control. </param>
		// Token: 0x06004926 RID: 18726 RVA: 0x000F2DCC File Offset: 0x000F0FCC
		public void SetIsStandalone(WebPart webPart, bool isStandalone)
		{
			webPart.SetIsStandalone(isStandalone);
		}

		/// <summary>Sets the <see cref="P:System.Web.UI.WebControls.WebParts.WebPartConnection.IsStatic" /> property of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> object.</summary>
		/// <param name="connection">The connection for which the property value is being set. </param>
		/// <param name="isStatic">A Boolean value that indicates whether <paramref name="connection" /> is static.  </param>
		// Token: 0x06004927 RID: 18727 RVA: 0x000F2DD5 File Offset: 0x000F0FD5
		public void SetIsStatic(WebPartConnection connection, bool isStatic)
		{
			connection.SetIsStatic(isStatic);
		}

		/// <summary>Sets the <see cref="P:System.Web.UI.WebControls.WebParts.WebPart.IsStatic" /> property of a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control.</summary>
		/// <param name="webPart">The control for which the property value is being set. </param>
		/// <param name="isStatic">A Boolean value that indicates whether <paramref name="webPart" /> is static. </param>
		// Token: 0x06004928 RID: 18728 RVA: 0x000F2DDE File Offset: 0x000F0FDE
		public void SetIsStatic(WebPart webPart, bool isStatic)
		{
			webPart.SetIsStatic(isStatic);
		}

		/// <summary>Assigns a <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> object to be used in a connection between two server controls.</summary>
		/// <param name="connection">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartConnection" /> that creates a connection between server controls. </param>
		/// <param name="transformer">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPartTransformer" /> to be used with <paramref name="connection" />.</param>
		// Token: 0x06004929 RID: 18729 RVA: 0x000F2DE7 File Offset: 0x000F0FE7
		public void SetTransformer(WebPartConnection connection, WebPartTransformer transformer)
		{
			connection.SetTransformer(transformer);
		}

		/// <summary>Sets a property that enables a <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or server control to keep the ID of the containing zone.</summary>
		/// <param name="webPart">The <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> whose <paramref name="zoneID" /> property value is being set. </param>
		/// <param name="zoneID">A string that contains the ID of the zone that <paramref name="webPart" /> belongs to. </param>
		// Token: 0x0600492A RID: 18730 RVA: 0x000F2DF0 File Offset: 0x000F0FF0
		public void SetZoneID(WebPart webPart, string zoneID)
		{
			webPart.ZoneID = zoneID;
		}

		/// <summary>Sets the index of the specified control within its zone relative to the other <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> controls within the zone.</summary>
		/// <param name="webPart">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> control for which the method sets a zone index.</param>
		/// <param name="zoneIndex">The index of <paramref name="webPart" /> within its zone relative to other controls in the zone.</param>
		// Token: 0x0600492B RID: 18731 RVA: 0x000F2DF9 File Offset: 0x000F0FF9
		public void SetZoneIndex(WebPart webPart, int zoneIndex)
		{
			webPart.SetZoneIndex(zoneIndex);
		}

		// Token: 0x04002791 RID: 10129
		private WebPartManager _manager;
	}
}
