using System;
using System.Configuration.Internal;

namespace System.Web.Configuration
{
	// Token: 0x02000774 RID: 1908
	internal sealed class WebConfigurationHostFileChange
	{
		// Token: 0x06005BF1 RID: 23537 RVA: 0x0013E81F File Offset: 0x0013CA1F
		internal WebConfigurationHostFileChange(StreamChangeCallback callback)
		{
			this._callback = callback;
		}

		// Token: 0x06005BF2 RID: 23538 RVA: 0x0013E82E File Offset: 0x0013CA2E
		internal void OnFileChanged(object sender, FileChangeEvent e)
		{
			this._callback(e.FileName);
		}

		// Token: 0x17001AE9 RID: 6889
		// (get) Token: 0x06005BF3 RID: 23539 RVA: 0x0013E841 File Offset: 0x0013CA41
		internal StreamChangeCallback Callback
		{
			get
			{
				return this._callback;
			}
		}

		// Token: 0x04003064 RID: 12388
		private StreamChangeCallback _callback;
	}
}
