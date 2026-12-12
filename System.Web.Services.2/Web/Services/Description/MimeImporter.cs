using System;
using System.CodeDom;

namespace System.Web.Services.Description
{
	// Token: 0x02000042 RID: 66
	internal abstract class MimeImporter
	{
		// Token: 0x060001B0 RID: 432
		internal abstract MimeParameterCollection ImportParameters();

		// Token: 0x060001B1 RID: 433
		internal abstract MimeReturn ImportReturn();

		// Token: 0x060001B2 RID: 434 RVA: 0x0000722D File Offset: 0x0000542D
		internal virtual void GenerateCode(MimeReturn[] importedReturns, MimeParameterCollection[] importedParameters)
		{
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000722D File Offset: 0x0000542D
		internal virtual void AddClassMetadata(CodeTypeDeclaration codeClass)
		{
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x0000722F File Offset: 0x0000542F
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x00007237 File Offset: 0x00005437
		internal HttpProtocolImporter ImportContext
		{
			get
			{
				return this.protocol;
			}
			set
			{
				this.protocol = value;
			}
		}

		// Token: 0x04000269 RID: 617
		private HttpProtocolImporter protocol;
	}
}
