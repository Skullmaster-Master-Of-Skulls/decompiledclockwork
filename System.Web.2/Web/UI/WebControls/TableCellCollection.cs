using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000657 RID: 1623
	[Editor("System.Web.UI.Design.WebControls.TableCellsCollectionEditor, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class TableCellCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x06004F79 RID: 20345 RVA: 0x0013F847 File Offset: 0x0013E847
		internal TableCellCollection(TableRow owner)
		{
			this.owner = owner;
		}

		// Token: 0x17001416 RID: 5142
		// (get) Token: 0x06004F7A RID: 20346 RVA: 0x0013F856 File Offset: 0x0013E856
		public int Count
		{
			get
			{
				if (this.owner.HasControls())
				{
					return this.owner.Controls.Count;
				}
				return 0;
			}
		}

		// Token: 0x17001417 RID: 5143
		public TableCell this[int index]
		{
			get
			{
				return (TableCell)this.owner.Controls[index];
			}
		}

		// Token: 0x06004F7C RID: 20348 RVA: 0x0013F88F File Offset: 0x0013E88F
		public int Add(TableCell cell)
		{
			this.AddAt(-1, cell);
			return this.owner.Controls.Count - 1;
		}

		// Token: 0x06004F7D RID: 20349 RVA: 0x0013F8AB File Offset: 0x0013E8AB
		public void AddAt(int index, TableCell cell)
		{
			this.owner.Controls.AddAt(index, cell);
		}

		// Token: 0x06004F7E RID: 20350 RVA: 0x0013F8C0 File Offset: 0x0013E8C0
		public void AddRange(TableCell[] cells)
		{
			if (cells == null)
			{
				throw new ArgumentNullException("cells");
			}
			foreach (TableCell tableCell in cells)
			{
				this.Add(tableCell);
			}
		}

		// Token: 0x06004F7F RID: 20351 RVA: 0x0013F8F7 File Offset: 0x0013E8F7
		public void Clear()
		{
			if (this.owner.HasControls())
			{
				this.owner.Controls.Clear();
			}
		}

		// Token: 0x06004F80 RID: 20352 RVA: 0x0013F916 File Offset: 0x0013E916
		public int GetCellIndex(TableCell cell)
		{
			if (this.owner.HasControls())
			{
				return this.owner.Controls.IndexOf(cell);
			}
			return -1;
		}

		// Token: 0x06004F81 RID: 20353 RVA: 0x0013F938 File Offset: 0x0013E938
		public IEnumerator GetEnumerator()
		{
			return this.owner.Controls.GetEnumerator();
		}

		// Token: 0x06004F82 RID: 20354 RVA: 0x0013F94C File Offset: 0x0013E94C
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		// Token: 0x17001418 RID: 5144
		// (get) Token: 0x06004F83 RID: 20355 RVA: 0x0013F97C File Offset: 0x0013E97C
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17001419 RID: 5145
		// (get) Token: 0x06004F84 RID: 20356 RVA: 0x0013F97F File Offset: 0x0013E97F
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700141A RID: 5146
		// (get) Token: 0x06004F85 RID: 20357 RVA: 0x0013F982 File Offset: 0x0013E982
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004F86 RID: 20358 RVA: 0x0013F985 File Offset: 0x0013E985
		public void Remove(TableCell cell)
		{
			this.owner.Controls.Remove(cell);
		}

		// Token: 0x06004F87 RID: 20359 RVA: 0x0013F998 File Offset: 0x0013E998
		public void RemoveAt(int index)
		{
			this.owner.Controls.RemoveAt(index);
		}

		// Token: 0x1700141B RID: 5147
		object IList.this[int index]
		{
			get
			{
				return this.owner.Controls[index];
			}
			set
			{
				this.RemoveAt(index);
				this.AddAt(index, (TableCell)value);
			}
		}

		// Token: 0x1700141C RID: 5148
		// (get) Token: 0x06004F8A RID: 20362 RVA: 0x0013F9D4 File Offset: 0x0013E9D4
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004F8B RID: 20363 RVA: 0x0013F9D7 File Offset: 0x0013E9D7
		int IList.Add(object o)
		{
			return this.Add((TableCell)o);
		}

		// Token: 0x06004F8C RID: 20364 RVA: 0x0013F9E5 File Offset: 0x0013E9E5
		bool IList.Contains(object o)
		{
			return this.owner.Controls.Contains((TableCell)o);
		}

		// Token: 0x06004F8D RID: 20365 RVA: 0x0013F9FD File Offset: 0x0013E9FD
		int IList.IndexOf(object o)
		{
			return this.owner.Controls.IndexOf((TableCell)o);
		}

		// Token: 0x06004F8E RID: 20366 RVA: 0x0013FA15 File Offset: 0x0013EA15
		void IList.Insert(int index, object o)
		{
			this.owner.Controls.AddAt(index, (TableCell)o);
		}

		// Token: 0x06004F8F RID: 20367 RVA: 0x0013FA2E File Offset: 0x0013EA2E
		void IList.Remove(object o)
		{
			this.owner.Controls.Remove((TableCell)o);
		}

		// Token: 0x04002CE9 RID: 11497
		private TableRow owner;
	}
}
