using System;

namespace System.Web.Services.Description
{
	// Token: 0x02000045 RID: 69
	internal abstract class MimeReflector
	{
		// Token: 0x060001C8 RID: 456
		internal abstract bool ReflectParameters();

		// Token: 0x060001C9 RID: 457
		internal abstract bool ReflectReturn();

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001CA RID: 458 RVA: 0x000072BD File Offset: 0x000054BD
		// (set) Token: 0x060001CB RID: 459 RVA: 0x000072C5 File Offset: 0x000054C5
		internal HttpProtocolReflector ReflectionContext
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

		// Token: 0x0400026E RID: 622
		private HttpProtocolReflector protocol;
	}
}
