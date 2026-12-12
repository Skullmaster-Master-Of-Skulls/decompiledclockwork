using System;

namespace System.Configuration
{
	// Token: 0x0200003F RID: 63
	internal class ConfigurationValue
	{
		// Token: 0x060002DB RID: 731 RVA: 0x000120FD File Offset: 0x000102FD
		internal ConfigurationValue(object value, ConfigurationValueFlags valueFlags, PropertySourceInfo sourceInfo)
		{
			this.Value = value;
			this.ValueFlags = valueFlags;
			this.SourceInfo = sourceInfo;
		}

		// Token: 0x0400021A RID: 538
		internal ConfigurationValueFlags ValueFlags;

		// Token: 0x0400021B RID: 539
		internal object Value;

		// Token: 0x0400021C RID: 540
		internal PropertySourceInfo SourceInfo;
	}
}
