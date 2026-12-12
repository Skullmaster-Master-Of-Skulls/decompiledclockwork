using System;
using System.IO;

namespace Spire.Pdf.General.Render.Decode
{
	// Token: 0x02000030 RID: 48
	public class RunLengthDecode
	{
		// Token: 0x0600019F RID: 415 RVA: 0x00066314 File Offset: 0x00065314
		private RunLengthDecode(byte[] A_0)
		{
			this.ᜁ = A_0;
			this.ᜂ = 0;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00066338 File Offset: 0x00065338
		private byte[] ᜀ()
		{
			switch (0)
			{
			default:
			{
				MemoryStream memoryStream;
				for (;;)
				{
					spr\u1AFE.ᜀ(ref this.ᜂ);
					memoryStream = new MemoryStream();
					byte b = 0;
					byte[] array = new byte[128];
					int num = 5;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							int num2;
							if (num2 >= 257 - (int)(b & 255))
							{
								num = 15;
								continue;
							}
							byte b2;
							memoryStream.WriteByte(b2);
							num2++;
							num = 14;
							continue;
						}
						case 1:
							num = 3;
							continue;
						case 2:
							if ((b = spr\u1AFE.ᜀ(this.ᜁ, ref this.ᜂ)) != 255)
							{
								num = 9;
								continue;
							}
							goto IL_0204;
						case 3:
							goto IL_00EC;
						case 4:
						{
							if (b <= 127)
							{
								num = 6;
								continue;
							}
							byte b2 = spr\u1AFE.ᜀ(this.ᜁ, ref this.ᜂ);
							int num2 = 0;
							num = 7;
							continue;
						}
						case 5:
							goto IL_00EC;
						case 6:
						{
							int num3 = (int)(b + 1);
							num = 8;
							continue;
						}
						case 7:
							if (true)
							{
							}
							goto IL_0080;
						case 8:
							goto IL_01AF;
						case 9:
							num = 10;
							continue;
						case 10:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01F1;
							default:
								if (false)
								{
								}
								if (b == 128)
								{
									num = 13;
									continue;
								}
								num = 4;
								continue;
							}
							break;
						case 11:
							goto IL_01F1;
						case 12:
						{
							int num3;
							if (num3 <= 0)
							{
								num = 1;
								continue;
							}
							Array.Copy(this.ᜁ, 0, array, 0, num3);
							memoryStream.Write(array, 0, num3);
							num = 11;
							continue;
						}
						case 13:
							goto IL_01AD;
						case 14:
							goto IL_0080;
						case 15:
							goto IL_00EC;
						}
						break;
						IL_0080:
						num = 0;
						continue;
						IL_00EC:
						num = 2;
						continue;
						IL_01AF:
						num = 12;
						continue;
						IL_01F1:
						goto IL_01AF;
					}
				}
				IL_01AD:
				IL_0204:
				return memoryStream.ToArray();
			}
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00066550 File Offset: 0x00065550
		internal static byte[] ᜀ(byte[] A_0, spr\u23E2 A_1)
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
			RunLengthDecode runLengthDecode = new RunLengthDecode(A_0);
			return runLengthDecode.ᜀ();
		}

		// Token: 0x04000207 RID: 519
		private const int ᜀ = 128;

		// Token: 0x04000208 RID: 520
		private byte[] \u2460\u00A0\u0093\u009D;

		// Token: 0x04000209 RID: 521
		private byte \u25D8\u0096\u009C\u009A;

		// Token: 0x0400020A RID: 522
		private string[] \u25D9\u0087\u00AD\u00AE;

		// Token: 0x0400020B RID: 523
		private float \u25D8\u0086\u0096\u00A5;

		// Token: 0x0400020C RID: 524
		private byte[] ᜁ;

		// Token: 0x0400020D RID: 525
		private int ᜂ;
	}
}
