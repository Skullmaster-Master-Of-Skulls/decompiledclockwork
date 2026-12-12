using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Spire.Xls;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000404 RID: 1028
[spr\u2400(FormulaToken.tArray2)]
[spr\u2400(FormulaToken.tArray1)]
[spr\u2400(FormulaToken.tArray3)]
internal class spr\u2372 : Ptg, sprḝ, ICloneable
{
	// Token: 0x06003DCE RID: 15822 RVA: 0x002266F8 File Offset: 0x002256F8
	public spr\u2372()
	{
	}

	// Token: 0x06003DCF RID: 15823 RVA: 0x0022670C File Offset: 0x0022570C
	public spr\u2372(string A_0, FormulaUtil A_1)
	{
		int num = 13;
		base..ctor();
		A_0 = A_0.Substring(1, A_0.Length - 2);
		List<string> list = A_1.SplitArray(A_0, A_1.ArrayRowSeparator);
		List<string>[] array = new List<string>[list.Count];
		int i = 0;
		int count = list.Count;
		while (i < count)
		{
			string text = list[i];
			array[i] = A_1.SplitArray(text, A_1.OperandsSeparator);
			if (i > 0 && array[i].Count != array[i - 1].Count)
			{
				throw new ArgumentException(RecordTableEnumerator.b("ق⑄⑆ⅈ歊㽌⁎♐獒㱔㥖祘⽚㕜㩞䅠ᝢ⑤ᕦ᭨੪ᑬ佮ᱰٲٴͶ奸፺ᱼॾ\ue480ꎂ\uf184\uef86\uec88ꮊﺌ\uee8eﲐ\uf692떔\uf496\uf698\uf79a\ue89c\uf29e쾠莢쮤튦쒨즪좬\uddae龰", num));
			}
			i++;
		}
		this.ᜀ(array, A_1);
		this.ᜁ(2);
	}

	// Token: 0x06003DD0 RID: 15824 RVA: 0x002267C4 File Offset: 0x002257C4
	public spr\u2372(DataProvider A_0, int A_1, ExcelVersion A_2)
		: base(A_0, A_1, A_2)
	{
	}

