using System;
using System.Collections;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200016D RID: 365
	internal class DependancyTable
	{
		// Token: 0x06000B3D RID: 2877 RVA: 0x000306C1 File Offset: 0x0002F6C1
		internal DependancyTable()
		{
			this._undoneSet = new ArrayList();
		}

		// Token: 0x17000266 RID: 614
		internal DependancyTableItem this[object value]
		{
			get
			{
				DependancyTableItem dependancyTableItem = null;
				for (int i = 0; i < this._undoneSet.Count; i++)
				{
					DependancyTableItem dependancyTableItem2 = this._undoneSet[i] as DependancyTableItem;
					if (dependancyTableItem2.Value == value)
					{
						dependancyTableItem = dependancyTableItem2;
						break;
					}
				}
				return dependancyTableItem;
			}
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x0003071C File Offset: 0x0002F71C
		internal DependancyTableItem Add(object value)
		{
			DependancyTableItem dependancyTableItem = this[value];
			if (dependancyTableItem == null)
			{
				dependancyTableItem = new DependancyTableItem(value);
				this._undoneSet.Add(dependancyTableItem);
			}
			return dependancyTableItem;
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x0003074C File Offset: 0x0002F74C
		internal ArrayList GetOrderedList()
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < this._undoneSet.Count; i++)
			{
				this.AddNode(this._undoneSet[i] as DependancyTableItem, arrayList);
			}
			return arrayList;
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x00030790 File Offset: 0x0002F790
		internal void AddNode(DependancyTableItem item, ArrayList doneSet)
		{
			if (item.Done)
			{
				return;
			}
			if (item.Waiting)
			{
				throw new ApplicationException(SR.GetString("WSE507"));
			}
			item.Waiting = true;
			for (int i = 0; i < item.DependancyList.Count; i++)
			{
				this.AddNode(item.DependancyList[i] as DependancyTableItem, doneSet);
			}
			doneSet.Add(item.Value);
			item.Done = true;
		}

		// Token: 0x0400071E RID: 1822
		private ArrayList _undoneSet;
	}
}
