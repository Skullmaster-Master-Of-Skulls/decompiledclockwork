using System;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util
{
	// Token: 0x02000CF5 RID: 3317
	public class MsgPrinter
	{
		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x060064A8 RID: 25768 RVA: 0x005033B8 File Offset: 0x005023B8
		// (set) Token: 0x060064A9 RID: 25769 RVA: 0x005033FC File Offset: 0x005023FC
		public virtual int LineWidth
		{
			get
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
				return this.lw;
			}
			set
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (value >= 1)
					{
						this.lw = value;
						return;
					}
					break;
				}
				throw new ArgumentException();
			}
		}

		// Token: 0x060064AA RID: 25770 RVA: 0x0050344C File Offset: 0x0050244C
		public MsgPrinter(int linewidth)
		{
			this.lw = linewidth;
		}

		// Token: 0x060064AB RID: 25771 RVA: 0x00503468 File Offset: 0x00502468
		public virtual void print(StreamWriter out_Renamed, int flind, int ind, string msg)
		{
			int num = 11;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					int num5 = this.lw - flind;
					int num6 = flind;
					int num7 = 21;
					for (;;)
					{
						switch (num7)
						{
						case 0:
							num7 = 9;
							continue;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								if (num3 != -2)
								{
									num7 = 3;
									continue;
								}
								break;
							}
							num7 = 12;
							continue;
						case 2:
							goto IL_01A5;
						case 3:
						{
							if (num5 > num3 - num4)
							{
								num7 = 4;
								continue;
							}
							int num8 = 0;
							num7 = 13;
							continue;
						}
						case 4:
							num5 -= num3 - num4;
							num4 = num3;
							num7 = 8;
							continue;
						case 5:
							goto IL_02DB;
						case 6:
						{
							int num8 = 0;
							num7 = 23;
							continue;
						}
						case 7:
							goto IL_01F3;
						case 8:
							goto IL_01A5;
						case 9:
							if (num2 == num4)
							{
								num7 = 22;
								continue;
							}
							out_Renamed.WriteLine(msg.Substring(num2, num4 - num2));
							num7 = 20;
							continue;
						case 10:
						{
							int num8;
							if (num8 >= num6)
							{
								num7 = 26;
								continue;
							}
							out_Renamed.Write(PdfNamedAction.b("ꦈ", num));
							num8++;
							num7 = 27;
							continue;
						}
						case 11:
							goto IL_0338;
						case 12:
						{
							int num8 = 0;
							num7 = 5;
							continue;
						}
						case 13:
							goto IL_01F3;
						case 14:
							goto IL_0338;
						case 15:
							if (this.ᜀ(msg, num4) == msg.Length)
							{
								num7 = 30;
								continue;
							}
							goto IL_00C6;
						case 16:
						{
							int num8;
							if (num8 >= num6)
							{
								num7 = 0;
								continue;
							}
							out_Renamed.Write(PdfNamedAction.b("ꦈ", num));
							num8++;
							num7 = 7;
							continue;
						}
						case 17:
							return;
						case 18:
							if (true)
							{
							}
							if (num4 != num2)
							{
								num7 = 6;
								continue;
							}
							return;
						case 19:
							if (num2 != -1)
							{
								num7 = 2;
								continue;
							}
							goto IL_0338;
						case 20:
							goto IL_00C6;
						case 21:
							goto IL_01A5;
						case 22:
							out_Renamed.WriteLine(msg.Substring(num2, num3 - num2));
							num4 = num3;
							num7 = 31;
							continue;
						case 23:
							goto IL_01D3;
						case 24:
							out_Renamed.WriteLine(msg.Substring(num2, num4 - num2));
							num7 = 17;
							continue;
						case 25:
							goto IL_01D3;
						case 26:
							out_Renamed.WriteLine(msg.Substring(num2, num4 - num2));
							num7 = 15;
							continue;
						case 27:
							goto IL_02DB;
						case 28:
							if ((num3 = this.ᜁ(msg, num4)) == -1)
							{
								num7 = 11;
								continue;
							}
							num7 = 1;
							continue;
						case 29:
						{
							int num8;
							if (num8 >= num6)
							{
								num7 = 24;
								continue;
							}
							out_Renamed.Write(PdfNamedAction.b("ꦈ", num));
							num8++;
							num7 = 25;
							continue;
						}
						case 30:
							out_Renamed.WriteLine("");
							num2 = num4;
							num7 = 14;
							continue;
						case 31:
							goto IL_00C6;
						}
						break;
						IL_00C6:
						num6 = ind;
						num5 = this.lw - ind;
						num2 = this.ᜀ(msg, num4);
						num4 = num2;
						num7 = 19;
						continue;
						IL_01A5:
						num7 = 28;
						continue;
						IL_01D3:
						num7 = 29;
						continue;
						IL_01F3:
						num7 = 16;
						continue;
						IL_02DB:
						num7 = 10;
						continue;
						IL_0338:
						num7 = 18;
					}
				}
				return;
			}
		}

		// Token: 0x060064AC RID: 25772 RVA: 0x00503868 File Offset: 0x00502868
		private int ᜁ(string A_0, int A_1)
		{
			for (;;)
			{
				int length = A_0.Length;
				char c = '\0';
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0080;
					case 1:
						goto IL_0080;
					case 2:
						if (char.IsWhiteSpace(A_0[A_1]))
						{
							num = 3;
							continue;
						}
						A_1++;
						num = 14;
						continue;
					case 3:
						goto IL_0113;
					case 4:
						num = 2;
						continue;
					case 5:
						return -2;
					case 6:
						num = 10;
						continue;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AC;
						default:
							goto IL_0075;
						}
						break;
					case 8:
						if (c == '\n')
						{
							num = 5;
							continue;
						}
						num = 12;
						continue;
					case 9:
						if (A_1 < length)
						{
							num = 4;
							continue;
						}
						return A_1;
					case 10:
						if ((c = A_0[A_1]) != '\n')
						{
							num = 16;
							continue;
						}
						goto IL_0118;
					case 11:
						if (A_1 < length)
						{
							num = 6;
							continue;
						}
						goto IL_0118;
					case 12:
						if (true)
						{
						}
						if (A_1 >= length)
						{
							num = 7;
							continue;
						}
						goto IL_00AC;
					case 13:
						goto IL_0118;
					case 14:
						goto IL_00AC;
					case 15:
						if (!char.IsWhiteSpace(c))
						{
							num = 13;
							continue;
						}
						A_1++;
						num = 0;
						continue;
					case 16:
						num = 15;
						continue;
					}
					break;
					IL_0080:
					num = 11;
					continue;
					IL_00AC:
					num = 9;
					continue;
					IL_0118:
					num = 8;
				}
			}
			IL_0075:
			if (false)
			{
			}
			return -1;
			IL_0113:
			return A_1;
		}

		// Token: 0x060064AD RID: 25773 RVA: 0x00503A24 File Offset: 0x00502A24
		private int ᜀ(string A_0, int A_1)
		{
			for (;;)
			{
				int length = A_0.Length;
				char c = '\0';
				int num = 6;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 8;
						continue;
					case 1:
						if (true)
						{
						}
						if (!char.IsWhiteSpace(c))
						{
							num = 4;
							continue;
						}
						A_1++;
						num = 3;
						continue;
					case 2:
						if (A_1 >= length)
						{
							num = 10;
							continue;
						}
						num = 5;
						continue;
					case 3:
						goto IL_006D;
					case 4:
						goto IL_0057;
					case 5:
						if (c == '\n')
						{
							num = 7;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0053;
						default:
							goto IL_011F;
						}
						break;
					case 6:
						goto IL_0053;
					case 7:
						goto IL_00B4;
					case 8:
						if ((c = A_0[A_1]) != '\n')
						{
							num = 9;
							continue;
						}
						goto IL_0057;
					case 9:
						num = 1;
						continue;
					case 10:
						return -1;
					case 11:
						if (A_1 < length)
						{
							num = 0;
							continue;
						}
						goto IL_0057;
					}
					break;
					IL_0057:
					num = 2;
					continue;
					IL_006D:
					num = 11;
					continue;
					IL_0053:
					goto IL_006D;
				}
			}
			return -1;
			IL_00B4:
			return A_1 + 1;
			IL_011F:
			if (false)
			{
			}
			return A_1;
		}

		// Token: 0x04004ACB RID: 19147
		private const int ᜀ = -2;

		// Token: 0x04004ACC RID: 19148
		private const int ᜁ = -1;

		// Token: 0x04004ACD RID: 19149
		private float \u25D9\u00A5\u00B0\u00AC;

		// Token: 0x04004ACE RID: 19150
		private long \u25D8\u0098\u00B0\u0080;

		// Token: 0x04004ACF RID: 19151
		public int lw;
	}
}
