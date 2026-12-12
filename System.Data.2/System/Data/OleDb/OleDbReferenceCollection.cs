using System;
using System.Data.ProviderBase;

namespace System.Data.OleDb
{
	// Token: 0x0200025F RID: 607
	internal sealed class OleDbReferenceCollection : DbReferenceCollection
	{
		// Token: 0x06002652 RID: 9810 RVA: 0x00103D00 File Offset: 0x00103100
		public override void Add(object value, int tag)
		{
			base.AddItem(value, tag);
		}

		// Token: 0x06002653 RID: 9811 RVA: 0x00103D18 File Offset: 0x00103118
		protected override void NotifyItem(int message, int tag, object value)
		{
			bool flag = -1 == message;
			if (1 == tag)
			{
				((OleDbCommand)value).CloseCommandFromConnection(flag);
				return;
			}
			if (2 == tag)
			{
				((OleDbDataReader)value).CloseReaderFromConnection(flag);
			}
		}

		// Token: 0x06002654 RID: 9812 RVA: 0x00103D4C File Offset: 0x0010314C
		public override void Remove(object value)
		{
			base.RemoveItem(value);
		}

		// Token: 0x0400178F RID: 6031
		internal const int Closing = 0;

		// Token: 0x04001790 RID: 6032
		internal const int Canceling = -1;

		// Token: 0x04001791 RID: 6033
		internal const int CommandTag = 1;

		// Token: 0x04001792 RID: 6034
		internal const int DataReaderTag = 2;
	}
}
