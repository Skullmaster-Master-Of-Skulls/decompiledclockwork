using System;

namespace System.Xml
{
	// Token: 0x02000069 RID: 105
	internal class BitStack
	{
		// Token: 0x0600039D RID: 925 RVA: 0x0000E761 File Offset: 0x0000C961
		public BitStack()
		{
			this.curr = 1U;
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0000E770 File Offset: 0x0000C970
		public void PushBit(bool bit)
		{
			if ((this.curr & 2147483648U) != 0U)
			{
				this.PushCurr();
			}
			this.curr = (this.curr << 1) | (bit ? 1U : 0U);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0000E79C File Offset: 0x0000C99C
		public bool PopBit()
		{
			bool flag = (this.curr & 1U) > 0U;
			this.curr >>= 1;
			if (this.curr == 1U)
			{
				this.PopCurr();
			}
			return flag;
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0000E7D3 File Offset: 0x0000C9D3
		public bool PeekBit()
		{
			return (this.curr & 1U) > 0U;
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x0000E7E0 File Offset: 0x0000C9E0
		public bool IsEmpty
		{
			get
			{
				return this.curr == 1U;
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0000E7EC File Offset: 0x0000C9EC
		private void PushCurr()
		{
			if (this.bitStack == null)
			{
				this.bitStack = new uint[16];
			}
			uint[] array = this.bitStack;
			int num = this.stackPos;
			this.stackPos = num + 1;
			array[num] = this.curr;
			this.curr = 1U;
			int num2 = this.bitStack.Length;
			if (this.stackPos >= num2)
			{
				uint[] array2 = new uint[2 * num2];
				Array.Copy(this.bitStack, array2, num2);
				this.bitStack = array2;
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0000E864 File Offset: 0x0000CA64
		private void PopCurr()
		{
			if (this.stackPos > 0)
			{
				uint[] array = this.bitStack;
				int num = this.stackPos - 1;
				this.stackPos = num;
				this.curr = array[num];
			}
		}

		// Token: 0x040001AE RID: 430
		private uint[] bitStack;

		// Token: 0x040001AF RID: 431
		private int stackPos;

		// Token: 0x040001B0 RID: 432
		private uint curr;
	}
}
