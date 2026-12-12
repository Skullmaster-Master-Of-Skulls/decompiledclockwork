using System;
using Microsoft.SqlServer.Server;

namespace System.Data.SqlClient
{
	// Token: 0x02000233 RID: 563
	internal class TdsParameterSetter : SmiTypedGetterSetter
	{
		// Token: 0x060022E3 RID: 8931 RVA: 0x000F1A18 File Offset: 0x000F0E18
		internal TdsParameterSetter(TdsParserStateObject stateObj, SmiMetaData md)
		{
			this._target = new TdsRecordBufferSetter(stateObj, md);
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x060022E4 RID: 8932 RVA: 0x000F1A38 File Offset: 0x000F0E38
		internal override bool CanGet
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x060022E5 RID: 8933 RVA: 0x000F1A48 File Offset: 0x000F0E48
		internal override bool CanSet
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060022E6 RID: 8934 RVA: 0x000F1A58 File Offset: 0x000F0E58
		internal override SmiTypedGetterSetter GetTypedGetterSetter(SmiEventSink sink, int ordinal)
		{
			return this._target;
		}

		// Token: 0x060022E7 RID: 8935 RVA: 0x000F1A6C File Offset: 0x000F0E6C
		public override void SetDBNull(SmiEventSink sink, int ordinal)
		{
			this._target.EndElements(sink);
		}

		// Token: 0x04001531 RID: 5425
		private TdsRecordBufferSetter _target;
	}
}
