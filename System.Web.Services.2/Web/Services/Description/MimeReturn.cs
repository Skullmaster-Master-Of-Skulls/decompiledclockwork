using System;
using System.CodeDom;

namespace System.Web.Services.Description
{
	// Token: 0x02000046 RID: 70
	internal class MimeReturn
	{
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001CD RID: 461 RVA: 0x000072CE File Offset: 0x000054CE
		// (set) Token: 0x060001CE RID: 462 RVA: 0x000072E4 File Offset: 0x000054E4
		internal string TypeName
		{
			get
			{
				if (this.typeName != null)
				{
					return this.typeName;
				}
				return string.Empty;
			}
			set
			{
				this.typeName = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001CF RID: 463 RVA: 0x000072ED File Offset: 0x000054ED
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x000072F5 File Offset: 0x000054F5
		internal Type ReaderType
		{
			get
			{
				return this.readerType;
			}
			set
			{
				this.readerType = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x000072FE File Offset: 0x000054FE
		internal CodeAttributeDeclarationCollection Attributes
		{
			get
			{
				if (this.attrs == null)
				{
					this.attrs = new CodeAttributeDeclarationCollection();
				}
				return this.attrs;
			}
		}

		// Token: 0x0400026F RID: 623
		private string typeName;

		// Token: 0x04000270 RID: 624
		private Type readerType;

		// Token: 0x04000271 RID: 625
		private CodeAttributeDeclarationCollection attrs;
	}
}
