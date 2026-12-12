using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Reflection;
using Spire.DataExport.Access;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.Common;

// Token: 0x02000033 RID: 51
internal class spr\u20EB : spr\u1BFE
{
	// Token: 0x0600019F RID: 415 RVA: 0x0000F04C File Offset: 0x0000E04C
	public spr\u20EB(ExportBase A_0, Stream A_1)
		: base(A_0, A_1)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x0000F080 File Offset: 0x0000E080
	public void ᜀ(string A_0, string A_1, string A_2)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			bool flag = false;
			OleDbConnection oleDbConnection = new OleDbConnection();
			try
			{
				oleDbConnection.ConnectionString = A_0;
				try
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
						oleDbConnection.Open();
						try
						{
							for (;;)
							{
								DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
								int num2 = 4;
								for (;;)
								{
									OleDbCommand oleDbCommand;
									switch (num2)
									{
									case 0:
										num2 = 1;
										continue;
									case 1:
										goto IL_00A2;
									case 2:
										try
										{
											try
											{
												oleDbCommand.ExecuteNonQuery();
											}
											catch (Exception ex)
											{
												throw new Exception(ex.Message + HyperlinksCollectionEditor.b("∮㬰爲嘴吶尸䠺丼栾㍀⩂ㅄ≆㭈煊睌\u0c4e⍐㙒㑔⍖㱘ཚ㱜㵞ൠ٢", num));
											}
											goto IL_0270;
										}
										finally
										{
											oleDbCommand.Dispose();
										}
										goto IL_00E0;
										IL_0270:
										num2 = 5;
										continue;
									case 3:
										if (flag)
										{
											num2 = 0;
											continue;
										}
										goto IL_00E0;
									case 4:
										try
										{
											IEnumerator enumerator = oleDbSchemaTable.Rows.GetEnumerator();
											try
											{
												num2 = 2;
												for (;;)
												{
													switch (num2)
													{
													case 0:
														goto IL_01ED;
													case 1:
														goto IL_01F9;
													case 3:
														if (!flag)
														{
															num2 = 6;
															continue;
														}
														goto IL_01ED;
													case 4:
													{
														if (!enumerator.MoveNext())
														{
															num2 = 0;
															continue;
														}
														DataRow dataRow = (DataRow)enumerator.Current;
														num2 = 5;
														continue;
													}
													case 5:
													{
														DataRow dataRow;
														if (string.Compare(dataRow[HyperlinksCollectionEditor.b("笮瀰焲礴父昸漺搼漾р", num)].ToString(), HyperlinksCollectionEditor.b("笮瀰焲礴父", num)) == 0)
														{
															num2 = 7;
															continue;
														}
														break;
													}
													case 7:
													{
														DataRow dataRow;
														flag = string.Compare(dataRow[HyperlinksCollectionEditor.b("笮瀰焲礴父昸町簼爾р", num)].ToString(), A_1, true) == 0;
														num2 = 3;
														continue;
													}
													}
													IL_0189:
													num2 = 4;
													continue;
													goto IL_0189;
													IL_01ED:
													num2 = 1;
												}
												IL_01F9:;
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
																num2 = 1;
																continue;
															}
															goto IL_0243;
														case 1:
															disposable.Dispose();
															num2 = 2;
															continue;
														case 2:
															goto IL_0241;
														}
														break;
													}
												}
												IL_0241:
												IL_0243:;
											}
										}
										finally
										{
											oleDbSchemaTable.Dispose();
										}
										num2 = 3;
										continue;
									case 5:
										goto IL_027C;
									}
									break;
									IL_00E0:
									oleDbCommand = new OleDbCommand(A_2, oleDbConnection);
									num2 = 2;
								}
							}
							IL_00A2:
							IL_027C:;
						}
						finally
						{
							oleDbConnection.Close();
						}
						break;
					}
				}
				catch
				{
				}
			}
			finally
			{
				oleDbConnection.Dispose();
			}
			return;
		}
		}
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x0000F3CC File Offset: 0x0000E3CC
	public void ᜀ(string A_0, string A_1, ParameterData[] A_2)
	{
		int num = 7;
		switch (0)
		{
		default:
			for (;;)
			{
				string text = string.Empty;
				int num2 = 0;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						if ((this.ᜀ as AccessExport).Password.Length > 0)
						{
							num2 = 3;
							continue;
						}
						text = HyperlinksCollectionEditor.b("猢圤䠦弨䈪䤬䨮䌰า破帶娸䤺刼䰾⹀╂ㅄ楆\u0348⹊㥌慎Ṑὒၔፖ᭘畚楜煞兠塢Ⅴ٦ᵨ੪䵬㱮Ṱٲݴᑶᱸ䙺ټ佾ﲀ", num);
						goto IL_01BE;
					case 1:
						goto IL_0170;
					case 2:
						goto IL_0170;
					case 3:
						text = HyperlinksCollectionEditor.b("猢圤䠦弨䈪䤬䨮䌰า破帶娸䤺刼䰾⹀╂ㅄ楆\u0348⹊㥌慎Ṑὒၔፖ᭘畚楜煞兠塢Ⅴ٦ᵨ੪䵬㱮Ṱٲݴᑶᱸ䙺ټ佾ﲀ", num) + string.Format(HyperlinksCollectionEditor.b("ᠢ漤䈦崨ପ戬挮琰眲眴ശ紸娺䤼帾⍀≂㙄≆楈ᭊⱌ㱎≐\u2452㩔╖㵘晚♜潞ᱠ", num), (this.ᜀ as AccessExport).Password);
						num2 = 5;
						continue;
					case 4:
						goto IL_01AD;
					case 5:
						goto IL_00E3;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01BE;
						default:
						{
							if (false)
							{
							}
							if (num3 >= A_2.Length)
							{
								num2 = 4;
								continue;
							}
							if (true)
							{
							}
							ParameterData parameterData = A_2[num3];
							this.ᜁ.Parameters.Add(new OleDbParameter(parameterData.Name, parameterData.Type, parameterData.Size, parameterData.ColumnName)).IsNullable = true;
							num3++;
							num2 = 2;
							continue;
						}
						}
						break;
					case 7:
						goto IL_00E3;
					}
					break;
					IL_00E3:
					this.ᜁ.Connection = new OleDbConnection(string.Format(text, A_0));
					this.ᜁ.Connection.Open();
					this.ᜁ.CommandText = A_1;
					num3 = 0;
					num2 = 1;
					continue;
					IL_0170:
					num2 = 6;
					continue;
					IL_01BE:
					num2 = 7;
				}
			}
			IL_01AD:
			this.ᜁ.Prepare();
			return;
		}
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x0000F5B4 File Offset: 0x0000E5B4
	internal void ᜀ(string A_0, IEnumerable<string> A_1)
	{
		int num = 13;
		switch (0)
		{
		default:
			for (;;)
			{
				string text = string.Empty;
				int num2 = 0;
				for (;;)
				{
					OleDbConnection oleDbConnection;
					switch (num2)
					{
					case 0:
						if ((this.ᜀ as AccessExport).Password.Length > 0)
						{
							num2 = 2;
							continue;
						}
						if (true)
						{
						}
						text = HyperlinksCollectionEditor.b("礨太䈬央堰圲倴䔶и瘺吼尾㍀ⱂ㙄⡆⽈㽊捌Վ㑐❒答ᡖᕘṚᥜᵞ你坢䭤坦剨⽪౬\u1b6eၰ卲♴ᡶ౸ॺṼ\u1a7e벀\uf882떄惘", num);
						num2 = 4;
						continue;
					case 1:
						goto IL_01E5;
					case 2:
						text = HyperlinksCollectionEditor.b("礨太䈬央堰圲倴䔶и瘺吼尾㍀ⱂ㙄⡆⽈㽊捌Վ㑐❒答ᡖᕘṚᥜᵞ你坢䭤坦剨⽪౬\u1b6eၰ卲♴ᡶ౸ॺṼ\u1a7e벀\uf882떄惘", num) + string.Format(HyperlinksCollectionEditor.b("ረ愪䠬嬮ᄰ簲礴父紸示\u073c笾\u2040㝂⑄╆⡈㡊⡌潎Ő㉒♔\u2456⹘㑚⽜㭞屠ᡢ啤\u1a66", num), (this.ᜀ as AccessExport).Password);
						num2 = 1;
						continue;
					case 3:
						try
						{
							oleDbConnection.Open();
							OleDbCommand oleDbCommand = new OleDbCommand();
							try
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
									oleDbCommand.Connection = oleDbConnection;
									IEnumerator<string> enumerator = A_1.GetEnumerator();
									try
									{
										num2 = 1;
										for (;;)
										{
											switch (num2)
											{
											case 0:
												num2 = 4;
												continue;
											case 2:
											{
												if (!enumerator.MoveNext())
												{
													num2 = 0;
													continue;
												}
												string text2 = enumerator.Current;
												oleDbCommand.CommandText = text2;
												oleDbCommand.ExecuteNonQuery();
												num2 = 3;
												continue;
											}
											case 4:
												goto IL_0120;
											}
											IL_00D9:
											num2 = 2;
											continue;
											goto IL_00D9;
										}
										IL_0120:;
									}
									finally
									{
										num2 = 2;
										for (;;)
										{
											switch (num2)
											{
											case 0:
												goto IL_015F;
											case 1:
												enumerator.Dispose();
												num2 = 0;
												continue;
											}
											if (enumerator == null)
											{
												break;
											}
											num2 = 1;
										}
										IL_015F:;
									}
									break;
								}
								}
							}
							finally
							{
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 1:
										((IDisposable)oleDbCommand).Dispose();
										num2 = 2;
										continue;
									case 2:
										goto IL_019F;
									}
									if (oleDbCommand == null)
									{
										break;
									}
									num2 = 1;
								}
								IL_019F:;
							}
							return;
						}
						finally
						{
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									((IDisposable)oleDbConnection).Dispose();
									num2 = 2;
									continue;
								case 2:
									goto IL_01E2;
								}
								if (oleDbConnection == null)
								{
									break;
								}
								num2 = 1;
							}
							IL_01E2:;
						}
						goto IL_01E5;
					case 4:
						goto IL_01E5;
					}
					break;
					IL_01E5:
					text = string.Format(text, A_0);
					oleDbConnection = new OleDbConnection(text);
					num2 = 3;
				}
			}
			return;
		}
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x0000F880 File Offset: 0x0000E880
	public void ᜁ(string A_0)
	{
		int num = 18;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return;
		}
		if (false)
		{
		}
		switch (0)
		{
		default:
		{
			Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(HyperlinksCollectionEditor.b("紭䀯嬱䘳匵ᘷ縹崻䨽ℿ\u0741㱃㙅❇㡉㡋恍ᅏㅑ㝓㍕⭗⥙牛\u135d\u245f\u2061㭣\u2065Ⅷ♩⥫", num));
			try
			{
				int num2 = 3;
				for (;;)
				{
					int num3;
					byte[] array;
					switch (num2)
					{
					case 0:
					{
						if (num3 > 0)
						{
							num2 = 1;
							continue;
						}
						FileStream fileStream;
						fileStream.Close();
						num2 = 7;
						continue;
					}
					case 1:
					{
						FileStream fileStream;
						fileStream.Write(array, 0, num3);
						num2 = 6;
						continue;
					}
					case 2:
					{
						FileStream fileStream = File.Create(A_0);
						num3 = 2048;
						array = new byte[2048];
						num2 = 4;
						continue;
					}
					case 4:
						goto IL_00D9;
					case 5:
						goto IL_0126;
					case 6:
						goto IL_00D9;
					case 7:
						goto IL_011A;
					}
					if (A_0 != string.Empty)
					{
						num2 = 2;
						continue;
					}
					goto IL_011A;
					IL_00D9:
					num3 = manifestResourceStream.Read(array, 0, array.Length);
					num2 = 0;
					continue;
					IL_011A:
					num2 = 5;
				}
				IL_0126:;
			}
			finally
			{
				if (true)
				{
				}
				manifestResourceStream.Close();
			}
			break;
		}
		}
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x0000F9D4 File Offset: 0x0000E9D4
	public bool ᜀ(string A_0)
	{
		int num = 1;
		bool flag;
		for (;;)
		{
			switch (0)
			{
			default:
				try
				{
					for (;;)
					{
						Type typeFromProgID = Type.GetTypeFromProgID(HyperlinksCollectionEditor.b("尜嬞渠笢ତ搦䠨弪䰬䌮帰吲", num));
						object obj = Activator.CreateInstance(typeFromProgID);
						if (true)
						{
						}
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								flag = false;
								num2 = 3;
								continue;
							case 1:
								goto IL_0106;
							case 2:
							{
								if (obj == null)
								{
									num2 = 0;
									continue;
								}
								typeFromProgID.InvokeMember(HyperlinksCollectionEditor.b("帜洞䐠䈢儤䈦", num), BindingFlags.InvokeMethod, null, obj, new object[] { string.Format(HyperlinksCollectionEditor.b("䴜洞丠唢䰤䌦䰨太\u102c戮堰倲䜴堶䨸吺嬼䬾潀\u0942⁄㍆杈ъŌ\u0a4eᕐᅒ答捖睘歚晜᭞`ᝢѤ䝦㩨Ѫᡬᵮተᙲ䡴\u0c76䥸ٺ", num), A_0) });
								object obj2 = typeFromProgID.InvokeMember(HyperlinksCollectionEditor.b("尜簞唠䨢匤䈦樨䐪䌬䄮吰倲䄴帶嘸唺", num), BindingFlags.GetProperty, null, obj, null);
								typeFromProgID.InvokeMember(HyperlinksCollectionEditor.b("帜猞丠倢䀤", num), BindingFlags.InvokeMethod, null, obj2, null);
								flag = true;
								num2 = 1;
								continue;
							}
							case 3:
								goto IL_007B;
							}
							break;
						}
					}
					IL_007B:
					IL_0106:;
				}
				catch (Exception)
				{
					flag = false;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0123;
				}
				break;
			}
		}
		IL_0123:
		if (false)
		{
		}
		return flag;
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x0000FB28 File Offset: 0x0000EB28
	public void ᜀ(string A_0, bool A_1)
	{
		int num = 15;
		int num2 = 0;
		for (;;)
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
				switch (num2)
				{
				case 1:
					if (File.Exists(A_0))
					{
						goto IL_0118;
					}
					goto IL_0055;
				case 2:
					num2 = 1;
					continue;
				case 3:
					goto IL_012D;
				}
				if (!A_1)
				{
					num2 = 2;
					continue;
				}
				goto IL_0055;
			}
			IL_0118:
			num2 = 3;
		}
		try
		{
			IL_0055:
			num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.ᜁ(A_0);
					num2 = 6;
					continue;
				case 1:
					if (!this.ᜀ(A_0))
					{
						num2 = 0;
						continue;
					}
					goto IL_00CF;
				case 2:
					goto IL_00CF;
				case 4:
					this.ᜁ(A_0);
					num2 = 2;
					continue;
				case 5:
					goto IL_00D7;
				case 6:
					goto IL_00CF;
				}
				if (sprᮌ.ᜀ())
				{
					num2 = 4;
					continue;
				}
				num2 = 1;
				continue;
				IL_00CF:
				num2 = 5;
			}
			IL_00D7:
			return;
		}
		catch (Exception ex)
		{
			throw new Exception(ex.Message + HyperlinksCollectionEditor.b("☪✬渮到倲倴䐶䨸氺似嘾㕀♂㝄絆獈ࡊ㽌⩎ぐ❒ごᙖ㩘㡚㡜ⱞበ❢Ѥ፦ࡨ४౬ᱮᑰ", num));
		}
		IL_00F9:
		if (true)
		{
		}
		return;
		IL_012D:
		goto IL_00F9;
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x0000FC74 File Offset: 0x0000EC74
	public void ᜀ(int A_0, string A_1)
	{
		if (A_1.Length != 0)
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
				this.ᜁ.Parameters[A_0].Value = A_1;
				return;
			}
		}
		this.ᜁ.Parameters[A_0].Value = DBNull.Value;
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x0000FCEC File Offset: 0x0000ECEC
	internal void ᜀ(int A_0, byte[] A_1)
	{
		if (true)
		{
		}
		if (A_1 != null)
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
				this.ᜁ.Parameters[A_0].Value = A_1;
				return;
			}
		}
		this.ᜁ.Parameters[A_0].Value = DBNull.Value;
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x0000FD60 File Offset: 0x0000ED60
	public OleDbCommand ᜀ()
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
		return this.ᜁ;
	}

	// Token: 0x04000088 RID: 136
	private ExportBase ᜀ;

	// Token: 0x04000089 RID: 137
	private OleDbCommand ᜁ = new OleDbCommand();

	// Token: 0x0400008A RID: 138
	private string ᜂ = string.Empty;
}
