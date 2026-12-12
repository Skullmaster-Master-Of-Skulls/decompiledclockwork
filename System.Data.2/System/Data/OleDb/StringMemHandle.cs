using System;
using System.Data.ProviderBase;

namespace System.Data.OleDb
{
	// Token: 0x02000286 RID: 646
	internal sealed class StringMemHandle : DbBuffer
	{
		// Token: 0x06002705 RID: 9989 RVA: 0x001085FC File Offset: 0x001079FC
		internal StringMemHandle(string value)
			: base((value != null) ? checked(2 + 2 * value.Length) : 0)
		{
			if (value != null)
			{
				base.WriteCharArray(0, value.ToCharArray(), 0, value.Length);
			}
		}
	}
}
