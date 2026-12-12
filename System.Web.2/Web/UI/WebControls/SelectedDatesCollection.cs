using System;
using System.Collections;
using System.Security.Permissions;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000638 RID: 1592
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SelectedDatesCollection : ICollection, IEnumerable
	{
		// Token: 0x06004EA4 RID: 20132 RVA: 0x0013DF6D File Offset: 0x0013CF6D
		public SelectedDatesCollection(ArrayList dateList)
		{
			this.dateList = dateList;
		}

		// Token: 0x170013E3 RID: 5091
		// (get) Token: 0x06004EA5 RID: 20133 RVA: 0x0013DF7C File Offset: 0x0013CF7C
		public int Count
		{
			get
			{
				return this.dateList.Count;
			}
		}

		// Token: 0x170013E4 RID: 5092
		public DateTime this[int index]
		{
			get
			{
				return (DateTime)this.dateList[index];
			}
		}

		// Token: 0x06004EA7 RID: 20135 RVA: 0x0013DF9C File Offset: 0x0013CF9C
		public void Add(DateTime date)
		{
			int num;
			if (!this.FindIndex(date.Date, out num))
			{
				this.dateList.Insert(num, date.Date);
			}
		}

		// Token: 0x06004EA8 RID: 20136 RVA: 0x0013DFD2 File Offset: 0x0013CFD2
		public void Clear()
		{
			this.dateList.Clear();
		}

		// Token: 0x06004EA9 RID: 20137 RVA: 0x0013DFE0 File Offset: 0x0013CFE0
		public bool Contains(DateTime date)
		{
			int num;
			return this.FindIndex(date.Date, out num);
		}

		// Token: 0x06004EAA RID: 20138 RVA: 0x0013DFFC File Offset: 0x0013CFFC
		private bool FindIndex(DateTime date, out int index)
		{
			int count = this.Count;
			int i = 0;
			int num = count;
			while (i < num)
			{
				index = (i + num) / 2;
				if (date == this[index])
				{
					return true;
				}
				if (date < this[index])
				{
					num = index;
				}
				else
				{
					i = index + 1;
				}
			}
			index = i;
			return false;
		}

		// Token: 0x06004EAB RID: 20139 RVA: 0x0013E051 File Offset: 0x0013D051
		public IEnumerator GetEnumerator()
		{
			return this.dateList.GetEnumerator();
		}

		// Token: 0x06004EAC RID: 20140 RVA: 0x0013E060 File Offset: 0x0013D060
		public void CopyTo(Array array, int index)
		{
			foreach (object obj in this)
			{
				array.SetValue(obj, index++);
			}
		}

		// Token: 0x170013E5 RID: 5093
		// (get) Token: 0x06004EAD RID: 20141 RVA: 0x0013E090 File Offset: 0x0013D090
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170013E6 RID: 5094
		// (get) Token: 0x06004EAE RID: 20142 RVA: 0x0013E093 File Offset: 0x0013D093
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170013E7 RID: 5095
		// (get) Token: 0x06004EAF RID: 20143 RVA: 0x0013E096 File Offset: 0x0013D096
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004EB0 RID: 20144 RVA: 0x0013E09C File Offset: 0x0013D09C
		public void Remove(DateTime date)
		{
			int num;
			if (this.FindIndex(date.Date, out num))
			{
				this.dateList.RemoveAt(num);
			}
		}

		// Token: 0x06004EB1 RID: 20145 RVA: 0x0013E0C8 File Offset: 0x0013D0C8
		public void SelectRange(DateTime fromDate, DateTime toDate)
		{
			this.dateList.Clear();
			if (fromDate <= toDate)
			{
				this.dateList.Add(fromDate);
				DateTime dateTime = fromDate;
				while (dateTime < toDate)
				{
					dateTime = dateTime.AddDays(1.0);
					this.dateList.Add(dateTime);
				}
			}
		}

		// Token: 0x04002CAD RID: 11437
		private ArrayList dateList;
	}
}
