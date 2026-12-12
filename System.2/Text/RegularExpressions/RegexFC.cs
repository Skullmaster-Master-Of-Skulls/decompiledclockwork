using System;
using System.Globalization;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000694 RID: 1684
	internal sealed class RegexFC
	{
		// Token: 0x06003EA2 RID: 16034 RVA: 0x00104AF0 File Offset: 0x00102CF0
		internal RegexFC(bool nullable)
		{
			this._cc = new RegexCharClass();
			this._nullable = nullable;
		}

		// Token: 0x06003EA3 RID: 16035 RVA: 0x00104B0C File Offset: 0x00102D0C
		internal RegexFC(char ch, bool not, bool nullable, bool caseInsensitive)
		{
			this._cc = new RegexCharClass();
			if (not)
			{
				if (ch > '\0')
				{
					this._cc.AddRange('\0', ch - '\u0001');
				}
				if (ch < '\uffff')
				{
					this._cc.AddRange(ch + '\u0001', char.MaxValue);
				}
			}
			else
			{
				this._cc.AddRange(ch, ch);
			}
			this._caseInsensitive = caseInsensitive;
			this._nullable = nullable;
		}

		// Token: 0x06003EA4 RID: 16036 RVA: 0x00104B7B File Offset: 0x00102D7B
		internal RegexFC(string charClass, bool nullable, bool caseInsensitive)
		{
			this._cc = RegexCharClass.Parse(charClass);
			this._nullable = nullable;
			this._caseInsensitive = caseInsensitive;
		}

		// Token: 0x06003EA5 RID: 16037 RVA: 0x00104BA0 File Offset: 0x00102DA0
		internal bool AddFC(RegexFC fc, bool concatenate)
		{
			if (!this._cc.CanMerge || !fc._cc.CanMerge)
			{
				return false;
			}
			if (concatenate)
			{
				if (!this._nullable)
				{
					return true;
				}
				if (!fc._nullable)
				{
					this._nullable = false;
				}
			}
			else if (fc._nullable)
			{
				this._nullable = true;
			}
			this._caseInsensitive |= fc._caseInsensitive;
			this._cc.AddCharClass(fc._cc);
			return true;
		}

		// Token: 0x06003EA6 RID: 16038 RVA: 0x00104C1B File Offset: 0x00102E1B
		internal string GetFirstChars(CultureInfo culture)
		{
			if (this._caseInsensitive)
			{
				this._cc.AddLowercase(culture);
			}
			return this._cc.ToStringClass();
		}

		// Token: 0x06003EA7 RID: 16039 RVA: 0x00104C3C File Offset: 0x00102E3C
		internal bool IsCaseInsensitive()
		{
			return this._caseInsensitive;
		}

		// Token: 0x04002DB5 RID: 11701
		internal RegexCharClass _cc;

		// Token: 0x04002DB6 RID: 11702
		internal bool _nullable;

		// Token: 0x04002DB7 RID: 11703
		internal bool _caseInsensitive;
	}
}
