using System;

namespace System.Configuration
{
	// Token: 0x02000067 RID: 103
	internal sealed class InvalidPropValue
	{
		// Token: 0x060003ED RID: 1005 RVA: 0x000141C4 File Offset: 0x000123C4
		internal InvalidPropValue(string value, ConfigurationException error)
		{
			this._value = value;
			this._error = error;
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x000141DA File Offset: 0x000123DA
		internal ConfigurationException Error
		{
			get
			{
				return this._error;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x000141E2 File Offset: 0x000123E2
		internal string Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x0400028A RID: 650
		private string _value;

		// Token: 0x0400028B RID: 651
		private ConfigurationException _error;
	}
}
