using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200004B RID: 75
	internal class EnumValue<T> where T : struct
	{
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0001542F File Offset: 0x0001362F
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x00015437 File Offset: 0x00013637
		public T Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0001543F File Offset: 0x0001363F
		public EnumValue(string name, T value)
		{
			this._name = name;
			this._value = value;
		}

		// Token: 0x040001B4 RID: 436
		private readonly string _name;

		// Token: 0x040001B5 RID: 437
		private readonly T _value;
	}
}
