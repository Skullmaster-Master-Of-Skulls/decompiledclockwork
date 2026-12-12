using System;

namespace System.Configuration
{
	// Token: 0x02000054 RID: 84
	internal class DefinitionUpdate : Update
	{
		// Token: 0x06000356 RID: 854 RVA: 0x00012AAF File Offset: 0x00010CAF
		internal DefinitionUpdate(string configKey, bool moved, string updatedXml, SectionRecord sectionRecord)
			: base(configKey, moved, updatedXml)
		{
			this._sectionRecord = sectionRecord;
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000357 RID: 855 RVA: 0x00012AC2 File Offset: 0x00010CC2
		internal SectionRecord SectionRecord
		{
			get
			{
				return this._sectionRecord;
			}
		}

		// Token: 0x04000251 RID: 593
		private SectionRecord _sectionRecord;
	}
}
