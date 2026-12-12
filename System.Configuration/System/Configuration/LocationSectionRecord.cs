using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace System.Configuration
{
	// Token: 0x0200006B RID: 107
	[DebuggerDisplay("LocationSectionRecord {ConfigKey}")]
	internal class LocationSectionRecord
	{
		// Token: 0x06000408 RID: 1032 RVA: 0x0001448B File Offset: 0x0001268B
		internal LocationSectionRecord(SectionXmlInfo sectionXmlInfo, List<ConfigurationException> errors)
		{
			this._sectionXmlInfo = sectionXmlInfo;
			this._errors = errors;
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x000144A1 File Offset: 0x000126A1
		internal string ConfigKey
		{
			get
			{
				return this._sectionXmlInfo.ConfigKey;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x000144AE File Offset: 0x000126AE
		internal SectionXmlInfo SectionXmlInfo
		{
			get
			{
				return this._sectionXmlInfo;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x000144B6 File Offset: 0x000126B6
		internal ICollection<ConfigurationException> Errors
		{
			get
			{
				return this._errors;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x000144B6 File Offset: 0x000126B6
		internal List<ConfigurationException> ErrorsList
		{
			get
			{
				return this._errors;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x000144BE File Offset: 0x000126BE
		internal bool HasErrors
		{
			get
			{
				return ErrorsHelper.GetHasErrors(this._errors);
			}
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x000144CB File Offset: 0x000126CB
		internal void AddError(ConfigurationException e)
		{
			ErrorsHelper.AddError(ref this._errors, e);
		}

		// Token: 0x04000294 RID: 660
		private SectionXmlInfo _sectionXmlInfo;

		// Token: 0x04000295 RID: 661
		private List<ConfigurationException> _errors;
	}
}