	// Token: 0x06003DD1 RID: 15825 RVA: 0x002267DC File Offset: 0x002257DC
	public int ᜄ()
	{
		int num = 12;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = 0;
				int num3 = 15;
				for (;;)
				{
					int num4;
					switch (num3)
					{
					case 0:
						goto IL_0184;
					case 1:
					{
						int upperBound;
						if (num4 > upperBound)
						{
							num3 = 4;
							continue;
						}
						object[,] array;
						int num5;
						object obj = array[num5, num4];
						if (true)
						{
						}
						num3 = 14;
						continue;
					}
					case 2:
						goto IL_01A6;
					case 3:
					{
						object obj;
						num2 += Encoding.Unicode.GetByteCount((string)obj) + 4;
						num3 = 18;
						continue;
					}
					case 4:
					{
						int num5;
						num5++;
						num3 = 11;
						continue;
					}
					case 5:
						goto IL_0136;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return num2;
						default:
						{
							if (false)
							{
							}
							num2 += 3;
							object[,] array = this.ᜉ;
							int upperBound2 = array.GetUpperBound(0);
							int upperBound = array.GetUpperBound(1);
							int num5 = array.GetLowerBound(0);
							num3 = 0;
							continue;
						}
						}
						break;
					case 7:
						goto IL_0170;
					case 8:
						num3 = 12;
						continue;
					case 9:
					{
						object obj;
						if (!(obj is byte))
						{
							num3 = 17;
							continue;
						}
						goto IL_01A6;
					}
					case 10:
						return num2;
					case 11:
						goto IL_0184;
					case 12:
					{
						object obj;
						if (!(obj is bool))
						{
							num3 = 13;
							continue;
						}
						goto IL_01A6;
					}
					case 13:
						num3 = 9;
						continue;
					case 14:
					{
						object obj;
						if (!(obj is double))
						{
							num3 = 8;
							continue;
						}
						goto IL_01A6;
					}
					case 15:
						if (this.ᜉ != null)
						{
							num3 = 6;
							continue;
						}
						return num2;
					case 16:
					{
						int num5;
						int upperBound2;
						if (num5 > upperBound2)
						{
							num3 = 10;
							continue;
						}
						object[,] array;
						num4 = array.GetLowerBound(1);
						num3 = 19;
						continue;
					}
					case 17:
						num3 = 20;
						continue;
					case 18:
						goto IL_0170;
					case 19:
						goto IL_0136;
					case 20:
					{
						object obj;
						if (obj == null)
						{
							num3 = 2;
							continue;
						}
						num3 = 21;
						continue;
					}
					case 21:
					{
						object obj;
						if (obj is string)
						{
							num3 = 3;
							continue;
						}
						goto IL_00B8;
					}
					}
					break;
					IL_0136:
					num3 = 1;
					continue;
					IL_0170:
					num4++;
					num3 = 5;
					continue;
					IL_0184:
					num3 = 16;
					continue;
					IL_01A6:
					num2 += 9;
					num3 = 7;
				}
			}
			IL_00B8:
			throw new ArrayTypeMismatchException(RecordTableEnumerator.b("ᝁ⩃⍅ぇ㩉⥋ⵍ\u244f㝑こ癕ⱗ⍙ⱛ㭝䁟ୡ\u0a63䙥ᱧ⭩ṫᱭᅯୱ婳", num));
		}
	}

	// Token: 0x06003DD2 RID: 15826 RVA: 0x00226A80 File Offset: 0x00225A80
	public int ᜀ(DataProvider A_0, int A_1)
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
		this.ᜇ = A_0.ReadByte(A_1);
		this.ᜈ = (ushort)A_0.ReadInt16(A_1 + 1);
		return this.ᜀ(A_0, A_1 + 3, (int)(this.ᜇ + 1), (int)(this.ᜈ + 1));
	}

	// Token: 0x06003DD3 RID: 15827 RVA: 0x00226AF4 File Offset: 0x00225AF4
	private int ᜀ(DataProvider A_0, int A_1, int A_2, int A_3)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			byte b2;
			for (;;)
			{
				this.ᜉ = new object[A_3, A_2];
				int num2 = 0;
				int num3 = 6;
				for (;;)
				{
					int num4;
					switch (num3)
					{
					case 0:
						goto IL_0188;
					case 1:
					{
						byte b;
						if (b != 16)
						{
							num3 = 7;
							continue;
						}
						this.ᜉ[num2, num4] = A_0.ReadByte(A_1);
						A_1 += 8;
						num3 = 14;
						continue;
					}
					case 2:
						goto IL_0171;
					case 3:
					{
						byte b;
						switch (b)
						{
						case 0:
							this.ᜉ[num2, num4] = null;
							A_1 += 8;
							num3 = 13;
							continue;
						case 1:
						{
							double num5 = A_0.ReadDouble(A_1);
							this.ᜉ[num2, num4] = num5;
							A_1 += 8;
							num3 = 17;
							continue;
						}
						case 2:
						{
							int num6;
							string text = A_0.ReadString16Bit(A_1, out num6);
							this.ᜉ[num2, num4] = text;
							A_1 += num6;
							num3 = 2;
							continue;
						}
						case 3:
							goto IL_0087;
						case 4:
						{
							bool flag = A_0.ReadBoolean(A_1);
							this.ᜉ[num2, num4] = flag;
							A_1 += 8;
							num3 = 11;
							continue;
						}
						default:
							num3 = 12;
							continue;
						}
						break;
					}
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0139;
						default:
							if (false)
							{
							}
							goto IL_0104;
						}
						break;
					case 5:
					{
						if (num4 >= A_2)
						{
							num3 = 9;
							continue;
						}
						b2 = A_0.ReadByte(A_1++);
						byte b = b2;
						goto IL_0139;
					}
					case 6:
						goto IL_0188;
					case 7:
						num3 = 10;
						continue;
					case 8:
						return A_1;
					case 9:
						num2++;
						num3 = 0;
						continue;
					case 10:
						goto IL_01EA;
					case 11:
						goto IL_0171;
					case 12:
						num3 = 1;
						continue;
					case 13:
						goto IL_0171;
					case 14:
						goto IL_0171;
					case 15:
						goto IL_0104;
					case 16:
						if (num2 >= A_3)
						{
							num3 = 8;
							continue;
						}
						if (true)
						{
						}
						num4 = 0;
						num3 = 4;
						continue;
					case 17:
						goto IL_0171;
					}
					break;
					IL_0104:
					num3 = 5;
					continue;
					IL_0139:
					num3 = 3;
					continue;
					IL_0171:
					num4++;
					num3 = 15;
					continue;
					IL_0188:
					num3 = 16;
				}
			}
			IL_0087:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("永唺嘼儾⹀㑂⭄杆㵈㉊㵌⩎煐㩒㭔睖ⵘ\u1a5a⽜ⵞ`\u1a62彤䝦", num) + b2);
			IL_01EA:
			goto IL_0087;
		}
		}
	}

	// Token: 0x06003DD4 RID: 15828 RVA: 0x00226DC8 File Offset: 0x00225DC8
	private int ᜀ(byte[] A_0, int A_1, int A_2, int A_3)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			byte b2;
			for (;;)
			{
				this.ᜉ = new object[A_3, A_2];
				int num2 = 0;
				int num3 = 3;
				for (;;)
				{
					int num4;
					switch (num3)
					{
					case 0:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02E0;
						default:
							if (false)
							{
							}
							if (A_1 + 8 > A_0.Length)
							{
								num3 = 6;
								continue;
							}
							this.ᜉ[num2, num4] = A_0[A_1];
							A_1 += 8;
							num3 = 19;
							continue;
						}
						break;
					case 1:
					{
						if (A_1 + 8 > A_0.Length)
						{
							num3 = 5;
							continue;
						}
						bool flag = BitConverter.ToBoolean(A_0, A_1);
						this.ᜉ[num2, num4] = flag;
						A_1 += 8;
						num3 = 12;
						continue;
					}
					case 2:
						if (num2 >= A_3)
						{
							num3 = 15;
							continue;
						}
						num4 = 0;
						num3 = 9;
						continue;
					case 3:
						goto IL_01CD;
					case 4:
					{
						byte b;
						if (b != 16)
						{
							num3 = 16;
							continue;
						}
						goto IL_02E0;
					}
					case 5:
						goto IL_034F;
					case 6:
						goto IL_0327;
					case 7:
						goto IL_0101;
					case 8:
					{
						if (num4 >= A_2)
						{
							num3 = 13;
							continue;
						}
						b2 = A_0[A_1++];
						byte b = b2;
						num3 = 17;
						continue;
					}
					case 9:
						goto IL_01AB;
					case 10:
					{
						if (A_1 + 8 > A_0.Length)
						{
							num3 = 21;
							continue;
						}
						double num5 = BitConverter.ToDouble(A_0, A_1);
						this.ᜉ[num2, num4] = num5;
						A_1 += 8;
						num3 = 14;
						continue;
					}
					case 11:
						goto IL_01AB;
					case 12:
						goto IL_0106;
					case 13:
						num2++;
						num3 = 22;
						continue;
					case 14:
						goto IL_0106;
					case 15:
						return A_1;
					case 16:
						num3 = 7;
						continue;
					case 17:
					{
						byte b;
						switch (b)
						{
						case 1:
							num3 = 10;
							continue;
						case 2:
						{
							int num6;
							string string16Bit = Ptg.GetString16Bit(A_0, A_1, out num6);
							this.ᜉ[num2, num4] = string16Bit;
							A_1 += num6;
							num3 = 18;
							continue;
						}
						case 3:
							goto IL_02C1;
						case 4:
							num3 = 1;
							continue;
						default:
							num3 = 20;
							continue;
						}
						break;
					}
					case 18:
						goto IL_0106;
					case 19:
						goto IL_0106;
					case 20:
						num3 = 4;
						continue;
					case 21:
						goto IL_01A6;
					case 22:
						goto IL_01CD;
					}
					break;
					IL_0106:
					num4++;
					num3 = 11;
					continue;
					IL_01AB:
					num3 = 8;
					continue;
					IL_01CD:
					num3 = 2;
					continue;
					IL_02E0:
					num3 = 0;
				}
			}
			IL_0101:
			goto IL_02C1;
			IL_01A6:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("\u0f48≊⅌⍎ᵐ㩒♔⍖捘筚㥜㹞ᕠɢ䕤٦᭨ᥪ౬᙮兰ݲ\u1a74ᡶ奸ࡺၼṾ\ued80\uef82ꮄ", num));
			IL_02C1:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("᱈╊♌ⅎ㹐\u2452㭔睖ⵘ≚ⵜ㩞䅠\u0a62\u0b64䝦ᵨ⩪Ὤᵮၰੲ佴坶", num) + b2);
			IL_0327:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("\u0f48≊⅌⍎ᵐ㩒♔⍖捘筚㥜㹞ᕠɢ䕤٦᭨ᥪ౬᙮兰ݲ\u1a74ᡶ奸ࡺၼṾ\ued80\uef82ꮄ", num));
			IL_034F:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("\u0f48≊⅌⍎ᵐ㩒♔⍖捘筚㥜㹞ᕠɢ䕤٦᭨ᥪ౬᙮兰ݲ\u1a74ᡶ奸ࡺၼṾ\ued80\uef82ꮄ", num));
		}
		}
	}

	// Token: 0x06003DD5 RID: 15829 RVA: 0x0022712C File Offset: 0x0022612C
	private void ᜀ(List<string>[] A_0, FormulaUtil A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = A_0.Length;
				int count = A_0[0].Count;
				this.ᜇ = (byte)(count - 1);
				this.ᜈ = (ushort)(num2 - 1);
				this.ᜉ = new object[num2, count];
				int num3 = 0;
				int num4 = 3;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num3 < num2)
						{
							if (true)
							{
							}
							num4 = 8;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015C;
						default:
							if (false)
							{
							}
							num4 = 9;
							continue;
						}
						break;
					case 1:
						goto IL_0083;
					case 2:
						goto IL_0083;
					case 3:
						goto IL_00E8;
					case 4:
						goto IL_015C;
					case 5:
						goto IL_00E8;
					case 6:
						goto IL_0157;
					case 7:
					{
						int num5;
						if (num5 >= count)
						{
							num4 = 4;
							continue;
						}
						this.ᜉ[num3, num5] = this.ᜀ(A_0[num3][num5], A_1);
						num5++;
						num4 = 1;
						continue;
					}
					case 8:
					{
						if (A_0[num3].Count != count)
						{
							num4 = 6;
							continue;
						}
						int num5 = 0;
						num4 = 2;
						continue;
					}
					case 9:
						return;
					}
					break;
					IL_0083:
					num4 = 7;
					continue;
					IL_00E8:
					num4 = 0;
					continue;
					IL_015C:
					num3++;
					num4 = 5;
				}
			}
			return;
			IL_0157:
			this.ᜉ = null;
			throw new ArgumentException(RecordTableEnumerator.b("\u0d47⭉⽋♍灏⁑㭓⅕硗㍙㉛繝ᑟ\u0a61ţ䙥ᱧ⭩ṫᱭᅯୱ味᭵൷ॹࡻ幽\ue87f\ue381\uf283\ue385ꢇ黎\ued8b\ue38d\uf58f늑望\ue395\uf597\uf899鍊\uec9d肟춡슣蚥쮧얩삫\udbad\uddaf\udcb1잳颵", num));
		}
	}

	// Token: 0x06003DD6 RID: 15830 RVA: 0x002272C0 File Offset: 0x002262C0
	private object ᜀ(string A_0, FormulaUtil A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			sprἪ sprἪ;
			double num3;
			for (;;)
			{
				Ptg[] array;
				switch (num2)
				{
				case 0:
					if ('"' == A_0[A_0.Length - 1])
					{
						if (true)
						{
						}
						num2 = 7;
						continue;
					}
					goto IL_012F;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009A;
					default:
						goto IL_00E7;
					}
					break;
				case 2:
					if (array.Length == 1)
					{
						num2 = 11;
						continue;
					}
					goto IL_0161;
				case 4:
					num2 = 2;
					continue;
				case 5:
					if (array != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_0161;
				case 6:
					if (A_0[0] == '"')
					{
						num2 = 9;
						continue;
					}
					goto IL_012F;
				case 7:
					goto IL_00CC;
				case 8:
					if (sprἪ != null)
					{
						num2 = 13;
						continue;
					}
					goto IL_0161;
				case 9:
					goto IL_009A;
				case 10:
					if (double.TryParse(A_0, NumberStyles.Any, A_1.NumberFormat, out num3))
					{
						num2 = 1;
						continue;
					}
					try
					{
						bool flag = bool.Parse(A_0.ToLower());
						return flag;
					}
					catch (FormatException)
					{
						goto IL_0163;
					}
					goto IL_01A4;
					IL_0163:
					num2 = 6;
					continue;
				case 11:
					goto IL_01A4;
				case 12:
					goto IL_0075;
				case 13:
					goto IL_01C8;
				}
				if (A_0.Length == 0)
				{
					num2 = 12;
					continue;
				}
				num2 = 10;
				continue;
				IL_009A:
				num2 = 0;
				continue;
				IL_012F:
				array = A_1.ᜃ(A_0);
				num2 = 5;
				continue;
				IL_01A4:
				sprἪ = array[0] as sprἪ;
				num2 = 8;
			}
			IL_0075:
			throw new ArgumentException(RecordTableEnumerator.b("\u033fⵁ⩃㕅㱇⭉≋㩍灏⅑⁓\u2455ㅗ㑙㭛繝\u035f\u0361\u0a63䅥ᱧ䩩\u0e6b୭偯\u1771ᥳٵ౷\u0379剻", num));
			IL_00CC:
			return A_0.Substring(1, A_0.Length - 2);
			IL_00E7:
			if (false)
			{
			}
			return num3;
			IL_0161:
			return null;
			IL_01C8:
			return sprἪ.ᜀ();
		}
		}
	}

	// Token: 0x06003DD7 RID: 15831 RVA: 0x002274D0 File Offset: 0x002264D0
	public spr\u177A ᜂ()
	{
		int num = 17;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u177A spr_u177A = new spr\u177A(false);
				spr_u177A.ᜀ(this.ᜇ);
				spr_u177A.ᜀ(BitConverter.GetBytes(this.ᜈ));
				object[,] array = this.ᜉ;
				int upperBound = array.GetUpperBound(0);
				int upperBound2 = array.GetUpperBound(1);
				int num2 = array.GetLowerBound(0);
				int num3 = 22;
				for (;;)
				{
					int num4;
					switch (num3)
					{
					case 0:
						goto IL_01E1;
					case 1:
						goto IL_026F;
					case 2:
					{
						object obj;
						if (obj is string)
						{
							num3 = 18;
							continue;
						}
						num3 = 6;
						continue;
					}
					case 3:
					{
						if (num4 > upperBound2)
						{
							num3 = 8;
							continue;
						}
						if (true)
						{
						}
						object obj = array[num2, num4];
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_029D;
						default:
							if (false)
							{
							}
							num3 = 13;
							continue;
						}
						break;
					}
					case 4:
						goto IL_0139;
					case 5:
						goto IL_026F;
					case 6:
					{
						object obj;
						if (obj is bool)
						{
							goto IL_029D;
						}
						num3 = 21;
						continue;
					}
					case 7:
						goto IL_026F;
					case 8:
						num2++;
						num3 = 0;
						continue;
					case 9:
						spr_u177A.ᜀ(0);
						spr_u177A.ᜀ(this.ᜀ());
						num3 = 1;
						continue;
					case 10:
					{
						object obj;
						if (obj == null)
						{
							num3 = 9;
							continue;
						}
						goto IL_00D2;
					}
					case 11:
						if (num2 > upperBound)
						{
							num3 = 17;
							continue;
						}
						num4 = array.GetLowerBound(1);
						num3 = 4;
						continue;
					case 12:
					{
						spr_u177A.ᜀ(1);
						object obj;
						spr_u177A.ᜀ(this.ᜀ((double)obj));
						num3 = 14;
						continue;
					}
					case 13:
					{
						object obj;
						if (obj is double)
						{
							num3 = 12;
							continue;
						}
						num3 = 2;
						continue;
					}
					case 14:
						goto IL_026F;
					case 15:
					{
						spr_u177A.ᜀ(4);
						object obj;
						spr_u177A.ᜀ(this.ᜀ((bool)obj));
						num3 = 16;
						continue;
					}
					case 16:
						goto IL_026F;
					case 17:
						return spr_u177A;
					case 18:
					{
						spr_u177A.ᜀ(2);
						object obj;
						spr_u177A.ᜀ(this.ᜀ((string)obj));
						num3 = 7;
						continue;
					}
					case 19:
						goto IL_0139;
					case 20:
					{
						spr_u177A.ᜀ(16);
						object obj;
						spr_u177A.ᜀ(this.ᜀ((byte)obj));
						num3 = 5;
						continue;
					}
					case 21:
					{
						object obj;
						if (obj is byte)
						{
							num3 = 20;
							continue;
						}
						num3 = 10;
						continue;
					}
					case 22:
						goto IL_01E1;
					}
					break;
					IL_0139:
					num3 = 3;
					continue;
					IL_01E1:
					num3 = 11;
					continue;
					IL_026F:
					num4++;
					num3 = 19;
					continue;
					IL_029D:
					num3 = 15;
				}
			}
			IL_00D2:
			throw new ArrayTypeMismatchException(RecordTableEnumerator.b("ቆ❈⹊㕌㽎㑐げ⅔㉖㵘筚⥜♞ᅠ٢䕤\u0e66ݨ䭪ᥬ\u2e6eͰŲᑴ\u0e76坸", num));
		}
	}

	// Token: 0x06003DD8 RID: 15832 RVA: 0x00227818 File Offset: 0x00226818
	private byte[] ᜀ(bool A_0)
	{
		byte[] array2;
		for (;;)
		{
			byte[] array = new byte[8];
			array2 = array;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					for (;;)
					{
						array2[0] = 1;
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0054;
						}
					}
					IL_0054:
					if (false)
					{
					}
					num = 2;
					continue;
				case 1:
					if (A_0)
					{
						num = 0;
						continue;
					}
					return array2;
				case 2:
					return array2;
				}
				break;
			}
		}
		return array2;
	}

	// Token: 0x06003DD9 RID: 15833 RVA: 0x00227894 File Offset: 0x00226894
	private byte[] ᜀ(byte A_0)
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
		byte[] array = new byte[8];
		array[0] = A_0;
		return array;
	}

	// Token: 0x06003DDA RID: 15834 RVA: 0x002278E0 File Offset: 0x002268E0
	private byte[] ᜀ()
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
		return new byte[8];
	}

	// Token: 0x06003DDB RID: 15835 RVA: 0x00227928 File Offset: 0x00226928
	private byte[] ᜀ(double A_0)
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
		return BitConverter.GetBytes(A_0);
	}

	// Token: 0x06003DDC RID: 15836 RVA: 0x0022796C File Offset: 0x0022696C
	private byte[] ᜀ(string A_0)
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
		byte[] bytes = Encoding.Unicode.GetBytes(A_0);
		byte[] array = new byte[bytes.Length + 3];
		bytes.CopyTo(array, 3);
		BitConverter.GetBytes((ushort)A_0.Length).CopyTo(array, 0);
		array[2] = 1;
		return array;
	}

	// Token: 0x06003DDD RID: 15837 RVA: 0x002279E0 File Offset: 0x002269E0
	private void ᜁ(int A_0)
	{
		int num = 16;
		for (;;)
		{
			IL_001D:
			if (true)
			{
			}
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0071;
				case 1:
					num2 = 0;
					continue;
				case 2:
					switch (A_0)
					{
					case 1:
						goto IL_0060;
					case 2:
						goto IL_0057;
					case 3:
						goto IL_008F;
					default:
						num2 = 1;
						continue;
					}
					break;
				}
				goto IL_001D;
			}
			IL_0071:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0087;
			}
		}
		IL_0057:
		this.TokenCode = FormulaToken.tArray2;
		return;
		IL_0060:
		this.TokenCode = FormulaToken.tArray1;
		return;
		IL_0087:
		if (false)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⽅♇⹉⥋㙍", num));
		IL_008F:
		this.TokenCode = FormulaToken.tArray3;
	}

	// Token: 0x06003DDE RID: 15838 RVA: 0x00227A98 File Offset: 0x00226A98
	public virtual int ᜁ(ExcelVersion A_0)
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
		return 8;
	}

	// Token: 0x06003DDF RID: 15839 RVA: 0x00227AD4 File Offset: 0x00226AD4
	public virtual string ᜀ(FormulaUtil A_0, int A_1, int A_2, bool A_3, NumberFormatInfo A_4, bool A_5)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				text += RecordTableEnumerator.b("䐾", num);
				string operandsSeparator = spr\u2372.ᜆ;
				string arrayRowSeparator = spr\u2372.ᜅ;
				int num2 = 1;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						operandsSeparator = A_0.OperandsSeparator;
						arrayRowSeparator = A_0.ArrayRowSeparator;
						goto IL_00AF;
					case 1:
						if (A_0 != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_00C7;
					case 2:
						goto IL_00C7;
					case 3:
						if (num3 != (int)this.ᜈ)
						{
							num2 = 10;
							continue;
						}
						goto IL_0239;
					case 4:
						goto IL_0239;
					case 5:
						if (num3 <= (int)this.ᜈ)
						{
							int num4 = 0;
							num2 = 8;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AF;
						default:
							if (false)
							{
							}
							num2 = 6;
							continue;
						}
						break;
					case 6:
						goto IL_028E;
					case 7:
						if (true)
						{
						}
						goto IL_0172;
					case 8:
						goto IL_0172;
					case 9:
						goto IL_024D;
					case 10:
						text += arrayRowSeparator;
						num2 = 4;
						continue;
					case 11:
						num2 = 13;
						continue;
					case 12:
					{
						int num4;
						if (num4 >= (int)this.ᜇ)
						{
							num2 = 11;
							continue;
						}
						num2 = 14;
						continue;
					}
					case 13:
					{
						int num4;
						text += ((this.ᜉ[num3, num4] is string) ? ('"' + this.ᜉ[num3, num4].ToString() + '"') : this.ᜉ[num3, (int)this.ᜇ]);
						num2 = 3;
						continue;
					}
					case 14:
					{
						int num4;
						text += ((this.ᜉ[num3, num4] is string) ? ('"' + this.ᜉ[num3, num4].ToString() + '"') : this.ᜉ[num3, num4]);
						text += operandsSeparator;
						num4++;
						num2 = 7;
						continue;
					}
					case 15:
						goto IL_024D;
					}
					break;
					IL_00AF:
					num2 = 2;
					continue;
					IL_00C7:
					num3 = 0;
					num2 = 15;
					continue;
					IL_0172:
					num2 = 12;
					continue;
					IL_0239:
					num3++;
					num2 = 9;
					continue;
					IL_024D:
					num2 = 5;
				}
			}
			IL_028E:
			return text + RecordTableEnumerator.b("䈾", num);
		}
		}
	}

	// Token: 0x06003DE0 RID: 15840 RVA: 0x00227D88 File Offset: 0x00226D88
	public virtual byte[] ᜀ(ExcelVersion A_0)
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
		byte[] array = base.ToByteArray(A_0);
		array[1] = 0;
		return array;
	}

	// Token: 0x06003DE1 RID: 15841 RVA: 0x00227DD0 File Offset: 0x00226DD0
	public static FormulaToken ᜀ(int A_0)
	{
		int num = 12;
		for (;;)
		{
			IL_001D:
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					goto IL_005D;
				case 2:
					switch (A_0)
					{
					case 1:
						return FormulaToken.tArray1;
					case 2:
						return FormulaToken.tArray2;
					case 3:
						return FormulaToken.tArray3;
					default:
						num2 = 0;
						continue;
					}
					break;
				}
				goto IL_001D;
			}
			IL_005D:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0073;
			}
		}
		return FormulaToken.tArray2;
		IL_0073:
		if (true)
		{
		}
		if (false)
		{
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭁⩃≅ⵇ㉉", num));
	}

	// Token: 0x06003DE2 RID: 15842 RVA: 0x00227E78 File Offset: 0x00226E78
	public object ᜃ()
	{
		switch (0)
		{
		default:
		{
			object obj;
			for (;;)
			{
				obj = base.Clone();
				object[,] array = this.ᜉ;
				int num = 5;
				for (;;)
				{
					int num2;
					int num3;
					int length2;
					switch (num)
					{
					case 0:
						goto IL_0129;
					case 1:
						num2++;
						num = 3;
						continue;
					case 2:
					{
						int length;
						if (num2 >= length)
						{
							num = 9;
							continue;
						}
						num3 = 0;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0135;
						default:
							if (false)
							{
							}
							num = 7;
							continue;
						}
						break;
					}
					case 3:
						if (true)
						{
						}
						goto IL_00D3;
					case 4:
					{
						int length = array.GetLength(0);
						length2 = array.GetLength(1);
						num2 = 0;
						num = 8;
						continue;
					}
					case 5:
						if (this.ᜉ != null)
						{
							num = 4;
							continue;
						}
						return obj;
					case 6:
						goto IL_0135;
					case 7:
						goto IL_0129;
					case 8:
						goto IL_00D3;
					case 9:
						return obj;
					}
					break;
					IL_0135:
					if (num3 >= length2)
					{
						num = 1;
						continue;
					}
					this.ᜉ[num2, num3] = array[num2, num3];
					num3++;
					num = 0;
					continue;
					IL_00D3:
					num = 2;
					continue;
					IL_0129:
					num = 6;
				}
			}
			return obj;
		}
		}
	}

	// Token: 0x06003DE3 RID: 15843 RVA: 0x00227FD4 File Offset: 0x00226FD4
	public virtual void ᜀ(DataProvider A_0, ref int A_1, ExcelVersion A_2)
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
		A_1 += this.GetSize(A_2) - 1;
	}

	// Token: 0x06003DE4 RID: 15844 RVA: 0x00228020 File Offset: 0x00227020
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2372()
	{
		int num = 15;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		spr\u2372.ᜅ = RecordTableEnumerator.b("繄", num);
		spr\u2372.ᜆ = RecordTableEnumerator.b("楄", num);
	}

	// Token: 0x04001A95 RID: 6805
	public const byte ᜀ = 1;

	// Token: 0x04001A96 RID: 6806
	public const byte ᜁ = 2;

	// Token: 0x04001A97 RID: 6807
	public const byte ᜂ = 4;

	// Token: 0x04001A98 RID: 6808
	public const byte ᜃ = 16;

	// Token: 0x04001A99 RID: 6809
	public const byte ᜄ = 0;

	// Token: 0x04001A9A RID: 6810
	public static readonly string ᜅ;

	// Token: 0x04001A9B RID: 6811
	public static readonly string ᜆ;

	// Token: 0x04001A9C RID: 6812
	private byte ᜇ;

	// Token: 0x04001A9D RID: 6813
	private ushort ᜈ;

	// Token: 0x04001A9E RID: 6814
	private object[,] ᜉ;
}
