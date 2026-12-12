using System;
using System.Data.ProviderBase;

namespace System.Data.OleDb
{
	// Token: 0x02000239 RID: 569
	internal sealed class OleDbReferenceCollection : DbReferenceCollection
	{
		// Token: 0x06002041 RID: 8257 RVA: 0x0027F3A8 File Offset: 0x0027E7A8
		public override void Add(object value, int tag)
		{
			base.AddItem(value, tag);
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x0027F3C8 File Offset: 0x0027E7C8
		protected override bool NotifyItem(int message, int tag, object value)
		{
			bool flag = -1 == message;
			if (1 == tag)
			{
				((OleDbCommand)value).CloseCommandFromConnection(flag);
			}
			else if (2 == tag)
			{
				((OleDbDataReader)value).CloseReaderFromConnection(flag);
			}
			return false;
		}

		// Token: 0x06002043 RID: 8259 RVA: 0x0027F408 File Offset: 0x0027E808
		public override void Remove(object value)
		{
			base.RemoveItem(value);
		}

		// Token: 0x0400147E RID: 5246
		internal const int Closing = 0;

		// Token: 0x0400147F RID: 5247
		internal const int Canceling = -1;

		// Token: 0x04001480 RID: 5248
		internal const int CommandTag = 1;

		// Token: 0x04001481 RID: 5249
		internal const int DataReaderTag = 2;
	}
}
