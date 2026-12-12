using System;
using System.Text;

namespace System.Web.Security.AntiXss
{
	// Token: 0x02000610 RID: 1552
	internal static class EncoderUtil
	{
		// Token: 0x06004DDB RID: 19931 RVA: 0x0010E3B4 File Offset: 0x0010C5B4
		internal static StringBuilder GetOutputStringBuilder(int inputLength, int worstCaseOutputCharsPerInputChar)
		{
			int num;
			if (inputLength >= 16384)
			{
				num = inputLength;
			}
			else
			{
				long num2 = (long)inputLength * (long)worstCaseOutputCharsPerInputChar;
				num = (int)Math.Min(16384L, num2);
			}
			return new StringBuilder(num);
		}
	}
}
