using System;
using System.IO;
using System.Web.Services.Protocols;

namespace System.Web.Services.Description
{
	// Token: 0x02000037 RID: 55
	internal class MimeAnyImporter : MimeImporter
	{
		// Token: 0x06000175 RID: 373 RVA: 0x00002BE8 File Offset: 0x00000DE8
		internal override MimeParameterCollection ImportParameters()
		{
			return null;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00006E4C File Offset: 0x0000504C
		internal override MimeReturn ImportReturn()
		{
			if (base.ImportContext.OperationBinding.Output.Extensions.Count == 0)
			{
				return null;
			}
			return new MimeReturn
			{
				TypeName = typeof(Stream).FullName,
				ReaderType = typeof(AnyReturnReader)
			};
		}
	}
}
