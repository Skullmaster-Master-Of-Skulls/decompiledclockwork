using System;
using System.ComponentModel;

namespace Hangfire
{
	// Token: 0x02000025 RID: 37
	[EditorBrowsable(EditorBrowsableState.Never)]
	public interface IGlobalConfiguration<out T> : IGlobalConfiguration
	{
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000128 RID: 296
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		T Entry { get; }
	}
}
