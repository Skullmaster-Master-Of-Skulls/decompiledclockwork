using System;
using System.Configuration;
using System.Configuration.Internal;

namespace System.Web.Configuration
{
	// Token: 0x020006D3 RID: 1747
	internal class ErrorRuntimeConfig : RuntimeConfig
	{
		// Token: 0x0600540D RID: 21517 RVA: 0x00126C5E File Offset: 0x00124E5E
		internal ErrorRuntimeConfig()
			: base(new ErrorRuntimeConfig.ErrorConfigRecord(), false)
		{
		}

		// Token: 0x0600540E RID: 21518 RVA: 0x00126C6C File Offset: 0x00124E6C
		protected override object GetSectionObject(string sectionName)
		{
			throw new ConfigurationErrorsException();
		}

		// Token: 0x02000A3E RID: 2622
		private class ErrorConfigRecord : IInternalConfigRecord
		{
			// Token: 0x06006E78 RID: 28280 RVA: 0x000030B5 File Offset: 0x000012B5
			internal ErrorConfigRecord()
			{
			}

			// Token: 0x17001E38 RID: 7736
			// (get) Token: 0x06006E79 RID: 28281 RVA: 0x00126C6C File Offset: 0x00124E6C
			string IInternalConfigRecord.ConfigPath
			{
				get
				{
					throw new ConfigurationErrorsException();
				}
			}

			// Token: 0x17001E39 RID: 7737
			// (get) Token: 0x06006E7A RID: 28282 RVA: 0x00126C6C File Offset: 0x00124E6C
			string IInternalConfigRecord.StreamName
			{
				get
				{
					throw new ConfigurationErrorsException();
				}
			}

			// Token: 0x17001E3A RID: 7738
			// (get) Token: 0x06006E7B RID: 28283 RVA: 0x000097B7 File Offset: 0x000079B7
			bool IInternalConfigRecord.HasInitErrors
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06006E7C RID: 28284 RVA: 0x00126C6C File Offset: 0x00124E6C
			void IInternalConfigRecord.ThrowIfInitErrors()
			{
				throw new ConfigurationErrorsException();
			}

			// Token: 0x06006E7D RID: 28285 RVA: 0x00126C6C File Offset: 0x00124E6C
			object IInternalConfigRecord.GetSection(string configKey)
			{
				throw new ConfigurationErrorsException();
			}

			// Token: 0x06006E7E RID: 28286 RVA: 0x00126C6C File Offset: 0x00124E6C
			object IInternalConfigRecord.GetLkgSection(string configKey)
			{
				throw new ConfigurationErrorsException();
			}

			// Token: 0x06006E7F RID: 28287 RVA: 0x00126C6C File Offset: 0x00124E6C
			void IInternalConfigRecord.RefreshSection(string configKey)
			{
				throw new ConfigurationErrorsException();
			}

			// Token: 0x06006E80 RID: 28288 RVA: 0x00126C6C File Offset: 0x00124E6C
			void IInternalConfigRecord.Remove()
			{
				throw new ConfigurationErrorsException();
			}
		}
	}
}
