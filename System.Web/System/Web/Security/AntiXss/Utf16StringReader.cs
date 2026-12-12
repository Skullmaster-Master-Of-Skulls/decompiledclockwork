using System;

namespace System.Web.Security.AntiXss
{
	// Token: 0x02000611 RID: 1553
	internal struct Utf16StringReader
	{
		// Token: 0x06004DDC RID: 19932 RVA: 0x0010E3E7 File Offset: 0x0010C5E7
		public Utf16StringReader(string input)
		{
			this._input = input;
			this._currentOffset = 0;
		}

		// Token: 0x06004DDD RID: 19933 RVA: 0x0010E3F7 File Offset: 0x0010C5F7
		private static int ConvertToUtf32(char leadingSurrogate, char trailingSurrogate)
		{
			return (int)((leadingSurrogate - '\ud800') * 'Ѐ' + (trailingSurrogate - '\udc00')) + 65536;
		}

		// Token: 0x06004DDE RID: 19934 RVA: 0x0010E414 File Offset: 0x0010C614
		private static bool IsValidUnicodeScalarValue(int codePoint)
		{
			return (0 <= codePoint && codePoint <= 55295) || (57344 <= codePoint && codePoint <= 1114111);
		}

		// Token: 0x06004DDF RID: 19935 RVA: 0x0010E43C File Offset: 0x0010C63C
		public int ReadNextScalarValue()
		{
			if (this._currentOffset >= this._input.Length)
			{
				return -1;
			}
			string input = this._input;
			int currentOffset = this._currentOffset;
			this._currentOffset = currentOffset + 1;
			char c = input[currentOffset];
			int num = (int)c;
			if (char.IsHighSurrogate(c) && this._currentOffset < this._input.Length)
			{
				char c2 = this._input[this._currentOffset];
				if (char.IsLowSurrogate(c2))
				{
					this._currentOffset++;
					num = Utf16StringReader.ConvertToUtf32(c, c2);
				}
			}
			if (Utf16StringReader.IsValidUnicodeScalarValue(num))
			{
				return num;
			}
			return 65533;
		}

		// Token: 0x04002993 RID: 10643
		private const char LeadingSurrogateStart = '\ud800';

		// Token: 0x04002994 RID: 10644
		private const char TrailingSurrogateStart = '\udc00';

		// Token: 0x04002995 RID: 10645
		private const int UnicodeReplacementCharacterCodePoint = 65533;

		// Token: 0x04002996 RID: 10646
		private int _currentOffset;

		// Token: 0x04002997 RID: 10647
		private readonly string _input;
	}
}
