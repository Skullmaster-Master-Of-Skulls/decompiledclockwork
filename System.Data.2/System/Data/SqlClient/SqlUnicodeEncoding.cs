using System;
using System.Text;

namespace System.Data.SqlClient
{
	// Token: 0x020001F8 RID: 504
	internal sealed class SqlUnicodeEncoding : UnicodeEncoding
	{
		// Token: 0x06001F4F RID: 8015 RVA: 0x000D8C40 File Offset: 0x000D8040
		private SqlUnicodeEncoding()
			: base(false, false, false)
		{
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x000D8C58 File Offset: 0x000D8058
		public override Decoder GetDecoder()
		{
			return new SqlUnicodeEncoding.SqlUnicodeDecoder();
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x000D8C6C File Offset: 0x000D806C
		public override int GetMaxByteCount(int charCount)
		{
			return charCount * 2;
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06001F52 RID: 8018 RVA: 0x000D8C7C File Offset: 0x000D807C
		public static Encoding SqlUnicodeEncodingInstance
		{
			get
			{
				return SqlUnicodeEncoding._singletonEncoding;
			}
		}

		// Token: 0x040011AF RID: 4527
		private static SqlUnicodeEncoding _singletonEncoding = new SqlUnicodeEncoding();

		// Token: 0x020003D4 RID: 980
		private sealed class SqlUnicodeDecoder : Decoder
		{
			// Token: 0x06003555 RID: 13653 RVA: 0x00144EFC File Offset: 0x001442FC
			public override int GetCharCount(byte[] bytes, int index, int count)
			{
				return count / 2;
			}

			// Token: 0x06003556 RID: 13654 RVA: 0x00144F0C File Offset: 0x0014430C
			public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
			{
				int num;
				int num2;
				bool flag;
				this.Convert(bytes, byteIndex, byteCount, chars, charIndex, chars.Length - charIndex, true, out num, out num2, out flag);
				return num2;
			}

			// Token: 0x06003557 RID: 13655 RVA: 0x00144F38 File Offset: 0x00144338
			public override void Convert(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed)
			{
				charsUsed = Math.Min(charCount, byteCount / 2);
				bytesUsed = charsUsed * 2;
				completed = bytesUsed == byteCount;
				Buffer.BlockCopy(bytes, byteIndex, chars, charIndex * 2, bytesUsed);
			}
		}
	}
}
