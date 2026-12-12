using System;
using Spire.CompoundFile.XLS;
using Spire.CompoundFile.XLS.Net;

namespace Spire.Xls
{
	// Token: 0x02000128 RID: 296
	public class DocumentProperty : XlsDocumentProperty
	{
		// Token: 0x06000CD5 RID: 3285 RVA: 0x0007D5E8 File Offset: 0x0007C5E8
		internal DocumentProperty(string A_0, object A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x0007D600 File Offset: 0x0007C600
		internal DocumentProperty(BuiltInPropertyType A_0, object A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x0007D618 File Offset: 0x0007C618
		internal DocumentProperty(IPropertyData A_0, bool A_1)
			: base(A_0, A_1)
		{
		}
	}
}
