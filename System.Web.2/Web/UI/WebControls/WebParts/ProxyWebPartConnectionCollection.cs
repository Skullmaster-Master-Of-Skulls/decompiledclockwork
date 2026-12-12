using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Permissions;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020006F0 RID: 1776
	[Editor("System.ComponentModel.Design.CollectionEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ProxyWebPartConnectionCollection : CollectionBase
	{
		// Token: 0x1700166D RID: 5741
		// (get) Token: 0x060056DC RID: 22236 RVA: 0x0015E4F8 File Offset: 0x0015D4F8
		public bool IsReadOnly
		{
			get
			{
				return this._webPartManager != null && this._webPartManager.StaticConnections.IsReadOnly;
			}
		}

		// Token: 0x1700166E RID: 5742
		public WebPartConnection this[int index]
		{
			get
			{
				return (WebPartConnection)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x1700166F RID: 5743
		public WebPartConnection this[string id]
		{
			get
			{
				foreach (object obj in base.List)
				{
					WebPartConnection webPartConnection = (WebPartConnection)obj;
					if (webPartConnection != null && string.Equals(webPartConnection.ID, id, StringComparison.OrdinalIgnoreCase))
					{
						return webPartConnection;
					}
				}
				return null;
			}
		}

		// Token: 0x060056E0 RID: 22240 RVA: 0x0015E5A4 File Offset: 0x0015D5A4
		public int Add(WebPartConnection value)
		{
			return base.List.Add(value);
		}

		// Token: 0x060056E1 RID: 22241 RVA: 0x0015E5B2 File Offset: 0x0015D5B2
		private void CheckReadOnly()
		{
			if (this.IsReadOnly)
			{
				throw new InvalidOperationException(SR.GetString("ProxyWebPartConnectionCollection_ReadOnly"));
			}
		}

		// Token: 0x060056E2 RID: 22242 RVA: 0x0015E5CC File Offset: 0x0015D5CC
		public bool Contains(WebPartConnection value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x060056E3 RID: 22243 RVA: 0x0015E5DA File Offset: 0x0015D5DA
		public void CopyTo(WebPartConnection[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x060056E4 RID: 22244 RVA: 0x0015E5E9 File Offset: 0x0015D5E9
		public int IndexOf(WebPartConnection value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x060056E5 RID: 22245 RVA: 0x0015E5F7 File Offset: 0x0015D5F7
		public void Insert(int index, WebPartConnection value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x060056E6 RID: 22246 RVA: 0x0015E608 File Offset: 0x0015D608
		protected override void OnClear()
		{
			this.CheckReadOnly();
			if (this._webPartManager != null)
			{
				foreach (object obj in this)
				{
					WebPartConnection webPartConnection = (WebPartConnection)obj;
					this._webPartManager.StaticConnections.Remove(webPartConnection);
				}
			}
			base.OnClear();
		}

		// Token: 0x060056E7 RID: 22247 RVA: 0x0015E67C File Offset: 0x0015D67C
		protected override void OnInsert(int index, object value)
		{
			this.CheckReadOnly();
			if (this._webPartManager != null)
			{
				this._webPartManager.StaticConnections.Insert(index, (WebPartConnection)value);
			}
			base.OnInsert(index, value);
		}

		// Token: 0x060056E8 RID: 22248 RVA: 0x0015E6AB File Offset: 0x0015D6AB
		protected override void OnRemove(int index, object value)
		{
			this.CheckReadOnly();
			if (this._webPartManager != null)
			{
				this._webPartManager.StaticConnections.Remove((WebPartConnection)value);
			}
			base.OnRemove(index, value);
		}

		// Token: 0x060056E9 RID: 22249 RVA: 0x0015E6DC File Offset: 0x0015D6DC
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.CheckReadOnly();
			if (this._webPartManager != null)
			{
				int num = this._webPartManager.StaticConnections.IndexOf((WebPartConnection)oldValue);
				this._webPartManager.StaticConnections[num] = (WebPartConnection)newValue;
			}
			base.OnSet(index, oldValue, newValue);
		}

		// Token: 0x060056EA RID: 22250 RVA: 0x0015E730 File Offset: 0x0015D730
		protected override void OnValidate(object value)
		{
			base.OnValidate(value);
			if (value == null)
			{
				throw new ArgumentNullException("value", SR.GetString("Collection_CantAddNull"));
			}
			if (!(value is WebPartConnection))
			{
				throw new ArgumentException(SR.GetString("Collection_InvalidType", new object[] { "WebPartConnection" }));
			}
		}

		// Token: 0x060056EB RID: 22251 RVA: 0x0015E784 File Offset: 0x0015D784
		public void Remove(WebPartConnection value)
		{
			base.List.Remove(value);
		}

		// Token: 0x060056EC RID: 22252 RVA: 0x0015E794 File Offset: 0x0015D794
		internal void SetWebPartManager(WebPartManager webPartManager)
		{
			this._webPartManager = webPartManager;
			foreach (object obj in this)
			{
				WebPartConnection webPartConnection = (WebPartConnection)obj;
				this._webPartManager.StaticConnections.Add(webPartConnection);
			}
		}

		// Token: 0x04002F79 RID: 12153
		private WebPartManager _webPartManager;
	}
}
