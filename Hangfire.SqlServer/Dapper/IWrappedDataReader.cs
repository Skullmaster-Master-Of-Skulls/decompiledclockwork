using System;
using System.Data;

namespace Dapper
{
	// Token: 0x02000048 RID: 72
	internal interface IWrappedDataReader : IDataReader, IDisposable, IDataRecord
	{
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060002FC RID: 764
		IDataReader Reader { get; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060002FD RID: 765
		IDbCommand Command { get; }
	}
}
