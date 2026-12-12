using System;

namespace System.Data.Odbc
{
	// Token: 0x020002AF RID: 687
	internal struct SQLLEN
	{
		// Token: 0x060029B8 RID: 10680 RVA: 0x00114B3C File Offset: 0x00113F3C
		internal SQLLEN(int value)
		{
			this._value = new IntPtr(value);
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x00114B58 File Offset: 0x00113F58
		internal SQLLEN(long value)
		{
			this._value = new IntPtr(value);
		}

		// Token: 0x060029BA RID: 10682 RVA: 0x00114B74 File Offset: 0x00113F74
		internal SQLLEN(IntPtr value)
		{
			this._value = value;
		}

		// Token: 0x060029BB RID: 10683 RVA: 0x00114B88 File Offset: 0x00113F88
		public static implicit operator SQLLEN(int value)
		{
			return new SQLLEN(value);
		}

		// Token: 0x060029BC RID: 10684 RVA: 0x00114B9C File Offset: 0x00113F9C
		public static explicit operator SQLLEN(long value)
		{
			return new SQLLEN(value);
		}

		// Token: 0x060029BD RID: 10685 RVA: 0x00114BB0 File Offset: 0x00113FB0
		public static implicit operator int(SQLLEN value)
		{
			long num = value._value.ToInt64();
			return checked((int)num);
		}

		// Token: 0x060029BE RID: 10686 RVA: 0x00114BCC File Offset: 0x00113FCC
		public static explicit operator long(SQLLEN value)
		{
			return value._value.ToInt64();
		}

		// Token: 0x060029BF RID: 10687 RVA: 0x00114BE8 File Offset: 0x00113FE8
		public long ToInt64()
		{
			return this._value.ToInt64();
		}

		// Token: 0x04001AE8 RID: 6888
		private IntPtr _value;
	}
}
