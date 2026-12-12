using System;
using System.Security.Permissions;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000738 RID: 1848
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WebPartManagerInternals
	{
		// Token: 0x060059AB RID: 22955 RVA: 0x0016A490 File Offset: 0x00169490
		internal WebPartManagerInternals(WebPartManager manager)
		{
			this._manager = manager;
		}

		// Token: 0x060059AC RID: 22956 RVA: 0x0016A49F File Offset: 0x0016949F
		public void AddWebPart(WebPart webPart)
		{
			this._manager.AddWebPart(webPart);
		}

		// Token: 0x060059AD RID: 22957 RVA: 0x0016A4AD File Offset: 0x001694AD
		public void CallOnClosing(WebPart webPart)
		{
			webPart.OnClosing(EventArgs.Empty);
		}

		// Token: 0x060059AE RID: 22958 RVA: 0x0016A4BA File Offset: 0x001694BA
		public void CallOnConnectModeChanged(WebPart webPart)
		{
			webPart.OnConnectModeChanged(EventArgs.Empty);
		}

		// Token: 0x060059AF RID: 22959 RVA: 0x0016A4C7 File Offset: 0x001694C7
		public void CallOnDeleting(WebPart webPart)
		{
			webPart.OnDeleting(EventArgs.Empty);
		}

		// Token: 0x060059B0 RID: 22960 RVA: 0x0016A4D4 File Offset: 0x001694D4
		public void CallOnEditModeChanged(WebPart webPart)
		{
			webPart.OnEditModeChanged(EventArgs.Empty);
		}

		// Token: 0x060059B1 RID: 22961 RVA: 0x0016A4E1 File Offset: 0x001694E1
		public object CreateObjectFromType(Type type)
		{
			return WebPartUtil.CreateObjectFromType(type);
		}

		// Token: 0x060059B2 RID: 22962 RVA: 0x0016A4E9 File Offset: 0x001694E9
		public bool ConnectionDeleted(WebPartConnection connection)
		{
			return connection.Deleted;
		}

		// Token: 0x060059B3 RID: 22963 RVA: 0x0016A4F1 File Offset: 0x001694F1
		public void DeleteConnection(WebPartConnection connection)
		{
			connection.Deleted = true;
		}

		// Token: 0x060059B4 RID: 22964 RVA: 0x0016A4FA File Offset: 0x001694FA
		public string GetZoneID(WebPart webPart)
		{
			return webPart.ZoneID;
		}

		// Token: 0x060059B5 RID: 22965 RVA: 0x0016A502 File Offset: 0x00169502
		public void LoadConfigurationState(WebPartTransformer transformer, object savedState)
		{
			transformer.LoadConfigurationState(savedState);
		}

		// Token: 0x060059B6 RID: 22966 RVA: 0x0016A50B File Offset: 0x0016950B
		public void RemoveWebPart(WebPart webPart)
		{
			this._manager.RemoveWebPart(webPart);
		}

		// Token: 0x060059B7 RID: 22967 RVA: 0x0016A519 File Offset: 0x00169519
		public object SaveConfigurationState(WebPartTransformer transformer)
		{
			return transformer.SaveConfigurationState();
		}

		// Token: 0x060059B8 RID: 22968 RVA: 0x0016A521 File Offset: 0x00169521
		public void SetConnectErrorMessage(WebPart webPart, string connectErrorMessage)
		{
			webPart.SetConnectErrorMessage(connectErrorMessage);
		}

		// Token: 0x060059B9 RID: 22969 RVA: 0x0016A52A File Offset: 0x0016952A
		public void SetHasUserData(WebPart webPart, bool hasUserData)
		{
			webPart.SetHasUserData(hasUserData);
		}

		// Token: 0x060059BA RID: 22970 RVA: 0x0016A533 File Offset: 0x00169533
		public void SetHasSharedData(WebPart webPart, bool hasSharedData)
		{
			webPart.SetHasSharedData(hasSharedData);
		}

		// Token: 0x060059BB RID: 22971 RVA: 0x0016A53C File Offset: 0x0016953C
		public void SetIsClosed(WebPart webPart, bool isClosed)
		{
			webPart.SetIsClosed(isClosed);
		}

		// Token: 0x060059BC RID: 22972 RVA: 0x0016A545 File Offset: 0x00169545
		public void SetIsShared(WebPartConnection connection, bool isShared)
		{
			connection.SetIsShared(isShared);
		}

		// Token: 0x060059BD RID: 22973 RVA: 0x0016A54E File Offset: 0x0016954E
		public void SetIsShared(WebPart webPart, bool isShared)
		{
			webPart.SetIsShared(isShared);
		}

		// Token: 0x060059BE RID: 22974 RVA: 0x0016A557 File Offset: 0x00169557
		public void SetIsStandalone(WebPart webPart, bool isStandalone)
		{
			webPart.SetIsStandalone(isStandalone);
		}

		// Token: 0x060059BF RID: 22975 RVA: 0x0016A560 File Offset: 0x00169560
		public void SetIsStatic(WebPartConnection connection, bool isStatic)
		{
			connection.SetIsStatic(isStatic);
		}

		// Token: 0x060059C0 RID: 22976 RVA: 0x0016A569 File Offset: 0x00169569
		public void SetIsStatic(WebPart webPart, bool isStatic)
		{
			webPart.SetIsStatic(isStatic);
		}

		// Token: 0x060059C1 RID: 22977 RVA: 0x0016A572 File Offset: 0x00169572
		public void SetTransformer(WebPartConnection connection, WebPartTransformer transformer)
		{
			connection.SetTransformer(transformer);
		}

		// Token: 0x060059C2 RID: 22978 RVA: 0x0016A57B File Offset: 0x0016957B
		public void SetZoneID(WebPart webPart, string zoneID)
		{
			webPart.ZoneID = zoneID;
		}

		// Token: 0x060059C3 RID: 22979 RVA: 0x0016A584 File Offset: 0x00169584
		public void SetZoneIndex(WebPart webPart, int zoneIndex)
		{
			webPart.SetZoneIndex(zoneIndex);
		}

		// Token: 0x04003062 RID: 12386
		private WebPartManager _manager;
	}
}
