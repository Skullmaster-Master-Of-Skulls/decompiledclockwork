using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200074C RID: 1868
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class WebPartZoneCollection : ReadOnlyCollectionBase
	{
		// Token: 0x06005ACA RID: 23242 RVA: 0x0016E5D8 File Offset: 0x0016D5D8
		public WebPartZoneCollection()
		{
		}

		// Token: 0x06005ACB RID: 23243 RVA: 0x0016E5E0 File Offset: 0x0016D5E0
		public WebPartZoneCollection(ICollection webPartZones)
		{
			if (webPartZones == null)
			{
				throw new ArgumentNullException("webPartZones");
			}
			foreach (object obj in webPartZones)
			{
				if (obj == null)
				{
					throw new ArgumentException(SR.GetString("Collection_CantAddNull"), "webPartZones");
				}
				if (!(obj is WebPartZone))
				{
					throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[] { "WebPartZone" }), "webPartZones");
				}
				base.InnerList.Add(obj);
			}
		}

		// Token: 0x06005ACC RID: 23244 RVA: 0x0016E690 File Offset: 0x0016D690
		internal int Add(WebPartZoneBase value)
		{
			return base.InnerList.Add(value);
		}

		// Token: 0x06005ACD RID: 23245 RVA: 0x0016E69E File Offset: 0x0016D69E
		public bool Contains(WebPartZoneBase value)
		{
			return base.InnerList.Contains(value);
		}

		// Token: 0x06005ACE RID: 23246 RVA: 0x0016E6AC File Offset: 0x0016D6AC
		public int IndexOf(WebPartZoneBase value)
		{
			return base.InnerList.IndexOf(value);
		}

		// Token: 0x17001789 RID: 6025
		public WebPartZoneBase this[int index]
		{
			get
			{
				return (WebPartZoneBase)base.InnerList[index];
			}
		}

		// Token: 0x1700178A RID: 6026
		public WebPartZoneBase this[string id]
		{
			get
			{
				WebPartZoneBase webPartZoneBase = null;
				foreach (object obj in base.InnerList)
				{
					WebPartZoneBase webPartZoneBase2 = (WebPartZoneBase)obj;
					if (string.Equals(webPartZoneBase2.ID, id, StringComparison.OrdinalIgnoreCase))
					{
						webPartZoneBase = webPartZoneBase2;
						break;
					}
				}
				return webPartZoneBase;
			}
		}

		// Token: 0x06005AD1 RID: 23249 RVA: 0x0016E738 File Offset: 0x0016D738
		public void CopyTo(WebPartZoneBase[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}
	}
}
