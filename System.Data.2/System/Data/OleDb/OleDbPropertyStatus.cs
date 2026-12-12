using System;

namespace System.Data.OleDb
{
	// Token: 0x0200025E RID: 606
	internal enum OleDbPropertyStatus
	{
		// Token: 0x04001785 RID: 6021
		Ok,
		// Token: 0x04001786 RID: 6022
		NotSupported,
		// Token: 0x04001787 RID: 6023
		BadValue,
		// Token: 0x04001788 RID: 6024
		BadOption,
		// Token: 0x04001789 RID: 6025
		BadColumn,
		// Token: 0x0400178A RID: 6026
		NotAllSettable,
		// Token: 0x0400178B RID: 6027
		NotSettable,
		// Token: 0x0400178C RID: 6028
		NotSet,
		// Token: 0x0400178D RID: 6029
		Conflicting,
		// Token: 0x0400178E RID: 6030
		NotAvailable
	}
}
