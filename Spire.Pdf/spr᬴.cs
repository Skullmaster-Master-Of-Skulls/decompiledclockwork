using System;
using System.Drawing;
using System.IO;
using System.Text;

// Token: 0x02000550 RID: 1360
internal class spr\u1B34 : BinaryReader
{
	// Token: 0x06002517 RID: 9495 RVA: 0x001CA194 File Offset: 0x001C9194
	internal spr\u1B34(Stream A_0)
		: base(A_0)
	{
	}

	// Token: 0x06002518 RID: 9496 RVA: 0x001CA1A8 File Offset: 0x001C91A8
	internal int[] ᜄ()
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		ushort num = base.ReadUInt16();
		return this.ᜀ((int)num);
	}

	// Token: 0x06002519 RID: 9497 RVA: 0x001CA1F4 File Offset: 0x001C91F4
	internal int[] ᜀ(int A_0)
	{
		int num;
		int num2;
		int[] array;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0061:
			if (num >= A_0)
			{
				num2 = 1;
			}
			else
			{
				array[num] = (int)base.ReadInt16();
				num++;
				num2 = 0;
			}
			break;
		default:
			if (false)
			{
			}
			goto IL_0034;
		}
		for (;;)
		{
			IL_001E:
			switch (num2)
			{
			case 0:
				goto IL_0059;
			case 1:
				return array;
			case 2:
				goto IL_0059;
			case 3:
				goto IL_0061;
			}
			goto IL_0034;
			IL_0059:
			num2 = 3;
		}
		return array;
		IL_0034:
		if (true)
		{
		}
		array = new int[A_0];
		num = 0;
		num2 = 2;
		goto IL_001E;
	}

	// Token: 0x0600251A RID: 9498 RVA: 0x001CA288 File Offset: 0x001C9288
	internal int[] ᜂ(int A_0)
	{
		int num;
		int num2;
		int[] array;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0059:
			if (num >= A_0)
			{
				num2 = 0;
			}
			else
			{
				if (true)
				{
				}
				array[num] = (int)base.ReadInt16();
				num++;
				num2 = 3;
			}
			break;
		default:
			if (false)
			{
			}
			goto IL_0034;
		}
		for (;;)
		{
			IL_001E:
			switch (num2)
			{
			case 0:
				return array;
			case 1:
				goto IL_0059;
			case 2:
				goto IL_0051;
			case 3:
				goto IL_0051;
			}
			goto IL_0034;
			IL_0051:
			num2 = 1;
		}
		return array;
		IL_0034:
		array = new int[A_0];
		num = 0;
		num2 = 2;
		goto IL_001E;
	}

	// Token: 0x0600251B RID: 9499 RVA: 0x001CA31C File Offset: 0x001C931C
	internal string ᜀ(int A_0, Encoding A_1)
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		byte[] array = base.ReadBytes(A_0);
		return A_1.GetString(array);
	}

	// Token: 0x0600251C RID: 9500 RVA: 0x001CA368 File Offset: 0x001C9368
	internal PointF ᜊ()
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		short num = base.ReadInt16();
		short num2 = base.ReadInt16();
		return new PointF((float)num2, (float)num);
	}

	// Token: 0x0600251D RID: 9501 RVA: 0x001CA3BC File Offset: 0x001C93BC
	internal Point ᜈ()
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		short num = base.ReadInt16();
		short num2 = base.ReadInt16();
		return new Point((int)num2, (int)num);
	}

	// Token: 0x0600251E RID: 9502 RVA: 0x001CA40C File Offset: 0x001C940C
	internal SizeF ᜀ()
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		short num = base.ReadInt16();
		short num2 = base.ReadInt16();
		return new SizeF((float)num2, (float)num);
	}

	// Token: 0x0600251F RID: 9503 RVA: 0x001CA460 File Offset: 0x001C9460
	internal RectangleF ᜆ()
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		int[] array = this.ᜀ(4);
		return RectangleF.FromLTRB((float)array[0], (float)array[1], (float)array[2], (float)array[3]);
	}

	// Token: 0x06002520 RID: 9504 RVA: 0x001CA4B8 File Offset: 0x001C94B8
	internal RectangleF ᜇ()
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		int[] array = this.ᜀ(4);
		return RectangleF.FromLTRB((float)array[3], (float)array[2], (float)array[1], (float)array[0]);
	}

	// Token: 0x06002521 RID: 9505 RVA: 0x001CA510 File Offset: 0x001C9510
	internal RectangleF ᜃ()
	{
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		int[] array = this.ᜀ(4);
		return new RectangleF((float)array[3], (float)array[2], (float)array[1], (float)array[0]);
	}

	// Token: 0x06002522 RID: 9506 RVA: 0x001CA568 File Offset: 0x001C9568
	internal spr\u2262 ᜉ()
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		int num = (int)base.ReadByte();
		int num2 = (int)base.ReadByte();
		int num3 = (int)base.ReadByte();
		base.ReadByte();
		return new spr\u2262(num, num2, num3);
	}

	// Token: 0x06002523 RID: 9507 RVA: 0x001CA5C8 File Offset: 0x001C95C8
	internal PointF[] ᜁ()
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		ushort num = base.ReadUInt16();
		return this.ᜁ((int)num);
	}

	// Token: 0x06002524 RID: 9508 RVA: 0x001CA614 File Offset: 0x001C9614
	internal PointF[] ᜁ(int A_0)
	{
		PointF[] array;
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
				for (;;)
				{
					array = new PointF[A_0];
					int num = 0;
					if (true)
					{
					}
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0043;
						case 1:
							return array;
						case 2:
							goto IL_0043;
						case 3:
						{
							if (num >= A_0)
							{
								num2 = 1;
								continue;
							}
							int num3 = (int)base.ReadInt16();
							int num4 = (int)base.ReadInt16();
							array[num] = new PointF((float)num3, (float)num4);
							num++;
							num2 = 0;
							continue;
						}
						}
						break;
						IL_0043:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						}
						if (false)
						{
						}
						num2 = 3;
					}
				}
				break;
			}
		}
		return array;
	}

	// Token: 0x06002525 RID: 9509 RVA: 0x001CA6D8 File Offset: 0x001C96D8
	internal PointF[][] ᜂ()
	{
		PointF[][] array;
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
				for (;;)
				{
					ushort num = base.ReadUInt16();
					array = new PointF[(int)num][];
					int[] array2 = this.ᜀ((int)num);
					int num2 = 0;
					if (true)
					{
					}
					int num3 = 2;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_0052;
						case 1:
							return array;
						case 2:
							goto IL_0052;
						case 3:
							if (num2 >= (int)num)
							{
								num3 = 1;
								continue;
							}
							array[num2] = this.ᜁ(array2[num2]);
							num2++;
							num3 = 0;
							continue;
						}
						break;
						IL_0052:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						}
						if (false)
						{
						}
						num3 = 3;
					}
				}
				break;
			}
		}
		return array;
	}

	// Token: 0x06002526 RID: 9510 RVA: 0x001CA794 File Offset: 0x001C9794
	internal spr\u2050 ᜅ()
	{
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		int num = (int)this.ReadInt16();
		int num2 = (int)this.ReadInt16();
		int num3 = (int)this.ReadInt16();
		int num4 = (int)this.ReadInt16();
		return new spr\u2050(num, num2, num3, num4);
	}
}
