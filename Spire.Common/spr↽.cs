using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Converter;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet;

// Token: 0x02000017 RID: 23
internal class spr\u21BD
{
	// Token: 0x06000070 RID: 112 RVA: 0x00006438 File Offset: 0x00004638
	static spr\u21BD()
	{
		int num = 0;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u21BD.ᜀ = null;
		spr\u21BD.ᜁ = new string[]
		{
			SheetFinishedEventHandler.b("첶覸욺", num),
			SheetFinishedEventHandler.b("첶覸욺\ue2bc펾꓀ꗂ뇄", num),
			SheetFinishedEventHandler.b("첶覸욺\ue2bc춾\ua8c0꓂귄돆", num)
		};
		spr\u21BD.ᜂ = null;
		spr\u21BD.ᜃ = new object();
		spr\u21BD.ᜂ = new Dictionary<BordersLineType, string>
		{
			{
				BordersLineType.EdgeLeft,
				SheetFinishedEventHandler.b("\udbb6\udcb8\uddba즼", num)
			},
			{
				BordersLineType.EdgeTop,
				SheetFinishedEventHandler.b("쎶횸쮺", num)
			},
			{
				BordersLineType.EdgeRight,
				SheetFinishedEventHandler.b("얶킸\udcba햼쮾", num)
			},
			{
				BordersLineType.EdgeBottom,
				SheetFinishedEventHandler.b("햶횸쾺즼킾곀", num)
			}
		};
	}

	// Token: 0x06000071 RID: 113 RVA: 0x00006534 File Offset: 0x00004734
	private spr\u21BD()
	{
	}

