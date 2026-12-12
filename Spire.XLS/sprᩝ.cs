using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using Spire.Xls;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020003F5 RID: 1013
[spr\u2593(TBIFFRecord.RangeProtection)]
[CLSCompliant(false)]
internal class spr\u1A5D : BiffRecordRaw
{
	// Token: 0x06003CEF RID: 15599 RVA: 0x002207F4 File Offset: 0x0021F7F4
	public IgnoreErrorType ᜁ()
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
		return this.ᜇ;
	}

	// Token: 0x06003CF0 RID: 15600 RVA: 0x00220838 File Offset: 0x0021F838
	public void ᜀ(IgnoreErrorType A_0)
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
		this.ᜇ = A_0;
	}

	// Token: 0x06003CF1 RID: 15601 RVA: 0x0022087C File Offset: 0x0021F87C
	public spr\u1F7E ᜂ()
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
		return this.ᜈ;
	}

	// Token: 0x06003CF2 RID: 15602 RVA: 0x002208C0 File Offset: 0x0021F8C0
	public void ᜀ(spr\u1F7E A_0)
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
		this.ᜈ = A_0;
	}

	// Token: 0x06003CF3 RID: 15603 RVA: 0x00220904 File Offset: 0x0021F904
	public virtual int ᜃ()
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
		return 39;
	}

	// Token: 0x06003CF4 RID: 15604 RVA: 0x00220944 File Offset: 0x0021F944
	public spr\u1A5D()
	{
		byte[] array = new byte[6];
		array[0] = 4;
		this.ᜆ = array;
		base..ctor();
	}

	// Token: 0x06003CF5 RID: 15605 RVA: 0x00220984 File Offset: 0x0021F984
	public spr\u1A5D(Stream A_0, out int A_1)
	{
		byte[] array = new byte[6];
		array[0] = 4;
		this.ᜆ = array;
		base..ctor(A_0, out A_1);
	}

	// Token: 0x06003CF6 RID: 15606 RVA: 0x002209C4 File Offset: 0x0021F9C4
	public spr\u1A5D(int A_0)
	{
		byte[] array = new byte[6];
		array[0] = 4;
		this.ᜆ = array;
		base..ctor(A_0);
	}

	// Token: 0x06003CF7 RID: 15607 RVA: 0x00220A04 File Offset: 0x0021FA04
	public virtual void ᜀ(DataProvider A_0, int A_1, int A_2, ExcelVersion A_3)
	{
		int num = 13;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = (int)A_0.ReadUInt16(A_1 + 19);
				int num3 = 27 + num2 * 8;
				int num4 = 0;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num3 > A_2)
						{
							num4 = 1;
							continue;
						}
						this.ᜇ = (IgnoreErrorType)A_0.ReadUInt16(A_1 + num3);
						A_1 += 27;
						num4 = 6;
						continue;
					case 1:
						goto IL_006B;
					case 2:
						return;
					case 3:
						goto IL_010F;
					case 4:
					{
						int num5;
						if (num5 >= num2)
						{
							num4 = 2;
							continue;
						}
						if (true)
						{
						}
						int num6 = (int)A_0.ReadUInt16(A_1);
						A_1 += 2;
						int num7 = (int)A_0.ReadUInt16(A_1);
						A_1 += 2;
						int num8 = (int)A_0.ReadUInt16(A_1);
						A_1 += 2;
						int num9 = (int)A_0.ReadUInt16(A_1);
						A_1 += 2;
						Rectangle rectangle = new Rectangle(num8, num6, num9 - num8, num7 - num6);
						this.ᜈ.ᜄ(rectangle);
						num5++;
						num4 = 5;
						continue;
					}
					case 5:
						goto IL_010F;
					case 6:
					{
						if (this.ᜇ == IgnoreErrorType.None)
						{
							num4 = 7;
							continue;
						}
						this.ᜈ = new spr\u1F7E(this.ᜇ);
						int num5 = 0;
						num4 = 3;
						continue;
					}
					case 7:
						return;
					}
					break;
					IL_010F:
					num4 = 4;
				}
			}
			IL_006B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (false)
				{
				}
				throw new ApplicationException(RecordTableEnumerator.b("B⑄⥆❈⑊㥌潎⅐㉒❔\u2456㱘筚㹜⩞፠ᅢd०ᵨ䭪Ὤ੮ተᱲݴ፶坸", num));
			}
			return;
		}
	}

	// Token: 0x06003CF8 RID: 15608 RVA: 0x00220BAC File Offset: 0x0021FBAC
	public virtual void ᜀ(DataProvider A_0, int A_1, ExcelVersion A_2)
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
			switch (0)
			{
			}
			break;
		}
		for (;;)
		{
			this.m_iLength = this.GetStoreSize(A_2);
			A_0.WriteBytes(A_1, this.ᜅ, 0, this.ᜅ.Length);
			A_1 += 19;
			List<Rectangle> list = this.ᜈ.ᜂ();
			int count = list.Count;
			A_0.WriteUInt16(A_1, (ushort)count);
			A_1 += 2;
			int num = this.ᜆ.Length;
			A_0.WriteBytes(A_1, this.ᜆ, 0, num);
			A_1 += num;
			int num2 = 0;
			int num3 = 3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num3)
				{
				case 0:
				{
					if (num2 >= count)
					{
						num3 = 1;
						continue;
					}
					Rectangle rectangle = list[num2];
					A_0.WriteUInt16(A_1, (ushort)rectangle.Y);
					A_1 += 2;
					A_0.WriteUInt16(A_1, (ushort)rectangle.Bottom);
					A_1 += 2;
					A_0.WriteUInt16(A_1, (ushort)rectangle.X);
					A_1 += 2;
					A_0.WriteUInt16(A_1, (ushort)rectangle.Right);
					A_1 += 2;
					num2++;
					num3 = 2;
					continue;
				}
				case 1:
					goto IL_00DE;
				case 2:
					goto IL_00C2;
				case 3:
					goto IL_00C2;
				}
				break;
				IL_00C2:
				num3 = 0;
			}
		}
		IL_00DE:
		A_0.WriteInt32(A_1, (int)this.ᜇ);
	}

	// Token: 0x06003CF9 RID: 15609 RVA: 0x00220D20 File Offset: 0x0021FD20
	public virtual int ᜀ(ExcelVersion A_0)
	{
		for (;;)
		{
			this.ᜀ();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0042;
					default:
						goto IL_0068;
					}
					break;
				case 1:
					if (this.ᜈ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0042;
				case 2:
					num = 3;
					continue;
				case 3:
					goto IL_0079;
				}
				break;
				IL_0042:
				num = 0;
			}
		}
		IL_0068:
		if (false)
		{
		}
		int num2 = 0;
		goto IL_008B;
		IL_0079:
		num2 = this.ᜈ.ᜂ().Count;
		IL_008B:
		int num3 = num2;
		return 27 + num3 * 8 + 4;
	}

	// Token: 0x06003CFA RID: 15610 RVA: 0x00220DC4 File Offset: 0x0021FDC4
	private void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				List<Rectangle> list = this.ᜈ.ᜂ();
				int num = 9;
				for (;;)
				{
					SortedDictionary<int, SortedList<int, Rectangle>> sortedDictionary;
					Rectangle rectangle;
					SortedList<int, Rectangle> sortedList;
					int num2;
					int num3;
					int num4;
					int count;
					switch (num)
					{
					case 0:
						goto IL_0171;
					case 1:
						goto IL_019C;
					case 2:
						if (!sortedDictionary.TryGetValue(rectangle.Top, out sortedList))
						{
							num = 8;
							continue;
						}
						goto IL_02AF;
					case 3:
						if (num2 == num3)
						{
							num = 11;
							continue;
						}
						goto IL_019C;
					case 4:
					{
						this.ᜈ.ᜃ();
						SortedDictionary<int, SortedList<int, Rectangle>>.KeyCollection.Enumerator enumerator = sortedDictionary.Keys.GetEnumerator();
						num = 12;
						continue;
					}
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0205;
						default:
							if (false)
							{
							}
							goto IL_02AF;
						}
						break;
					case 6:
						goto IL_0171;
					case 7:
						num3 = list.Count;
						num = 1;
						continue;
					case 8:
						sortedList = new SortedList<int, Rectangle>();
						sortedDictionary.Add(rectangle.Top, sortedList);
						num = 5;
						continue;
					case 9:
						if (list.Count > 1)
						{
							num = 7;
							continue;
						}
						return;
					case 10:
						if (num4 >= count)
						{
							num = 4;
							continue;
						}
						rectangle = list[num4];
						num = 2;
						continue;
					case 11:
						return;
					case 12:
						try
						{
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 1:
									goto IL_012F;
								case 2:
									goto IL_012F;
								case 3:
								{
									SortedDictionary<int, SortedList<int, Rectangle>>.KeyCollection.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = 7;
										continue;
									}
									int num5 = enumerator.Current;
									IList<Rectangle> list2 = sortedDictionary[num5].Values;
									list2 = this.ᜀ(list2);
									int num6 = 0;
									int count2 = list2.Count;
									num = 2;
									continue;
								}
								case 4:
								{
									int num6;
									int count2;
									if (num6 >= count2)
									{
										num = 6;
										continue;
									}
									IList<Rectangle> list2;
									this.ᜈ.ᜄ(list2[num6]);
									num6++;
									num = 1;
									continue;
								}
								case 5:
									goto IL_015E;
								case 7:
									num = 5;
									continue;
								}
								IL_00AE:
								num = 3;
								continue;
								goto IL_00AE;
								IL_012F:
								num = 4;
							}
							IL_015E:
							goto IL_0205;
						}
						finally
						{
							SortedDictionary<int, SortedList<int, Rectangle>>.KeyCollection.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0171;
					}
					break;
					IL_0171:
					if (true)
					{
					}
					num = 10;
					continue;
					IL_019C:
					num2 = num3;
					sortedDictionary = new SortedDictionary<int, SortedList<int, Rectangle>>();
					num4 = 0;
					count = list.Count;
					num = 0;
					continue;
					IL_0205:
					num3 = this.ᜈ.ᜂ().Count;
					num = 3;
					continue;
					IL_02AF:
					sortedList.Add(rectangle.Left, rectangle);
					num4++;
					num = 6;
				}
			}
			return;
		}
	}

	// Token: 0x06003CFB RID: 15611 RVA: 0x002210B8 File Offset: 0x002200B8
	private IList<Rectangle> ᜀ(IList<Rectangle> A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 15;
			for (;;)
			{
				Rectangle rectangle2;
				List<Rectangle> list;
				int num3;
				switch (num)
				{
				case 0:
					goto IL_006C;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006C;
					default:
					{
						if (false)
						{
						}
						Rectangle rectangle = Rectangle.FromLTRB(rectangle.Left, rectangle.Top, rectangle2.Right, rectangle.Bottom);
						int num2;
						list[num2] = rectangle;
						num = 11;
						continue;
					}
					}
					break;
				case 2:
					if (true)
					{
					}
					num = 3;
					continue;
				case 3:
				{
					Rectangle rectangle;
					if (rectangle.Bottom == rectangle2.Bottom)
					{
						num = 6;
						continue;
					}
					goto IL_006E;
				}
				case 4:
					goto IL_00FD;
				case 5:
				{
					Rectangle rectangle;
					if (rectangle.Top == rectangle2.Top)
					{
						num = 2;
						continue;
					}
					goto IL_006E;
				}
				case 6:
					num = 10;
					continue;
				case 7:
				{
					if (A_0.Count == 0)
					{
						num = 4;
						continue;
					}
					list = new List<Rectangle>();
					list.Add(A_0[0]);
					num3 = 1;
					int count = A_0.Count;
					num = 8;
					continue;
				}
				case 8:
					goto IL_0139;
				case 9:
				{
					int count;
					if (num3 >= count)
					{
						num = 14;
						continue;
					}
					int num2 = list.Count - 1;
					Rectangle rectangle = list[num2];
					rectangle2 = A_0[num3];
					num = 5;
					continue;
				}
				case 10:
				{
					Rectangle rectangle;
					if (rectangle.Right + 1 == rectangle2.Left)
					{
						num = 1;
						continue;
					}
					goto IL_006E;
				}
				case 11:
					goto IL_00C8;
				case 12:
					goto IL_00C8;
				case 13:
					goto IL_0139;
				case 14:
					return list;
				}
				if (A_0 != null)
				{
					num = 0;
					continue;
				}
				break;
				IL_006C:
				num = 7;
				continue;
				IL_006E:
				list.Add(rectangle2);
				num = 12;
				continue;
				IL_00C8:
				num3++;
				num = 13;
				continue;
				IL_0139:
				num = 9;
			}
			return A_0;
			IL_00FD:
			return A_0;
		}
		}
	}

	// Token: 0x04001A46 RID: 6726
	private new const int ᜀ = 19;

	// Token: 0x04001A47 RID: 6727
	private const int ᜁ = 27;

	// Token: 0x04001A48 RID: 6728
	private const int ᜂ = 8;

	// Token: 0x04001A49 RID: 6729
	private new const int ᜃ = 4;

	// Token: 0x04001A4A RID: 6730
	public const int ᜄ = 1024;

	// Token: 0x04001A4B RID: 6731
	private readonly byte[] ᜅ = new byte[]
	{
		104, 8, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 3, 0, 0, 0, 0, 0, 0
	};

	// Token: 0x04001A4C RID: 6732
	private readonly byte[] ᜆ;

	// Token: 0x04001A4D RID: 6733
	private IgnoreErrorType ᜇ;

	// Token: 0x04001A4E RID: 6734
	private spr\u1F7E ᜈ;
}
