using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Charts;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.TemplateMarkers;

// Token: 0x020002D3 RID: 723
internal class spr\u25CA : XlsObject, IMarkersDesigner
{
	// Token: 0x06002C4A RID: 11338 RVA: 0x0018C02C File Offset: 0x0018B02C
	static spr\u25CA()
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
		spr\u25CA.ᜇ = new List<spr\u22EA>();
		spr\u25CA.ᜈ = new Type[]
		{
			typeof(XlsWorksheet),
			typeof(XlsWorkbook)
		};
		spr\u25CA.ᜇ.Add(new spr\u227C());
		spr\u25CA.ᜇ.Add(new sprᵼ());
		spr\u25CA.ᜇ.Add(new spr\u25AF());
		spr\u25CA.ᜇ.Add(new spr\u25C1());
	}

	// Token: 0x06002C4B RID: 11339 RVA: 0x0018C0D4 File Offset: 0x0018B0D4
	public spr\u25CA(spr\u1DF5 A_0, object A_1)
	{
		int num = 9;
		this.ᜉ = new Dictionary<string, object>();
		this.ᜊ = RecordTableEnumerator.b("\u193e籀", num);
		this.ᜋ = ',';
		this.ᜌ = new Dictionary<string, VariableTypeAction>();
		base..ctor(A_0, A_1);
		this.ᜆ = base.FindParent(typeof(XlsWorkbook)) as XlsWorkbook;
		if (this.ᜆ == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("簾\u2040ⵂ⭄⡆㵈歊⭌♎㽐㝒畔❖㡘⥚㡜ㅞᕠ䍢ቤࡦ᭨jཬnṰᡲ孴", num));
		}
	}

	// Token: 0x06002C4C RID: 11340 RVA: 0x0018C160 File Offset: 0x0018B160
	public void ᜁ()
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
		this.ᜀ(UnknownVariableAction.Exception);
	}

	// Token: 0x06002C4D RID: 11341 RVA: 0x0018C1A4 File Offset: 0x0018B1A4
	public void ᜀ(UnknownVariableAction A_0)
	{
		int num = 19;
		object obj;
		IWorksheet worksheet;
		for (;;)
		{
			for (;;)
			{
				obj = base.FindParent(spr\u25CA.ᜈ);
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (obj == null)
						{
							num2 = 1;
							continue;
						}
						worksheet = obj as IWorksheet;
						this.ᜆ.InnerFormats.ᜇ();
						num2 = 2;
						continue;
					case 1:
						goto IL_004A;
					case 2:
						if (worksheet == null)
						{
							goto IL_00BC;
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
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 3:
						goto IL_00A6;
					}
					break;
				}
			}
		}
		IL_004A:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("᥈⩊㽌⩎㽐❒畔㡖㭘ㅚ㡜㱞ᕠ䍢٤٦ݨժɬ\u1b6e兰ᅲ\u1074坶ὸᑺࡼᅾ\ue580궂", num));
		IL_00A6:
		this.ᜀ(worksheet, A_0);
		return;
		IL_00BC:
		this.ᜀ((IWorkbook)obj, A_0);
	}

	// Token: 0x06002C4E RID: 11342 RVA: 0x0018C27C File Offset: 0x0018B27C
	public void ᜀ(string A_0, object A_1)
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
		this.ᜀ(A_0, A_1, VariableTypeAction.None);
	}

	// Token: 0x06002C4F RID: 11343 RVA: 0x0018C2C0 File Offset: 0x0018B2C0
	internal void ᜀ(string A_0, object A_1, VariableTypeAction A_2)
	{
		int num = 16;
		for (;;)
		{
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00E4;
				case 1:
					if (A_0.Length == 0)
					{
						num2 = 0;
						continue;
					}
					num2 = 4;
					continue;
				case 2:
					goto IL_003F;
				case 3:
					goto IL_0061;
				case 4:
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_00E9;
				}
				if (A_0 == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 1;
				}
			}
			IL_00E4:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0079;
			}
		}
		IL_003F:
		if (true)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("⡅⥇❉⥋", num));
		IL_0061:
		throw new ArgumentNullException(RecordTableEnumerator.b("ぅ⥇㡉╋⽍㉏㹑ㅓ", num));
		IL_0079:
		if (false)
		{
		}
		throw new ArgumentException(RecordTableEnumerator.b("ࡅ⥇❉⥋湍㍏㍑㩓㡕㝗⹙籛㱝՟䉡ţ\u0b65ᡧṩᕫ䁭", num));
		IL_00E9:
		this.ᜌ.Add(A_0, A_2);
		this.ᜉ.Add(A_0, A_1);
	}

	// Token: 0x06002C50 RID: 11344 RVA: 0x0018C3D0 File Offset: 0x0018B3D0
	public void ᜂ(string A_0)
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
		this.ᜌ.Remove(A_0);
		this.ᜉ.Remove(A_0);
	}

	// Token: 0x06002C51 RID: 11345 RVA: 0x0018C428 File Offset: 0x0018B428
	public void ᜀ(IWorksheet A_0)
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
		this.ᜀ(A_0, UnknownVariableAction.Exception);
	}

	// Token: 0x06002C52 RID: 11346 RVA: 0x0018C46C File Offset: 0x0018B46C
	public void ᜀ(IWorksheet A_0, UnknownVariableAction A_1)
	{
		int num = 9;
		if (A_0 == null)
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
				throw new ArgumentNullException(RecordTableEnumerator.b("䰾⥀♂⁄㍆", num));
			}
		}
		XlsWorkbook xlsWorkbook = (XlsWorkbook)A_0.Workbook;
		SSTDictionary sstdictionary = xlsWorkbook.InnerSST;
		List<int> list = sstdictionary.StartWith(this.ᜊ);
		this.ᜀ(A_0, list, A_1);
	}

	// Token: 0x06002C53 RID: 11347 RVA: 0x0018C4F4 File Offset: 0x0018B4F4
	public void ᜀ(IWorkbook A_0)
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
		this.ᜀ(A_0, UnknownVariableAction.Exception);
	}

	// Token: 0x06002C54 RID: 11348 RVA: 0x0018C538 File Offset: 0x0018B538
	public void ᜀ(IWorkbook A_0, UnknownVariableAction A_1)
	{
		int num = 15;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_005D;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num2 = 4;
				break;
			}
			break;
		}
		int num3;
		int count;
		IWorksheets worksheets;
		List<int> list;
		for (;;)
		{
			IL_003E:
			switch (num2)
			{
			case 0:
				goto IL_00E9;
			case 1:
				goto IL_0069;
			case 2:
				return;
			case 3:
				goto IL_00E9;
			case 5:
			{
				if (num3 >= count)
				{
					num2 = 2;
					continue;
				}
				IWorksheet worksheet = worksheets[num3];
				this.ᜀ(worksheet, list, A_1);
				num3++;
				num2 = 3;
				continue;
			}
			}
			goto IL_005D;
			IL_00E9:
			if (true)
			{
			}
			num2 = 5;
		}
		IL_0069:
		throw new ArgumentNullException(RecordTableEnumerator.b("❄⡆♈⁊", num));
		IL_005D:
		if (A_0 == null)
		{
			num2 = 1;
			goto IL_003E;
		}
		XlsWorkbook xlsWorkbook = (XlsWorkbook)A_0;
		SSTDictionary sstdictionary = xlsWorkbook.InnerSST;
		list = sstdictionary.StartWith(this.ᜊ);
		worksheets = A_0.Worksheets;
		num3 = 0;
		count = worksheets.Count;
		num2 = 0;
		goto IL_003E;
	}

	// Token: 0x06002C55 RID: 11349 RVA: 0x0018C65C File Offset: 0x0018B65C
	public bool ᜄ(string A_0)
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
		return this.ᜉ.ContainsKey(A_0);
	}

	// Token: 0x06002C56 RID: 11350 RVA: 0x0018C6A4 File Offset: 0x0018B6A4
	internal IConditionalFormats ᜀ(IXLSRange A_0)
	{
		CondFormatCollectionWrapper condFormatCollectionWrapper;
		for (;;)
		{
			for (;;)
			{
				condFormatCollectionWrapper = null;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜍ.ContainsKey(A_0.RangeGlobalAddress))
						{
							num = 4;
							continue;
						}
						condFormatCollectionWrapper = ((XlsRange)A_0).ConditionalFormats;
						this.ᜍ.Add(A_0.RangeGlobalAddress, condFormatCollectionWrapper);
						num = 1;
						continue;
					case 1:
						return condFormatCollectionWrapper;
					case 2:
						return condFormatCollectionWrapper;
					case 3:
						goto IL_0092;
					case 4:
						if (true)
						{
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
							condFormatCollectionWrapper = this.ᜍ[((XlsRange)A_0).RangeGlobalAddress];
							num = 2;
							continue;
						}
						break;
					case 5:
						if (this.ᜍ == null)
						{
							num = 6;
							continue;
						}
						goto IL_0092;
					case 6:
						this.ᜍ = new Dictionary<string, CondFormatCollectionWrapper>();
						num = 3;
						continue;
					}
					break;
					IL_0092:
					num = 0;
				}
			}
		}
		return condFormatCollectionWrapper;
	}

	// Token: 0x06002C57 RID: 11351 RVA: 0x0018C7B4 File Offset: 0x0018B7B4
	private void ᜀ(IWorksheet A_0, List<int> A_1, UnknownVariableAction A_2)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				IList<long> list;
				List<sprᮐ> list2;
				int count;
				int num3;
				IMigrantRange migrantRange;
				switch (num2)
				{
				case 0:
					this.ᜀ(A_0.Workbook, A_0, list, list2);
					num2 = 1;
					continue;
				case 1:
					return;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_014D;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 3:
					goto IL_0094;
				case 4:
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					goto IL_014D;
				case 5:
					goto IL_00EE;
				case 6:
					goto IL_0094;
				case 7:
					if (count > 0)
					{
						num2 = 0;
						continue;
					}
					return;
				case 8:
					if (num3 >= count)
					{
						num2 = 9;
						continue;
					}
					list2.Add(this.ᜀ(A_0, list, num3, migrantRange, A_2));
					num3++;
					num2 = 6;
					continue;
				case 9:
					this.ᜀ(list2, A_0);
					num2 = 7;
					continue;
				case 10:
					goto IL_0087;
				}
				if (A_0 == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 4;
				continue;
				IL_0094:
				num2 = 8;
				continue;
				IL_014D:
				list = this.ᜀ(A_0, A_1);
				count = list.Count;
				list2 = new List<sprᮐ>(count);
				migrantRange = new spr\u24F1((spr\u2158)base.ReservedHandle, A_0);
				num3 = 0;
				num2 = 3;
			}
			IL_0087:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("あⵄ≆ⱈ㽊", num));
			IL_00EE:
			throw new ArgumentNullException(RecordTableEnumerator.b("≂㝄㕆Ո⩊⽌⩎㵐⁒", num));
		}
		}
	}

	// Token: 0x06002C58 RID: 11352 RVA: 0x0018C960 File Offset: 0x0018B960
	private void ᜀ(List<sprᮐ> A_0, IWorksheet A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 2:
				{
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					if (true)
					{
					}
					bool flag = false;
					int num3 = 0;
					bool flag2 = false;
					Dictionary<string, CondFormatCollectionWrapper>.Enumerator enumerator = this.ᜍ.GetEnumerator();
					num2 = 5;
					continue;
				}
				case 3:
					if (A_0.Count == 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_0450;
				case 4:
					return;
				case 5:
					goto IL_00C2;
					try
					{
						for (;;)
						{
							IL_00C2:
							num2 = 4;
							for (;;)
							{
								bool flag2;
								KeyValuePair<string, CondFormatCollectionWrapper> keyValuePair;
								Rectangle rectangle;
								switch (num2)
								{
								case 0:
									goto IL_0284;
								case 2:
									if (!flag2)
									{
										num2 = 13;
										continue;
									}
									rectangle = keyValuePair.Value.ConditionalFormats.CellRectangles[0];
									num2 = 9;
									continue;
								case 3:
									goto IL_0440;
								case 5:
									try
									{
										num2 = 8;
										for (;;)
										{
											switch (num2)
											{
											case 0:
												num2 = 6;
												continue;
											case 1:
												flag2 = true;
												num2 = 13;
												continue;
											case 2:
												goto IL_0274;
											case 3:
											{
												List<sprᮐ>.Enumerator enumerator2;
												if (!enumerator2.MoveNext())
												{
													num2 = 5;
													continue;
												}
												sprᮐ sprᮐ = enumerator2.Current;
												num2 = 12;
												continue;
											}
											case 4:
												goto IL_0258;
											case 5:
												goto IL_0268;
											case 6:
											{
												bool flag;
												if (flag)
												{
													num2 = 9;
													continue;
												}
												int width;
												int num3 = width;
												num2 = 7;
												continue;
											}
											case 7:
												goto IL_0258;
											case 9:
											{
												int height;
												int num3 = height;
												num2 = 4;
												continue;
											}
											case 10:
												goto IL_0268;
											case 11:
											{
												spr\u2530 spr_u;
												Rectangle rectangle2;
												if (spr_u.ᜃ(rectangle2))
												{
													num2 = 0;
													continue;
												}
												break;
											}
											case 12:
											{
												sprᮐ sprᮐ;
												if (sprᮐ.ᜁ() == 0)
												{
													num2 = 1;
													continue;
												}
												Rectangle rectangle2 = sprᮐ.ᜀ(0);
												int width = rectangle2.Width;
												int height = rectangle2.Height;
												bool flag = width == 0;
												rectangle2.Width = 0;
												rectangle2.Height = 0;
												num2 = 11;
												continue;
											}
											}
											IL_01F2:
											num2 = 3;
											continue;
											goto IL_01F2;
											IL_0258:
											flag2 = true;
											num2 = 10;
											continue;
											IL_0268:
											num2 = 2;
										}
										IL_0274:
										goto IL_02D0;
									}
									finally
									{
										List<sprᮐ>.Enumerator enumerator2;
										((IDisposable)enumerator2).Dispose();
									}
									goto IL_0284;
									IL_02D0:
									num2 = 2;
									continue;
								case 6:
								{
									Dictionary<string, CondFormatCollectionWrapper>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 12;
										continue;
									}
									keyValuePair = enumerator.Current;
									spr\u2530 spr_u = new spr\u2530();
									IXLSRange ixlsrange = keyValuePair.Value.Range;
									Rectangle rectangle3 = sprṔ.ᜀ(ixlsrange, true);
									spr_u.ᜄ(new Rectangle[] { rectangle3 });
									num2 = 10;
									continue;
								}
								case 7:
									goto IL_0284;
								case 8:
								{
									List<sprᮐ>.Enumerator enumerator2 = A_0.GetEnumerator();
									num2 = 5;
									continue;
								}
								case 9:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_00C2;
									default:
									{
										if (false)
										{
										}
										bool flag;
										if (flag)
										{
											num2 = 11;
											continue;
										}
										int num3;
										rectangle.Width += num3;
										num2 = 0;
										continue;
									}
									}
									break;
								case 10:
								{
									IXLSRange ixlsrange;
									if (ixlsrange.Worksheet.Name.Equals(A_1.Name))
									{
										num2 = 8;
										continue;
									}
									break;
								}
								case 11:
								{
									int num3;
									rectangle.Height += num3;
									num2 = 7;
									continue;
								}
								case 12:
									num2 = 3;
									continue;
								case 13:
									goto IL_02EE;
								}
								goto IL_010C;
								IL_0284:
								keyValuePair.Value.ConditionalFormats.ᜀ(rectangle);
								flag2 = false;
								num2 = 1;
								continue;
								IL_02A7:
								num2 = 6;
								continue;
								IL_010C:
								goto IL_02A7;
							}
						}
						IL_02EE:
						throw new ArgumentException(RecordTableEnumerator.b("渹吻嬽怿ㅁ㑃⍅⭇⍉⩋❍㕏㙑瑓㕕㝗㑙㡛㝝ᑟୡ\u0b63ࡥ१٩䱫\u086dὯqᥳ\u1775౷婹\u0e7bώ\uee7f\ue581\ue183ꚅ\ue187黎겋\uef8dﺏ늑ﶓ\uf895\uee97ﮙ\uf09b\uf79d쒟芡\uf0a3쎥얧\udaa9삫쾭쒯ힱ钳\udbb5\ud9b7좹ힻ\udbbd늿\ue2c1뛃Ʂꛇ귉꧋\ue0cd", num));
						IL_0440:
						return;
					}
					finally
					{
						Dictionary<string, CondFormatCollectionWrapper>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					goto IL_0450;
				case 6:
					goto IL_046E;
				}
				if (this.ᜍ == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 3;
				continue;
				IL_0450:
				num2 = 2;
			}
			return;
			IL_046E:
			throw new ArgumentNullException(RecordTableEnumerator.b("䤹吻嬽┿㙁", num));
		}
		}
	}

	// Token: 0x06002C59 RID: 11353 RVA: 0x0018CE18 File Offset: 0x0018BE18
	private void ᜀ(IWorkbook A_0, IWorksheet A_1, IList<long> A_2, IList<sprᮐ> A_3)
	{
		int num = 5;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00C9:
			num2 = 8;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num2 = 0;
				break;
			}
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0129;
			case 2:
				if (A_3 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 5;
				continue;
			case 3:
				goto IL_0079;
			case 4:
				goto IL_008D;
			case 5:
			{
				if (A_1 == null)
				{
					num2 = 9;
					continue;
				}
				int num3 = 0;
				int count = A_2.Count;
				num2 = 4;
				continue;
			}
			case 6:
				goto IL_00C4;
			case 7:
				return;
			case 8:
			{
				int num3;
				int count;
				if (num3 >= count)
				{
					num2 = 7;
					continue;
				}
				long num4 = A_2[num3];
				sprᮐ sprᮐ = A_3[num3];
				this.ᜀ(A_0, A_1, num4, sprᮐ);
				num3++;
				num2 = 1;
				continue;
			}
			case 9:
				goto IL_0153;
			}
			if (A_2 == null)
			{
				num2 = 3;
			}
			else
			{
				if (true)
				{
				}
				num2 = 2;
			}
		}
		IL_0079:
		throw new ArgumentNullException(RecordTableEnumerator.b("娺似䴾ɀ♂⥄⭆㩈", num));
		IL_008D:
		goto IL_00C9;
		IL_00C4:
		throw new ArgumentNullException(RecordTableEnumerator.b("娺似䴾ፀ♂㙄㉆╈㽊Ὄ⹎㽐㑒ご\u2456", num));
		IL_0129:
		goto IL_00C9;
		IL_0153:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠺唼娾⑀㝂", num));
	}

	// Token: 0x06002C5A RID: 11354 RVA: 0x0018CF94 File Offset: 0x0018BF94
	private void ᜀ(IWorkbook A_0, IWorksheet A_1, long A_2, sprᮐ A_3)
	{
		switch (0)
		{
		default:
			if (true)
			{
			}
			for (;;)
			{
				IWorksheets worksheets = A_0.Worksheets;
				int num = 0;
				int count = worksheets.Count;
				int num2 = 0;
				for (;;)
				{
					int num3;
					int count2;
					ICharts charts;
					switch (num2)
					{
					case 0:
						goto IL_0110;
					case 1:
						return;
					case 2:
						if (num >= count)
						{
							num2 = 5;
							continue;
						}
						this.ᜀ(worksheets[num], A_1, A_2, A_3);
						num++;
						num2 = 3;
						continue;
					case 3:
						goto IL_0110;
					case 4:
						goto IL_00D1;
					case 5:
						goto IL_008E;
					case 6:
					{
						if (num3 >= count2)
						{
							num2 = 1;
							continue;
						}
						IChart chart = charts[num3];
						this.ᜀ(chart, A_1, A_2, A_3);
						num3++;
						num2 = 4;
						continue;
					}
					case 7:
						goto IL_00D1;
					}
					break;
					IL_008E:
					charts = A_0.Charts;
					num3 = 0;
					count2 = charts.Count;
					num2 = 7;
					continue;
					IL_00D1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008E;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					IL_0110:
					num2 = 2;
				}
			}
			return;
		}
	}

	// Token: 0x06002C5B RID: 11355 RVA: 0x0018D0D4 File Offset: 0x0018C0D4
	private void ᜀ(IWorksheet A_0, IWorksheet A_1, long A_2, sprᮐ A_3)
	{
		int num = 2;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00CD:
			num2 = 6;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num2 = 4;
				break;
			}
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				goto IL_0079;
			case 2:
				goto IL_00C8;
			case 3:
				goto IL_0157;
			case 5:
				goto IL_0099;
			case 6:
			{
				int num3;
				int count;
				if (num3 >= count)
				{
					num2 = 0;
					continue;
				}
				IChartShapes charts;
				IChartShape chartShape = charts[num3];
				this.ᜀ(chartShape, A_1, A_2, A_3);
				num3++;
				num2 = 9;
				continue;
			}
			case 7:
			{
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				IChartShapes charts = ((XlsWorksheet)A_0).Charts;
				int num3 = 0;
				int count = charts.Count;
				num2 = 5;
				continue;
			}
			case 8:
				if (A_3 == null)
				{
					num2 = 2;
					continue;
				}
				if (true)
				{
				}
				num2 = 7;
				continue;
			case 9:
				goto IL_0125;
			}
			if (A_0 == null)
			{
				num2 = 1;
			}
			else
			{
				num2 = 8;
			}
		}
		IL_0079:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬷刹夻嬽㐿", num));
		IL_0099:
		goto IL_00CD;
		IL_00C8:
		throw new ArgumentNullException(RecordTableEnumerator.b("娷伹唻刽\u243f❁㙃", num));
		IL_0125:
		goto IL_00CD;
		IL_0157:
		throw new ArgumentNullException(RecordTableEnumerator.b("䬷刹夻嬽㐿Ł⅃⩅⑇", num));
	}

	// Token: 0x06002C5C RID: 11356 RVA: 0x0018D254 File Offset: 0x0018C254
	private void ᜀ(IChart A_0, IWorksheet A_1, long A_2, sprᮐ A_3)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 16;
			for (;;)
			{
				XlsChartSeries xlsChartSeries;
				IXLSRange ixlsrange;
				IChartSerie chartSerie;
				int num3;
				int count;
				switch (num2)
				{
				case 0:
					goto IL_0163;
				case 1:
					goto IL_0187;
				case 2:
					xlsChartSeries = ((XlsChart)A_0).Series;
					num2 = 17;
					continue;
				case 3:
					goto IL_01C5;
				case 4:
					goto IL_01D7;
				case 5:
					goto IL_011D;
				case 6:
					goto IL_0089;
				case 7:
					if (this.ᜀ(ixlsrange, A_1, A_2))
					{
						num2 = 18;
						continue;
					}
					goto IL_01D7;
				case 8:
					if (!this.ᜀ(ixlsrange, A_1, A_2))
					{
						goto IL_011D;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01D7;
					default:
						if (false)
						{
						}
						num2 = 11;
						continue;
					}
					break;
				case 9:
					chartSerie.Bubbles = A_3.ᜀ(A_1);
					num2 = 3;
					continue;
				case 10:
					if (A_0 is XlsChart)
					{
						num2 = 2;
						continue;
					}
					xlsChartSeries = ((XlsChartShape)A_0).Series;
					num2 = 1;
					continue;
				case 11:
					chartSerie.Values = A_3.ᜀ(A_1);
					num2 = 5;
					continue;
				case 12:
					if (num3 >= count)
					{
						num2 = 19;
						continue;
					}
					chartSerie = xlsChartSeries[num3];
					ixlsrange = chartSerie.Values;
					num2 = 8;
					continue;
				case 13:
					if (A_3 == null)
					{
						num2 = 20;
						continue;
					}
					xlsChartSeries = null;
					num2 = 10;
					continue;
				case 14:
					goto IL_0163;
				case 15:
					if (this.ᜀ(ixlsrange, A_1, A_2))
					{
						num2 = 9;
						continue;
					}
					goto IL_01C5;
				case 17:
					goto IL_0187;
				case 18:
					chartSerie.CategoryLabels = A_3.ᜀ(A_1);
					num2 = 4;
					continue;
				case 19:
					return;
				case 20:
					goto IL_011B;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 13;
				continue;
				IL_011D:
				if (true)
				{
				}
				ixlsrange = chartSerie.CategoryLabels;
				num2 = 7;
				continue;
				IL_0163:
				num2 = 12;
				continue;
				IL_0187:
				num3 = 0;
				count = xlsChartSeries.Count;
				num2 = 0;
				continue;
				IL_01C5:
				num3++;
				num2 = 14;
				continue;
				IL_01D7:
				ixlsrange = chartSerie.Bubbles;
				num2 = 15;
			}
			IL_0089:
			throw new ArgumentNullException(RecordTableEnumerator.b("帼圾\u2040ㅂㅄ", num));
			IL_011B:
			throw new ArgumentNullException(RecordTableEnumerator.b("弼䨾⡀⽂⅄≆㭈", num));
		}
		}
	}

	// Token: 0x06002C5D RID: 11357 RVA: 0x0018D510 File Offset: 0x0018C510
	private bool ᜀ(IXLSRange A_0, IWorksheet A_1, long A_2)
	{
		int num = 18;
		int num2 = 0;
		int num4;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				return false;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BA;
				default:
					if (false)
					{
					}
					num2 = 7;
					continue;
				}
				break;
			case 3:
			{
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				int num3 = sprṔ.ᜁ(A_2);
				num4 = sprṔ.ᜀ(A_2);
				num2 = 9;
				continue;
			}
			case 4:
				goto IL_00DD;
			case 5:
				if (A_0.Column == num4)
				{
					num2 = 6;
					continue;
				}
				goto IL_0120;
			case 6:
				goto IL_010A;
			case 7:
			{
				int num3;
				if (A_0.LastRow == num3)
				{
					num2 = 8;
					continue;
				}
				goto IL_0120;
			}
			case 8:
				num2 = 5;
				continue;
			case 9:
			{
				int num3;
				if (A_0.Row == num3)
				{
					num2 = 2;
					continue;
				}
				goto IL_0120;
			}
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			IL_00BA:
			num2 = 3;
		}
		return false;
		IL_00DD:
		throw new ArgumentNullException(RecordTableEnumerator.b("㭇≉⥋⭍\u244f", num));
		IL_010A:
		return A_0.LastColumn == num4;
		IL_0120:
		if (true)
		{
		}
		return false;
	}

	// Token: 0x06002C5E RID: 11358 RVA: 0x0018D648 File Offset: 0x0018C648
	private IList<long> ᜀ(IWorksheet A_0, List<int> A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				List<long> list;
				IDictionaryEnumerator enumerator;
				int count;
				switch (num2)
				{
				case 0:
					try
					{
						num2 = 8;
						for (;;)
						{
							BiffRecordRaw biffRecordRaw;
							string text;
							switch (num2)
							{
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_028A;
								default:
								{
									if (false)
									{
									}
									long num3;
									list.Add(num3);
									num2 = 9;
									continue;
								}
								}
								break;
							case 2:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 11;
									continue;
								}
								DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
								biffRecordRaw = (BiffRecordRaw)dictionaryEntry.Value;
								long num3 = (long)dictionaryEntry.Key;
								TBIFFRecord typeCode = biffRecordRaw.TypeCode;
								num2 = 14;
								continue;
							}
							case 3:
							{
								int num4;
								if (num4 >= 0)
								{
									num2 = 17;
									continue;
								}
								break;
							}
							case 4:
								if (text.StartsWith(this.ᜊ))
								{
									num2 = 1;
									continue;
								}
								break;
							case 5:
							{
								TBIFFRecord typeCode;
								if (typeCode != TBIFFRecord.LabelSST)
								{
									num2 = 16;
									continue;
								}
								num2 = 10;
								continue;
							}
							case 7:
								goto IL_028A;
							case 10:
								if (count > 0)
								{
									num2 = 15;
									continue;
								}
								break;
							case 11:
								num2 = 7;
								continue;
							case 12:
								num2 = 0;
								continue;
							case 13:
							{
								TBIFFRecord typeCode;
								if (typeCode != TBIFFRecord.Label)
								{
									num2 = 12;
									continue;
								}
								goto IL_00D7;
							}
							case 14:
							{
								TBIFFRecord typeCode;
								if (typeCode != TBIFFRecord.RString)
								{
									num2 = 18;
									continue;
								}
								goto IL_00D7;
							}
							case 15:
							{
								spr\u1C7C spr_u1C7C = (spr\u1C7C)biffRecordRaw;
								int num5 = spr_u1C7C.ᜁ();
								int num4 = A_1.BinarySearch(num5);
								num2 = 3;
								continue;
							}
							case 16:
								num2 = 13;
								continue;
							case 17:
							{
								long num3;
								list.Add(num3);
								num2 = 6;
								continue;
							}
							case 18:
								num2 = 5;
								continue;
							}
							goto IL_00AF;
							IL_00D7:
							spr\u22BB spr_u22BB = (spr\u22BB)biffRecordRaw;
							text = spr_u22BB.ᜀ();
							num2 = 4;
							continue;
							IL_0115:
							num2 = 2;
							continue;
							IL_00AF:
							goto IL_0115;
						}
						IL_028A:
						return list;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable = enumerator as IDisposable;
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									if (disposable != null)
									{
										num2 = 2;
										continue;
									}
									goto IL_02D7;
								case 1:
									goto IL_02D5;
								case 2:
									disposable.Dispose();
									num2 = 1;
									continue;
								}
								break;
							}
						}
						IL_02D5:
						IL_02D7:;
					}
					goto IL_02D8;
				case 1:
					goto IL_004C;
				case 2:
					if (true)
					{
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				IL_02D8:
				XlsWorksheet xlsWorksheet = (XlsWorksheet)A_0;
				XlsCellRecordCollection cellRecords = xlsWorksheet.CellRecords;
				list = new List<long>();
				count = A_1.Count;
				enumerator = cellRecords.GetEnumerator();
				num2 = 0;
			}
			IL_004C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䨸区堼娾㕀", num));
		}
		}
	}

	// Token: 0x06002C5F RID: 11359 RVA: 0x0018D99C File Offset: 0x0018C99C
	private sprᮐ ᜀ(IWorksheet A_0, IList<long> A_1, int A_2, IMigrantRange A_3, UnknownVariableAction A_4)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (true)
					{
					}
					int count;
					if (A_2 > count - 1)
					{
						num2 = 7;
						continue;
					}
					goto IL_016E;
				}
				case 2:
					goto IL_00B7;
				case 3:
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 5;
					continue;
				case 4:
					if (A_2 >= 0)
					{
						num2 = 9;
						continue;
					}
					goto IL_00BC;
				case 5:
				{
					if (A_3 == null)
					{
						num2 = 6;
						continue;
					}
					int count = A_1.Count;
					num2 = 4;
					continue;
				}
				case 6:
					goto IL_0139;
				case 7:
					goto IL_0118;
				case 8:
					goto IL_0067;
				case 9:
					num2 = 0;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 8;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_0067:
			goto IL_00DE;
			IL_00B7:
			throw new ArgumentNullException(RecordTableEnumerator.b("╃㑅㩇\u0949⥋≍㱏⅑", num));
			IL_00BC:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⵃ", num), RecordTableEnumerator.b("ቃ❅⑇㽉⥋湍㍏㍑㩓㡕㝗⹙籛㱝՟䉡ࡣ\u0365᭧ᥩ䱫\u1a6dᡯ፱\u1a73噵䡷婹ᵻၽ\ue47fꊁ\ue383\uf485\ued87\ueb89\uf88b\ueb8d\ue28f늑\ue093ﺕ聯\uf499벛\uf79d\ue39f춡톣좥\udca7誩膫躭膯鲱", num));
			IL_00DE:
			throw new ArgumentNullException(RecordTableEnumerator.b("㝃⹅ⵇ⽉㡋", num));
			IL_0118:
			goto IL_00BC;
			IL_0139:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00DE;
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("⥃⽅⽇㡉ⵋ⁍\u244fQ㕓㡕㽗㽙", num));
			}
			IL_016E:
			XlsWorksheet xlsWorksheet = (XlsWorksheet)A_0;
			long num3 = A_1[A_2];
			string stringValue = xlsWorksheet.GetStringValue(num3);
			string text = stringValue;
			string text3;
			string text2 = this.ᜀ(ref stringValue, out text3);
			spr\u2064 spr_u;
			IList list = this.ᜀ(text3, out spr_u);
			spr_u.ᜀ(A_2);
			sprᮐ sprᮐ = new sprᮐ();
			spr_u.ᜀ(text);
			int num4 = sprṔ.ᜁ(num3);
			int num5 = sprṔ.ᜀ(num3);
			A_3.ResetRowColumn(num4, num5);
			this.ᜀ(text2, stringValue, A_0, A_3, A_1, list, spr_u, sprᮐ, A_4);
			return sprᮐ;
		}
		}
	}

	// Token: 0x06002C60 RID: 11360 RVA: 0x0018DB94 File Offset: 0x0018CB94
	private string ᜀ(ref string A_0, out string A_1)
	{
		int num = 18;
		int num3;
		string text2;
		for (;;)
		{
			A_1 = null;
			int num2 = 13;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					A_1 = A_0.Substring(num3 + 1, A_0.Length - num3 - 2);
					A_0 = A_0.Substring(0, num3);
					num2 = 15;
					continue;
				case 1:
					if (A_0.EndsWith(RecordTableEnumerator.b("慇", num)))
					{
						num2 = 0;
						continue;
					}
					goto IL_0139;
				case 2:
					text = A_0;
					goto IL_00B6;
				case 3:
					if (true)
					{
					}
					num2 = 1;
					continue;
				case 4:
					goto IL_006C;
				case 5:
					goto IL_00CC;
				case 6:
					goto IL_0193;
				case 7:
					if (A_0.Length != 0)
					{
						num3 = A_0.LastIndexOf('(');
						num2 = 11;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_017C;
					default:
						if (false)
						{
						}
						num2 = 14;
						continue;
					}
					break;
				case 8:
					A_0 = A_0.Remove(0, this.ᜊ.Length);
					num2 = 6;
					continue;
				case 9:
					num2 = 2;
					continue;
				case 10:
					if (A_0.StartsWith(this.ᜊ))
					{
						num2 = 8;
						continue;
					}
					goto IL_0193;
				case 11:
					if (num3 > 0)
					{
						goto IL_017C;
					}
					goto IL_0139;
				case 12:
					if (num3 < 0)
					{
						num2 = 9;
						continue;
					}
					num2 = 16;
					continue;
				case 13:
					if (A_0 == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 7;
					continue;
				case 14:
					goto IL_0111;
				case 15:
					goto IL_0139;
				case 16:
					text = A_0.Substring(0, num3);
					goto IL_00B6;
				}
				break;
				IL_00B6:
				text2 = text;
				num2 = 5;
				continue;
				IL_0139:
				num2 = 10;
				continue;
				IL_017C:
				num2 = 3;
				continue;
				IL_0193:
				num3 = A_0.IndexOf(RecordTableEnumerator.b("晇", num));
				num2 = 12;
			}
		}
		IL_006C:
		throw new ArgumentNullException(RecordTableEnumerator.b("㭇㹉㹋ᩍ㕏⩑⁓", num));
		IL_00CC:
		A_0 = ((num3 >= 0) ? A_0.Remove(0, num3 + 1) : string.Empty);
		return text2;
		IL_0111:
		throw new ArgumentException(RecordTableEnumerator.b("㭇㹉㹋ᩍ㕏⩑⁓癕畗穙⽛⩝\u125fୡ\u0a63ť䡧३൫mṯᵱs噵\u1a77ό屻᭽\ued7f\uf281\uf083ﾅꚇ", num));
	}

	// Token: 0x06002C61 RID: 11361 RVA: 0x0018DDF0 File Offset: 0x0018CDF0
	private void ᜀ(string A_0, string A_1, IWorksheet A_2, IMigrantRange A_3, IList<long> A_4, IList A_5, spr\u2064 A_6, sprᮐ A_7, UnknownVariableAction A_8)
	{
		int num = 9;
		int num2 = 0;
		object empty;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 1:
				goto IL_00F9;
			case 2:
				goto IL_00CD;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0078;
				default:
					goto IL_006A;
				}
				break;
			case 4:
				if (A_0.Length == 0)
				{
					num2 = 2;
					continue;
				}
				this.ᜉ.TryGetValue(A_0, out empty);
				num2 = 8;
				continue;
			case 5:
				goto IL_0080;
			case 6:
				num2 = 9;
				continue;
			case 7:
				num2 = 1;
				continue;
			case 8:
				if (empty == null)
				{
					num2 = 6;
					continue;
				}
				goto IL_0151;
			case 9:
				switch (A_8)
				{
				case UnknownVariableAction.Exception:
					goto IL_00FB;
				case UnknownVariableAction.Skip:
					return;
				case UnknownVariableAction.ReplaceBlank:
					empty = string.Empty;
					goto IL_0078;
				default:
					num2 = 7;
					continue;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 4;
			continue;
			IL_0078:
			num2 = 5;
		}
		IL_006A:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("䰾㕀ㅂፄ♆㭈≊ⱌⵎ㵐㙒", num));
		IL_0080:
		goto IL_0151;
		IL_00CD:
		throw new ArgumentException(RecordTableEnumerator.b("䰾㕀ㅂፄ♆㭈≊ⱌⵎ㵐㙒畔穖祘⡚⥜ⵞࡠ\u0d62ɤ䝦੨੪\u036cŮṰݲ啴ᕶᱸ孺\u187cቾ\uf180\uf782ﲄꦆ", num));
		IL_00F9:
		goto IL_0151;
		IL_00FB:
		throw new ArgumentOutOfRangeException(A_0, RecordTableEnumerator.b("樾⽀⡂⩄う❈歊ᭌ⹎⍐㩒㑔㕖㕘㹚絜繞", num));
		IL_0151:
		VariableTypeAction variableTypeAction = VariableTypeAction.None;
		this.ᜌ.TryGetValue(A_0, out variableTypeAction);
		A_3.Text = string.Empty;
		this.ᜀ(empty, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, variableTypeAction);
	}

	// Token: 0x06002C62 RID: 11362 RVA: 0x0018DF84 File Offset: 0x0018CF84
	private void ᜀ(object A_0, string A_1, IWorksheet A_2, IMigrantRange A_3, IList<long> A_4, IList A_5, spr\u2064 A_6, sprᮐ A_7, UnknownVariableAction A_8, VariableTypeAction A_9)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_01E2;
			case 1:
				if (this.ᜄ(A_0))
				{
					num = 0;
					continue;
				}
				num = 4;
				continue;
			case 2:
				goto IL_00BC;
			case 4:
				if (this.ᜃ(A_0))
				{
					num = 2;
					continue;
				}
				num = 5;
				continue;
			case 5:
				if (this.ᜂ(A_0))
				{
					num = 7;
					continue;
				}
				num = 11;
				continue;
			case 6:
				goto IL_00E3;
			case 7:
				goto IL_0098;
			case 8:
				goto IL_0051;
			case 9:
				if (this.ᜅ(A_0))
				{
					num = 6;
					continue;
				}
				num = 1;
				continue;
			case 10:
				goto IL_010A;
			case 11:
				if (this.ᜀ(A_0))
				{
					num = 10;
					continue;
				}
				goto IL_01E4;
			}
			if (this.ᜁ(A_0))
			{
				num = 8;
			}
			else
			{
				num = 9;
			}
		}
		IL_0051:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_010C;
		}
		if (false)
		{
		}
		IL_010C:
		this.ᜀ((DataView)A_0, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, A_9);
		return;
		IL_0098:
		this.ᜀ((DataTable)A_0, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, A_9);
		return;
		IL_00BC:
		this.ᜀ((DataSet)A_0, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, A_9);
		return;
		IL_00E3:
		this.ᜀ((IList)A_0, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, A_9);
		return;
		IL_010A:
		if (true)
		{
		}
		this.ᜀ((DataColumn)A_0, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, A_9);
		return;
		IL_01E2:
		this.ᜀ((ICollection)A_0, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8);
		return;
		IL_01E4:
		this.ᜀ(A_0, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, null, null);
	}

	// Token: 0x06002C63 RID: 11363 RVA: 0x0018E18C File Offset: 0x0018D18C
	private void ᜀ(object A_0, string A_1, IWorksheet A_2, IMigrantRange A_3, IList<long> A_4, IList A_5, spr\u2064 A_6, sprᮐ A_7, UnknownVariableAction A_8, string A_9, Type A_10)
	{
		int num = 3;
		int num2 = 9;
		VariableTypeAction variableTypeAction;
		for (;;)
		{
			object obj;
			switch (num2)
			{
			case 0:
				goto IL_00F7;
			case 1:
				if (A_1.Length == 0)
				{
					num2 = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0092;
				default:
					goto IL_022E;
				}
				break;
			case 2:
				obj = this.ᜀ(A_0 as string, A_10);
				goto IL_016B;
			case 3:
				obj = A_0;
				goto IL_016B;
			case 4:
				goto IL_0200;
			case 5:
				A_3.Value2 = ((A_0 != null) ? A_0 : RecordTableEnumerator.b("眸渺焼猾", num));
				num2 = 14;
				continue;
			case 6:
				if (A_10 != null)
				{
					num2 = 19;
					continue;
				}
				num2 = 10;
				continue;
			case 7:
				if (!(A_0 is string))
				{
					num2 = 8;
					continue;
				}
				num2 = 2;
				continue;
			case 8:
				num2 = 3;
				continue;
			case 10:
				A_3.Value2 = ((A_0 != null) ? A_0 : RecordTableEnumerator.b("眸渺焼猾", num));
				num2 = 4;
				continue;
			case 11:
				goto IL_0074;
			case 12:
				variableTypeAction = VariableTypeAction.DetectNumberFormat;
				A_3.NumberFormat = A_9;
				num2 = 16;
				continue;
			case 13:
				goto IL_0092;
			case 14:
				if (A_9 != null)
				{
					num2 = 12;
					continue;
				}
				goto IL_0202;
			case 15:
				if (A_1 != null)
				{
					num2 = 17;
					continue;
				}
				goto IL_00F7;
			case 16:
				goto IL_01C9;
			case 17:
				num2 = 1;
				continue;
			case 18:
				goto IL_00A1;
			case 19:
				variableTypeAction = VariableTypeAction.DetectDataType;
				num2 = 7;
				continue;
			}
			if (A_2 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 13;
			continue;
			IL_0092:
			if (A_7 == null)
			{
				num2 = 18;
				continue;
			}
			variableTypeAction = VariableTypeAction.None;
			num2 = 15;
			continue;
			IL_00F7:
			num2 = 6;
			continue;
			IL_016B:
			A_0 = obj;
			num2 = 5;
		}
		IL_0074:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨸区堼娾㕀", num));
		IL_00A1:
		throw new ArgumentNullException(RecordTableEnumerator.b("嬸为吼匾╀♂㝄", num));
		IL_01C9:
		IL_0200:
		IL_0202:
		A_7.ᜁ(A_3.Row, A_3.Column);
		return;
		IL_022E:
		if (true)
		{
		}
		if (false)
		{
		}
		A_0 = this.ᜀ(A_0, ref A_1);
		this.ᜀ(A_0, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, variableTypeAction);
	}

	// Token: 0x06002C64 RID: 11364 RVA: 0x0018E3F8 File Offset: 0x0018D3F8
	internal void ᜀ(string[] A_0, out List<string> A_1, out List<Type> A_2, VariableTypeAction A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				A_1 = new List<string>();
				A_2 = new List<Type>();
				int num = 5;
				for (;;)
				{
					string text;
					Type type;
					int num2;
					switch (num)
					{
					case 0:
						goto IL_006F;
					case 1:
						goto IL_011D;
					case 2:
						goto IL_00B9;
					case 3:
						if (true)
						{
						}
						goto IL_00B9;
					case 4:
					{
						bool flag;
						if (flag)
						{
							num = 1;
							continue;
						}
						goto IL_006F;
					}
					case 5:
					{
						if (A_3 == VariableTypeAction.None)
						{
							num = 6;
							continue;
						}
						text = null;
						type = null;
						bool flag = A_3 == VariableTypeAction.DetectNumberFormat;
						num2 = 0;
						num = 3;
						continue;
					}
					case 6:
						return;
					case 7:
						return;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_011D;
						default:
						{
							if (false)
							{
							}
							if (num2 >= A_0.Length)
							{
								num = 7;
								continue;
							}
							string text2 = A_0[num2];
							bool flag;
							this.ᜀ(text2, ref text, ref type, flag);
							num = 4;
							continue;
						}
						}
						break;
					}
					break;
					IL_006F:
					A_2.Add(type);
					num2++;
					num = 2;
					continue;
					IL_00B9:
					num = 8;
					continue;
					IL_011D:
					A_1.Add(text);
					num = 0;
				}
			}
			return;
		}
	}

	// Token: 0x06002C65 RID: 11365 RVA: 0x0018E53C File Offset: 0x0018D53C
	internal object ᜀ(string A_0, Type A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			bool flag;
			int num4;
			double num7;
			DateTime now;
			for (;;)
			{
				string text = A_0;
				int num2 = A_0.IndexOf(RecordTableEnumerator.b("浇", num));
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0210;
					case 1:
						if (bool.TryParse(A_0, out flag))
						{
							num3 = 0;
							continue;
						}
						return A_0;
					case 2:
						goto IL_00B7;
					case 3:
						if (int.TryParse(text, NumberStyles.Any, null, out num4))
						{
							num3 = 21;
							continue;
						}
						return A_0;
					case 4:
						goto IL_02AC;
					case 5:
					{
						double num5 = 0.0;
						double num6 = 0.0;
						string[] array;
						bool flag2 = double.TryParse(array[0], out num5);
						bool flag3 = double.TryParse(array[1], out num6);
						num3 = 27;
						continue;
					}
					case 6:
					{
						string[] array;
						if (array.Length == 2)
						{
							num3 = 5;
							continue;
						}
						goto IL_02E2;
					}
					case 7:
						goto IL_02E2;
					case 8:
						if (A_1 == typeof(int))
						{
							num3 = 19;
							continue;
						}
						num3 = 20;
						continue;
					case 9:
						goto IL_0392;
					case 10:
						if (double.TryParse(text, NumberStyles.Any, null, out num7))
						{
							num3 = 9;
							continue;
						}
						return A_0;
					case 11:
						now = DateTime.Now;
						num3 = 12;
						continue;
					case 12:
						if (DateTime.TryParse(A_0, null, DateTimeStyles.AdjustToUniversal, out now))
						{
							num3 = 24;
							continue;
						}
						return A_0;
					case 13:
						if (A_1 == typeof(DateTime))
						{
							num3 = 11;
							continue;
						}
						num3 = 23;
						continue;
					case 14:
						num3 = 15;
						continue;
					case 15:
					{
						bool flag3;
						if (flag3)
						{
							num3 = 22;
							continue;
						}
						goto IL_026A;
					}
					case 16:
					{
						string[] array = A_0.Split(new char[] { RecordTableEnumerator.b("杇", num)[0] });
						num3 = 6;
						continue;
					}
					case 17:
						if (num2 != -1)
						{
							num3 = 16;
							continue;
						}
						goto IL_02E2;
					case 18:
						text = A_0.Remove(num2);
						num3 = 4;
						continue;
					case 19:
						num4 = 0;
						num3 = 3;
						continue;
					case 20:
						if (A_1 == typeof(double))
						{
							num3 = 25;
							continue;
						}
						num3 = 13;
						continue;
					case 21:
						goto IL_03C5;
					case 22:
					{
						double num5;
						double num6;
						text = (num5 / num6).ToString();
						num3 = 7;
						continue;
					}
					case 23:
						if (A_1 == typeof(bool))
						{
							num3 = 28;
							continue;
						}
						return A_0;
					case 24:
						goto IL_033E;
					case 25:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B7;
						default:
							if (false)
							{
							}
							num7 = 0.0;
							num3 = 10;
							continue;
						}
						break;
					case 26:
						goto IL_02E2;
					case 27:
					{
						bool flag2;
						if (flag2)
						{
							num3 = 14;
							continue;
						}
						goto IL_026A;
					}
					case 28:
						flag = false;
						num3 = 1;
						continue;
					}
					break;
					IL_00B7:
					if (num2 != -1)
					{
						num3 = 18;
						continue;
					}
					goto IL_02AC;
					IL_026A:
					text = A_0;
					num3 = 26;
					continue;
					IL_02AC:
					num2 = A_0.IndexOf(RecordTableEnumerator.b("杇", num));
					num3 = 17;
					continue;
					IL_02E2:
					num3 = 8;
				}
			}
			IL_0210:
			return flag;
			IL_033E:
			if (true)
			{
			}
			return now;
			IL_0392:
			return num7;
			IL_03C5:
			return num4;
		}
		}
	}

	// Token: 0x06002C66 RID: 11366 RVA: 0x0018E914 File Offset: 0x0018D914
	internal object ᜀ(string A_0, ref string A_1, ref Type A_2, bool A_3)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			DateTime now;
			double num2;
			bool flag;
			int num3;
			for (;;)
			{
				string text = A_0;
				now = DateTime.Now;
				num2 = 0.0;
				flag = false;
				num3 = 0;
				int num4 = 18;
				for (;;)
				{
					string[] array;
					int num7;
					switch (num4)
					{
					case 0:
					{
						double num5 = 0.0;
						double num6 = 0.0;
						bool flag2 = double.TryParse(array[0], out num5);
						bool flag3 = double.TryParse(array[1], out num6);
						num4 = 10;
						continue;
					}
					case 1:
						goto IL_01DC;
					case 2:
						goto IL_029E;
					case 3:
						if (num7 != -1)
						{
							num4 = 8;
							continue;
						}
						goto IL_029E;
					case 4:
					{
						bool flag3;
						if (flag3)
						{
							num4 = 29;
							continue;
						}
						goto IL_027C;
					}
					case 5:
						goto IL_038A;
					case 6:
						goto IL_00D8;
					case 7:
						if (double.TryParse(text, NumberStyles.Any, null, out num2))
						{
							num4 = 27;
							continue;
						}
						num4 = 11;
						continue;
					case 8:
						text = A_0.Remove(num7);
						num4 = 2;
						continue;
					case 9:
						goto IL_038A;
					case 10:
					{
						bool flag2;
						if (flag2)
						{
							num4 = 25;
							continue;
						}
						goto IL_027C;
					}
					case 11:
						if (int.TryParse(text, NumberStyles.Currency, null, out num3))
						{
							num4 = 20;
							continue;
						}
						num4 = 13;
						continue;
					case 12:
						num4 = 22;
						continue;
					case 13:
						if (DateTime.TryParse(A_0, null, DateTimeStyles.AdjustToUniversal, out now))
						{
							num4 = 12;
							continue;
						}
						num4 = 15;
						continue;
					case 14:
						if (num7 != -1)
						{
							num4 = 21;
							continue;
						}
						goto IL_038A;
					case 15:
						if (bool.TryParse(A_0, out flag))
						{
							num4 = 1;
							continue;
						}
						return A_0;
					case 16:
						goto IL_0174;
					case 17:
						if (A_3)
						{
							if (true)
							{
							}
							num4 = 24;
							continue;
						}
						goto IL_00DD;
					case 18:
						if (A_0 == null)
						{
							num4 = 6;
							continue;
						}
						num7 = A_0.IndexOf(RecordTableEnumerator.b("ጵ", num));
						num4 = 3;
						continue;
					case 19:
						if (A_3)
						{
							num4 = 30;
							continue;
						}
						goto IL_00F1;
					case 20:
						num4 = 17;
						continue;
					case 21:
						goto IL_0104;
					case 22:
						if (A_3)
						{
							num4 = 26;
							continue;
						}
						goto IL_0256;
					case 23:
						goto IL_0200;
					case 24:
						A_1 = this.ᜆ.InnerFormats.ᜅ(A_0);
						num4 = 31;
						continue;
					case 25:
						num4 = 4;
						continue;
					case 26:
						A_1 = this.ᜆ.InnerFormats.ᜇ(A_0);
						num4 = 16;
						continue;
					case 27:
						num4 = 19;
						continue;
					case 28:
						if (array.Length == 2)
						{
							num4 = 0;
							continue;
						}
						goto IL_038A;
					case 29:
					{
						double num5;
						double num6;
						text = (num5 / num6).ToString();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0104;
						default:
							if (false)
							{
							}
							num4 = 9;
							continue;
						}
						break;
					}
					case 30:
						A_1 = this.ᜆ.InnerFormats.ᜅ(A_0);
						num4 = 23;
						continue;
					case 31:
						goto IL_01B2;
					}
					break;
					IL_0104:
					array = A_0.Split(new char[] { RecordTableEnumerator.b("\u1935", num)[0] });
					num4 = 28;
					continue;
					IL_027C:
					text = A_0;
					num4 = 5;
					continue;
					IL_029E:
					num7 = A_0.IndexOf(RecordTableEnumerator.b("\u1935", num));
					num4 = 14;
					continue;
					IL_038A:
					num4 = 7;
				}
			}
			IL_00D8:
			return RecordTableEnumerator.b("砵洷瘹瀻", num);
			IL_00DD:
			A_2 = typeof(int);
			return num3;
			IL_00F1:
			A_2 = typeof(double);
			return num2;
			IL_0174:
			goto IL_0256;
			IL_01B2:
			goto IL_00DD;
			IL_01DC:
			A_2 = typeof(bool);
			return flag;
			IL_0200:
			goto IL_00F1;
			IL_0256:
			A_2 = typeof(DateTime);
			return now;
		}
		}
	}

	// Token: 0x06002C67 RID: 11367 RVA: 0x0018ED90 File Offset: 0x0018DD90
	private object ᜀ(object A_0, ref string A_1)
	{
		int num = 3;
		PropertyInfo property;
		for (;;)
		{
			IL_0009:
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0060;
				case 1:
				{
					if (A_1.Length == 0)
					{
						num2 = 3;
						continue;
					}
					string text = this.ᜀ(ref A_1);
					Type type = A_0.GetType();
					property = type.GetProperty(text);
					num2 = 2;
					continue;
				}
				case 2:
					if (true)
					{
					}
					if (property == null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0135;
				case 3:
					goto IL_008F;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 5:
					goto IL_011F;
				case 6:
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					num2 = 1;
					continue;
				case 7:
					goto IL_00A5;
				}
				if (A_0 == null)
				{
					num2 = 0;
				}
				else
				{
					num2 = 6;
				}
			}
		}
		IL_0060:
		throw new ArgumentNullException(RecordTableEnumerator.b("伸娺儼䨾⑀", num));
		IL_008F:
		throw new ArgumentException(RecordTableEnumerator.b("䨸伺似款⑀㭂ㅄ杆摈歊㹌㭎⍐㩒㭔ざ祘㡚㱜ㅞའ\u0c62ᅤ䝦୨\u0e6a䵬੮ᱰͲŴ\u0e76坸", num));
		IL_00A5:
		throw new ArgumentNullException(RecordTableEnumerator.b("䨸伺似款⑀㭂ㅄ", num));
		IL_011F:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䨸伺似款⑀㭂ㅄ", num), RecordTableEnumerator.b("椸䤺刼伾⑀ㅂㅄ㹆楈⡊ⱌⅎ癐❒畔㕖㱘筚㭜ぞᑠ\u0d62Ť䥦䥨", num));
		IL_0135:
		A_0 = property.GetValue(A_0, null);
		return A_0;
	}

	// Token: 0x06002C68 RID: 11368 RVA: 0x0018EEE0 File Offset: 0x0018DEE0
	private void ᜀ(IList A_0, string A_1, IWorksheet A_2, IMigrantRange A_3, IList<long> A_4, IList A_5, spr\u2064 A_6, sprᮐ A_7, UnknownVariableAction A_8, VariableTypeAction A_9)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 22;
			for (;;)
			{
				string text;
				int num3;
				Type type;
				switch (num2)
				{
				case 0:
				{
					List<Type> list;
					if (list.Count > 0)
					{
						num2 = 4;
						continue;
					}
					goto IL_009E;
				}
				case 1:
				{
					List<string> list2;
					text = list2[0];
					num2 = 7;
					continue;
				}
				case 2:
				{
					int count;
					if (num3 >= count)
					{
						num2 = 10;
						continue;
					}
					num2 = 21;
					continue;
				}
				case 3:
				{
					int count;
					if (count == 0)
					{
						num2 = 6;
						continue;
					}
					List<string> list2 = new List<string>();
					List<Type> list = new List<Type>();
					num2 = 14;
					continue;
				}
				case 4:
				{
					List<Type> list;
					type = list[0];
					num2 = 18;
					continue;
				}
				case 5:
					goto IL_0149;
				case 6:
					return;
				case 7:
					goto IL_009E;
				case 8:
				{
					if (A_0 == null)
					{
						num2 = 5;
						continue;
					}
					int count = A_0.Count;
					text = null;
					type = null;
					num2 = 3;
					continue;
				}
				case 9:
					return;
				case 10:
					return;
				case 11:
					goto IL_0175;
				case 12:
				{
					List<Type> list;
					if (list.Count > 0)
					{
						num2 = 23;
						continue;
					}
					goto IL_0175;
				}
				case 13:
					if (true)
					{
					}
					goto IL_022D;
				case 14:
					if (A_0[0] is string)
					{
						num2 = 17;
						continue;
					}
					goto IL_009E;
				case 15:
					goto IL_0098;
				case 16:
				{
					List<string> list2;
					text = list2[num3];
					num2 = 11;
					continue;
				}
				case 17:
				{
					int count;
					string[] array = new string[count];
					A_0.CopyTo(array, 0);
					List<Type> list;
					List<string> list2;
					this.ᜀ(array, out list2, out list, A_9);
					num2 = 0;
					continue;
				}
				case 18:
				{
					List<string> list2;
					if (list2.Count > 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_009E;
				}
				case 19:
				{
					List<string> list2;
					if (list2.Count > 0)
					{
						num2 = 16;
						continue;
					}
					goto IL_0175;
				}
				case 20:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0124;
					default:
						if (false)
						{
						}
						goto IL_022D;
					}
					break;
				case 21:
					if (!this.ᜀ(A_2, A_3, A_4, A_5, A_6))
					{
						num2 = 9;
						continue;
					}
					num2 = 12;
					continue;
				case 23:
				{
					List<Type> list;
					type = list[num3];
					num2 = 19;
					continue;
				}
				}
				if (A_2 == null)
				{
					num2 = 15;
					continue;
				}
				goto IL_0124;
				IL_009E:
				object obj = A_0[0];
				this.ᜀ(obj, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, text, type);
				text = null;
				type = null;
				num3 = 1;
				num2 = 13;
				continue;
				IL_0124:
				num2 = 8;
				continue;
				IL_0175:
				obj = A_0[num3];
				this.ᜀ(obj, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, text, type);
				num3++;
				num2 = 20;
				continue;
				IL_022D:
				num2 = 2;
			}
			IL_0098:
			throw new ArgumentNullException(RecordTableEnumerator.b("㩈⍊⡌⩎═", num));
			IL_0149:
			throw new ArgumentNullException(RecordTableEnumerator.b("㽈⩊⅌㩎㑐", num));
		}
		}
	}

	// Token: 0x06002C69 RID: 11369 RVA: 0x0018F234 File Offset: 0x0018E234
	private void ᜀ(ICollection A_0, string A_1, IWorksheet A_2, IMigrantRange A_3, IList<long> A_4, IList A_5, spr\u2064 A_6, sprᮐ A_7, UnknownVariableAction A_8)
	{
		int num = 18;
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
			switch (0)
			{
			default:
			{
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (A_7 == null)
						{
							num2 = 6;
							continue;
						}
						bool flag = true;
						IEnumerator enumerator = A_0.GetEnumerator();
						num2 = 3;
						continue;
					}
					case 1:
						goto IL_0075;
					case 2:
						goto IL_00B7;
					case 3:
						try
						{
							num2 = 3;
							for (;;)
							{
								bool flag;
								object obj;
								switch (num2)
								{
								case 0:
									if (!flag)
									{
										num2 = 8;
										continue;
									}
									goto IL_0142;
								case 1:
									goto IL_0194;
								case 2:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 1;
										continue;
									}
									obj = enumerator.Current;
									num2 = 0;
									continue;
								}
								case 5:
									goto IL_01A0;
								case 6:
									goto IL_0142;
								case 7:
									if (this.ᜀ(A_2, A_3, A_4, A_5, A_6))
									{
										num2 = 6;
										continue;
									}
									goto IL_0194;
								case 8:
									num2 = 7;
									continue;
								}
								IL_0126:
								num2 = 2;
								continue;
								goto IL_0126;
								IL_0142:
								this.ᜀ(obj, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, null, null);
								flag = false;
								num2 = 4;
								continue;
								IL_0194:
								num2 = 5;
							}
							IL_01A0:
							return;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_01E7;
									case 1:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_01E9;
									case 2:
										disposable.Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
							IL_01E7:
							IL_01E9:;
						}
						goto IL_01EA;
					case 4:
						if (A_0 == null)
						{
							num2 = 2;
							continue;
						}
						goto IL_01EA;
					case 6:
						goto IL_0209;
					}
					if (A_2 == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 4;
					continue;
					IL_01EA:
					num2 = 0;
				}
				IL_0075:
				throw new ArgumentNullException(RecordTableEnumerator.b("㭇≉⥋⭍\u244f", num));
				IL_00B7:
				throw new ArgumentNullException(RecordTableEnumerator.b("㹇⭉⁋㭍㕏", num));
				IL_0209:
				break;
			}
			}
			break;
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("⩇㽉╋≍㑏㝑♓", num));
	}

	// Token: 0x06002C6A RID: 11370 RVA: 0x0018F480 File Offset: 0x0018E480
	private void ᜀ(DataSet A_0, string A_1, IWorksheet A_2, IMigrantRange A_3, IList<long> A_4, IList A_5, spr\u2064 A_6, sprᮐ A_7, UnknownVariableAction A_8, VariableTypeAction A_9)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 13;
			string text;
			int length;
			object value;
			DataTable dataTable;
			for (;;)
			{
				PropertyInfo propertyInfo;
				switch (num2)
				{
				case 0:
					goto IL_013F;
				case 1:
				{
					if (A_1.Length == 0)
					{
						num2 = 0;
						continue;
					}
					text = this.ᜁ(A_1);
					length = text.Length;
					int length2 = A_1.Length;
					num2 = 19;
					continue;
				}
				case 2:
					value = propertyInfo.GetValue(A_0, null);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02B8;
					default:
						if (false)
						{
						}
						num2 = 10;
						continue;
					}
					break;
				case 3:
					if (A_0 == null)
					{
						num2 = 5;
						continue;
					}
					if (true)
					{
					}
					num2 = 11;
					continue;
				case 4:
					goto IL_0090;
				case 5:
					goto IL_013D;
				case 6:
					num2 = 1;
					continue;
				case 7:
					goto IL_0176;
				case 8:
					if (A_0.Tables.Count == 1)
					{
						num2 = 12;
						continue;
					}
					goto IL_0281;
				case 9:
				{
					int length2;
					if (length2 <= length)
					{
						num2 = 14;
						continue;
					}
					num2 = 17;
					continue;
				}
				case 10:
				{
					int length2;
					if (length2 <= length)
					{
						num2 = 21;
						continue;
					}
					num2 = 7;
					continue;
				}
				case 11:
					if (A_1 != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_013F;
				case 12:
					goto IL_0168;
				case 14:
					num2 = 20;
					continue;
				case 15:
					goto IL_02F8;
				case 16:
					num2 = 9;
					continue;
				case 17:
					goto IL_009E;
				case 18:
					if ((dataTable = A_0.Tables[text]) != null)
					{
						num2 = 16;
						continue;
					}
					goto IL_0302;
				case 19:
					goto IL_02B8;
				case 20:
					goto IL_01B0;
				case 21:
					num2 = 15;
					continue;
				}
				if (A_2 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 3;
				continue;
				IL_02B8:
				if (this.ᜀ(A_0, text, out propertyInfo))
				{
					num2 = 2;
					continue;
				}
				num2 = 18;
				continue;
				IL_013F:
				num2 = 8;
			}
			IL_0090:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴽⠿❁⅃㉅", num));
			IL_009E:
			string text2 = A_1.Substring(length + 1);
			goto IL_01F4;
			IL_013D:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠽ℿ⹁ㅃ⍅", num));
			IL_0168:
			this.ᜀ(A_0.Tables[0], A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, A_9);
			return;
			IL_0176:
			string text3 = A_1.Substring(length + 1);
			goto IL_01B7;
			IL_01B0:
			text2 = string.Empty;
			goto IL_01F4;
			IL_01B7:
			A_1 = text3;
			this.ᜀ(value, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, A_9);
			return;
			IL_01F4:
			A_1 = text2;
			this.ᜀ(dataTable, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, A_9);
			return;
			IL_0281:
			throw new ArgumentException(RecordTableEnumerator.b("紽ℿⱁ捃㉅桇⍉⅋㹍㽏⁑⁓癕᱗㭙⡛㽝㍟ݡ\u1063", num));
			IL_02F8:
			text3 = string.Empty;
			goto IL_01B7;
			IL_0302:
			this.ᜀ(text, A_8, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_9);
			return;
		}
		}
	}

	// Token: 0x06002C6B RID: 11371 RVA: 0x0018F7A8 File Offset: 0x0018E7A8
	private void ᜀ(DataView A_0, string A_1, IWorksheet A_2, IMigrantRange A_3, IList<long> A_4, IList A_5, spr\u2064 A_6, sprᮐ A_7, UnknownVariableAction A_8, VariableTypeAction A_9)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			string text;
			object value;
			int length;
			DataColumn dataColumn;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					PropertyInfo propertyInfo;
					if (this.ᜀ(A_0, text, out propertyInfo))
					{
						num2 = 2;
						continue;
					}
					num2 = 10;
					continue;
				}
				case 1:
					if (true)
					{
					}
					if (A_1 == null)
					{
						goto IL_02B3;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C6;
					default:
						if (false)
						{
						}
						num2 = 17;
						continue;
					}
					break;
				case 2:
				{
					PropertyInfo propertyInfo;
					value = propertyInfo.GetValue(A_0, null);
					num2 = 15;
					continue;
				}
				case 3:
					if (A_0 == null)
					{
						num2 = 13;
						continue;
					}
					goto IL_00C6;
				case 4:
					goto IL_01DE;
				case 5:
					goto IL_019A;
				case 6:
					if (A_1.Length > 0)
					{
						num2 = 9;
						continue;
					}
					goto IL_02B3;
				case 7:
					goto IL_00B8;
				case 8:
					num2 = 11;
					continue;
				case 9:
				{
					text = this.ᜁ(A_1);
					length = text.Length;
					int length2 = A_1.Length;
					num2 = 0;
					continue;
				}
				case 10:
					if ((dataColumn = A_0.ToTable().Columns[text]) != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_0176;
				case 11:
				{
					int length2;
					if (length2 <= length)
					{
						num2 = 12;
						continue;
					}
					num2 = 18;
					continue;
				}
				case 12:
					num2 = 4;
					continue;
				case 13:
					goto IL_0142;
				case 15:
				{
					int length2;
					if (length2 <= length)
					{
						num2 = 16;
						continue;
					}
					num2 = 7;
					continue;
				}
				case 16:
					num2 = 5;
					continue;
				case 17:
					num2 = 6;
					continue;
				case 18:
					goto IL_0119;
				case 19:
					goto IL_0088;
				}
				if (A_2 == null)
				{
					num2 = 19;
					continue;
				}
				num2 = 3;
				continue;
				IL_00C6:
				num2 = 1;
			}
			IL_0088:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰾⥀♂⁄㍆", num));
			IL_00B8:
			string text2 = A_1.Substring(length + 1);
			goto IL_0298;
			IL_0119:
			string text3 = A_1.Substring(length + 1);
			goto IL_01B8;
			IL_0142:
			throw new ArgumentNullException(RecordTableEnumerator.b("䤾\u2040⽂い≆", num));
			IL_0176:
			this.ᜀ(text, A_8, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_9);
			return;
			IL_019A:
			text2 = string.Empty;
			goto IL_0298;
			IL_01B8:
			A_1 = text3;
			this.ᜀ(dataColumn, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, A_9);
			return;
			IL_01DE:
			text3 = string.Empty;
			goto IL_01B8;
			IL_0298:
			A_1 = text2;
			this.ᜀ(value, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, A_9);
			return;
			IL_02B3:
			throw new NotImplementedException();
		}
		}
	}

	// Token: 0x06002C6C RID: 11372 RVA: 0x0018FA70 File Offset: 0x0018EA70
	private void ᜀ(DataTable A_0, string A_1, IWorksheet A_2, IMigrantRange A_3, IList<long> A_4, IList A_5, spr\u2064 A_6, sprᮐ A_7, UnknownVariableAction A_8, VariableTypeAction A_9)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 10;
			int length2;
			string text;
			DataColumn dataColumn;
			object value;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 3;
					continue;
				case 1:
					goto IL_00B8;
				case 2:
				{
					int length;
					if (length <= length2)
					{
						num2 = 0;
						continue;
					}
					num2 = 1;
					continue;
				}
				case 3:
					goto IL_0195;
				case 4:
					goto IL_0088;
				case 5:
					goto IL_0111;
				case 6:
					if (A_0 == null)
					{
						num2 = 12;
						continue;
					}
					goto IL_00C6;
				case 7:
				{
					int length;
					if (length <= length2)
					{
						num2 = 18;
						continue;
					}
					num2 = 5;
					continue;
				}
				case 8:
					if (A_1.Length > 0)
					{
						num2 = 13;
						continue;
					}
					goto IL_02AE;
				case 9:
					if ((dataColumn = A_0.Columns[text]) != null)
					{
						num2 = 15;
						continue;
					}
					goto IL_0171;
				case 11:
					num2 = 8;
					continue;
				case 12:
					goto IL_013A;
				case 13:
				{
					text = this.ᜁ(A_1);
					length2 = text.Length;
					int length = A_1.Length;
					num2 = 14;
					continue;
				}
				case 14:
				{
					PropertyInfo propertyInfo;
					if (this.ᜀ(A_0, text, out propertyInfo))
					{
						num2 = 19;
						continue;
					}
					if (true)
					{
					}
					num2 = 9;
					continue;
				}
				case 15:
					num2 = 7;
					continue;
				case 16:
					goto IL_01D9;
				case 17:
					if (A_1 == null)
					{
						goto IL_02AE;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C6;
					default:
						if (false)
						{
						}
						num2 = 11;
						continue;
					}
					break;
				case 18:
					num2 = 16;
					continue;
				case 19:
				{
					PropertyInfo propertyInfo;
					value = propertyInfo.GetValue(A_0, null);
					num2 = 2;
					continue;
				}
				}
				if (A_2 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 6;
				continue;
				IL_00C6:
				num2 = 17;
			}
			IL_0088:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠺唼娾⑀㝂", num));
			IL_00B8:
			string text2 = A_1.Substring(length2 + 1);
			goto IL_0293;
			IL_0111:
			string text3 = A_1.Substring(length2 + 1);
			goto IL_01B3;
			IL_013A:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴺尼匾㑀♂", num));
			IL_0171:
			this.ᜀ(text, A_8, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_9);
			return;
			IL_0195:
			text2 = string.Empty;
			goto IL_0293;
			IL_01B3:
			A_1 = text3;
			this.ᜀ(dataColumn, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, A_9);
			return;
			IL_01D9:
			text3 = string.Empty;
			goto IL_01B3;
			IL_0293:
			A_1 = text2;
			this.ᜀ(value, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, A_9);
			return;
			IL_02AE:
			throw new NotImplementedException();
		}
		}
	}

	// Token: 0x06002C6D RID: 11373 RVA: 0x0018FD30 File Offset: 0x0018ED30
	private void ᜀ(string A_0, UnknownVariableAction A_1, string A_2, IWorksheet A_3, IMigrantRange A_4, IList<long> A_5, IList A_6, spr\u2064 A_7, sprᮐ A_8, VariableTypeAction A_9)
	{
		int num = 12;
		for (;;)
		{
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
						goto IL_00D1;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 1:
					goto IL_00C0;
				case 2:
					switch (A_1)
					{
					case UnknownVariableAction.Exception:
						goto IL_008D;
					case UnknownVariableAction.Skip:
						goto IL_00C2;
					case UnknownVariableAction.ReplaceBlank:
						goto IL_0071;
					default:
						num2 = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0071:
		this.ᜀ(string.Empty, A_2, A_3, A_4, A_5, A_6, A_7, A_8, A_1, null, null);
		return;
		IL_008D:
		throw new ApplicationException(RecordTableEnumerator.b("ᑁ╃㑅ⅇ⭉⹋≍㕏牑", num) + A_0 + RecordTableEnumerator.b("扁⩃⥅㱇橉⩋⅍╏㱑こ", num));
		IL_00C0:
		goto IL_00D1;
		IL_00C2:
		A_4.Text = A_7.ᜂ();
		return;
		IL_00D1:
		throw new ApplicationException();
	}

	// Token: 0x06002C6E RID: 11374 RVA: 0x0018FE14 File Offset: 0x0018EE14
	private void ᜀ(DataColumn A_0, string A_1, IWorksheet A_2, IMigrantRange A_3, IList<long> A_4, IList A_5, spr\u2064 A_6, sprᮐ A_7, UnknownVariableAction A_8, VariableTypeAction A_9)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				DataTable table = A_0.Table;
				DataRowCollection rows = table.Rows;
				string text = null;
				Type type = null;
				int num = 9;
				for (;;)
				{
					int num2;
					object obj;
					int count;
					bool flag;
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (num2 > 0)
						{
							num = 7;
							continue;
						}
						goto IL_00EB;
					case 2:
						goto IL_01BF;
					case 3:
						if (A_9 == VariableTypeAction.DetectDataType)
						{
							num = 8;
							continue;
						}
						goto IL_01BF;
					case 4:
						goto IL_019C;
					case 5:
						if (obj is string)
						{
							num = 12;
							continue;
						}
						goto IL_01BF;
					case 6:
						goto IL_019C;
					case 7:
						num = 13;
						continue;
					case 8:
						goto IL_00AC;
					case 9:
						if (A_9 != VariableTypeAction.DetectNumberFormat)
						{
							num = 14;
							continue;
						}
						goto IL_00AC;
					case 10:
						return;
					case 11:
						if (num2 >= count)
						{
							num = 10;
							continue;
						}
						num = 1;
						continue;
					case 12:
						this.ᜀ(obj as string, ref text, ref type, flag);
						num = 2;
						continue;
					case 13:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AC;
						default:
							if (false)
							{
							}
							if (!this.ᜀ(A_2, A_3, A_4, A_5, A_6))
							{
								num = 0;
								continue;
							}
							goto IL_00EB;
						}
						break;
					case 14:
						if (true)
						{
						}
						num = 3;
						continue;
					}
					break;
					IL_00AC:
					flag = A_9 == VariableTypeAction.DetectNumberFormat;
					obj = rows[0][A_0];
					num = 5;
					continue;
					IL_00EB:
					DataRow dataRow = rows[num2];
					object obj2 = dataRow[A_0];
					this.ᜀ(obj2, A_1, A_2, A_3, A_4, A_5, A_6, A_7, A_8, text, type);
					num2++;
					num = 6;
					continue;
					IL_019C:
					num = 11;
					continue;
					IL_01BF:
					num2 = 0;
					count = rows.Count;
					num = 4;
				}
			}
			return;
		}
	}

	// Token: 0x06002C6F RID: 11375 RVA: 0x00190028 File Offset: 0x0018F028
	private bool ᜀ(IWorksheet A_0, IMigrantRange A_1, IList<long> A_2, IList A_3, spr\u2064 A_4)
	{
		bool flag;
		for (;;)
		{
			int row;
			int column;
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
				row = A_1.Row;
				column = A_1.Column;
				this.ᜀ(A_0, ref row, ref column, A_2, A_3, A_4);
				num = 4;
				break;
			}
			for (;;)
			{
				bool flag2;
				switch (num)
				{
				case 0:
					if (flag)
					{
						num = 3;
						continue;
					}
					return flag;
				case 1:
					if (true)
					{
					}
					num = 6;
					continue;
				case 2:
					flag2 = false;
					goto IL_00A4;
				case 3:
					A_1.ResetRowColumn(row, column);
					num = 5;
					continue;
				case 4:
					if (row != 0)
					{
						num = 1;
						continue;
					}
					num = 2;
					continue;
				case 5:
					return flag;
				case 6:
					flag2 = column != 0;
					goto IL_00A4;
				}
				break;
				IL_00A4:
				flag = flag2;
				num = 0;
			}
		}
		return flag;
	}

	// Token: 0x06002C70 RID: 11376 RVA: 0x00190110 File Offset: 0x0018F110
	private bool ᜅ(object A_0)
	{
		if (true)
		{
		}
		if (A_0 != null)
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
				return A_0 is IList;
			}
		}
		return false;
	}

	// Token: 0x06002C71 RID: 11377 RVA: 0x0019015C File Offset: 0x0018F15C
	private bool ᜄ(object A_0)
	{
		if (A_0 != null)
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
				return A_0 is ICollection;
			}
		}
		if (true)
		{
		}
		return false;
	}

	// Token: 0x06002C72 RID: 11378 RVA: 0x001901A8 File Offset: 0x0018F1A8
	private bool ᜃ(object A_0)
	{
		if (A_0 != null)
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
				if (true)
				{
				}
				return A_0 is DataSet;
			}
		}
		return false;
	}

	// Token: 0x06002C73 RID: 11379 RVA: 0x001901F4 File Offset: 0x0018F1F4
	private bool ᜂ(object A_0)
	{
		if (A_0 != null)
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
				return A_0 is DataTable;
			}
		}
		if (true)
		{
		}
		return false;
	}

	// Token: 0x06002C74 RID: 11380 RVA: 0x00190240 File Offset: 0x0018F240
	private bool ᜁ(object A_0)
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
		return A_0 is DataView;
	}

	// Token: 0x06002C75 RID: 11381 RVA: 0x00190288 File Offset: 0x0018F288
	private bool ᜀ(object A_0)
	{
		if (A_0 != null)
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
				return A_0 is DataColumn;
			}
		}
		return false;
	}

	// Token: 0x06002C76 RID: 11382 RVA: 0x001902D4 File Offset: 0x0018F2D4
	private bool ᜀ(object A_0, string A_1, out PropertyInfo A_2)
	{
		int num = 16;
		for (;;)
		{
			IL_0045:
			A_2 = null;
			int num2 = 1;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0045;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						return false;
					case 1:
						if (A_0 == null)
						{
							num2 = 0;
							continue;
						}
						num2 = 5;
						continue;
					case 2:
						goto IL_0087;
					case 3:
						num2 = 4;
						continue;
					case 4:
						if (A_1.Length == 0)
						{
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						goto IL_00BA;
					case 5:
						if (A_1 != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_00A6;
					}
					goto IL_0045;
				}
			}
		}
		return false;
		IL_0087:
		IL_00A6:
		throw new ArgumentException(RecordTableEnumerator.b("㕅㱇㡉\u1c4b㱍㽏≑ᩓ㝕㕗㽙籛獝䁟ᅡ\u1063ᑥŧѩ୫乭፯፱\u1a73ᡵ\u1777\u0e79屻ᱽ\ue57fꊁ\ue183\ueb85\uf887ﺉ\uf58bꂍ", num));
		IL_00BA:
		Type type = A_0.GetType();
		A_2 = type.GetProperty(A_1);
		return A_2 != null;
	}

	// Token: 0x06002C77 RID: 11383 RVA: 0x001903B4 File Offset: 0x0018F3B4
	private string ᜀ(ref string A_0)
	{
		int num = 7;
		int num2 = 3;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0048;
			case 1:
				goto IL_004A;
			case 2:
			{
				if (A_0.Length == 0)
				{
					num2 = 4;
					continue;
				}
				int num3 = A_0.IndexOf(RecordTableEnumerator.b("ጼ", num));
				num2 = 5;
				continue;
			}
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004A;
				default:
					goto IL_00F3;
				}
				break;
			case 5:
			{
				int num3;
				if (num3 < 0)
				{
					num2 = 1;
					continue;
				}
				text = A_0.Substring(0, num3);
				A_0 = A_0.Substring(num3 + 1);
				if (true)
				{
				}
				num2 = 7;
				continue;
			}
			case 6:
				goto IL_0066;
			case 7:
				goto IL_00BC;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 2;
			continue;
			IL_004A:
			text = A_0;
			A_0 = string.Empty;
			num2 = 6;
		}
		IL_0048:
		throw new ArgumentNullException(RecordTableEnumerator.b("丼䬾㍀ᝂ⁄㽆㵈", num));
		IL_0066:
		IL_00BC:
		return text;
		IL_00F3:
		if (false)
		{
		}
		throw new ArgumentException(RecordTableEnumerator.b("丼䬾㍀ᝂ⁄㽆㵈歊恌潎≐❒❔㹖㝘㱚絜㱞`\u0d62\u0b64ࡦᵨ䭪ཬ੮兰ᙲᡴݶ൸ɺ卼", num));
	}

	// Token: 0x06002C78 RID: 11384 RVA: 0x001904F8 File Offset: 0x0018F4F8
	private string ᜁ(string A_0)
	{
		int num = 2;
		int num2 = 6;
		int num3;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00D3;
			default:
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					if (num3 >= 0)
					{
						num2 = 5;
						continue;
					}
					num2 = 3;
					continue;
				case 1:
					if (A_0.Length == 0)
					{
						num2 = 7;
						continue;
					}
					num3 = A_0.IndexOf(RecordTableEnumerator.b("ᘷ", num));
					num2 = 0;
					continue;
				case 2:
					goto IL_0072;
				case 3:
					goto IL_00B2;
				case 4:
					goto IL_0060;
				case 5:
					if (true)
					{
					}
					num2 = 2;
					continue;
				case 7:
					goto IL_00D3;
				}
				if (A_0 == null)
				{
					num2 = 4;
				}
				else
				{
					num2 = 1;
				}
				break;
			}
		}
		IL_0060:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰷弹䐻䨽", num));
		IL_0072:
		return A_0.Substring(0, num3);
		IL_00B2:
		return A_0;
		IL_00D3:
		throw new ArgumentException(RecordTableEnumerator.b("男嬹主唽┿ぁ摃㉅ⵇ㉉㡋湍㍏㍑㩓㡕㝗⹙籛㱝՟䉡ţ\u0b65ᡧṩᕫ䁭", num));
	}

	// Token: 0x06002C79 RID: 11385 RVA: 0x0019061C File Offset: 0x0018F61C
	private IList ᜀ(string A_0, out spr\u2064 A_1)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			SortedList<int, List<spr\u22EA>> sortedList;
			for (;;)
			{
				A_1 = new spr\u2064(this.ᜆ);
				sortedList = null;
				int num2 = 10;
				for (;;)
				{
					spr\u22EA spr_u22EA;
					List<spr\u22EA> list;
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_0135;
					case 1:
						if (!sortedList.TryGetValue(spr_u22EA.ᜀ(), out list))
						{
							num2 = 12;
							continue;
						}
						goto IL_0238;
					case 2:
						spr_u22EA.ᜀ(A_1);
						num2 = 6;
						continue;
					case 3:
						goto IL_013A;
					case 4:
					{
						string[] array = A_0.Split(new char[] { this.ᜋ });
						int num3 = array.Length;
						sortedList = new SortedList<int, List<spr\u22EA>>(num3);
						num4 = 0;
						num2 = 14;
						continue;
					}
					case 5:
						goto IL_0238;
					case 6:
						goto IL_00D9;
					case 7:
						if (spr_u22EA.ᜂ())
						{
							num2 = 2;
							continue;
						}
						goto IL_00D9;
					case 8:
						if (A_0.Length != 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_028E;
					case 9:
						if (spr_u22EA.ᜁ())
						{
							num2 = 18;
							continue;
						}
						goto IL_013A;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_010E;
						default:
							if (false)
							{
							}
							if (A_0 != null)
							{
								num2 = 17;
								continue;
							}
							goto IL_028E;
						}
						break;
					case 11:
						if (true)
						{
						}
						if (spr_u22EA == null)
						{
							num2 = 0;
							continue;
						}
						num2 = 7;
						continue;
					case 12:
					{
						list = new List<spr\u22EA>();
						int num5;
						sortedList.Add(num5, list);
						num2 = 5;
						continue;
					}
					case 13:
					{
						int num3;
						if (num4 >= num3)
						{
							num2 = 16;
							continue;
						}
						string[] array;
						string text = array[num4];
						spr_u22EA = this.ᜀ(text);
						goto IL_010E;
					}
					case 14:
						goto IL_01C6;
					case 15:
						goto IL_01C6;
					case 16:
						goto IL_01E5;
					case 17:
						num2 = 8;
						continue;
					case 18:
					{
						int num5 = spr_u22EA.ᜀ();
						num2 = 1;
						continue;
					}
					}
					break;
					IL_00D9:
					num2 = 9;
					continue;
					IL_010E:
					num2 = 11;
					continue;
					IL_013A:
					num4++;
					num2 = 15;
					continue;
					IL_01C6:
					num2 = 13;
					continue;
					IL_0238:
					list.Add(spr_u22EA);
					num2 = 3;
				}
			}
			IL_0135:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("眵䨷崹䤻匽┿ⱁぃ", num), RecordTableEnumerator.b("挵嘷儹刻儽㜿ⱁ摃⭅⥇㡉❋⭍≏牑㕓\u2455㽗⽙ㅛ㭝\u0e5fᙡ䩣", num));
			IL_01E5:
			IL_028E:
			return this.ᜁ(sortedList, A_1);
		}
		}
	}

	// Token: 0x06002C7A RID: 11386 RVA: 0x001908C0 File Offset: 0x0018F8C0
	private IList ᜁ(SortedList<int, List<spr\u22EA>> A_0, spr\u2064 A_1)
	{
		switch (0)
		{
		default:
		{
			List<spr\u22EA> list;
			for (;;)
			{
				IL_0057:
				list = new List<spr\u22EA>();
				int num = 6;
				for (;;)
				{
					int num2;
					int count;
					IList<List<spr\u22EA>> values;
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
						switch (num)
						{
						case 0:
							goto IL_00DD;
						case 1:
							return list;
						case 2:
							A_0 = new SortedList<int, List<spr\u22EA>>(1);
							num = 5;
							continue;
						case 3:
						{
							if (num2 >= count)
							{
								num = 1;
								continue;
							}
							List<spr\u22EA> list2 = values[num2];
							list.AddRange(list2);
							num2++;
							num = 4;
							continue;
						}
						case 4:
							goto IL_00DD;
						case 5:
							goto IL_0097;
						case 6:
							if (A_0 == null)
							{
								num = 2;
								continue;
							}
							goto IL_0097;
						}
						goto IL_0057;
						IL_00DD:
						num = 3;
						continue;
					}
					IL_0097:
					this.ᜀ(A_0, A_1);
					values = A_0.Values;
					num2 = 0;
					count = A_0.Count;
					num = 0;
				}
			}
			return list;
		}
		}
	}

	// Token: 0x06002C7B RID: 11387 RVA: 0x001909CC File Offset: 0x0018F9CC
	private void ᜀ(SortedList<int, List<spr\u22EA>> A_0, spr\u2064 A_1)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				int num3;
				int num4;
				spr\u25AF spr_u25AF;
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					num3 = 0;
					num4 = 1;
					num2 = 10;
					continue;
				case 1:
				{
					List<spr\u22EA> list = new List<spr\u22EA>(1);
					list.Add(spr_u25AF);
					A_0.Add(spr_u25AF.ᜀ(), list);
					num2 = 8;
					continue;
				}
				case 2:
					goto IL_0061;
				case 4:
					if (!A_0.ContainsKey(spr_u25AF.ᜀ()))
					{
						num2 = 1;
						continue;
					}
					return;
				case 5:
					if (A_1 == null)
					{
						num2 = 9;
						continue;
					}
					num2 = 6;
					continue;
				case 6:
					if (A_1.ᜁ() == DataMarkerDirection.Horizontal)
					{
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_010E;
					default:
						if (false)
						{
						}
						num3 = 1;
						num4 = 0;
						num2 = 7;
						continue;
					}
					break;
				case 7:
					goto IL_010E;
				case 8:
					return;
				case 9:
					goto IL_00C9;
				case 10:
					goto IL_010E;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 5;
				continue;
				IL_010E:
				spr_u25AF = new spr\u25AF(num3, num4, true, true);
				num2 = 4;
			}
			IL_0061:
			throw new ArgumentNullException(RecordTableEnumerator.b("儼䰾㕀โ⑄㕆≈⹊㽌㱎", num));
			IL_00C9:
			throw new ArgumentNullException(RecordTableEnumerator.b("刼伾㕀⩂⩄⥆㩈", num));
		}
		}
	}

	// Token: 0x06002C7C RID: 11388 RVA: 0x00190B60 File Offset: 0x0018FB60
	private spr\u22EA ᜀ(string A_0)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00CB;
				case 1:
					goto IL_005D;
				case 2:
					goto IL_00CD;
				case 3:
				{
					spr\u22EA spr_u22EA;
					return spr_u22EA;
				}
				case 4:
				{
					spr\u22EA spr_u22EA;
					if (spr_u22EA != null)
					{
						num2 = 3;
						continue;
					}
					if (true)
					{
					}
					int num3;
					num3++;
					num2 = 2;
					continue;
				}
				case 5:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 9;
						continue;
					}
					spr\u22EA spr_u22EA2 = spr\u25CA.ᜇ[num3];
					spr\u22EA spr_u22EA = spr_u22EA2.ᜀ(A_0);
					num2 = 4;
					continue;
				}
				case 7:
					if (A_0.Length != 0)
					{
						int num3 = 0;
						int count = spr\u25CA.ᜇ.Count;
						num2 = 8;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0152;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 8:
					goto IL_00CD;
				case 9:
					goto IL_00E9;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 7;
				continue;
				IL_00CD:
				num2 = 5;
			}
			IL_005D:
			throw new ArgumentNullException(RecordTableEnumerator.b("⑄㕆⹈㹊⁌⩎㽐❒", num));
			IL_00CB:
			throw new ArgumentException(RecordTableEnumerator.b("ࡄ♆㭈⁊⡌㵎煐㉒❔ざⱘ㙚㡜ㅞᕠ䍢䡤䝦\u1a68ὪὬٮὰᑲ啴ᑶᡸᕺ፼ၾ\uf580ꎂ\ue784\ue286ꦈ\uee8a\ue08cﾎ\ue590\uea92뮔", num));
			IL_00E9:
			IL_0152:
			return null;
		}
		}
	}

	// Token: 0x06002C7D RID: 11389 RVA: 0x00190CC0 File Offset: 0x0018FCC0
	private void ᜀ(IWorksheet A_0, ref int A_1, ref int A_2, IList<long> A_3, IList A_4, spr\u2064 A_5)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				int count;
				Point point;
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_00C3;
				case 1:
					goto IL_00B7;
				case 2:
					if (count == 0)
					{
						num2 = 6;
						continue;
					}
					if (true)
					{
					}
					point = new Point(A_1, A_2);
					num3 = 0;
					num2 = 1;
					continue;
				case 4:
					goto IL_00B7;
				case 5:
					goto IL_0059;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C3;
					default:
						goto IL_009C;
					}
					break;
				case 7:
					return;
				}
				if (A_4 == null)
				{
					num2 = 5;
					continue;
				}
				count = A_4.Count;
				num2 = 2;
				continue;
				IL_00C3:
				if (num3 >= count)
				{
					num2 = 7;
					continue;
				}
				spr\u22EA spr_u22EA = (spr\u22EA)A_4[num3];
				spr_u22EA.ᜀ(A_0, point, ref A_1, ref A_2, A_3, A_5);
				num3++;
				num2 = 4;
				continue;
				IL_00B7:
				num2 = 0;
			}
			IL_0059:
			throw new ArgumentNullException(RecordTableEnumerator.b("⡃㕅㱇\u0b49㹋⥍╏㽑ㅓ㡕ⱗ⥙", num));
			IL_009C:
			if (false)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06002C7E RID: 11390 RVA: 0x00190DF4 File Offset: 0x0018FDF4
	public string ᜂ()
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
		return this.ᜊ;
	}

	// Token: 0x06002C7F RID: 11391 RVA: 0x00190E38 File Offset: 0x0018FE38
	public void ᜃ(string A_0)
	{
		int num = 1;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0090;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A6;
				default:
					if (false)
					{
					}
					if (A_0.Length == 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_00A6;
				}
				break;
			case 3:
				goto IL_003C;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䄶堸场䠼娾", num));
		IL_0090:
		throw new ArgumentException(RecordTableEnumerator.b("䄶堸场䠼娾慀湂敄㑆㵈㥊\u244cⅎ㙐獒㙔㙖㝘㕚㉜⭞䅠Ţd䝦౨٪ᵬ\u1b6eࡰ嵲", num));
		IL_00A6:
		this.ᜊ = A_0;
	}

	// Token: 0x06002C80 RID: 11392 RVA: 0x00190EF4 File Offset: 0x0018FEF4
	public char ᜀ()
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
		return this.ᜋ;
	}

	// Token: 0x06002C81 RID: 11393 RVA: 0x00190F38 File Offset: 0x0018FF38
	public void ᜀ(char A_0)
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
		this.ᜋ = A_0;
	}

	// Token: 0x04001484 RID: 5252
	private const string ᜀ = "&=";

	// Token: 0x04001485 RID: 5253
	private const string ᜁ = ".";

	// Token: 0x04001486 RID: 5254
	private const string ᜂ = "NULL";

	// Token: 0x04001487 RID: 5255
	private const char ᜃ = ',';

	// Token: 0x04001488 RID: 5256
	private const char ᜄ = '(';

	// Token: 0x04001489 RID: 5257
	private const string ᜅ = ")";

	// Token: 0x0400148A RID: 5258
	private XlsWorkbook ᜆ;

	// Token: 0x0400148B RID: 5259
	private static readonly List<spr\u22EA> ᜇ;

	// Token: 0x0400148C RID: 5260
	private static readonly Type[] ᜈ;

	// Token: 0x0400148D RID: 5261
	private Dictionary<string, object> ᜉ;

	// Token: 0x0400148E RID: 5262
	private string ᜊ;

	// Token: 0x0400148F RID: 5263
	private char ᜋ;

	// Token: 0x04001490 RID: 5264
	private Dictionary<string, VariableTypeAction> ᜌ;

	// Token: 0x04001491 RID: 5265
	private Dictionary<string, CondFormatCollectionWrapper> ᜍ;
}