	// Token: 0x06000072 RID: 114 RVA: 0x00006548 File Offset: 0x00004748
	public static spr\u21BD ᜁ(Worksheet A_0)
	{
		spr\u21BD spr_u21BD;
		for (;;)
		{
			IL_0038:
			spr_u21BD = new spr\u21BD();
			spr_u21BD.ᜄ = A_0;
			for (;;)
			{
				IL_0045:
				int num = 10;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (A_0.ListObjects.Count == 0)
						{
							num = 3;
							continue;
						}
						spr_u21BD.ᜅ = new List<IListObject>(A_0.ListObjects);
						num = 8;
						continue;
					case 1:
						num = 5;
						continue;
					case 2:
						num = 0;
						continue;
					case 3:
						if (true)
						{
						}
						goto IL_0180;
					case 4:
						goto IL_008D;
					case 5:
						if (A_0.ListObjects != null)
						{
							num = 2;
							continue;
						}
						goto IL_0180;
					case 6:
						return spr_u21BD;
					case 7:
					{
						int num2;
						if (num2 < spr_u21BD.ᜅ.Count)
						{
							spr_u21BD.ᜆ[num2 * 2] = spr_u21BD.ᜅ[num2].Location.Row;
							spr_u21BD.ᜆ[num2 * 2 + 1] = spr_u21BD.ᜅ[num2].Location.LastRow;
							num2++;
							num = 9;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0045;
						default:
							if (false)
							{
							}
							num = 11;
							continue;
						}
						break;
					}
					case 8:
					{
						List<IListObject> list = spr_u21BD.ᜅ;
						if (spr\u21BD.ᜇ == null)
						{
							spr\u21BD.ᜇ = new Comparison<IListObject>(spr\u21BD.ᜀ);
						}
						list.Sort(spr\u21BD.ᜇ);
						spr_u21BD.ᜆ = new int[spr_u21BD.ᜅ.Count * 2];
						int num2 = 0;
						num = 4;
						continue;
					}
					case 9:
						goto IL_008D;
					case 10:
						if (A_0 != null)
						{
							num = 1;
							continue;
						}
						goto IL_0180;
					case 11:
						goto IL_00CD;
					}
					goto IL_0038;
					IL_008D:
					num = 7;
					continue;
					IL_0180:
					num = 6;
				}
			}
		}
		IL_00CD:
		spr\u21BD.ᜀ(A_0);
		return spr_u21BD;
	}

	// Token: 0x06000073 RID: 115 RVA: 0x00006730 File Offset: 0x00004930
	private static void ᜀ(Worksheet A_0)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				object obj;
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					try
					{
						num2 = 4;
						for (;;)
						{
							Dictionary<TableBuiltInStyles, spr\u233E> dictionary4;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								switch (num2)
								{
								case 0:
									goto IL_04E4;
								case 1:
									num2 = 2;
									continue;
								case 2:
									goto IL_00AD;
								case 3:
									try
									{
										Assembly assembly = A_0.GetType().Assembly;
										Stream manifestResourceStream = assembly.GetManifestResourceStream(SheetFinishedEventHandler.b("\uedbd낿ꯁ뛃ꏅ\ue6c7鋉ꃋ뷍ﻏ金믓ꓕ뷗\uf4d9进껝鋟蟡藣若鯧苩觫语蓯\udcf1ꃳ韵髷雹駻跽\u2eff瘁攃搅搇漉匋納搏欑砓猕欗㐙搛猝䰟", num));
										try
										{
											XmlDocument xmlDocument = new XmlDocument();
											xmlDocument.Load(manifestResourceStream);
											IEnumerator enumerator = xmlDocument.DocumentElement.SelectNodes(SheetFinishedEventHandler.b("\ueabdꆿꃁ\ua8c3ꏅ鯇뻉뗋ꋍ뗏", num)).GetEnumerator();
											try
											{
												num2 = 4;
												for (;;)
												{
													switch (num2)
													{
													case 0:
													{
														if (!enumerator.MoveNext())
														{
															num2 = 5;
															continue;
														}
														XmlNode xmlNode = (XmlNode)enumerator.Current;
														XmlElement xmlElement = xmlNode as XmlElement;
														string attribute = xmlElement.GetAttribute(SheetFinishedEventHandler.b("\uf0bdꆿ꿁ꇃ", num));
														TableBuiltInStyles tableBuiltInStyles = (TableBuiltInStyles)Enum.Parse(typeof(TableBuiltInStyles), attribute);
														Dictionary<string, Dictionary<string, string>> dictionary = new Dictionary<string, Dictionary<string, string>>();
														IEnumerator enumerator2 = xmlElement.SelectNodes(SheetFinishedEventHandler.b("\uedbd뒿믁\ua8c3ꏅ", num)).GetEnumerator();
														num2 = 2;
														continue;
													}
													case 1:
														goto IL_042B;
													case 2:
													{
														Dictionary<string, Dictionary<string, string>> dictionary;
														try
														{
															num2 = 2;
															for (;;)
															{
																switch (num2)
																{
																case 0:
																	num2 = 3;
																	continue;
																case 1:
																{
																	IEnumerator enumerator2;
																	if (!enumerator2.MoveNext())
																	{
																		num2 = 0;
																		continue;
																	}
																	XmlNode xmlNode2 = (XmlNode)enumerator2.Current;
																	XmlElement xmlElement2 = xmlNode2 as XmlElement;
																	string attribute2 = xmlElement2.GetAttribute(SheetFinishedEventHandler.b("\uf0bdꆿ꿁ꇃ", num));
																	Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
																	IEnumerator enumerator3 = xmlElement2.SelectNodes(SheetFinishedEventHandler.b("\ueebd늿귁듃ꏅ뫇뻉뗋", num)).GetEnumerator();
																	num2 = 4;
																	continue;
																}
																case 3:
																	goto IL_037D;
																case 4:
																{
																	Dictionary<string, string> dictionary2;
																	try
																	{
																		num2 = 2;
																		for (;;)
																		{
																			switch (num2)
																			{
																			case 0:
																				goto IL_02A8;
																			case 1:
																				num2 = 0;
																				continue;
																			case 3:
																			{
																				IEnumerator enumerator3;
																				if (!enumerator3.MoveNext())
																				{
																					num2 = 1;
																					continue;
																				}
																				XmlNode xmlNode3 = (XmlNode)enumerator3.Current;
																				XmlElement xmlElement3 = xmlNode3 as XmlElement;
																				dictionary2[xmlElement3.GetAttribute(SheetFinishedEventHandler.b("\uf0bdꆿ꿁ꇃ", num))] = xmlElement3.SelectSingleNode(SheetFinishedEventHandler.b("쪽ꖿ뫁냃\ueec5\ue1c7", num)).Value;
																				num2 = 4;
																				continue;
																			}
																			}
																			IL_027C:
																			num2 = 3;
																			continue;
																			goto IL_027C;
																		}
																		IL_02A8:;
																	}
																	finally
																	{
																		for (;;)
																		{
																			IEnumerator enumerator3;
																			IDisposable disposable = enumerator3 as IDisposable;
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
																					goto IL_02F2;
																				case 1:
																					goto IL_02F0;
																				case 2:
																					disposable.Dispose();
																					num2 = 1;
																					continue;
																				}
																				break;
																			}
																		}
																		IL_02F0:
																		IL_02F2:;
																	}
																	string attribute2;
																	dictionary[attribute2] = dictionary2;
																	num2 = 5;
																	continue;
																}
																}
																IL_01D9:
																num2 = 1;
																continue;
																goto IL_01D9;
															}
															IL_037D:;
														}
														finally
														{
															for (;;)
															{
																IEnumerator enumerator2;
																IDisposable disposable2 = enumerator2 as IDisposable;
																num2 = 1;
																for (;;)
																{
																	switch (num2)
																	{
																	case 0:
																		disposable2.Dispose();
																		num2 = 2;
																		continue;
																	case 1:
																		if (disposable2 != null)
																		{
																			num2 = 0;
																			continue;
																		}
																		goto IL_03C7;
																	case 2:
																		goto IL_03C5;
																	}
																	break;
																}
															}
															IL_03C5:
															IL_03C7:;
														}
														Dictionary<TableBuiltInStyles, spr\u233E> dictionary3 = dictionary4;
														TableBuiltInStyles tableBuiltInStyles;
														TableBuiltInStyles tableBuiltInStyles2 = tableBuiltInStyles;
														spr\u233E spr_u233E = new spr\u233E();
														spr_u233E.ᜀ(tableBuiltInStyles);
														spr_u233E.ᜀ(dictionary);
														dictionary3[tableBuiltInStyles2] = spr_u233E;
														num2 = 3;
														continue;
													}
													case 5:
														num2 = 1;
														continue;
													}
													IL_03F9:
													num2 = 0;
													continue;
													goto IL_03F9;
												}
												IL_042B:;
											}
											finally
											{
												for (;;)
												{
													IDisposable disposable3 = enumerator as IDisposable;
													num2 = 0;
													for (;;)
													{
														switch (num2)
														{
														case 0:
															if (disposable3 != null)
															{
																num2 = 2;
																continue;
															}
															goto IL_0475;
														case 1:
															goto IL_0473;
														case 2:
															disposable3.Dispose();
															num2 = 1;
															continue;
														}
														break;
													}
												}
												IL_0473:
												IL_0475:;
											}
										}
										finally
										{
											num2 = 1;
											for (;;)
											{
												switch (num2)
												{
												case 0:
													((IDisposable)manifestResourceStream).Dispose();
													num2 = 2;
													continue;
												case 2:
													goto IL_04B3;
												}
												if (manifestResourceStream == null)
												{
													break;
												}
												num2 = 0;
											}
											IL_04B3:;
										}
										goto IL_04D2;
									}
									catch (Exception)
									{
										goto IL_04D2;
									}
									goto IL_04BB;
									IL_04D2:
									spr\u21BD.ᜀ = dictionary4;
									num2 = 0;
									continue;
								}
								if (spr\u21BD.ᜀ != null)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							IL_04BB:
							dictionary4 = new Dictionary<TableBuiltInStyles, spr\u233E>();
							num2 = 3;
						}
						IL_00AD:
						IL_04E4:
						return;
					}
					finally
					{
						Monitor.Exit(obj);
					}
					goto IL_04EE;
				case 2:
					return;
				}
				if (spr\u21BD.ᜀ != null)
				{
					num2 = 2;
					continue;
				}
				IL_04EE:
				Monitor.Enter(obj = spr\u21BD.ᜃ);
				num2 = 0;
			}
			return;
		}
		}
	}

	// Token: 0x06000074 RID: 116 RVA: 0x00006CF0 File Offset: 0x00004EF0
	public spr\u192F ᜀ(XlsRange A_0, spr\u192F A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 39;
			spr\u192F spr_u192F;
			for (;;)
			{
				List<string> list;
				Dictionary<string, string> dictionary;
				List<string>.Enumerator enumerator;
				IListObject listObject;
				int num5;
				switch (num2)
				{
				case 0:
					goto IL_0352;
				case 1:
					list.Add(SheetFinishedEventHandler.b("좹펻즽\uf1bf", num));
					num2 = 34;
					continue;
				case 2:
					if (spr_u192F.ᜤ() == ExcelPatternType.None)
					{
						num2 = 6;
						continue;
					}
					goto IL_02ED;
				case 3:
					goto IL_028F;
				case 4:
					if (dictionary.ContainsKey(SheetFinishedEventHandler.b("\ud9b9펻튽꾿냁", num)))
					{
						num2 = 17;
						continue;
					}
					goto IL_06A8;
				case 5:
					goto IL_02ED;
				case 6:
					num2 = 24;
					continue;
				case 7:
					goto IL_030A;
				case 8:
					list.Add(SheetFinishedEventHandler.b("특\ud9bb\udfbd꒿ꟁ뛃", num));
					num2 = 7;
					continue;
				case 9:
					spr_u192F.ᜀ().IsBold = true;
					num2 = 3;
					continue;
				case 10:
				{
					try
					{
						num2 = 9;
						for (;;)
						{
							int num3;
							switch (num2)
							{
							case 0:
								num2 = 4;
								continue;
							case 1:
								goto IL_0204;
							case 2:
							{
								spr\u233E spr_u233E;
								string text;
								if (spr_u233E.ᜁ().ContainsKey(text))
								{
									num2 = 5;
									continue;
								}
								goto IL_0229;
							}
							case 3:
							{
								string[] array;
								if (num3 >= array.Length)
								{
									num2 = 7;
									continue;
								}
								string text2 = array[num3];
								string text3;
								string text = string.Format(text2, text3);
								num2 = 2;
								continue;
							}
							case 4:
								goto IL_0249;
							case 5:
							{
								spr\u233E spr_u233E;
								string text;
								this.ᜀ<string, string>(dictionary, spr_u233E.ᜁ()[text]);
								num2 = 8;
								continue;
							}
							case 6:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 0;
									continue;
								}
								string text3 = enumerator.Current;
								string[] array = spr\u21BD.ᜁ;
								num3 = 0;
								num2 = 1;
								continue;
							}
							case 8:
								goto IL_0229;
							case 10:
								goto IL_0204;
							}
							IL_0185:
							num2 = 6;
							continue;
							goto IL_0185;
							IL_0204:
							num2 = 3;
							continue;
							IL_0229:
							num3++;
							num2 = 10;
						}
						IL_0249:
						goto IL_0524;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					goto IL_025C;
					IL_0524:
					IFont font = A_0.Workbook.InnerExtFormats.ᜁ(A_0.Workbook.DefaultXFIndex).ᜀ();
					num2 = 16;
					continue;
				}
				case 11:
					if (listObject.Location.Column <= A_0.Column)
					{
						num2 = 29;
						continue;
					}
					return A_1;
				case 12:
					num2 = 19;
					continue;
				case 13:
					list.Add(SheetFinishedEventHandler.b("좹펻즽龿껁ꗃ뗅볇", num));
					num2 = 35;
					continue;
				case 14:
				{
					if (listObject.Location.LastColumn < A_0.Column)
					{
						num2 = 0;
						continue;
					}
					spr\u233E spr_u233E = spr\u21BD.ᜀ[listObject.BuiltInTableStyle];
					spr_u192F = new spr\u22FD(A_1);
					dictionary = new Dictionary<string, string>();
					int num4 = A_0.Row - listObject.Location.Row;
					list = new List<string>();
					num2 = 28;
					continue;
				}
				case 15:
					return A_1;
				case 16:
				{
					IFont font;
					if (spr_u192F.ᜀ() != font)
					{
						num2 = 30;
						continue;
					}
					goto IL_00EC;
				}
				case 17:
					goto IL_00EC;
				case 18:
					num5 = ~num5;
					num2 = 22;
					continue;
				case 19:
					if (dictionary[SheetFinishedEventHandler.b("\udcb9펻킽뒿\uefc1돃ꏅꇇ귉\ua4cb뫍", num)] == SheetFinishedEventHandler.b("趹費躽", num))
					{
						num2 = 9;
						continue;
					}
					goto IL_028F;
				case 20:
					if (num5 < 0)
					{
						num2 = 18;
						continue;
					}
					goto IL_03B9;
				case 21:
					if (dictionary.ContainsKey(SheetFinishedEventHandler.b("\udcb9펻킽뒿\uefc1돃ꏅꇇ귉\ua4cb뫍", num)))
					{
						num2 = 12;
						continue;
					}
					goto IL_028F;
				case 22:
					if (num5 % 2 == 0)
					{
						num2 = 32;
						continue;
					}
					goto IL_03B9;
				case 23:
					goto IL_06A8;
				case 24:
					if (dictionary.ContainsKey(SheetFinishedEventHandler.b("\ud8b9\uddbb\uddbdꮿꗁ뛃꧅뷇\ua4c9\ua8cb", num)))
					{
						num2 = 33;
						continue;
					}
					goto IL_02ED;
				case 25:
					if (A_0.Row == listObject.Location.LastRow)
					{
						num2 = 13;
						continue;
					}
					goto IL_030A;
				case 26:
					if (listObject.BuiltInTableStyle == TableBuiltInStyles.None)
					{
						num2 = 38;
						continue;
					}
					goto IL_025C;
				case 27:
				{
					IFont font;
					if (spr_u192F.ᜀ().Color == font.Color)
					{
						num2 = 40;
						continue;
					}
					goto IL_06A8;
				}
				case 28:
				{
					int num4;
					if (num4 == 0)
					{
						num2 = 8;
						continue;
					}
					num2 = 36;
					continue;
				}
				case 29:
					num2 = 14;
					continue;
				case 30:
					num2 = 27;
					continue;
				case 31:
					goto IL_0305;
				case 32:
					return A_1;
				case 33:
					spr_u192F.ᜀ(ExcelPatternType.Solid);
					spr_u192F.ᜃ(ColorTranslator.FromHtml(dictionary[SheetFinishedEventHandler.b("\ud8b9\uddbb\uddbdꮿꗁ뛃꧅뷇\ua4c9\ua8cb", num)]));
					num2 = 5;
					continue;
				case 34:
					goto IL_04F1;
				case 35:
					if (true)
					{
					}
					goto IL_030A;
				case 36:
				{
					int num4;
					if (num4 % 2 == 1)
					{
						num2 = 1;
						continue;
					}
					list.Add(SheetFinishedEventHandler.b("좹펻즽\uf2bf", num));
					num2 = 37;
					continue;
				}
				case 37:
					goto IL_04F1;
				case 38:
					return A_1;
				case 40:
					num2 = 4;
					continue;
				}
				if (this.ᜅ == null)
				{
					num2 = 15;
					continue;
				}
				num5 = Array.BinarySearch<int>(this.ᜆ, A_0.Row);
				num2 = 20;
				continue;
				IL_00EC:
				spr_u192F.ᜀ().Color = ColorTranslator.FromHtml(dictionary[SheetFinishedEventHandler.b("\ud9b9펻튽꾿냁", num)]);
				num2 = 23;
				continue;
				IL_025C:
				num2 = 11;
				continue;
				IL_028F:
				num2 = 2;
				continue;
				IL_02ED:
				Dictionary<BordersLineType, string>.Enumerator enumerator2 = spr\u21BD.ᜂ.GetEnumerator();
				num2 = 31;
				continue;
				IL_030A:
				enumerator = list.GetEnumerator();
				num2 = 10;
				continue;
				IL_03B9:
				num5 /= 2;
				listObject = this.ᜅ[num5];
				num2 = 26;
				continue;
				IL_04F1:
				num2 = 25;
				continue;
				IL_06A8:
				num2 = 21;
			}
			return A_1;
			IL_0305:
			try
			{
				num2 = 1;
				for (;;)
				{
					Dictionary<string, string> dictionary;
					KeyValuePair<BordersLineType, string> keyValuePair;
					string text5;
					switch (num2)
					{
					case 0:
						goto IL_0768;
					case 2:
						goto IL_08F0;
					case 3:
						goto IL_0768;
					case 4:
						if (spr_u192F.ᜪ()[keyValuePair.Key].LineStyle == LineStyleType.None)
						{
							num2 = 11;
							continue;
						}
						break;
					case 5:
						num2 = 2;
						continue;
					case 6:
						spr_u192F.ᜪ()[keyValuePair.Key].LineStyle = LineStyleType.Thin;
						num2 = 3;
						continue;
					case 7:
					{
						string text4 = string.Format(SheetFinishedEventHandler.b("\ud8b9펻첽꒿ꟁ뛃\uebc5돇韛뇋\ue3cd\ua7cf믑냓ꋕ냗", num), keyValuePair.Value);
						text5 = string.Format(SheetFinishedEventHandler.b("\ud8b9펻첽꒿ꟁ뛃\uebc5돇韛뇋\ue3cd돏뷑룓맕\uaad7", num), keyValuePair.Value);
						num2 = 10;
						continue;
					}
					case 9:
					{
						Dictionary<BordersLineType, string>.Enumerator enumerator2;
						if (!enumerator2.MoveNext())
						{
							num2 = 5;
							continue;
						}
						keyValuePair = enumerator2.Current;
						num2 = 4;
						continue;
					}
					case 10:
					{
						string text4;
						if (dictionary[text4] == SheetFinishedEventHandler.b("钹覻캽뒿", num))
						{
							num2 = 6;
							continue;
						}
						spr_u192F.ᜪ()[keyValuePair.Key].LineStyle = LineStyleType.Medium;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					}
					case 11:
					{
						string text6 = string.Format(SheetFinishedEventHandler.b("\ud8b9펻첽꒿ꟁ뛃\uebc5돇韛뇋\ue3cdꏏꛑ귓뫕뷗", num), keyValuePair.Value);
						num2 = 12;
						continue;
					}
					case 12:
					{
						string text6;
						if (dictionary.ContainsKey(text6))
						{
							num2 = 7;
							continue;
						}
						break;
					}
					}
					goto IL_0725;
					IL_0768:
					spr_u192F.ᜪ()[keyValuePair.Key].Color = ColorTranslator.FromHtml(dictionary[text5]);
					num2 = 8;
					continue;
					IL_08BE:
					num2 = 9;
					continue;
					IL_0725:
					goto IL_08BE;
				}
				IL_08F0:;
			}
			finally
			{
				Dictionary<BordersLineType, string>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			return spr_u192F;
			IL_0352:
			return A_1;
		}
		}
	}

	// Token: 0x06000075 RID: 117 RVA: 0x00007634 File Offset: 0x00005834
	private void ᜀ<ᜀ, ᜁ>(Dictionary<ᜀ, ᜁ> A_0, Dictionary<ᜀ, ᜁ> A_1)
	{
		Dictionary<ᜀ, ᜁ>.Enumerator enumerator = A_1.GetEnumerator();
		try
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0097;
				case 1:
					num = 0;
					continue;
				case 2:
				{
					if (!enumerator.MoveNext())
					{
						num = 1;
						continue;
					}
					KeyValuePair<ᜀ, ᜁ> keyValuePair = enumerator.Current;
					A_0[keyValuePair.Key] = keyValuePair.Value;
					num = 3;
					continue;
				}
				case 3:
					goto IL_0071;
				}
				goto IL_002D;
				IL_0071:
				num = 2;
				continue;
				IL_002D:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0097;
				default:
					if (false)
					{
					}
					goto IL_0071;
				}
			}
			IL_0097:;
		}
		finally
		{
			if (true)
			{
			}
			((IDisposable)enumerator).Dispose();
		}
	}

	// Token: 0x06000076 RID: 118 RVA: 0x0000770C File Offset: 0x0000590C
	[CompilerGenerated]
	private static int ᜀ(IListObject A_0, IListObject A_1)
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
		return A_0.Location.Row - A_1.Location.Row;
	}

	// Token: 0x0400003C RID: 60
	private static Dictionary<TableBuiltInStyles, spr\u233E> ᜀ;

	// Token: 0x0400003D RID: 61
	private static string[] ᜁ;

	// Token: 0x0400003E RID: 62
	private static Dictionary<BordersLineType, string> ᜂ;

	// Token: 0x0400003F RID: 63
	private static object ᜃ;

	// Token: 0x04000040 RID: 64
	private Worksheet ᜄ;

	// Token: 0x04000041 RID: 65
	private List<IListObject> ᜅ;

	// Token: 0x04000042 RID: 66
	private int[] ᜆ;

	// Token: 0x04000043 RID: 67
	[CompilerGenerated]
	private static Comparison<IListObject> ᜇ;
}
