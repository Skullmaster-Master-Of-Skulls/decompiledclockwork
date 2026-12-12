using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Web;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.ResourceMgr;
using Spire.DataExport.XLS;

// Token: 0x02000083 RID: 131
internal abstract class sprᮌ
{
	// Token: 0x060003EA RID: 1002
	[DllImport("kernel32")]
	public static extern void CopyMemory(IntPtr A_0, IntPtr A_1, int A_2);

	// Token: 0x060003EB RID: 1003 RVA: 0x00024BEC File Offset: 0x00023BEC
	public unsafe static ushort ᜁ(byte[] A_0, int A_1)
	{
		int num = 6;
		int num2 = 6;
		for (;;)
		{
			ushort num3;
			switch (num2)
			{
			case 0:
				goto IL_0057;
			case 1:
				goto IL_00A8;
			case 2:
				goto IL_00A8;
			case 3:
				return num3;
			case 4:
				goto IL_00F7;
			case 5:
				num2 = 7;
				continue;
			case 7:
				if (A_0.Length == 0)
				{
					num2 = 4;
					continue;
				}
				fixed (byte* ptr = &A_0[0])
				{
					if (true)
					{
					}
					num2 = 2;
					continue;
					break;
				}
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (A_0 == null)
					{
						goto IL_00F7;
					}
					break;
				}
				num2 = 5;
				continue;
			}
			if (A_0.Length - A_1 < 2)
			{
				num2 = 0;
				continue;
			}
			num2 = 8;
			continue;
			IL_00A8:
			byte* ptr;
			num3 = ((ushort*)ptr)[A_1 / 2];
			num2 = 3;
			continue;
			IL_00F7:
			ptr = null;
			num2 = 1;
		}
		IL_0057:
		throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("次䨣倥䤧䘩䔫䨭缯䈱儳䐵夷丹唻儽⸿ᵁ\u0343⍅㱇ὉὋ♍㽏⁑⁓U㥗㙙⥛㭝", num)));
	}

	// Token: 0x060003EC RID: 1004 RVA: 0x00024D04 File Offset: 0x00023D04
	public static void ᜀ(byte[] A_0, int A_1, ushort A_2)
	{
		int num = 19;
		while (A_0.Length - A_1 >= 2)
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
				byte[] bytes = BitConverter.GetBytes(A_2);
				Array.Copy(bytes, 0, A_0, A_1, bytes.Length);
				return;
			}
			}
		}
		if (true)
		{
		}
		throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("昮弰䔲吴嬶倸强爼伾⑀ㅂ⑄㍆⁈⑊⍌၎ၐ⁒♔㹖㹘㕚\u085c\u0c5eॠ\u0c62ᝤ፦", num)));
	}

	// Token: 0x060003ED RID: 1005 RVA: 0x00024D84 File Offset: 0x00023D84
	public unsafe static int ᜀ(byte[] A_0, int A_1)
	{
		int num = 2;
		int num2 = 4;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				goto IL_0050;
			case 1:
				goto IL_00FD;
			case 2:
				goto IL_00C2;
			case 3:
				if (A_0.Length != 0)
				{
					fixed (byte* ptr = &A_0[0])
					{
						num2 = 6;
						continue;
					}
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0062;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 5:
				return num3;
			case 6:
				goto IL_0062;
			case 7:
				if (A_0 != null)
				{
					if (true)
					{
					}
					num2 = 8;
					continue;
				}
				goto IL_00FD;
			case 8:
				num2 = 3;
				continue;
			}
			if (A_0.Length - A_1 < 4)
			{
				num2 = 0;
				continue;
			}
			num2 = 7;
			continue;
			IL_00C2:
			byte* ptr;
			num3 = ((int*)ptr)[A_1 / 4];
			num2 = 5;
			continue;
			IL_0062:
			goto IL_00C2;
			IL_00FD:
			ptr = null;
			num2 = 2;
		}
		IL_0050:
		throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("圝丟吡䔣䨥䄧丩挫席唯䀱唳䈵儷唹刻愽\u073f❁ぃཅ♇㹉⥋⥍㕏⁑", num)));
	}

	// Token: 0x060003EE RID: 1006 RVA: 0x00024EA0 File Offset: 0x00023EA0
	public static void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 14;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0037;
		}
		if (false)
		{
		}
		if (A_0.Length - A_1 >= 4)
		{
			byte[] bytes = BitConverter.GetBytes(A_2);
			Array.Copy(bytes, 0, A_0, A_1, bytes.Length);
			return;
		}
		IL_0037:
		if (true)
		{
		}
		throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("挩䈫堭儯帱崳刵眷䨹夻䰽ℿ㙁ⵃ⥅♇ᕉ\u0d4b㵍⍏㭑㍓㡕ᅗ㑙⡛\u1a5dşᙡգ", num)));
	}

	// Token: 0x060003EF RID: 1007 RVA: 0x00024F20 File Offset: 0x00023F20
	internal unsafe static void ᜀ(ref spr\u2320 A_0, ref int A_1, int A_2, void* A_3)
	{
		int num = 11;
		int num2 = 21;
		int num3;
		for (;;)
		{
			byte[] array;
			switch (num2)
			{
			case 0:
				goto IL_0203;
			case 1:
				if (A_3 != null)
				{
					num2 = 15;
					continue;
				}
				goto IL_02D6;
			case 2:
				if (num3 == 0)
				{
					num2 = 18;
					continue;
				}
				goto IL_0203;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_02B8;
				default:
					if (false)
					{
					}
					if (A_2 > 0)
					{
						num2 = 13;
						continue;
					}
					goto IL_0203;
				}
				break;
			case 4:
				if (num3 < 0)
				{
					num2 = 14;
					continue;
				}
				num2 = 2;
				continue;
			case 5:
				if (array.Length == 0)
				{
					num2 = 9;
					continue;
				}
				fixed (byte* ptr = &array[0])
				{
					num2 = 8;
					continue;
					break;
				}
			case 6:
				goto IL_01C3;
			case 7:
				num2 = 5;
				continue;
			case 8:
				goto IL_01C3;
			case 9:
				goto IL_008A;
			case 10:
				goto IL_01F0;
			case 11:
				num2 = 12;
				continue;
			case 12:
				goto IL_02B8;
			case 13:
				A_1 = 0;
				A_0 = A_0.ᜡ();
				num2 = 0;
				continue;
			case 14:
				goto IL_010A;
			case 15:
				goto IL_0159;
			case 16:
				goto IL_0220;
			case 17:
				if (A_2 <= num3)
				{
					num2 = 20;
					continue;
				}
				sprᮌ.ᜀ(ref A_0, ref A_1, num3, A_3);
				num2 = 1;
				continue;
			case 18:
				num2 = 3;
				continue;
			case 19:
				if (A_0 == null)
				{
					num2 = 16;
					continue;
				}
				num3 = A_0.ᜌ() - A_1;
				num2 = 17;
				continue;
			case 20:
				num2 = 22;
				continue;
			case 22:
				if (A_3 != null)
				{
					num2 = 11;
					continue;
				}
				goto IL_00DE;
			case 23:
				goto IL_0085;
			}
			if (A_0 == null)
			{
				num2 = 23;
				continue;
			}
			num3 = A_0.ᜌ() - A_1;
			num2 = 4;
			continue;
			IL_008A:
			byte* ptr = null;
			num2 = 6;
			continue;
			IL_02B8:
			if ((array = A_0.ᜢ()) != null)
			{
				num2 = 7;
				continue;
			}
			goto IL_008A;
			IL_01C3:
			sprᮌ.CopyMemory((IntPtr)A_3, (IntPtr)((int)ptr[A_1]), A_2);
			ptr = null;
			if (true)
			{
			}
			num2 = 10;
			continue;
			IL_0203:
			num2 = 19;
		}
		IL_0085:
		throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("渦䜨崪䰬䌮堰圲稴䜶尸䤺尼䬾⡀ⱂ⭄ᡆᭈ⹊ⱌ⭎㡐㵒㉔Ֆ㱘㡚㉜ⵞՠ", num)));
		IL_00DE:
		A_1 += A_2;
		return;
		IL_010A:
		throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("渦䜨崪䰬䌮堰圲稴䜶尸䤺尼䬾⡀ⱂ⭄ᡆᭈ⹊ⱌ⭎㡐㵒㉔Ֆ㱘㡚㉜ⵞՠ", num)));
		IL_0159:
		sprᮌ.ᜀ(ref A_0, ref A_1, A_2 - num3, (void*)((byte*)A_3 + num3));
		return;
		IL_01F0:
		goto IL_00DE;
		IL_0220:
		throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("渦䜨崪䰬䌮堰圲稴䜶尸䤺尼䬾⡀ⱂ⭄ᡆᭈ⹊ⱌ⭎㡐㵒㉔Ֆ㱘㡚㉜ⵞՠ", num)));
		IL_02D6:
		sprᮌ.ᜀ(ref A_0, ref A_1, A_2 - num3, null);
	}

	// Token: 0x060003F0 RID: 1008 RVA: 0x0002521C File Offset: 0x0002421C
	internal unsafe static void ᜀ(ref spr\u2320 A_0, ref int A_1, ref byte[] A_2, ref char[] A_3, ref byte A_4, ref byte A_5, ref int A_6, int A_7)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			IntPtr* ptr2;
			IntPtr* ptr3;
			for (;;)
			{
				int num2;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0319:
					fixed (byte* ptr = &A_0.ᜢ()[A_1])
					{
						sprᮌ.CopyMemory((IntPtr)((void*)ptr2), (IntPtr)((void*)ptr), num2);
					}
					num3 = 56;
					break;
				default:
					if (false)
					{
					}
					num2 = A_0.ᜌ() - A_1;
					num3 = 47;
					break;
				}
				for (;;)
				{
					int num5;
					int num8;
					switch (num3)
					{
					case 0:
						goto IL_0618;
					case 1:
						goto IL_055D;
					case 2:
						num3 = 16;
						continue;
					case 3:
						num3 = 62;
						continue;
					case 4:
						goto IL_0618;
					case 5:
					{
						string text = sprᮌ.ᜀ(A_2);
						char[] chars = Encoding.Unicode.GetChars(Encoding.Unicode.GetBytes(text));
						Array.Copy(chars, A_3, text.Length);
						A_4 |= 1;
						num3 = 1;
						continue;
					}
					case 6:
						num3 = 10;
						continue;
					case 7:
						goto IL_0422;
					case 8:
						goto IL_07D6;
					case 9:
						if ((A_4 & 1) == 1)
						{
							num3 = 13;
							continue;
						}
						goto IL_078A;
					case 10:
						if ((A_5 & 1) == 0)
						{
							num3 = 29;
							continue;
						}
						goto IL_04FB;
					case 11:
					{
						int num4;
						if (num4 >= num2 / num5)
						{
							num3 = 25;
							continue;
						}
						A_3[A_6 + 1 + num4] = (char)A_0.ᜢ()[A_1 + num4];
						num4++;
						num3 = 20;
						continue;
					}
					case 12:
						if ((A_4 & 1) == 1)
						{
							num3 = 17;
							continue;
						}
						goto IL_04FB;
					case 13:
					{
						int num4 = 0;
						num3 = 28;
						continue;
					}
					case 14:
						if ((A_5 & 1) == 0)
						{
							num3 = 35;
							continue;
						}
						goto IL_0472;
					case 15:
						goto IL_055D;
					case 16:
						if ((A_4 & 1) == 0)
						{
							num3 = 5;
							continue;
						}
						goto IL_055D;
					case 17:
					{
						int num6 = 0;
						num3 = 37;
						continue;
					}
					case 18:
						num3 = 14;
						continue;
					case 19:
						if (A_6 == 0)
						{
							num3 = 52;
							continue;
						}
						A_1 = 1;
						num3 = 40;
						continue;
					case 20:
						goto IL_0287;
					case 21:
						if ((A_5 & 1) == 0)
						{
							num3 = 41;
							continue;
						}
						goto IL_078A;
					case 22:
						if ((A_4 & 1) == 1)
						{
							num3 = 65;
							continue;
						}
						goto IL_0472;
					case 23:
					{
						int num7;
						if (num7 >= num8 / num5)
						{
							num3 = 46;
							continue;
						}
						A_3[A_6 + 1 + num7] = (char)A_0.ᜢ()[A_1 + num7];
						num7++;
						num3 = 55;
						continue;
					}
					case 24:
						goto IL_0634;
					case 25:
						num3 = 8;
						continue;
					case 26:
						goto IL_0803;
					case 27:
						if (A_5 == 1)
						{
							num3 = 2;
							continue;
						}
						goto IL_055D;
					case 28:
						goto IL_0287;
					case 29:
						num3 = 12;
						continue;
					case 30:
						goto IL_020E;
					case 31:
						if (num8 <= num2)
						{
							num3 = 18;
							continue;
						}
						num3 = 21;
						continue;
					case 32:
						goto IL_0671;
					case 33:
						goto IL_0808;
					case 34:
					{
						int num6;
						if (num6 >= num8 / num5)
						{
							num3 = 3;
							continue;
						}
						A_3[A_6 + 1 + num6] = (char)A_0.ᜢ()[A_1 + num6];
						num6++;
						num3 = 7;
						continue;
					}
					case 35:
						num3 = 22;
						continue;
					case 36:
						num3 = 59;
						continue;
					case 37:
						goto IL_0422;
					case 38:
						num3 = 64;
						continue;
					case 39:
						if (true)
						{
						}
						num8 = A_7 - A_6;
						num5 = 1;
						fixed (IntPtr* ptr3 = (IntPtr*)(&A_2[A_6 + 1]))
						{
							num3 = 31;
							continue;
						}
					case 40:
						if (A_0.ᜡ() == null)
						{
							num3 = 43;
							continue;
						}
						A_0 = A_0.ᜡ();
						A_5 = A_0.ᜢ()[0];
						num3 = 27;
						continue;
					case 41:
						num3 = 9;
						continue;
					case 42:
						num3 = 33;
						continue;
					case 43:
						goto IL_03C8;
					case 44:
						if (num8 <= num2)
						{
							num3 = 6;
							continue;
						}
						num3 = 67;
						continue;
					case 45:
					{
						int num9 = 0;
						num3 = 51;
						continue;
					}
					case 46:
						num3 = 0;
						continue;
					case 47:
						if (num2 < 0)
						{
							num3 = 60;
							continue;
						}
						num3 = 66;
						continue;
					case 48:
						goto IL_06BA;
					case 49:
						if (A_0.ᜡ() == null)
						{
							num3 = 48;
							continue;
						}
						A_0 = A_0.ᜡ();
						num3 = 15;
						continue;
					case 50:
						num3 = 19;
						continue;
					case 51:
						goto IL_0671;
					case 52:
						A_1 = 0;
						num3 = 49;
						continue;
					case 53:
						if ((A_5 & 1) == 0)
						{
							num3 = 39;
							continue;
						}
						num8 = (A_7 - A_6) * 2;
						num5 = 2;
						fixed (IntPtr* ptr2 = (IntPtr*)(&A_3[A_6 + 1]))
						{
							num3 = 44;
							continue;
							break;
						}
					case 54:
					{
						int num9;
						if (num9 >= num2 / num5)
						{
							num3 = 42;
							continue;
						}
						A_3[A_6 + 1 + num9] = (char)A_0.ᜢ()[A_1 + num9];
						num9++;
						num3 = 32;
						continue;
					}
					case 55:
						goto IL_044A;
					case 56:
						goto IL_0808;
					case 57:
						goto IL_044A;
					case 58:
						goto IL_0835;
					case 59:
						if ((A_4 & 1) == 1)
						{
							num3 = 45;
							continue;
						}
						goto IL_0319;
					case 60:
						goto IL_0179;
					case 61:
						goto IL_01F2;
					case 62:
						goto IL_01F2;
					case 63:
						goto IL_07D6;
					case 64:
						if (A_7 > 0)
						{
							num3 = 50;
							continue;
						}
						goto IL_055D;
					case 65:
					{
						int num7 = 0;
						num3 = 57;
						continue;
					}
					case 66:
						if (num2 == 0)
						{
							num3 = 38;
							continue;
						}
						goto IL_055D;
					case 67:
						if ((A_5 & 1) == 0)
						{
							num3 = 36;
							continue;
						}
						goto IL_0319;
					}
					break;
					IL_01F2:
					A_1 += num8;
					A_6 += num8 / num5;
					num3 = 30;
					continue;
					IL_0287:
					num3 = 11;
					continue;
					IL_0422:
					num3 = 34;
					continue;
					IL_044A:
					num3 = 23;
					continue;
					IL_0472:
					fixed (byte* ptr4 = &A_0.ᜢ()[A_1])
					{
						sprᮌ.CopyMemory((IntPtr)((void*)ptr3), (IntPtr)((void*)ptr4), num8);
					}
					num3 = 4;
					continue;
					IL_04FB:
					fixed (byte* ptr5 = &A_0.ᜢ()[A_1])
					{
						sprᮌ.CopyMemory((IntPtr)((void*)ptr2), (IntPtr)((void*)ptr5), num8);
					}
					num3 = 61;
					continue;
					IL_055D:
					num2 = A_0.ᜌ() - A_1;
					num8 = 0;
					num5 = 0;
					num3 = 53;
					continue;
					IL_0618:
					A_1 += num8;
					A_6 += num8 / num5;
					num3 = 24;
					continue;
					IL_0671:
					num3 = 54;
					continue;
					IL_078A:
					fixed (byte* ptr6 = &A_0.ᜢ()[A_1])
					{
						sprᮌ.CopyMemory((IntPtr)((void*)ptr3), (IntPtr)((void*)ptr6), num2);
					}
					num3 = 63;
					continue;
					IL_07D6:
					A_1 += num2;
					A_6 += num2 / num5;
					sprᮌ.ᜀ(ref A_0, ref A_1, ref A_2, ref A_3, ref A_4, ref A_5, ref A_6, A_7);
					num3 = 26;
					continue;
					IL_0808:
					A_1 += num2;
					A_6 += num2 / num5;
					sprᮌ.ᜀ(ref A_0, ref A_1, ref A_2, ref A_3, ref A_4, ref A_5, ref A_6, A_7);
					num3 = 58;
				}
			}
			IL_0179:
			throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("搬䄮䜰刲头帶崸琺䴼娾㍀≂ㅄ⹆♈╊ቌᵎ㑐㉒ㅔ㹖㝘㱚ཛྷ㩞ɠ\u0c62ᝤ\u0366", num)));
			IL_020E:
			goto IL_08CF;
			IL_03C8:
			throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("搬䄮䜰刲头帶崸琺䴼娾㍀≂ㅄ⹆♈╊ቌᵎ㑐㉒ㅔ㹖㝘㱚ཛྷ㩞ɠ\u0c62ᝤ\u0366", num)));
			IL_04AD:
			ptr3 = null;
			return;
			IL_0634:
			goto IL_04AD;
			IL_06BA:
			throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("搬䄮䜰刲头帶崸琺䴼娾㍀≂ㅄ⹆♈╊ቌᵎ㑐㉒ㅔ㹖㝘㱚ཛྷ㩞ɠ\u0c62ᝤ\u0366", num)));
			IL_0803:
			goto IL_04AD;
			IL_0835:
			IL_08CF:
			ptr2 = null;
			return;
		}
		}
	}

	// Token: 0x060003F1 RID: 1009 RVA: 0x00025AFC File Offset: 0x00024AFC
	public static string ᜀ(byte[] A_0)
	{
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				for (;;)
				{
					stringBuilder = new StringBuilder(A_0.Length);
					int num = 0;
					if (true)
					{
					}
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0047;
						case 1:
							goto IL_0047;
						case 2:
							goto IL_005F;
						case 3:
						{
							if (num >= A_0.Length)
							{
								num2 = 2;
								continue;
							}
							byte b = A_0[num];
							stringBuilder.Append((char)b);
							num++;
							num2 = 1;
							continue;
						}
						}
						break;
						IL_0047:
						num2 = 3;
					}
				}
				IL_005F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_009C;
				}
			}
			IL_009C:
			if (false)
			{
			}
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x060003F2 RID: 1010 RVA: 0x00025BB4 File Offset: 0x00024BB4
	public static byte[] ᜆ(string A_0)
	{
		byte[] array;
		for (;;)
		{
			array = new byte[A_0.Length];
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002E;
					default:
						goto IL_0082;
					}
					break;
				case 1:
					if (num >= A_0.Length)
					{
						num2 = 0;
						continue;
					}
					if (true)
					{
					}
					array[num] = (byte)A_0[num];
					num++;
					num2 = 3;
					continue;
				case 2:
					goto IL_002E;
				case 3:
					goto IL_0030;
				}
				break;
				IL_0030:
				num2 = 1;
				continue;
				IL_002E:
				goto IL_0030;
			}
		}
		IL_0082:
		if (false)
		{
		}
		return array;
	}

	// Token: 0x060003F3 RID: 1011 RVA: 0x00025C54 File Offset: 0x00024C54
	public static string ᜁ(int A_0)
	{
		int num = 12;
		string text;
		int num4;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
				for (;;)
				{
					if (true)
					{
					}
					int num2 = A_0 - 1;
					text = string.Empty;
					int num3 = num2 / 26;
					num4 = num2 % 26;
					int num5 = 0;
					for (;;)
					{
						switch (num5)
						{
						case 0:
							if (num3 > 0)
							{
								num5 = 2;
								continue;
							}
							goto IL_00B2;
						case 1:
							goto IL_00B0;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								text += HyperlinksCollectionEditor.b("椧栩漫樭甯琱猳縵焷瀹眻爽\u0d3f\u0c41\u0b43ᙅ᥇ᡉὋᩍՏё\u0353๕ŗY", num).Substring(num3 - 1, 1);
								num5 = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				break;
			}
		}
		IL_00B0:
		IL_00B2:
		return text + HyperlinksCollectionEditor.b("椧栩漫樭甯琱猳縵焷瀹眻爽\u0d3f\u0c41\u0b43ᙅ᥇ᡉὋᩍՏё\u0353๕ŗY", num).Substring(num4, 1);
	}

	// Token: 0x060003F4 RID: 1012 RVA: 0x00025D30 File Offset: 0x00024D30
	public static string ᜀ(int A_0)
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
		return A_0.ToString();
	}

	// Token: 0x060003F5 RID: 1013 RVA: 0x00025D74 File Offset: 0x00024D74
	public static string ᜀ(byte A_0)
	{
		int num = 3;
		for (;;)
		{
			if (true)
			{
			}
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0 != 42)
					{
						num2 = 7;
						continue;
					}
					goto IL_0185;
				case 1:
					goto IL_024A;
				case 2:
					if (A_0 != 23)
					{
						num2 = 8;
						continue;
					}
					goto IL_0176;
				case 3:
					if (A_0 <= 15)
					{
						num2 = 14;
						continue;
					}
					goto IL_0156;
				case 4:
					if (A_0 != 7)
					{
						num2 = 12;
						continue;
					}
					goto IL_008C;
				case 5:
					num2 = 0;
					continue;
				case 6:
					num2 = 4;
					continue;
				case 7:
					num2 = 1;
					continue;
				case 8:
					num2 = 17;
					continue;
				case 9:
					if (A_0 != 15)
					{
						num2 = 11;
						continue;
					}
					goto IL_0230;
				case 10:
					goto IL_00C9;
				case 11:
					num2 = 10;
					continue;
				case 12:
					num2 = 9;
					continue;
				case 13:
					if (A_0 <= 29)
					{
						num2 = 16;
						continue;
					}
					num2 = 18;
					continue;
				case 14:
					num2 = 20;
					continue;
				case 15:
					num2 = 19;
					continue;
				case 16:
					num2 = 2;
					continue;
				case 17:
					if (A_0 != 29)
					{
						num2 = 15;
						continue;
					}
					goto IL_00CE;
				case 18:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0156;
					default:
						if (false)
						{
						}
						if (A_0 != 36)
						{
							num2 = 5;
							continue;
						}
						goto IL_010B;
					}
					break;
				case 19:
					goto IL_022E;
				case 20:
					if (A_0 != 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_00FC;
				}
				break;
				IL_0156:
				num2 = 13;
			}
		}
		IL_008C:
		return HyperlinksCollectionEditor.b("㰞攠樢猤\u0826\u1928ਪ", num);
		IL_00C9:
		goto IL_024C;
		IL_00CE:
		return HyperlinksCollectionEditor.b("㰞漠戢栤戦ᘨ", num);
		IL_00FC:
		return HyperlinksCollectionEditor.b("㰞漠瘢椤欦ࠨ", num);
		IL_010B:
		return HyperlinksCollectionEditor.b("㰞漠瘢栤ئ", num);
		IL_0176:
		return HyperlinksCollectionEditor.b("㰞猠昢挤ئ", num);
		IL_0185:
		return HyperlinksCollectionEditor.b("㰞漠ఢ搤", num);
		IL_022E:
		goto IL_024C;
		IL_0230:
		return HyperlinksCollectionEditor.b("㰞眠戢椤爦氨ਪ", num);
		IL_024A:
		IL_024C:
		return HyperlinksCollectionEditor.b("㰞漠瘢椤欦ࠨ", num);
	}

	// Token: 0x060003F6 RID: 1014 RVA: 0x00025FDC File Offset: 0x00024FDC
	public static byte ᜅ(string A_0)
	{
		int num = 18;
		int num2 = 11;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return 7;
			case 1:
				if (A_0 == HyperlinksCollectionEditor.b("ഭ戯眱爳᜵", num))
				{
					num2 = 8;
					continue;
				}
				num2 = 6;
				continue;
			case 2:
				return 29;
			case 3:
				if (A_0 == HyperlinksCollectionEditor.b("ഭ琯笱戳\u1935࠷\u1b39", num))
				{
					num2 = 0;
					continue;
				}
				num2 = 13;
				continue;
			case 4:
				return 36;
			case 5:
				return 0;
			case 6:
				if (A_0 == HyperlinksCollectionEditor.b("ഭ縯猱礳猵\u0737", num))
				{
					num2 = 2;
					continue;
				}
				num2 = 10;
				continue;
			case 7:
				return 15;
			case 8:
				return 23;
			case 9:
				return 42;
			case 10:
				if (A_0 == HyperlinksCollectionEditor.b("ഭ縯朱礳᜵", num))
				{
					num2 = 4;
					continue;
				}
				goto IL_00B4;
			case 12:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B4;
				default:
					if (false)
					{
					}
					if (A_0 == HyperlinksCollectionEditor.b("ഭ縯ᴱ申", num))
					{
						num2 = 9;
						continue;
					}
					goto IL_01DB;
				}
				break;
			case 13:
				if (A_0 == HyperlinksCollectionEditor.b("ഭ是猱砳挵紷\u1b39", num))
				{
					num2 = 7;
					continue;
				}
				num2 = 1;
				continue;
			}
			if (A_0 == HyperlinksCollectionEditor.b("ഭ縯朱砳稵\u1937", num))
			{
				num2 = 5;
				continue;
			}
			num2 = 3;
			continue;
			IL_00B4:
			num2 = 12;
		}
		return 0;
		IL_01DB:
		throw new Exception(string.Format(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("漭䈯唱䜳椵笷弹倻刽ጿ㙁㙃", num)), A_0));
	}

	// Token: 0x060003F7 RID: 1015 RVA: 0x000261E8 File Offset: 0x000251E8
	public unsafe static bool ᜀ(double A_0, ref int A_1)
	{
		switch (0)
		{
		default:
		{
			int num;
			double num3;
			int* ptr2;
			for (;;)
			{
				num = 0;
				int num2 = 0;
				for (;;)
				{
					IL_0010:
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_0152;
					case 1:
						goto IL_0152;
					case 2:
						num2 = 9;
						continue;
					case 3:
						return false;
					case 4:
						goto IL_00DF;
					case 5:
						if ((double)((int)num3) == num3)
						{
							num2 = 2;
							continue;
						}
						goto IL_00E4;
					case 6:
					{
						int* ptr;
						if (*ptr == 0)
						{
							num2 = 7;
							continue;
						}
						goto IL_0170;
					}
					case 7:
						num2 = 10;
						continue;
					case 8:
						goto IL_014D;
					case 9:
						if (num3 <= (double)num4)
						{
							num2 = 12;
							continue;
						}
						goto IL_00E4;
					case 10:
						while ((*ptr2 & 3) == 0)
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
								num2 = 4;
								goto IL_0010;
							}
						}
						goto IL_0170;
					case 11:
						if (num3 >= (double)(-(double)num4 - 1))
						{
							num2 = 8;
							continue;
						}
						goto IL_00E4;
					case 12:
						if (true)
						{
						}
						num2 = 11;
						continue;
					case 13:
					{
						if (num > 1)
						{
							num2 = 3;
							continue;
						}
						num3 = A_0 * (double)(1 + 99 * num);
						int* ptr = (int*)(&num3);
						ptr2 = ptr;
						ptr2++;
						num2 = 6;
						continue;
					}
					}
					break;
					IL_00E4:
					num++;
					num2 = 1;
					continue;
					IL_0152:
					num2 = 13;
					continue;
					IL_0170:
					num4 = 536870911;
					num2 = 5;
				}
			}
			IL_00DF:
			A_1 = *ptr2 + num;
			return true;
			IL_014D:
			A_1 = ((int)Math.Round(num3) << 2) + num + 2;
			return true;
		}
		}
	}

	// Token: 0x060003F8 RID: 1016 RVA: 0x0002639C File Offset: 0x0002539C
	public static int ᜀ(bool A_0, byte[] A_1, int A_2, bool A_3, int A_4)
	{
		switch (0)
		{
		default:
		{
			int num;
			uint num2;
			uint num4;
			uint num5;
			byte b2;
			for (;;)
			{
				num = A_2;
				num2 = 0U;
				int num3 = 12;
				for (;;)
				{
					byte b;
					switch (num3)
					{
					case 0:
						num4 = (uint)sprᮌ.ᜀ(A_1, num);
						num += 4;
						num3 = 2;
						continue;
					case 1:
						goto IL_008E;
					case 2:
						goto IL_0118;
					case 3:
						goto IL_012E;
					case 4:
						if ((b & 4) == 4)
						{
							num3 = 0;
							continue;
						}
						goto IL_0187;
					case 5:
						goto IL_008E;
					case 6:
						if (A_0)
						{
							num3 = 7;
							continue;
						}
						num2 = (uint)A_1[num];
						num++;
						num3 = 10;
						continue;
					case 7:
						num2 = (uint)sprᮌ.ᜁ(A_1, num);
						num += 2;
						num3 = 1;
						continue;
					case 8:
						num5 = (uint)sprᮌ.ᜁ(A_1, num);
						num += 2;
						num3 = 3;
						continue;
					case 9:
						num2 = (uint)A_4;
						num3 = 5;
						continue;
					case 10:
						goto IL_008E;
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009E;
						default:
							if (false)
							{
							}
							if ((b & 8) == 8)
							{
								num3 = 8;
								continue;
							}
							goto IL_012E;
						}
						break;
					case 12:
						if (A_3)
						{
							num3 = 9;
							continue;
						}
						num3 = 6;
						continue;
					}
					break;
					IL_009E:
					if (true)
					{
					}
					num3 = 11;
					continue;
					IL_008E:
					b = A_1[num];
					num++;
					b2 = b & 1;
					num5 = 0U;
					goto IL_009E;
					IL_012E:
					num4 = 0U;
					num3 = 4;
				}
			}
			IL_0118:
			IL_0187:
			return (int)((long)(num - A_2) + (long)((ulong)((ulong)num2 << (int)b2)) + (long)((ulong)((ulong)num5 << 2)) + (long)((ulong)num4));
		}
		}
	}

	// Token: 0x060003F9 RID: 1017 RVA: 0x00026548 File Offset: 0x00025548
	public static void ᜀ(ushort A_0, ushort A_1, ushort A_2, int A_3, sprḗ A_4)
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
		spr\u1CC5 spr_u1CC;
		spr_u1CC.ᜀ = (ushort)((int)A_1 + ((int)A_2 << 4));
		spr_u1CC.ᜁ = A_0;
		spr_u1CC.ᜂ = (uint)A_3;
		byte[] array = spr\u1CC5.ᜀ(spr_u1CC);
		A_4.ᜁ(array, array.Length);
	}

	// Token: 0x060003FA RID: 1018 RVA: 0x000265B4 File Offset: 0x000255B4
	public static void ᜀ(ushort A_0, ushort A_1, ushort A_2, int A_3, byte[] A_4, ref int A_5)
	{
		int num = 14;
		if (true)
		{
		}
		spr\u1CC5 spr_u1CC;
		spr_u1CC.ᜀ = (ushort)((int)A_1 + ((int)A_2 << 4));
		spr_u1CC.ᜁ = A_0;
		spr_u1CC.ᜂ = (uint)A_3;
		if (A_4.Length >= spr\u1CC5.ᜀ())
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
				byte[] array = spr\u1CC5.ᜀ(spr_u1CC);
				Array.Copy(array, 0, A_4, A_5, array.Length);
				A_5 += spr\u1CC5.ᜀ();
				return;
			}
			}
		}
		throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("欩師䤭䌯洱瘳伵䰷弹紻䰽㈿⍁㵃ᕅⅇぉ⥋", num)));
	}

	// Token: 0x060003FB RID: 1019 RVA: 0x00026664 File Offset: 0x00025664
	internal static spr\u2320 ᜀ(sprᲤ A_0, sprḗ A_1, spr\u1DCF A_2)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			spr\u2320 spr_u;
			for (;;)
			{
				byte[] array = new byte[(int)A_2.ᜁ];
				int num2 = 50;
				for (;;)
				{
					spr\u1DCF spr_u1DCF;
					byte[] array2;
					switch (num2)
					{
					case 0:
						goto IL_0846;
					case 1:
						num2 = 36;
						continue;
					case 2:
						num2 = 57;
						continue;
					case 3:
						num2 = 51;
						continue;
					case 4:
					{
						ushort ᜀ;
						if (ᜀ != 6)
						{
							num2 = 69;
							continue;
						}
						spr_u = new spr᠗(A_0, A_2.ᜀ, A_2.ᜁ, array);
						num2 = 22;
						continue;
					}
					case 5:
					{
						ushort ᜀ;
						if (ᜀ != 10)
						{
							num2 = 3;
							continue;
						}
						spr_u = new spr\u1809(A_0, A_2.ᜀ, A_2.ᜁ, array);
						num2 = 61;
						continue;
					}
					case 6:
						goto IL_0846;
					case 7:
						if (!(spr_u is sprẴ))
						{
							num2 = 32;
							continue;
						}
						goto IL_08B4;
					case 8:
						goto IL_0420;
					case 9:
					{
						ushort ᜀ;
						if (ᜀ != 1054)
						{
							num2 = 25;
							continue;
						}
						spr_u = new sprᵾ(A_0, A_2.ᜀ, A_2.ᜁ, array);
						num2 = 65;
						continue;
					}
					case 10:
					{
						ushort ᜀ;
						if (ᜀ <= 190)
						{
							num2 = 30;
							continue;
						}
						num2 = 42;
						continue;
					}
					case 11:
						num2 = 46;
						continue;
					case 12:
						goto IL_0846;
					case 13:
					{
						ushort ᜀ;
						switch (ᜀ)
						{
						case 252:
							spr_u = new spr\u2422(A_0, A_2.ᜀ, A_2.ᜁ, array);
							num2 = 28;
							continue;
						case 253:
							spr_u = new spr\u2103(A_0, A_2.ᜀ, A_2.ᜁ, array);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_08D4;
							default:
								if (false)
								{
								}
								num2 = 15;
								continue;
							}
							break;
						default:
							num2 = 24;
							continue;
						}
						break;
					}
					case 14:
						num2 = 66;
						continue;
					case 15:
						goto IL_0846;
					case 16:
						return spr_u;
					case 17:
						goto IL_0846;
					case 18:
					{
						ushort ᜀ;
						if (ᜀ <= 24)
						{
							num2 = 38;
							continue;
						}
						num2 = 62;
						continue;
					}
					case 19:
						goto IL_0846;
					case 20:
						goto IL_0846;
					case 21:
						if (spr_u1DCF.ᜀ == 60)
						{
							num2 = 35;
							continue;
						}
						num2 = 39;
						continue;
					case 22:
						goto IL_0846;
					case 23:
					{
						ushort ᜀ;
						if (ᜀ != 1212)
						{
							num2 = 14;
							continue;
						}
						spr_u = new sprẴ(A_0, A_2.ᜀ, A_2.ᜁ, array);
						num2 = 58;
						continue;
					}
					case 24:
						num2 = 60;
						continue;
					case 25:
						num2 = 47;
						continue;
					case 26:
						goto IL_039E;
					case 27:
						num2 = 13;
						continue;
					case 28:
						goto IL_0846;
					case 29:
						goto IL_0846;
					case 30:
						num2 = 18;
						continue;
					case 31:
						if (!(spr_u is spr᠗))
						{
							num2 = 40;
							continue;
						}
						goto IL_08B4;
					case 32:
						goto IL_0728;
					case 33:
						num2 = 9;
						continue;
					case 34:
						spr_u = new spr\u1F46(A_0, A_2.ᜀ, A_2.ᜁ, array);
						num2 = 43;
						continue;
					case 35:
						spr_u.ᜀ(sprᮌ.ᜀ(A_0, A_1, spr_u1DCF) as spr\u20E7);
						num2 = 8;
						continue;
					case 36:
						goto IL_01D9;
					case 37:
						goto IL_01D9;
					case 38:
						if (true)
						{
						}
						num2 = 4;
						continue;
					case 39:
						if (spr_u1DCF.ᜀ == 519)
						{
							num2 = 59;
							continue;
						}
						goto IL_08B4;
					case 40:
						num2 = 7;
						continue;
					case 41:
						goto IL_0846;
					case 42:
					{
						ushort ᜀ;
						if (ᜀ <= 519)
						{
							num2 = 48;
							continue;
						}
						num2 = 63;
						continue;
					}
					case 43:
						goto IL_0846;
					case 44:
						goto IL_0846;
					case 45:
						if (A_1.ᜀ(array2, array2.Length) == array2.Length)
						{
							num2 = 49;
							continue;
						}
						return spr_u;
					case 46:
					{
						ushort ᜀ;
						if (ᜀ != 638)
						{
							num2 = 33;
							continue;
						}
						spr_u = new spr\u1DC2(A_0, A_2.ᜀ, A_2.ᜁ, array);
						num2 = 29;
						continue;
					}
					case 47:
						goto IL_01D9;
					case 48:
						num2 = 52;
						continue;
					case 49:
						spr\u1DCF.ᜀ(array2, ref spr_u1DCF);
						num2 = 21;
						continue;
					case 50:
					{
						try
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_036B;
								case 2:
									goto IL_0394;
								}
								if (A_1.ᜀ(array, (int)A_2.ᜁ) != (int)A_2.ᜁ)
								{
									num2 = 0;
								}
								else
								{
									num2 = 2;
								}
							}
							IL_036B:
							throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("吜焞圠䈢䤤並䴨搪崬䨮䌰刲䄴帶嘸唺戼稾㥀⁂⁄⭆ᭈ⹊⹌⁎⍐㝒", num)));
							IL_0394:
							goto IL_06D1;
						}
						catch
						{
							array = null;
							throw;
						}
						goto IL_039E;
						IL_06D1:
						spr_u = null;
						ushort ᜀ = A_2.ᜀ;
						num2 = 10;
						continue;
					}
					case 51:
					{
						ushort ᜀ;
						if (ᜀ != 24)
						{
							num2 = 2;
							continue;
						}
						spr_u = new sprṱ(A_0, A_2.ᜀ, A_2.ᜁ, array);
						num2 = 17;
						continue;
					}
					case 52:
					{
						ushort ᜀ;
						if (ᜀ != 224)
						{
							num2 = 27;
							continue;
						}
						spr_u = new spr\u1885(A_0, A_2.ᜀ, A_2.ᜁ, array);
						num2 = 12;
						continue;
					}
					case 53:
						num2 = 37;
						continue;
					case 54:
						num2 = 67;
						continue;
					case 55:
						goto IL_0846;
					case 56:
						goto IL_0846;
					case 57:
						goto IL_01D9;
					case 58:
						goto IL_0846;
					case 59:
						num2 = 31;
						continue;
					case 60:
					{
						ushort ᜀ;
						switch (ᜀ)
						{
						case 513:
							spr_u = new sprᜀ(A_0, A_2.ᜀ, A_2.ᜁ, array);
							num2 = 19;
							continue;
						case 514:
						case 516:
						case 518:
							goto IL_01D9;
						case 515:
							spr_u = new spr\u2416(A_0, A_2.ᜀ, A_2.ᜁ, array);
							num2 = 56;
							continue;
						case 517:
							spr_u = new sprᮘ(A_0, A_2.ᜀ, A_2.ᜁ, array);
							num2 = 44;
							continue;
						case 519:
							spr_u = new sprᮕ(A_0, A_2.ᜀ, A_2.ᜁ, array);
							num2 = 0;
							continue;
						default:
							num2 = 1;
							continue;
						}
						break;
					}
					case 61:
						goto IL_0846;
					case 62:
					{
						ushort ᜀ;
						if (ᜀ != 60)
						{
							num2 = 26;
							continue;
						}
						spr_u = new spr\u20E7(A_0, A_2.ᜀ, A_2.ᜁ, array);
						num2 = 55;
						continue;
					}
					case 63:
					{
						ushort ᜀ;
						if (ᜀ <= 1054)
						{
							num2 = 11;
							continue;
						}
						num2 = 23;
						continue;
					}
					case 64:
					{
						ushort ᜀ;
						if (ᜀ != 133)
						{
							num2 = 54;
							continue;
						}
						spr_u = new spr᭒(A_0, A_2.ᜀ, A_2.ᜁ, array);
						num2 = 6;
						continue;
					}
					case 65:
						goto IL_0846;
					case 66:
					{
						ushort ᜀ;
						if (ᜀ == 2057)
						{
							num2 = 34;
							continue;
						}
						goto IL_01D9;
					}
					case 67:
					{
						ushort ᜀ;
						switch (ᜀ)
						{
						case 189:
							spr_u = new spr\u222A(A_0, A_2.ᜀ, A_2.ᜁ, array);
							num2 = 41;
							continue;
						case 190:
							goto IL_08D4;
						default:
							num2 = 53;
							continue;
						}
						break;
					}
					case 68:
						goto IL_0846;
					case 69:
						num2 = 5;
						continue;
					}
					break;
					IL_01D9:
					spr_u = new spr\u2320(A_0, A_2.ᜀ, A_2.ᜁ, array);
					num2 = 68;
					continue;
					IL_039E:
					num2 = 64;
					continue;
					IL_0846:
					spr_u1DCF.ᜀ = 0;
					spr_u1DCF.ᜁ = 0;
					array2 = new byte[spr\u1DCF.ᜀ()];
					num2 = 45;
					continue;
					IL_08B4:
					A_1.Seek((long)(-(long)spr\u1DCF.ᜀ()), SeekOrigin.Current);
					num2 = 16;
					continue;
					IL_08D4:
					spr_u = new sprḐ(A_0, A_2.ᜀ, A_2.ᜁ, array);
					num2 = 20;
				}
			}
			IL_0420:
			return spr_u;
			IL_0728:
			throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("吜焞圠䈢䤤並䴨搪崬䨮䌰刲䄴帶嘸唺戼稾㥀⁂⁄⭆ᭈ⹊⹌⁎⍐㝒", num)));
		}
		}
	}

	// Token: 0x060003FC RID: 1020 RVA: 0x00026FD8 File Offset: 0x00025FD8
	public static string ᜀ(CellColor A_0)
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
		return spr\u2009.᠑[(int)A_0].ToString();
	}

	// Token: 0x060003FD RID: 1021 RVA: 0x00027024 File Offset: 0x00026024
	public static CellColor ᜄ(string A_0)
	{
		int num = 12;
		CellColor cellColor;
		for (;;)
		{
			int num2 = spr\u2009.᠑.GetLowerBound(0);
			int num3 = 1;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (num2 > spr\u2009.᠑.GetUpperBound(0))
					{
						num3 = 3;
						continue;
					}
					try
					{
						num3 = 0;
						for (;;)
						{
							switch (num3)
							{
							case 1:
								cellColor = (CellColor)num2;
								num3 = 3;
								continue;
							case 2:
								goto IL_00CE;
							case 3:
								goto IL_00C4;
							}
							if (Convert.ToUInt32(A_0) == spr\u2009.᠑[num2])
							{
								num3 = 1;
							}
							else
							{
								num3 = 2;
							}
						}
						IL_00C4:
						goto IL_00F2;
						IL_00CE:
						goto IL_0073;
					}
					catch (Exception ex)
					{
						throw new Exception(ex.Message + HyperlinksCollectionEditor.b("┧\u2029琫䈭䌯朱䀳張吷䤹ػнጿ㙁㙃瑅၇♉㽋\u0d4d㱏⁑硓⁕㥗⡙晛", num));
					}
					return CellColor.Black;
					IL_0073:
					num2++;
					num3 = 2;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return CellColor.Black;
					default:
						if (false)
						{
						}
						goto IL_0053;
					}
					break;
				case 2:
					goto IL_0053;
				case 3:
					return CellColor.Black;
				}
				break;
				IL_0053:
				num3 = 0;
			}
		}
		return CellColor.Black;
		IL_00F2:
		if (true)
		{
		}
		return cellColor;
	}

	// Token: 0x060003FE RID: 1022 RVA: 0x00027148 File Offset: 0x00026148
	internal static Image ᜃ(string A_0)
	{
		Image image;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return image;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		WebRequest webRequest = WebRequest.Create(A_0);
		try
		{
			image = Image.FromStream(webRequest.GetResponse().GetResponseStream());
		}
		catch (Exception)
		{
			image = null;
		}
		return image;
	}

	// Token: 0x060003FF RID: 1023 RVA: 0x000271B8 File Offset: 0x000261B8
	internal static FileStream ᜂ(string A_0)
	{
		FileStream fileStream;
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
			WebRequest webRequest = WebRequest.Create(A_0);
			try
			{
				if (true)
				{
				}
				fileStream = (FileStream)webRequest.GetResponse().GetResponseStream();
			}
			catch (Exception)
			{
				fileStream = null;
			}
			break;
		}
		}
		return fileStream;
	}

	// Token: 0x06000400 RID: 1024 RVA: 0x00027228 File Offset: 0x00026228
	internal static bool ᜀ()
	{
		if (true)
		{
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0037;
		}
		if (false)
		{
		}
		if (Environment.UserInteractive)
		{
			return false;
		}
		IL_0037:
		return HttpContext.Current != null;
	}

	// Token: 0x06000401 RID: 1025 RVA: 0x0002727C File Offset: 0x0002627C
	internal static bool ᜁ(string A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			num = 1;
			break;
		}
		for (;;)
		{
			WebRequest webRequest;
			switch (num)
			{
			case 0:
				try
				{
					Image.FromStream(webRequest.GetResponse().GetResponseStream());
					return true;
				}
				catch (Exception)
				{
					return false;
				}
				goto IL_006D;
			case 2:
				goto IL_006D;
			}
			if (sprᮌ.ᜀ())
			{
				num = 2;
				continue;
			}
			break;
			IL_006D:
			webRequest = WebRequest.Create(A_0);
			if (true)
			{
			}
			num = 0;
		}
		return File.Exists(A_0);
	}

	// Token: 0x06000402 RID: 1026 RVA: 0x00027328 File Offset: 0x00026328
	public static CellPictureType ᜀ(string A_0)
	{
		int num = 11;
		for (;;)
		{
			string text = Path.GetExtension(A_0).Trim().ToUpper();
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (text == HyperlinksCollectionEditor.b("戦搨洪", num))
					{
						num2 = 12;
						continue;
					}
					num2 = 16;
					continue;
				case 1:
					if (true)
					{
					}
					num2 = 15;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return CellPictureType.EMF;
					default:
						if (false)
						{
						}
						num2 = 13;
						continue;
					}
					break;
				case 3:
					return CellPictureType.DIB;
				case 4:
					num2 = 9;
					continue;
				case 5:
					if (!(text == HyperlinksCollectionEditor.b("眦木氪", num)))
					{
						num2 = 6;
						continue;
					}
					return CellPictureType.PNG;
				case 6:
					num2 = 17;
					continue;
				case 7:
					return CellPictureType.WMF;
				case 8:
					if (text.Length > 0)
					{
						num2 = 4;
						continue;
					}
					return CellPictureType.Undefined;
				case 9:
					if (text[0] == '.')
					{
						num2 = 18;
						continue;
					}
					return CellPictureType.Undefined;
				case 10:
					if (text == HyperlinksCollectionEditor.b("攦搨笪", num))
					{
						num2 = 3;
						continue;
					}
					return CellPictureType.Undefined;
				case 11:
					goto IL_00E9;
				case 12:
					goto IL_021B;
				case 13:
					if (text == HyperlinksCollectionEditor.b("瀦搨洪", num))
					{
						num2 = 7;
						continue;
					}
					num2 = 0;
					continue;
				case 14:
					goto IL_01BF;
				case 15:
					if (text == HyperlinksCollectionEditor.b("洦礨渪樬", num))
					{
						num2 = 11;
						continue;
					}
					num2 = 5;
					continue;
				case 16:
					if (!(text == HyperlinksCollectionEditor.b("洦礨氪", num)))
					{
						num2 = 1;
						continue;
					}
					return CellPictureType.JPEG;
				case 17:
					if (text == HyperlinksCollectionEditor.b("怦怨洪", num))
					{
						num2 = 14;
						continue;
					}
					num2 = 10;
					continue;
				case 18:
					text = text.Remove(0, 1);
					num2 = 2;
					continue;
				}
				break;
			}
		}
		IL_00E9:
		return CellPictureType.JPEG;
		IL_01BF:
		return CellPictureType.PNG;
		IL_021B:
		return CellPictureType.EMF;
	}
}
