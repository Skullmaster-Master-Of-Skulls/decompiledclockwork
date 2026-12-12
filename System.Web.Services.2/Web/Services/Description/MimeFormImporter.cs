using System;
using System.Web.Services.Protocols;

namespace System.Web.Services.Description
{
	// Token: 0x02000040 RID: 64
	internal class MimeFormImporter : MimeImporter
	{
		// Token: 0x060001AA RID: 426 RVA: 0x00007154 File Offset: 0x00005354
		internal override MimeParameterCollection ImportParameters()
		{
			MimeContentBinding mimeContentBinding = (MimeContentBinding)base.ImportContext.OperationBinding.Input.Extensions.Find(typeof(MimeContentBinding));
			if (mimeContentBinding == null)
			{
				return null;
			}
			if (string.Compare(mimeContentBinding.Type, "application/x-www-form-urlencoded", StringComparison.OrdinalIgnoreCase) != 0)
			{
				return null;
			}
			MimeParameterCollection mimeParameterCollection = base.ImportContext.ImportStringParametersMessage();
			if (mimeParameterCollection == null)
			{
				return null;
			}
			mimeParameterCollection.WriterType = typeof(HtmlFormParameterWriter);
			return mimeParameterCollection;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00002BE8 File Offset: 0x00000DE8
		internal override MimeReturn ImportReturn()
		{
			return null;
		}
	}
}
