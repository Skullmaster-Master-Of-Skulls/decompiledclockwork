using System;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x020004E3 RID: 1251
	internal class CategoryEntry
	{
		// Token: 0x06002F57 RID: 12119 RVA: 0x000D5AEC File Offset: 0x000D3CEC
		internal CategoryEntry(NativeMethods.PERF_OBJECT_TYPE perfObject)
		{
			this.NameIndex = perfObject.ObjectNameTitleIndex;
			this.HelpIndex = perfObject.ObjectHelpTitleIndex;
			this.CounterIndexes = new int[perfObject.NumCounters];
			this.HelpIndexes = new int[perfObject.NumCounters];
		}

		// Token: 0x040027D2 RID: 10194
		internal int NameIndex;

		// Token: 0x040027D3 RID: 10195
		internal int HelpIndex;

		// Token: 0x040027D4 RID: 10196
		internal int[] CounterIndexes;

		// Token: 0x040027D5 RID: 10197
		internal int[] HelpIndexes;
	}
}
