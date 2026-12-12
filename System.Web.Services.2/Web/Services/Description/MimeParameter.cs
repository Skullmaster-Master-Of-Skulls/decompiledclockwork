using System;
using System.CodeDom;

namespace System.Web.Services.Description
{
	// Token: 0x02000043 RID: 67
	internal class MimeParameter
	{
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00007240 File Offset: 0x00005440
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x00007256 File Offset: 0x00005456
		internal string Name
		{
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return string.Empty;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000725F File Offset: 0x0000545F
		// (set) Token: 0x060001BA RID: 442 RVA: 0x00007275 File Offset: 0x00005475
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

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000727E File Offset: 0x0000547E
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

		// Token: 0x0400026A RID: 618
		private string name;

		// Token: 0x0400026B RID: 619
		private string typeName;

		// Token: 0x0400026C RID: 620
		private CodeAttributeDeclarationCollection attrs;
	}
}
