using System;
using System.IO;
using System.Text;

// Token: 0x02000C8E RID: 3214
internal class sprᤁ
{
	// Token: 0x060063EE RID: 25582 RVA: 0x004F4474 File Offset: 0x004F3474
	private sprᤁ()
	{
	}

	// Token: 0x060063EF RID: 25583 RVA: 0x004F4488 File Offset: 0x004F3488
	internal static spr\u2094 ᜀ(Stream A_0, int A_1, uint A_2, int A_3)
	{
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream;
			for (;;)
			{
				memoryStream = new MemoryStream();
				byte[] array = new byte[512];
				A_0.Position = 76L;
				int num = Math.Min(A_1, 109) * 4;
				A_0.Read(array, 0, num);
				memoryStream.Write(array, 0, num);
				uint num2 = A_2;
				int num3 = 0;
				if (true)
				{
				}
				int num4 = 0;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_007F;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007F;
						default:
							goto IL_0115;
						}
						break;
					case 2:
						goto IL_0081;
					case 3:
					{
						if (num3 >= A_3)
						{
							num4 = 1;
							continue;
						}
						A_0.Position = sprᢧ.ᜀ(num2, true);
						A_0.Read(array, 0, 512);
						int num5 = 508;
						memoryStream.Write(array, 0, num5);
						num2 = (uint)((int)array[num5] | ((int)array[num5 + 1] << 8) | ((int)array[num5 + 2] << 16) | ((int)array[num5 + 3] << 24));
						num3++;
						num4 = 2;
						continue;
					}
					}
					break;
					IL_0081:
					num4 = 3;
					continue;
					IL_007F:
					goto IL_0081;
				}
			}
			IL_0115:
			if (false)
			{
			}
			return new spr\u2094(memoryStream);
		}
		}
	}

	// Token: 0x060063F0 RID: 25584 RVA: 0x004F45B8 File Offset: 0x004F35B8
	internal static void ᜀ(Stream A_0, uint A_1, int A_2, sprᦆ A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				uint num = A_1;
				BinaryWriter binaryWriter = new BinaryWriter(A_0, Encoding.Unicode);
				long position = A_0.Position;
				A_0.Position = 76L;
				int num2 = Math.Min(A_2, 109);
				int num3 = 0;
				int num4 = 8;
				for (;;)
				{
					int num5;
					int num7;
					int num8;
					switch (num4)
					{
					case 0:
						if (true)
						{
						}
						if (num5 > 0)
						{
							num4 = 10;
							continue;
						}
						goto IL_0281;
					case 1:
						goto IL_0143;
					case 2:
						goto IL_011E;
					case 3:
						goto IL_00B9;
					case 4:
					{
						uint num6 = sprᢧ.ᜀ(A_0.Position, true) + 1U;
						binaryWriter.Write(num6);
						num4 = 12;
						continue;
					}
					case 5:
						goto IL_011E;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_012A;
						default:
							if (false)
							{
							}
							sprᢧ.ᜀ(binaryWriter);
							A_0.Position = position;
							num5 = A_2 - num2;
							num4 = 0;
							continue;
						}
						break;
					case 7:
						return;
					case 8:
						goto IL_0143;
					case 9:
						if (num7 >= num8)
						{
							num4 = 11;
							continue;
						}
						binaryWriter.Write(num);
						num += 1U;
						num7++;
						num4 = 14;
						continue;
					case 10:
						A_3.ᜍ = sprᢧ.ᜀ(A_0.Position, true);
						A_3.ᜅ = 0;
						num4 = 2;
						continue;
					case 11:
						sprᢧ.ᜀ(binaryWriter);
						num5 -= num8;
						A_3.ᜅ++;
						A_0.Position -= 4L;
						num4 = 15;
						continue;
					case 12:
						goto IL_011E;
					case 13:
						goto IL_012A;
					case 14:
						goto IL_00B9;
					case 15:
						if (num5 > 0)
						{
							num4 = 4;
							continue;
						}
						binaryWriter.Write(4294967294U);
						num4 = 5;
						continue;
					case 16:
						if (num3 >= num2)
						{
							num4 = 6;
							continue;
						}
						binaryWriter.Write(num);
						num += 1U;
						num3++;
						num4 = 1;
						continue;
					}
					break;
					IL_00B9:
					num4 = 9;
					continue;
					IL_011E:
					num4 = 13;
					continue;
					IL_012A:
					if (num5 <= 0)
					{
						num4 = 7;
						continue;
					}
					num8 = Math.Min(num5, 127);
					num7 = 0;
					num4 = 3;
					continue;
					IL_0143:
					num4 = 16;
				}
			}
			return;
			IL_0281:
			A_3.ᜍ = 4294967294U;
			A_3.ᜅ = 0;
			return;
		}
	}
}
