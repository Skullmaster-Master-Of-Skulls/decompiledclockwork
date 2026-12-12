using System;
using System.Drawing;
using System.IO;
using System.Text;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x02000B2D RID: 2861
internal class sprὯ : BinaryReader
{
	// Token: 0x06005995 RID: 22933 RVA: 0x00482024 File Offset: 0x00481024
	internal sprὯ(Stream A_0)
		: base(A_0)
	{
	}

	// Token: 0x06005996 RID: 22934 RVA: 0x00482038 File Offset: 0x00481038
	internal int[] ᜀ()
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
		int num = base.ReadInt32();
		return this.ᜄ(num);
	}

	// Token: 0x06005997 RID: 22935 RVA: 0x00482084 File Offset: 0x00481084
	internal int[] ᜄ(int A_0)
	{
		int[] array;
		for (;;)
		{
			if (true)
			{
			}
			array = new int[A_0];
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0065;
				}
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_0059;
				case 1:
					return array;
				case 2:
					if (num >= A_0)
					{
						goto IL_0065;
					}
					array[num] = base.ReadInt32();
					num++;
					num2 = 0;
					continue;
				case 3:
					goto IL_0059;
				}
				break;
				IL_0059:
				num2 = 2;
				continue;
				IL_0065:
				num2 = 1;
			}
		}
		return array;
	}

	// Token: 0x06005998 RID: 22936 RVA: 0x0048211C File Offset: 0x0048111C
	internal int[] ᜆ(int A_0)
	{
		int[] array;
		for (;;)
		{
			array = new int[A_0];
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005D;
				}
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					if (num >= A_0)
					{
						goto IL_005D;
					}
					if (true)
					{
					}
					array[num] = (int)base.ReadInt16();
					num++;
					num2 = 1;
					continue;
				case 1:
					goto IL_0051;
				case 2:
					goto IL_0051;
				case 3:
					return array;
				}
				break;
				IL_0051:
				num2 = 0;
				continue;
				IL_005D:
				num2 = 3;
			}
		}
		return array;
	}

	// Token: 0x06005999 RID: 22937 RVA: 0x004821B4 File Offset: 0x004811B4
	internal float[] ᜉ()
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
		int num = base.ReadInt32();
		return this.ᜇ(num);
	}

	// Token: 0x0600599A RID: 22938 RVA: 0x00482200 File Offset: 0x00481200
	internal float[] ᜇ(int A_0)
	{
		float[] array;
		for (;;)
		{
			array = new float[A_0];
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005D;
				}
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					if (num >= A_0)
					{
						goto IL_005D;
					}
					array[num] = base.ReadSingle();
					num++;
					num2 = 3;
					continue;
				case 1:
					return array;
				case 2:
					goto IL_0051;
				case 3:
					goto IL_0051;
				}
				break;
				IL_0051:
				num2 = 0;
				continue;
				IL_005D:
				if (true)
				{
				}
				num2 = 1;
			}
		}
		return array;
	}

	// Token: 0x0600599B RID: 22939 RVA: 0x00482298 File Offset: 0x00481298
	internal string ᜀ(int A_0)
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
		byte[] array = base.ReadBytes(A_0 * 2);
		return Encoding.Unicode.GetString(array);
	}

	// Token: 0x0600599C RID: 22940 RVA: 0x004822E8 File Offset: 0x004812E8
	internal PointF ᜂ()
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
		int num = base.ReadInt32();
		int num2 = base.ReadInt32();
		return new PointF((float)num, (float)num2);
	}

	// Token: 0x0600599D RID: 22941 RVA: 0x0048233C File Offset: 0x0048133C
	internal PointF ᜃ()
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
		float num = base.ReadSingle();
		float num2 = base.ReadSingle();
		return new PointF(num, num2);
	}

	// Token: 0x0600599E RID: 22942 RVA: 0x0048238C File Offset: 0x0048138C
	internal SizeF ᜅ()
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
		int num = base.ReadInt32();
		int num2 = base.ReadInt32();
		return new SizeF((float)num, (float)num2);
	}

	// Token: 0x0600599F RID: 22943 RVA: 0x004823E0 File Offset: 0x004813E0
	internal RectangleF ᜌ()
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
		int num = this.ReadInt32();
		int num2 = this.ReadInt32();
		int num3 = this.ReadInt32();
		int num4 = this.ReadInt32();
		return RectangleF.FromLTRB((float)Math.Min(num, num3), (float)Math.Min(num2, num4), (float)Math.Max(num, num3), (float)Math.Max(num2, num4));
	}

	// Token: 0x060059A0 RID: 22944 RVA: 0x0048245C File Offset: 0x0048145C
	public RectangleF ᜋ()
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
		return new RectangleF(this.ReadSingle(), this.ReadSingle(), this.ReadSingle(), this.ReadSingle());
	}

	// Token: 0x060059A1 RID: 22945 RVA: 0x004824B4 File Offset: 0x004814B4
	internal spr\u2262 ᜁ()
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
		int num = (int)base.ReadByte();
		int num2 = (int)base.ReadByte();
		int num3 = (int)base.ReadByte();
		base.ReadByte();
		return new spr\u2262(num, num2, num3);
	}

	// Token: 0x060059A2 RID: 22946 RVA: 0x00482514 File Offset: 0x00481514
	internal spr\u2262 ᜄ()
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
		int num = (int)base.ReadByte();
		int num2 = (int)base.ReadByte();
		int num3 = (int)base.ReadByte();
		int num4 = (int)base.ReadByte();
		return new spr\u2262(num4, num3, num2, num);
	}

	// Token: 0x060059A3 RID: 22947 RVA: 0x00482574 File Offset: 0x00481574
	internal PointF[] ᜂ(int A_0)
	{
		PointF[] array;
		for (;;)
		{
			if (true)
			{
			}
			array = new PointF[A_0];
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0065;
				}
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					if (num >= A_0)
					{
						goto IL_0065;
					}
					array[num] = this.ᜃ();
					num++;
					num2 = 1;
					continue;
				case 1:
					goto IL_0059;
				case 2:
					goto IL_0059;
				case 3:
					return array;
				}
				break;
				IL_0059:
				num2 = 0;
				continue;
				IL_0065:
				num2 = 3;
			}
		}
		return array;
	}

	// Token: 0x060059A4 RID: 22948 RVA: 0x00482614 File Offset: 0x00481614
	internal PointF[] ᜇ()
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
		int num = base.ReadInt32();
		return this.ᜅ(num);
	}

	// Token: 0x060059A5 RID: 22949 RVA: 0x00482660 File Offset: 0x00481660
	internal PointF[] ᜅ(int A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			PointF[] array;
			for (;;)
			{
				IL_002F:
				array = new PointF[A_0];
				int num = 0;
				for (;;)
				{
					IL_0038:
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return array;
						case 1:
							goto IL_0069;
						case 2:
						{
							if (num >= A_0)
							{
								num2 = 0;
								continue;
							}
							int num3 = base.ReadInt32();
							int num4 = base.ReadInt32();
							array[num] = new PointF((float)num3, (float)num4);
							num++;
							num2 = 1;
							continue;
						}
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0038;
							default:
								if (false)
								{
								}
								goto IL_0069;
							}
							break;
						}
						goto IL_002F;
						IL_0069:
						num2 = 2;
					}
				}
			}
			return array;
		}
		}
	}

	// Token: 0x060059A6 RID: 22950 RVA: 0x00482724 File Offset: 0x00481724
	internal PointF[] ᜊ()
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
		int num = base.ReadInt32();
		return this.ᜁ(num);
	}

	// Token: 0x060059A7 RID: 22951 RVA: 0x00482770 File Offset: 0x00481770
	internal PointF[] ᜁ(int A_0)
	{
		switch (0)
		{
		default:
		{
			PointF[] array;
			for (;;)
			{
				IL_0027:
				array = new PointF[A_0];
				int num = 0;
				for (;;)
				{
					IL_0030:
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0030;
							default:
								if (false)
								{
								}
								goto IL_0069;
							}
							break;
						case 1:
							goto IL_0069;
						case 2:
						{
							if (num >= A_0)
							{
								num2 = 3;
								continue;
							}
							int num3 = (int)base.ReadInt16();
							int num4 = (int)base.ReadInt16();
							array[num] = new PointF((float)num3, (float)num4);
							num++;
							num2 = 1;
							continue;
						}
						case 3:
							return array;
						}
						goto IL_0027;
						IL_0069:
						num2 = 2;
					}
				}
			}
			return array;
		}
		}
	}

	// Token: 0x060059A8 RID: 22952 RVA: 0x00482834 File Offset: 0x00481834
	internal PointF[][] ᜍ()
	{
		switch (0)
		{
		default:
		{
			PointF[][] array;
			for (;;)
			{
				IL_0027:
				int num = base.ReadInt32();
				base.ReadInt32();
				array = new PointF[num][];
				int[] array2 = this.ᜄ(num);
				int num2 = 0;
				for (;;)
				{
					IL_0046:
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0046;
							default:
								if (false)
								{
								}
								goto IL_0077;
							}
							break;
						case 1:
							goto IL_008D;
						case 2:
							goto IL_0077;
						case 3:
							if (num2 >= num)
							{
								num3 = 1;
								continue;
							}
							array[num2] = this.ᜅ(array2[num2]);
							num2++;
							num3 = 2;
							continue;
						}
						goto IL_0027;
						IL_0077:
						num3 = 3;
					}
				}
			}
			IL_008D:
			if (true)
			{
			}
			return array;
		}
		}
	}

	// Token: 0x060059A9 RID: 22953 RVA: 0x004828F8 File Offset: 0x004818F8
	internal PointF[][] ᜆ()
	{
		switch (0)
		{
		default:
		{
			PointF[][] array;
			for (;;)
			{
				IL_002F:
				int num = base.ReadInt32();
				base.ReadInt32();
				array = new PointF[num][];
				int[] array2 = this.ᜄ(num);
				int num2 = 0;
				for (;;)
				{
					IL_004E:
					int num3 = 1;
					for (;;)
					{
						if (true)
						{
						}
						switch (num3)
						{
						case 0:
							if (num2 >= num)
							{
								num3 = 3;
								continue;
							}
							array[num2] = this.ᜁ(array2[num2]);
							num2++;
							num3 = 2;
							continue;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_004E;
							default:
								if (false)
								{
								}
								goto IL_007F;
							}
							break;
						case 2:
							goto IL_007F;
						case 3:
							return array;
						}
						goto IL_002F;
						IL_007F:
						num3 = 0;
					}
				}
			}
			return array;
		}
		}
	}

	// Token: 0x060059AA RID: 22954 RVA: 0x004829C0 File Offset: 0x004819C0
	internal spr\u25FD ᜈ()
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
		float num = this.ReadSingle();
		float num2 = this.ReadSingle();
		float num3 = this.ReadSingle();
		float num4 = this.ReadSingle();
		float num5 = this.ReadSingle();
		float num6 = this.ReadSingle();
		return new spr\u25FD(num, num2, num3, num4, num5, num6);
	}

	// Token: 0x060059AB RID: 22955 RVA: 0x00482A34 File Offset: 0x00481A34
	internal GdiPolyPointType[] ᜃ(int A_0)
	{
		GdiPolyPointType[] array;
		for (;;)
		{
			array = new GdiPolyPointType[A_0];
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_002B;
				case 1:
					goto IL_0029;
				case 2:
					if (num >= A_0)
					{
						num2 = 3;
						continue;
					}
					array[num] = (GdiPolyPointType)base.ReadByte();
					num++;
					num2 = 0;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0029;
					}
					goto Block_2;
				}
				break;
				IL_002B:
				num2 = 2;
				continue;
				IL_0029:
				goto IL_002B;
			}
		}
		Block_2:
		if (true)
		{
		}
		if (false)
		{
		}
		return array;
	}

	// Token: 0x060059AC RID: 22956 RVA: 0x00482AC8 File Offset: 0x00481AC8
	internal spr\u2050 ᜎ()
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
		int num = this.ReadInt32();
		int num2 = this.ReadInt32();
		int num3 = this.ReadInt32();
		int num4 = this.ReadInt32();
		return new spr\u2050(num, num2, num3, num4);
	}
}
