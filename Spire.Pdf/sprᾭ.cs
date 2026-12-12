using System;
using System.Runtime.InteropServices;

// Token: 0x02000627 RID: 1575
internal class spr\u1FAD
{
	// Token: 0x06002D41 RID: 11585 RVA: 0x0022E3A4 File Offset: 0x0022D3A4
	private spr\u1FAD()
	{
	}

	// Token: 0x06002D42 RID: 11586
	[DllImport("Usp10.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	internal static extern uint ScriptItemize(string A_0, int A_1, int A_2, ref spr\u1FAD.ᜄ A_3, ref spr\u1FAD.ᜁ A_4, ref spr\u1FAD.ᜅ A_5, ref int A_6);

	// Token: 0x06002D43 RID: 11587
	[DllImport("Usp10.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	internal static extern uint ScriptItemize(string A_0, int A_1, int A_2, ref spr\u1FAD.ᜄ A_3, ref spr\u1FAD.ᜁ A_4, spr\u1FAD.ᜅ A_5, ref int A_6);

	// Token: 0x06002D44 RID: 11588
	[DllImport("Usp10.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	internal static extern uint ScriptShape(IntPtr A_0, ref IntPtr A_1, string A_2, int A_3, int A_4, ref spr\u1FAD.ᜃ A_5, ref ushort A_6, ref ushort A_7, ref spr\u1FAD.ᜂ A_8, ref int A_9);

	// Token: 0x06002D45 RID: 11589
	[DllImport("Usp10.dll")]
	internal static extern uint ScriptLayout(int A_0, ref byte A_1, ref int A_2, ref int A_3);

	// Token: 0x06002D46 RID: 11590
	[DllImport("Usp10.dll")]
	internal static extern uint ScriptPlace(IntPtr A_0, ref IntPtr A_1, ref ushort A_2, int A_3, ref spr\u1FAD.ᜂ A_4, ref spr\u1FAD.ᜃ A_5, ref int A_6, ref spr\u1FAD.ᜀ A_7, ref spr\u20DD A_8);

	// Token: 0x06002D47 RID: 11591 RVA: 0x0022E3B8 File Offset: 0x0022D3B8
	public static int ᜀ(int A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = 0;
				int i = A_1;
				int num2 = A_1 + A_2;
				if (true)
				{
				}
				int num3 = 1;
				for (;;)
				{
					IL_0010:
					switch (num3)
					{
					case 0:
						return num;
					case 1:
						goto IL_004C;
					case 2:
						while (i < num2)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
							{
								if (false)
								{
								}
								int num4 = (int)Math.Pow(2.0, (double)i);
								int num5 = A_0 & num4;
								num |= num5;
								i++;
								num3 = 3;
								goto IL_0010;
							}
							}
						}
						num3 = 0;
						continue;
					case 3:
						goto IL_004C;
					}
					break;
					IL_004C:
					num3 = 2;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x040023A6 RID: 9126
	public const int ᜀ = 0;

	// Token: 0x040023A7 RID: 9127
	public const uint ᜁ = 2147942414U;

	// Token: 0x040023A8 RID: 9128
	public const int ᜂ = 16;

	// Token: 0x040023A9 RID: 9129
	public const uint ᜃ = 2147746304U;

	// Token: 0x040023AA RID: 9130
	public const uint ᜄ = 0U;

	// Token: 0x040023AB RID: 9131
	public const ushort ᜅ = 64512;

	// Token: 0x040023AC RID: 9132
	public const ushort ᜆ = 1;

	// Token: 0x02000628 RID: 1576
	internal struct ᜁ
	{
		// Token: 0x040023AD RID: 9133
		public ushort ᜀ;
	}

	// Token: 0x02000629 RID: 1577
	internal struct ᜅ
	{
		// Token: 0x040023AE RID: 9134
		public int ᜀ;

		// Token: 0x040023AF RID: 9135
		public spr\u1FAD.ᜃ ᜁ;
	}

	// Token: 0x0200062A RID: 1578
	internal struct ᜃ
	{
		// Token: 0x040023B0 RID: 9136
		public ushort ᜀ;

		// Token: 0x040023B1 RID: 9137
		public spr\u1FAD.ᜁ ᜁ;
	}

	// Token: 0x0200062B RID: 1579
	internal struct ᜄ
	{
		// Token: 0x040023B2 RID: 9138
		public int ᜀ;
	}

	// Token: 0x0200062C RID: 1580
	internal struct ᜂ
	{
		// Token: 0x040023B3 RID: 9139
		public ushort ᜀ;
	}

	// Token: 0x0200062D RID: 1581
	internal struct ᜀ
	{
		// Token: 0x040023B4 RID: 9140
		public int ᜀ;

		// Token: 0x040023B5 RID: 9141
		public int ᜁ;
	}
}
