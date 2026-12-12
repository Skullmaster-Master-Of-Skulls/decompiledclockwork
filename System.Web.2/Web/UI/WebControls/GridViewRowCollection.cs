using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x020005A7 RID: 1447
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class GridViewRowCollection : ICollection, IEnumerable
	{
		// Token: 0x06004724 RID: 18212 RVA: 0x00123C42 File Offset: 0x00122C42
		public GridViewRowCollection(ArrayList rows)
		{
			this._rows = rows;
		}

		// Token: 0x17001186 RID: 4486
		// (get) Token: 0x06004725 RID: 18213 RVA: 0x00123C51 File Offset: 0x00122C51
		public int Count
		{
			get
			{
				return this._rows.Count;
			}
		}

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x06004726 RID: 18214 RVA: 0x00123C5E File Offset: 0x00122C5E
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x06004727 RID: 18215 RVA: 0x00123C61 File Offset: 0x00122C61
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x06004728 RID: 18216 RVA: 0x00123C64 File Offset: 0x00122C64
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700118A RID: 4490
		public GridViewRow this[int index]
		{
			get
			{
				return (GridViewRow)this._rows[index];
			}
		}

		// Token: 0x0600472A RID: 18218 RVA: 0x00123C7A File Offset: 0x00122C7A
		public void CopyTo(GridViewRow[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x0600472B RID: 18219 RVA: 0x00123C84 File Offset: 0x00122C84
		void ICollection.CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		// Token: 0x0600472C RID: 18220 RVA: 0x00123CB4 File Offset: 0x00122CB4
		public IEnumerator GetEnumerator()
		{
			return this._rows.GetEnumerator();
		}

		// Token: 0x04002A86 RID: 10886
		private ArrayList _rows;
	}
}
