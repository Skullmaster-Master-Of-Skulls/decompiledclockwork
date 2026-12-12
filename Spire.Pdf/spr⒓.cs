using System;
using System.Collections;
using System.IO;

// Token: 0x02000402 RID: 1026
internal abstract class spr\u2493 : sprᲾ
{
	// Token: 0x06001A0E RID: 6670 RVA: 0x0014D8B8 File Offset: 0x0014C8B8
	public ArrayList ᜂ()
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
		return this.ᜀ;
	}

	// Token: 0x06001A0F RID: 6671 RVA: 0x0014D8FC File Offset: 0x0014C8FC
	public void ᜀ(ArrayList A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06001A10 RID: 6672 RVA: 0x0014D940 File Offset: 0x0014C940
	protected override void ᜀ(BinaryReader A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				ushort num = A_0.ReadUInt16();
				A_0.ReadUInt16();
				ushort num2 = A_0.ReadUInt16();
				int num3 = 0;
				for (;;)
				{
					int num6;
					switch (num3)
					{
					case 0:
						if (num2 == 65520)
						{
							num3 = 5;
							continue;
						}
						goto IL_02ED;
					case 1:
						goto IL_00AD;
					case 2:
						try
						{
							MemoryStream memoryStream;
							BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
							try
							{
								for (;;)
								{
									int num4 = 0;
									num3 = 0;
									for (;;)
									{
										switch (num3)
										{
										case 0:
											goto IL_0107;
										case 1:
										{
											memoryStream.Seek(0L, SeekOrigin.Begin);
											BinaryReader binaryReader = new BinaryReader(memoryStream);
											num3 = 2;
											continue;
										}
										case 2:
											try
											{
												for (;;)
												{
													int num5 = 0;
													num3 = 2;
													for (;;)
													{
														switch (num3)
														{
														case 0:
															goto IL_01C2;
														case 1:
															switch ((1 == 1) ? 1 : 0)
															{
															case 0:
															case 2:
																continue;
															default:
																if (false)
																{
																}
																num3 = 0;
																continue;
															}
															break;
														case 2:
															goto IL_0181;
														case 3:
														{
															if (num5 >= (int)num)
															{
																num3 = 1;
																continue;
															}
															sprᲾ sprᲾ = this.ᜀ();
															BinaryReader binaryReader;
															sprᲾ.ᜉ(binaryReader);
															this.ᜂ().Add(sprᲾ);
															num5++;
															num3 = 4;
															continue;
														}
														case 4:
															goto IL_0181;
														}
														break;
														IL_0181:
														num3 = 3;
													}
												}
												IL_01C2:
												goto IL_0259;
											}
											finally
											{
												num3 = 1;
												for (;;)
												{
													BinaryReader binaryReader;
													switch (num3)
													{
													case 0:
														((IDisposable)binaryReader).Dispose();
														num3 = 2;
														continue;
													case 2:
														goto IL_0204;
													}
													if (binaryReader == null)
													{
														break;
													}
													num3 = 0;
												}
												IL_0204:;
											}
											goto IL_0207;
											IL_0259:
											num3 = 5;
											continue;
										case 3:
											goto IL_0107;
										case 4:
											if (num4 >= (int)num)
											{
												num3 = 1;
												continue;
											}
											goto IL_0207;
										case 5:
											goto IL_0265;
										}
										break;
										IL_0107:
										num3 = 4;
										continue;
										IL_0207:
										binaryWriter.Write((uint)A_0.ReadUInt16());
										binaryWriter.Write((uint)A_0.ReadUInt16());
										num4++;
										num3 = 3;
									}
								}
								IL_0265:;
							}
							finally
							{
								num3 = 2;
								for (;;)
								{
									switch (num3)
									{
									case 0:
										goto IL_02A2;
									case 1:
										((IDisposable)binaryWriter).Dispose();
										num3 = 0;
										continue;
									}
									if (binaryWriter == null)
									{
										break;
									}
									num3 = 1;
								}
								IL_02A2:;
							}
							return;
						}
						finally
						{
							num3 = 2;
							for (;;)
							{
								MemoryStream memoryStream;
								switch (num3)
								{
								case 0:
									goto IL_02E2;
								case 1:
									((IDisposable)memoryStream).Dispose();
									num3 = 0;
									continue;
								}
								if (memoryStream == null)
								{
									goto IL_02EC;
								}
								num3 = 1;
							}
							IL_02E2:
							if (true)
							{
							}
							IL_02EC:;
						}
						goto IL_02ED;
					case 3:
						goto IL_00AD;
					case 4:
						return;
					case 5:
					{
						MemoryStream memoryStream = new MemoryStream();
						num3 = 2;
						continue;
					}
					case 6:
					{
						if (num6 >= (int)num)
						{
							num3 = 4;
							continue;
						}
						sprᲾ sprᲾ2 = this.ᜀ();
						sprᲾ2.ᜉ(A_0);
						this.ᜂ().Add(sprᲾ2);
						num6++;
						num3 = 1;
						continue;
					}
					}
					break;
					IL_00AD:
					num3 = 6;
					continue;
					IL_02ED:
					num6 = 0;
					num3 = 3;
				}
			}
			return;
		}
	}

	// Token: 0x06001A11 RID: 6673 RVA: 0x0014DCA4 File Offset: 0x0014CCA4
	protected override void ᜀ(BinaryWriter A_0)
	{
		A_0.Write((ushort)this.ᜂ().Count);
		A_0.Write((ushort)this.ᜂ().Count);
		A_0.Write(this.ᜁ());
		IEnumerator enumerator = this.ᜂ().GetEnumerator();
		try
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00BF;
				case 1:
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
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						sprᲾ sprᲾ = (sprᲾ)enumerator.Current;
						sprᲾ.ᜉ(A_0);
						num = 4;
						continue;
					}
					}
					break;
				case 3:
					num = 0;
					continue;
				}
				IL_0081:
				num = 1;
				continue;
				goto IL_0081;
			}
			IL_00BF:;
		}
		finally
		{
			for (;;)
			{
				if (true)
				{
				}
				IDisposable disposable = enumerator as IDisposable;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (disposable != null)
						{
							num = 2;
							continue;
						}
						goto IL_0109;
					case 1:
						goto IL_0107;
					case 2:
						disposable.Dispose();
						num = 1;
						continue;
					}
					break;
				}
			}
			IL_0107:
			IL_0109:;
		}
	}

	// Token: 0x06001A12 RID: 6674
	protected abstract sprᲾ ᜀ();

	// Token: 0x06001A13 RID: 6675
	protected abstract ushort ᜁ();

	// Token: 0x0400189B RID: 6299
	private new ArrayList ᜀ = new ArrayList();
}
