using System;
using System.Security;

namespace System.Collections.Generic
{
	// Token: 0x020003CE RID: 974
	internal class BitHelper
	{
		// Token: 0x06002538 RID: 9528 RVA: 0x000AD542 File Offset: 0x000AB742
		[SecurityCritical]
		internal unsafe BitHelper(int* bitArrayPtr, int length)
		{
			this.m_arrayPtr = bitArrayPtr;
			this.m_length = length;
			this.useStackAlloc = true;
		}

		// Token: 0x06002539 RID: 9529 RVA: 0x000AD55F File Offset: 0x000AB75F
		internal BitHelper(int[] bitArray, int length)
		{
			this.m_array = bitArray;
			this.m_length = length;
		}

		// Token: 0x0600253A RID: 9530 RVA: 0x000AD578 File Offset: 0x000AB778
		[SecurityCritical]
		internal unsafe void MarkBit(int bitPosition)
		{
			if (this.useStackAlloc)
			{
				int num = bitPosition / 32;
				if (num < this.m_length && num >= 0)
				{
					this.m_arrayPtr[num] |= 1 << bitPosition % 32;
					return;
				}
			}
			else
			{
				int num2 = bitPosition / 32;
				if (num2 < this.m_length && num2 >= 0)
				{
					this.m_array[num2] |= 1 << bitPosition % 32;
				}
			}
		}

		// Token: 0x0600253B RID: 9531 RVA: 0x000AD5E4 File Offset: 0x000AB7E4
		[SecurityCritical]
		internal unsafe bool IsMarked(int bitPosition)
		{
			if (this.useStackAlloc)
			{
				int num = bitPosition / 32;
				return num < this.m_length && num >= 0 && (this.m_arrayPtr[num] & (1 << bitPosition % 32)) != 0;
			}
			int num2 = bitPosition / 32;
			return num2 < this.m_length && num2 >= 0 && (this.m_array[num2] & (1 << bitPosition % 32)) != 0;
		}

		// Token: 0x0600253C RID: 9532 RVA: 0x000AD650 File Offset: 0x000AB850
		internal static int ToIntArrayLength(int n)
		{
			if (n <= 0)
			{
				return 0;
			}
			return (n - 1) / 32 + 1;
		}

		// Token: 0x04002031 RID: 8241
		private const byte MarkedBitFlag = 1;

		// Token: 0x04002032 RID: 8242
		private const byte IntSize = 32;

		// Token: 0x04002033 RID: 8243
		private int m_length;

		// Token: 0x04002034 RID: 8244
		[SecurityCritical]
		private unsafe int* m_arrayPtr;

		// Token: 0x04002035 RID: 8245
		private int[] m_array;

		// Token: 0x04002036 RID: 8246
		private bool useStackAlloc;
	}
}
