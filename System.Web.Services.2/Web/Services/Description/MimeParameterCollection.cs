using System;
using System.Collections;

namespace System.Web.Services.Description
{
	// Token: 0x02000044 RID: 68
	internal class MimeParameterCollection : CollectionBase
	{
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00007299 File Offset: 0x00005499
		// (set) Token: 0x060001BE RID: 446 RVA: 0x000072A1 File Offset: 0x000054A1
		internal Type WriterType
		{
			get
			{
				return this.writerType;
			}
			set
			{
				this.writerType = value;
			}
		}

		// Token: 0x17000083 RID: 131
		internal MimeParameter this[int index]
		{
			get
			{
				return (MimeParameter)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00006F45 File Offset: 0x00005145
		internal int Add(MimeParameter parameter)
		{
			return base.List.Add(parameter);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00006F53 File Offset: 0x00005153
		internal void Insert(int index, MimeParameter parameter)
		{
			base.List.Insert(index, parameter);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00006F62 File Offset: 0x00005162
		internal int IndexOf(MimeParameter parameter)
		{
			return base.List.IndexOf(parameter);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00006F70 File Offset: 0x00005170
		internal bool Contains(MimeParameter parameter)
		{
			return base.List.Contains(parameter);
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00006F7E File Offset: 0x0000517E
		internal void Remove(MimeParameter parameter)
		{
			base.List.Remove(parameter);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00006F8C File Offset: 0x0000518C
		internal void CopyTo(MimeParameter[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x0400026D RID: 621
		private Type writerType;
	}
}
