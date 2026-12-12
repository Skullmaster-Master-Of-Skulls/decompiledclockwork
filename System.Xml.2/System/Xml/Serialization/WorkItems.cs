using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x0200019E RID: 414
	internal class WorkItems
	{
		// Token: 0x170005FD RID: 1533
		internal ImportStructWorkItem this[int index]
		{
			get
			{
				return (ImportStructWorkItem)this.list[index];
			}
			set
			{
				this.list[index] = value;
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06001B52 RID: 6994 RVA: 0x0007C1BB File Offset: 0x0007A3BB
		internal int Count
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x0007C1C8 File Offset: 0x0007A3C8
		internal void Add(ImportStructWorkItem item)
		{
			this.list.Add(item);
		}

		// Token: 0x06001B54 RID: 6996 RVA: 0x0007C1D7 File Offset: 0x0007A3D7
		internal bool Contains(StructMapping mapping)
		{
			return this.IndexOf(mapping) >= 0;
		}

		// Token: 0x06001B55 RID: 6997 RVA: 0x0007C1E8 File Offset: 0x0007A3E8
		internal int IndexOf(StructMapping mapping)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (this[i].Mapping == mapping)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001B56 RID: 6998 RVA: 0x0007C218 File Offset: 0x0007A418
		internal void RemoveAt(int index)
		{
			this.list.RemoveAt(index);
		}

		// Token: 0x04000C16 RID: 3094
		private ArrayList list = new ArrayList();
	}
}
