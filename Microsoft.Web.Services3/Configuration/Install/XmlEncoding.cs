using System;
using System.Text;

namespace Microsoft.Web.Services3.Configuration.Install
{
	// Token: 0x0200006F RID: 111
	internal class XmlEncoding : UTF8Encoding
	{
		// Token: 0x060003E2 RID: 994 RVA: 0x0000F50D File Offset: 0x0000E50D
		public override byte[] GetPreamble()
		{
			return new byte[0];
		}
	}
}
