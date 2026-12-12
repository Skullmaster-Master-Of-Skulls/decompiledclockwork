using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000582 RID: 1410
internal class spr\u1FCD
{
	// Token: 0x06002754 RID: 10068 RVA: 0x001E1474 File Offset: 0x001E0474
	private spr\u1FCD(Guid A_0)
	{
		this.ᜎ = Guid.Empty;
		base..ctor();
		this.ᜎ = A_0;
		this.ᜍ = new sprᲇ();
	}

	// Token: 0x06002755 RID: 10069 RVA: 0x001E14A4 File Offset: 0x001E04A4
	public spr\u1FCD(Guid A_0, int A_1)
	{
		int num = 2;
		this..ctor(A_0);
		if (A_1 <= 0)
		{
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue37f\ued81\ue083\ue385\ud887\ueb89\ueb8b\ueb8d", num));
		}
		this.ᜌ = A_1;
	}

	// Token: 0x06002756 RID: 10070 RVA: 0x001E14E4 File Offset: 0x001E04E4
	public spr\u1FCD(Guid A_0, BinaryReader A_1)
		: this(A_0)
	{
		long position = A_1.BaseStream.Position;
		A_1.ReadInt32();
		int num = A_1.ReadInt32();
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < num; i++)
		{
			arrayList.Add(new spr\u1AC2(A_1));
		}
		this.ᜌ = 1252;
		int num2 = spr\u1FCD.ᜀ(arrayList, 1);
		if (num2 != -1)
		{
			A_1.BaseStream.Position = position + (long)num2;
			object obj = spr\u1FCD.ᜄ(A_1, 0);
			if (obj is short)
			{
				short num3 = (short)obj;
				this.ᜌ = (int)num3 & 65535;
			}
		}
		Hashtable hashtable = new Hashtable();
		int num4 = spr\u1FCD.ᜀ(arrayList, 0);
		if (num4 != -1)
		{
			A_1.BaseStream.Position = position + (long)num4;
			spr\u1FCD.ᜀ(A_1, hashtable, this.ᜌ);
		}
		for (int j = 0; j < arrayList.Count; j++)
		{
			spr\u1AC2 spr_u1AC = (spr\u1AC2)arrayList[j];
			long num5 = (long)spr_u1AC.ᜀ & 268435455L;
			if (num5 >= 2L && num5 <= 2147483647L)
			{
				A_1.BaseStream.Position = position + (long)spr_u1AC.ᜁ;
				object obj2 = spr\u1FCD.ᜄ(A_1, this.ᜌ);
				if (obj2 != null)
				{
					string text = (string)hashtable[spr_u1AC.ᜀ];
					this.ᜍ.ᜀ(new sprᨩ(spr_u1AC.ᜀ, text, obj2));
				}
			}
		}
	}

	// Token: 0x06002757 RID: 10071 RVA: 0x001E1698 File Offset: 0x001E0698
	public sprᲇ ᜂ()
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
		return this.ᜍ;
	}

	// Token: 0x06002758 RID: 10072 RVA: 0x001E16DC File Offset: 0x001E06DC
	public Guid ᜁ()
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
		return this.ᜎ;
	}

	// Token: 0x06002759 RID: 10073 RVA: 0x001E1720 File Offset: 0x001E0720
	public int ᜃ()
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
		return this.ᜌ;
	}

	// Token: 0x0600275A RID: 10074 RVA: 0x001E1764 File Offset: 0x001E0764
	private static int ᜀ(ArrayList A_0, int A_1)
	{
		spr\u1AC2 spr_u1AC;
		for (;;)
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0069;
				case 1:
					goto IL_0069;
				case 2:
					if (spr_u1AC.ᜀ == A_1)
					{
						num2 = 3;
						continue;
					}
					num++;
					num2 = 1;
					continue;
				case 3:
					goto IL_0067;
				case 4:
					if (true)
					{
					}
					if (num >= A_0.Count)
					{
						num2 = 5;
						continue;
					}
					spr_u1AC = (spr\u1AC2)A_0[num];
					num2 = 2;
					continue;
				case 5:
					return -1;
				}
				break;
				IL_0069:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return -1;
				default:
					if (false)
					{
					}
					num2 = 4;
					break;
				}
			}
		}
		IL_0067:
		return spr_u1AC.ᜁ;
	}

	// Token: 0x0600275B RID: 10075 RVA: 0x001E182C File Offset: 0x001E082C
	public byte[] ᜀ()
	{
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream;
			for (;;)
			{
				IL_005F:
				int num;
				int num2;
				BinaryWriter binaryWriter;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00E1:
					num += 8;
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					memoryStream = new MemoryStream();
					binaryWriter = new BinaryWriter(memoryStream);
					num = 16 + 8 * this.ᜍ.ᜂ();
					num2 = 6;
					break;
				}
				for (;;)
				{
					bool flag;
					bool flag2;
					ArrayList arrayList;
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_0166;
					case 1:
						num2 = 7;
						continue;
					case 2:
						goto IL_0111;
					case 3:
						if (true)
						{
						}
						goto IL_0227;
					case 4:
						goto IL_0227;
					case 5:
						if (flag)
						{
							num2 = 12;
							continue;
						}
						goto IL_019E;
					case 6:
						if (!this.ᜍ.ᜀ())
						{
							num2 = 1;
							continue;
						}
						num2 = 9;
						continue;
					case 7:
						flag2 = this.ᜎ.Equals(spr\u1FCD.ᜋ);
						goto IL_00F3;
					case 8:
						goto IL_0140;
					case 9:
						flag2 = true;
						goto IL_00F3;
					case 10:
					{
						int num3;
						if (num3 >= arrayList.Count)
						{
							num2 = 0;
							continue;
						}
						spr\u1AC2 spr_u1AC = (spr\u1AC2)arrayList[num3];
						spr_u1AC.ᜀ(binaryWriter);
						num3++;
						num2 = 11;
						continue;
					}
					case 11:
						goto IL_0140;
					case 12:
						arrayList.Add(new spr\u1AC2(0, (int)memoryStream.Position));
						spr\u1FCD.ᜀ(binaryWriter, this.ᜍ, this.ᜌ);
						num2 = 16;
						continue;
					case 13:
						goto IL_010F;
					case 14:
						if (flag)
						{
							num2 = 13;
							continue;
						}
						goto IL_0111;
					case 15:
					{
						memoryStream.Position = 0L;
						binaryWriter.Write((int)memoryStream.Length);
						binaryWriter.Write(arrayList.Count);
						int num3 = 0;
						num2 = 8;
						continue;
					}
					case 16:
						goto IL_019E;
					case 17:
					{
						if (num4 >= this.ᜍ.ᜂ())
						{
							num2 = 15;
							continue;
						}
						sprᨩ sprᨩ = this.ᜍ.ᜀ(num4);
						arrayList.Add(new spr\u1AC2(sprᨩ.ᜀ, (int)memoryStream.Position));
						spr\u1FCD.ᜀ(binaryWriter, sprᨩ.ᜂ, this.ᜌ, true);
						num4++;
						num2 = 4;
						continue;
					}
					}
					goto IL_005F;
					IL_00F3:
					flag = flag2;
					num2 = 14;
					continue;
					IL_0111:
					memoryStream.Position = (long)num;
					arrayList = new ArrayList();
					num2 = 5;
					continue;
					IL_0140:
					num2 = 10;
					continue;
					IL_019E:
					arrayList.Add(new spr\u1AC2(1, (int)memoryStream.Position));
					spr\u1FCD.ᜀ(binaryWriter, (short)this.ᜌ, this.ᜌ, true);
					num4 = 0;
					num2 = 3;
					continue;
					IL_0227:
					num2 = 17;
				}
				IL_010F:
				goto IL_00E1;
			}
			IL_0166:
			return memoryStream.ToArray();
		}
		}
	}

	// Token: 0x0600275C RID: 10076 RVA: 0x001E1B28 File Offset: 0x001E0B28
	private static void ᜀ(BinaryReader A_0, Hashtable A_1, int A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = A_0.ReadInt32();
				int num2 = 0;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						if (num2 >= num)
						{
							num3 = 5;
							continue;
						}
						int num4 = A_0.ReadInt32();
						string text = spr\u1FCD.ᜀ(A_0, A_2);
						goto IL_009D;
					}
					case 1:
						goto IL_00BF;
					case 2:
						goto IL_00BF;
					case 3:
						return;
					case 4:
					{
						string text;
						if (!spr\u1CC6.ᜋ(text))
						{
							num3 = 3;
							continue;
						}
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009D;
						default:
						{
							if (false)
							{
							}
							int num4;
							A_1.Add(num4, text);
							num2++;
							num3 = 2;
							continue;
						}
						}
						break;
					}
					case 5:
						return;
					}
					break;
					IL_009D:
					num3 = 4;
					continue;
					IL_00BF:
					num3 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x0600275D RID: 10077 RVA: 0x001E1C14 File Offset: 0x001E0C14
	private static void ᜀ(BinaryWriter A_0, sprᲇ A_1, int A_2)
	{
		for (;;)
		{
			A_0.Write(A_1.ᜁ());
			int num = 0;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					sprᨩ sprᨩ;
					A_0.Write(sprᨩ.ᜀ);
					spr\u1FCD.ᜀ(A_0, sprᨩ.ᜁ, A_2);
					num2 = 2;
					continue;
				}
				case 1:
					goto IL_0050;
				case 2:
					goto IL_003C;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0050;
					default:
						goto IL_00DE;
					}
					break;
				case 4:
					goto IL_009D;
				case 5:
				{
					if (num >= A_1.ᜂ())
					{
						num2 = 3;
						continue;
					}
					sprᨩ sprᨩ = A_1.ᜀ(num);
					num2 = 6;
					continue;
				}
				case 6:
				{
					sprᨩ sprᨩ;
					if (sprᨩ.ᜀ())
					{
						num2 = 0;
						continue;
					}
					goto IL_003C;
				}
				}
				break;
				IL_003C:
				num++;
				if (true)
				{
				}
				num2 = 1;
				continue;
				IL_009D:
				num2 = 5;
				continue;
				IL_0050:
				goto IL_009D;
			}
		}
		IL_00DE:
		if (false)
		{
		}
	}

	// Token: 0x0600275E RID: 10078 RVA: 0x001E1D08 File Offset: 0x001E0D08
	private static object ᜄ(BinaryReader A_0, int A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			long num3;
			for (;;)
			{
				VarEnum varEnum = (VarEnum)A_0.ReadInt32();
				VarEnum varEnum2 = varEnum;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (varEnum2 <= VarEnum.VT_UI4)
						{
							num2 = 23;
							continue;
						}
						num2 = 11;
						continue;
					case 1:
						if (varEnum2 != VarEnum.VT_BOOL)
						{
							num2 = 3;
							continue;
						}
						goto IL_00C4;
					case 2:
						goto IL_016A;
					case 3:
						num2 = 15;
						continue;
					case 4:
						num2 = 8;
						continue;
					case 5:
						num2 = 9;
						continue;
					case 6:
						if (num3 > DateTime.MaxValue.Ticks)
						{
							num2 = 20;
							continue;
						}
						goto IL_00D6;
					case 7:
						num2 = 6;
						continue;
					case 8:
						switch (varEnum2)
						{
						case VarEnum.VT_FILETIME:
							num3 = A_0.ReadInt64();
							num2 = 14;
							continue;
						case VarEnum.VT_BLOB:
							goto IL_032F;
						default:
							num2 = 5;
							continue;
						}
						break;
					case 9:
						goto IL_0187;
					case 10:
						switch (varEnum2)
						{
						case (VarEnum)4126:
							num2 = 12;
							continue;
						case (VarEnum)4127:
							goto IL_01A2;
						default:
							num2 = 19;
							continue;
						}
						break;
					case 11:
						if (varEnum2 <= VarEnum.VT_BLOB)
						{
							num2 = 28;
							continue;
						}
						num2 = 24;
						continue;
					case 12:
						if (A_1 == 1200)
						{
							num2 = 16;
							continue;
						}
						num2 = 2;
						continue;
					case 13:
						num2 = 10;
						continue;
					case 14:
						if (num3 > DateTime.MinValue.Ticks)
						{
							num2 = 7;
							continue;
						}
						goto IL_0170;
					case 15:
						if (varEnum2 != VarEnum.VT_UI4)
						{
							num2 = 25;
							continue;
						}
						goto IL_02B8;
					case 16:
						num2 = 22;
						continue;
					case 17:
						goto IL_02B3;
					case 18:
						goto IL_014D;
					case 19:
						if (true)
						{
						}
						num2 = 17;
						continue;
					case 20:
						goto IL_03A3;
					case 21:
						switch (varEnum2)
						{
						case VarEnum.VT_I2:
							goto IL_0152;
						case VarEnum.VT_I4:
							goto IL_03D9;
						case VarEnum.VT_R4:
							goto IL_03E5;
						case VarEnum.VT_R8:
							goto IL_0274;
						default:
							num2 = 26;
							continue;
						}
						break;
					case 22:
						goto IL_0198;
					case 23:
						num2 = 21;
						continue;
					case 24:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (varEnum2 != (VarEnum)4108)
							{
								num2 = 13;
								continue;
							}
							goto IL_026C;
						}
						break;
					case 25:
						num2 = 18;
						continue;
					case 26:
						num2 = 1;
						continue;
					case 27:
						switch (varEnum2)
						{
						case VarEnum.VT_LPSTR:
							goto IL_01AA;
						case VarEnum.VT_LPWSTR:
							goto IL_0280;
						default:
							num2 = 4;
							continue;
						}
						break;
					case 28:
						num2 = 27;
						continue;
					}
					break;
				}
			}
			IL_00C4:
			return A_0.ReadInt16() != 0;
			IL_00D6:
			return spr\u18AC.ᜀ(num3, PdfNamedAction.b("\u0a7d\ue97f\ue181\uef83\uf585", num));
			IL_014D:
			goto IL_03E5;
			IL_0152:
			return A_0.ReadInt16();
			IL_016A:
			int num4 = A_1;
			goto IL_03CE;
			IL_0170:
			return DateTime.MinValue;
			IL_0187:
			goto IL_03E5;
			IL_0198:
			num4 = 1252;
			goto IL_03CE;
			IL_01A2:
			return spr\u1FCD.ᜃ(A_0, A_1);
			IL_01AA:
			return spr\u1FCD.ᜁ(A_0, A_1);
			IL_026C:
			return spr\u1FCD.ᜂ(A_0, A_1);
			IL_0274:
			return A_0.ReadDouble();
			IL_0280:
			string text = spr\u1FCD.ᜀ(A_0);
			spr\u1CC6.ᜁ(A_0.BaseStream, 4);
			return text;
			IL_02B3:
			goto IL_03E5;
			IL_02B8:
			return A_0.ReadUInt32();
			IL_032F:
			int num5 = A_0.ReadInt32();
			return A_0.ReadBytes(num5);
			IL_03A3:
			goto IL_0170;
			IL_03CE:
			int num6 = num4;
			return spr\u1FCD.ᜃ(A_0, num6);
			IL_03D9:
			return A_0.ReadInt32();
			IL_03E5:
			return null;
		}
		}
	}

	// Token: 0x0600275F RID: 10079 RVA: 0x001E20FC File Offset: 0x001E10FC
	private static string[] ᜃ(BinaryReader A_0, int A_1)
	{
		string[] array;
		for (;;)
		{
			int num = A_0.ReadInt32();
			array = new string[num];
			int num2 = 0;
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return array;
			}
			if (false)
			{
			}
			int num3 = 1;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return array;
				case 1:
					goto IL_0060;
				case 2:
					if (num2 >= num)
					{
						num3 = 0;
						continue;
					}
					array[num2] = spr\u1FCD.ᜀ(A_0, A_1);
					num2++;
					num3 = 3;
					continue;
				case 3:
					goto IL_0060;
				}
				break;
				IL_0060:
				num3 = 2;
			}
		}
		return array;
	}

	// Token: 0x06002760 RID: 10080 RVA: 0x001E219C File Offset: 0x001E119C
	private static object[] ᜂ(BinaryReader A_0, int A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = A_0.ReadInt32();
				object[] array = new object[num];
				int num2 = 0;
				int num3 = 8;
				for (;;)
				{
					int num4;
					bool flag;
					switch (num3)
					{
					case 0:
						num3 = 5;
						continue;
					case 1:
						if (num2 >= num)
						{
							num3 = 6;
							continue;
						}
						array[num2] = spr\u1FCD.ᜄ(A_0, A_1);
						num2++;
						num3 = 4;
						continue;
					case 2:
					{
						if (num4 >= array.Length)
						{
							if (true)
							{
							}
							num3 = 0;
							continue;
						}
						object obj = array[num4];
						num3 = 3;
						continue;
					}
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009A;
						default:
						{
							if (false)
							{
							}
							object obj;
							flag &= (spr\u1CC6.ᜀ((long)num4) ? (obj is int && (int)obj > 0) : (obj is string));
							num4++;
							num3 = 9;
							continue;
						}
						}
						break;
					case 4:
						goto IL_0081;
					case 5:
						if (!flag)
						{
							num3 = 10;
							continue;
						}
						return array;
					case 6:
						goto IL_009A;
					case 7:
						goto IL_0126;
					case 8:
						goto IL_0081;
					case 9:
						goto IL_0126;
					case 10:
						goto IL_016D;
					}
					break;
					IL_0081:
					num3 = 1;
					continue;
					IL_009A:
					flag = true;
					num4 = 0;
					num3 = 7;
					continue;
					IL_0126:
					num3 = 2;
				}
			}
			IL_016D:
			return null;
		}
	}

	// Token: 0x06002761 RID: 10081 RVA: 0x001E231C File Offset: 0x001E131C
	private static void ᜀ(BinaryWriter A_0, object A_1, int A_2, bool A_3)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 37;
			for (;;)
			{
				int num3;
				string[] array;
				switch (num2)
				{
				case 0:
					num2 = 25;
					continue;
				case 1:
					goto IL_0462;
				case 2:
					if (A_1 is uint)
					{
						num2 = 48;
						continue;
					}
					num2 = 45;
					continue;
				case 3:
					goto IL_05CB;
				case 4:
					A_0.Write(2);
					A_0.Write((short)A_1);
					num2 = 16;
					continue;
				case 5:
				{
					A_0.Write(64);
					DateTime dateTime = (DateTime)A_1;
					num2 = 12;
					continue;
				}
				case 6:
					spr\u1CC6.ᜁ(A_0.BaseStream, 4);
					num2 = 10;
					continue;
				case 7:
					goto IL_019E;
				case 8:
					goto IL_025A;
				case 9:
					num2 = 15;
					continue;
				case 10:
					goto IL_0330;
				case 11:
					goto IL_019E;
				case 12:
				{
					DateTime dateTime;
					if (dateTime != DateTime.MinValue)
					{
						num2 = 50;
						continue;
					}
					A_0.Write(0L);
					num2 = 11;
					continue;
				}
				case 13:
					if (A_1 is DateTime)
					{
						num2 = 5;
						continue;
					}
					num2 = 32;
					continue;
				case 14:
				{
					if (num3 >= array.Length)
					{
						num2 = 9;
						continue;
					}
					string text = array[num3];
					spr\u1FCD.ᜀ(A_0, text, A_2);
					num3++;
					num2 = 3;
					continue;
				}
				case 15:
					goto IL_019E;
				case 16:
					goto IL_019E;
				case 17:
					A_0.Write(4127);
					num2 = 38;
					continue;
				case 18:
					if (true)
					{
					}
					if (A_1 is object[])
					{
						num2 = 41;
						continue;
					}
					goto IL_054D;
				case 19:
					goto IL_019E;
				case 20:
					goto IL_019E;
				case 21:
				{
					A_0.Write(65);
					byte[] array2 = (byte[])A_1;
					A_0.Write(array2.Length);
					A_0.Write(array2);
					num2 = 49;
					continue;
				}
				case 22:
					if (A_1 is int)
					{
						num2 = 23;
						continue;
					}
					num2 = 2;
					continue;
				case 23:
					A_0.Write(3);
					A_0.Write((int)A_1);
					num2 = 42;
					continue;
				case 24:
					num2 = 39;
					continue;
				case 25:
					if (A_2 == 1200)
					{
						num2 = 17;
						continue;
					}
					A_0.Write(4126);
					num2 = 52;
					continue;
				case 26:
					num2 = 20;
					continue;
				case 27:
					goto IL_025A;
				case 28:
					if (A_3)
					{
						num2 = 6;
						continue;
					}
					return;
				case 29:
					A_0.Write(5);
					A_0.Write((double)A_1);
					num2 = 30;
					continue;
				case 30:
					goto IL_019E;
				case 31:
				{
					A_0.Write(11);
					bool flag = (bool)A_1;
					num2 = 40;
					continue;
				}
				case 32:
					if (A_1 is byte[])
					{
						num2 = 21;
						continue;
					}
					num2 = 34;
					continue;
				case 33:
					if (A_1 is short)
					{
						num2 = 4;
						continue;
					}
					num2 = 22;
					continue;
				case 34:
					if (A_1 is string[])
					{
						num2 = 0;
						continue;
					}
					num2 = 18;
					continue;
				case 35:
					goto IL_05CB;
				case 36:
				{
					int num4;
					object[] array3;
					if (num4 >= array3.Length)
					{
						num2 = 26;
						continue;
					}
					object obj = array3[num4];
					spr\u1FCD.ᜀ(A_0, obj, A_2, false);
					num4++;
					num2 = 1;
					continue;
				}
				case 38:
					goto IL_04C0;
				case 39:
					if (A_2 == 1200)
					{
						num2 = 44;
						continue;
					}
					A_0.Write(30);
					num2 = 8;
					continue;
				case 40:
				{
					bool flag;
					A_0.Write(flag ? -1 : 0);
					num2 = 19;
					continue;
				}
				case 41:
				{
					A_0.Write(4108);
					object[] array4 = (object[])A_1;
					A_0.Write(array4.Length);
					object[] array3 = array4;
					int num4 = 0;
					num2 = 51;
					continue;
				}
				case 42:
					goto IL_019E;
				case 43:
					goto IL_019E;
				case 44:
					A_0.Write(31);
					num2 = 27;
					continue;
				case 45:
					if (A_1 is double)
					{
						num2 = 29;
						continue;
					}
					num2 = 47;
					continue;
				case 46:
					goto IL_020E;
				case 47:
					if (A_1 is bool)
					{
						num2 = 31;
						continue;
					}
					num2 = 13;
					continue;
				case 48:
					A_0.Write(19);
					A_0.Write((uint)A_1);
					num2 = 7;
					continue;
				case 49:
					goto IL_019E;
				case 50:
				{
					DateTime dateTime;
					A_0.Write(spr\u18AC.ᜀ(dateTime, PdfNamedAction.b("\uef8a\uec8cﮎ\uf490잒ﲔ殺ﲘ", num)));
					num2 = 46;
					continue;
				}
				case 51:
					goto IL_0462;
				case 52:
					goto IL_04C0;
				}
				if (A_1 is string)
				{
					num2 = 24;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 33;
					continue;
				}
				IL_019E:
				num2 = 28;
				continue;
				IL_020E:
				goto IL_019E;
				IL_025A:
				spr\u1FCD.ᜀ(A_0, (string)A_1, A_2);
				num2 = 43;
				continue;
				IL_0462:
				num2 = 36;
				continue;
				IL_04C0:
				string[] array5 = (string[])A_1;
				A_0.Write(array5.Length);
				array = array5;
				num3 = 0;
				num2 = 35;
				continue;
				IL_05CB:
				num2 = 14;
			}
			IL_0330:
			return;
			IL_054D:
			throw new NotSupportedException(PdfNamedAction.b("\udf8a권ﾎ\ue390ﲒ\ue594\uf296\ueb98\uef9a\ue49c뾞힠슢즤튦첨讪슬즮醰잲\uddb4\udeb6쪸鮺즼욾뇀ꛂ\ue5c4꓆\ua8c8ꗊ\uedccꇎ뻐\ua7d2\uf5d4뗖볘ﯚ껜꫞釠鏢諤闦鷨軪觬쇮", num));
		}
		}
	}

	// Token: 0x06002762 RID: 10082 RVA: 0x001E29A0 File Offset: 0x001E19A0
	private static string ᜁ(BinaryReader A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0077:
				num = 1;
				break;
			default:
				if (false)
				{
				}
				goto IL_0051;
			}
			int num2;
			for (;;)
			{
				IL_0036:
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (!spr\u1CC6.ᜀ(A_0, num2))
					{
						num = 2;
						continue;
					}
					goto IL_0082;
				case 1:
					goto IL_0080;
				case 2:
					goto IL_0073;
				}
				goto IL_0051;
			}
			IL_0073:
			num2 = 0;
			goto IL_0077;
			IL_0080:
			IL_0082:
			byte[] array = A_0.ReadBytes(num2);
			string @string = Encoding.GetEncoding(A_1).GetString(array, 0, num2);
			string text = @string;
			char[] array2 = new char[1];
			return text.TrimEnd(array2);
			IL_0051:
			num2 = A_0.ReadInt32();
			num = 0;
			goto IL_0036;
		}
		}
	}

	// Token: 0x06002763 RID: 10083 RVA: 0x001E2A58 File Offset: 0x001E1A58
	private static void ᜁ(BinaryWriter A_0, string A_1, int A_2)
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
		A_1 += '\0';
		byte[] bytes = Encoding.GetEncoding(A_2).GetBytes(A_1);
		A_0.Write(bytes.Length);
		A_0.Write(bytes);
	}

	// Token: 0x06002764 RID: 10084 RVA: 0x001E2AC0 File Offset: 0x001E1AC0
	private static string ᜀ(BinaryReader A_0)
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
		int num = A_0.ReadInt32() * 2;
		byte[] array = A_0.ReadBytes(num);
		return Encoding.Unicode.GetString(array, 0, num - 2);
	}

	// Token: 0x06002765 RID: 10085 RVA: 0x001E2B1C File Offset: 0x001E1B1C
	private static void ᜀ(BinaryWriter A_0, string A_1)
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
		A_0.Write(A_1.Length + 1);
		A_0.Write(Encoding.Unicode.GetBytes(A_1));
		A_0.Write(0);
	}

	// Token: 0x06002766 RID: 10086 RVA: 0x001E2B80 File Offset: 0x001E1B80
	private static string ᜀ(BinaryReader A_0, int A_1)
	{
		int num = 1;
		string text;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return text;
			case 1:
				if (true)
				{
				}
				break;
			case 2:
				return text;
			case 3:
				text = spr\u1FCD.ᜀ(A_0);
				spr\u1CC6.ᜁ(A_0.BaseStream, 4);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				break;
			}
			if (A_1 == 1200)
			{
				num = 3;
			}
			else
			{
				text = spr\u1FCD.ᜁ(A_0, A_1);
				num = 0;
			}
		}
		return text;
	}

	// Token: 0x06002767 RID: 10087 RVA: 0x001E2C20 File Offset: 0x001E1C20
	private static void ᜀ(BinaryWriter A_0, string A_1, int A_2)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (A_2 != 1200)
			{
				spr\u1FCD.ᜁ(A_0, A_1, A_2);
				return;
			}
			break;
		}
		if (true)
		{
		}
		spr\u1FCD.ᜀ(A_0, A_1);
		spr\u1CC6.ᜁ(A_0.BaseStream, 4);
	}

	// Token: 0x06002768 RID: 10088 RVA: 0x001E2C84 File Offset: 0x001E1C84
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1FCD()
	{
		int num = 15;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u1FCD.ᜉ = new Guid(PdfNamedAction.b("쮌붎ꢐ햒궔ꊖ\udc98ꮚ난ꮞ\ue7a0\ue5a2鲤誦風鮪鮬鞮鲰\uf2b2\uf7b4躶袸隺趼螾\uf1c0\uf3c2\uf7c4藆\ufbc8ﳊ迌ﳎ闐\uead2", num));
		spr\u1FCD.ᜊ = new Guid(PdfNamedAction.b("즌몎튐힒톔ꊖꦘꦚ난궞\ue4a0骢\ue6a4誦風鮪鲬\uedae鲰課蚴躶躸隺趼螾\uf1c0\uf3c2\uf7c4藆\ufbc8裊诌\uf6ce郐雒", num));
		spr\u1FCD.ᜋ = new Guid(PdfNamedAction.b("즌몎튐힒톔ꊖꦘ꺚난궞\ue4a0骢\ue6a4誦風鮪鲬\uedae鲰課蚴躶躸隺趼螾\uf1c0\uf3c2\uf7c4藆\ufbc8裊诌\uf6ce郐雒", num));
	}

	// Token: 0x04001F90 RID: 8080
	private const short ᜀ = 1252;

	// Token: 0x04001F91 RID: 8081
	private const short ᜁ = 1200;

	// Token: 0x04001F92 RID: 8082
	private const int ᜂ = 4;

	// Token: 0x04001F93 RID: 8083
	private const int ᜃ = 0;

	// Token: 0x04001F94 RID: 8084
	private const int ᜄ = 1;

	// Token: 0x04001F95 RID: 8085
	private const int ᜅ = 2;

	// Token: 0x04001F96 RID: 8086
	private const int ᜆ = 2147483647;

	// Token: 0x04001F97 RID: 8087
	private const int ᜇ = -2147483648;

	// Token: 0x04001F98 RID: 8088
	private const int ᜈ = -2147483645;

	// Token: 0x04001F99 RID: 8089
	public static Guid ᜉ;

	// Token: 0x04001F9A RID: 8090
	public static Guid ᜊ;

	// Token: 0x04001F9B RID: 8091
	public static Guid ᜋ;

	// Token: 0x04001F9C RID: 8092
	private readonly int ᜌ;

	// Token: 0x04001F9D RID: 8093
	private readonly sprᲇ ᜍ;

	// Token: 0x04001F9E RID: 8094
	private Guid ᜎ;
}
