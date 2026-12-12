using System;
using System.IO;
using Spire.CompoundFile.Doc;
using Spire.Doc.Fields.Shape;

// Token: 0x0200018A RID: 394
internal class spr᭙ : spr\u17BB
{
	// Token: 0x06000DD0 RID: 3536 RVA: 0x000E4548 File Offset: 0x000E3548
	internal spr᭙(int A_0, int A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06000DD1 RID: 3537 RVA: 0x000E4560 File Offset: 0x000E3560
	private spr᭙(int A_0, int A_1, int A_2)
		: base(A_0, spr᭙.ᜀ(A_1, A_2))
	{
		this.ᜁ = A_1;
		this.ᜂ = A_1;
		this.ᜃ = A_2;
		this.ᜄ = new byte[this.ᜃ * this.ᜁ];
	}

	// Token: 0x06000DD2 RID: 3538 RVA: 0x000E45A8 File Offset: 0x000E35A8
	private static int ᜀ(int A_0, int A_1)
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
		return 6 + A_0 * A_1;
	}

	// Token: 0x06000DD3 RID: 3539 RVA: 0x000E45E8 File Offset: 0x000E35E8
	internal spr᭙(int A_0, spr\u2143[] A_1)
		: this(A_0, A_1.Length, 8)
	{
		using (MemoryStream memoryStream = new MemoryStream(this.ᜄ))
		{
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			for (int i = 0; i < A_1.Length; i++)
			{
				binaryWriter.Write(spr\u20D8.ᜀ(A_1[i].ᜀ));
				binaryWriter.Write(A_1[i].ᜁ);
			}
		}
	}

	// Token: 0x06000DD4 RID: 3540 RVA: 0x000E4668 File Offset: 0x000E3668
	internal spr᭙(int A_0, sprᠣ[] A_1)
		: this(A_0, A_1.Length, 12)
	{
		using (MemoryStream memoryStream = new MemoryStream(this.ᜄ))
		{
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			for (int i = 0; i < A_1.Length; i++)
			{
				binaryWriter.Write(A_1[i].ᜀ);
				binaryWriter.Write(A_1[i].ᜁ);
				binaryWriter.Write(A_1[i].ᜂ);
			}
		}
	}

	// Token: 0x06000DD5 RID: 3541 RVA: 0x000E46F4 File Offset: 0x000E36F4
	internal spr᭙(int A_0, spr\u2055[] A_1)
		: this(A_0, A_1.Length, 8)
	{
		using (MemoryStream memoryStream = new MemoryStream(this.ᜄ))
		{
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			for (int i = 0; i < A_1.Length; i++)
			{
				binaryWriter.Write(spr᭙.ᜀ(A_1[i].ᜂ()));
				binaryWriter.Write(spr᭙.ᜀ(A_1[i].ᜁ()));
			}
		}
	}

	// Token: 0x06000DD6 RID: 3542 RVA: 0x000E477C File Offset: 0x000E377C
	internal spr᭙(int A_0, spr\u2528[] A_1)
		: this(A_0, A_1.Length, 8)
	{
		using (MemoryStream memoryStream = new MemoryStream(this.ᜄ))
		{
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			for (int i = 0; i < A_1.Length; i++)
			{
				binaryWriter.Write((byte)A_1[i].ᜀ);
				binaryWriter.Write((byte)A_1[i].ᜁ);
				binaryWriter.Write((short)A_1[i].ᜂ);
				binaryWriter.Write((short)A_1[i].ᜃ);
				binaryWriter.Write((short)A_1[i].ᜄ);
			}
		}
	}

	// Token: 0x06000DD7 RID: 3543 RVA: 0x000E4828 File Offset: 0x000E3828
	internal spr᭙(int A_0, sprᥴ[] A_1)
		: this(A_0, A_1.Length, 36)
	{
		using (MemoryStream memoryStream = new MemoryStream(this.ᜄ))
		{
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			for (int i = 0; i < A_1.Length; i++)
			{
				binaryWriter.Write(A_1[i].ᜀ());
				binaryWriter.Write(A_1[i].ᜇ.ᜁ());
				binaryWriter.Write(A_1[i].ᜈ.ᜁ());
				binaryWriter.Write(A_1[i].ᜉ.ᜂ());
				binaryWriter.Write(A_1[i].ᜊ.ᜂ());
				binaryWriter.Write(A_1[i].ᜋ.ᜂ());
				binaryWriter.Write(A_1[i].ᜌ.ᜂ());
				binaryWriter.Write(A_1[i].ᜍ.ᜂ());
				binaryWriter.Write(A_1[i].ᜎ.ᜂ());
			}
		}
	}

	// Token: 0x06000DD8 RID: 3544 RVA: 0x000E4934 File Offset: 0x000E3934
	internal spr᭙(int A_0, spr\u1D34[] A_1)
		: this(A_0, A_1.Length, 16)
	{
		using (MemoryStream memoryStream = new MemoryStream(this.ᜄ))
		{
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			foreach (spr\u1D34 spr_u1D in A_1)
			{
				binaryWriter.Write(spr᭙.ᜀ(spr_u1D.ᜀ));
				binaryWriter.Write(spr᭙.ᜀ(spr_u1D.ᜁ));
				binaryWriter.Write(spr᭙.ᜀ(spr_u1D.ᜂ));
				binaryWriter.Write(spr᭙.ᜀ(spr_u1D.ᜃ));
			}
		}
	}

	// Token: 0x06000DD9 RID: 3545 RVA: 0x000E49DC File Offset: 0x000E39DC
	internal spr᭙(int A_0, int[] A_1)
		: this(A_0, A_1.Length, 4)
	{
		using (MemoryStream memoryStream = new MemoryStream(this.ᜄ))
		{
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			for (int i = 0; i < A_1.Length; i++)
			{
				binaryWriter.Write(A_1[i]);
			}
		}
	}

	// Token: 0x06000DDA RID: 3546 RVA: 0x000E4A44 File Offset: 0x000E3A44
	internal spr᭙(int A_0, sprỬ[] A_1)
		: this(A_0, A_1.Length, 2)
	{
		using (MemoryStream memoryStream = new MemoryStream(this.ᜄ))
		{
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			for (int i = 0; i < A_1.Length; i++)
			{
				int num = spr\u1DC6.ᜀ(A_1[i]);
				binaryWriter.Write((ushort)num);
			}
		}
	}

	// Token: 0x06000DDB RID: 3547 RVA: 0x000E4AB4 File Offset: 0x000E3AB4
	internal override void ᜀ(BinaryReader A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_01CA;
			case 1:
				if (this.ᜁ * this.ᜃ > base.ᜊ())
				{
					goto IL_00F4;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0139;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			case 3:
				num = 4;
				continue;
			case 4:
				if (true)
				{
				}
				if (this.ᜂ(this.ᜃ))
				{
					num = 5;
					continue;
				}
				goto IL_00F4;
			case 5:
				num = 9;
				continue;
			case 6:
				return;
			case 7:
				this.ᜃ = 4;
				num = 0;
				continue;
			case 8:
				goto IL_0139;
			case 9:
				if (this.ᜁ != 0)
				{
					num = 13;
					continue;
				}
				goto IL_00F4;
			case 10:
				goto IL_00F4;
			case 11:
				if (this.ᜃ == 0)
				{
					num = 10;
					continue;
				}
				goto IL_01CC;
			case 12:
				if (this.ᜃ == 65520)
				{
					num = 7;
					continue;
				}
				num = 1;
				continue;
			case 13:
				num = 11;
				continue;
			}
			if (base.ᜊ() == 0)
			{
				num = 6;
				continue;
			}
			this.ᜁ = (int)A_0.ReadUInt16();
			this.ᜂ = (int)A_0.ReadUInt16();
			this.ᜃ = (int)A_0.ReadUInt16();
			num = 12;
			continue;
			IL_00F4:
			A_0.BaseStream.Position = 0L;
			this.ᜃ = 4;
			this.ᜁ = base.ᜊ() / this.ᜃ;
			this.ᜂ = base.ᜊ() / this.ᜃ;
			num = 8;
		}
		return;
		IL_0139:
		IL_01CA:
		IL_01CC:
		this.ᜄ = A_0.ReadBytes(this.ᜁ * this.ᜃ);
	}

	// Token: 0x06000DDC RID: 3548 RVA: 0x000E4CA8 File Offset: 0x000E3CA8
	public bool ᜂ(int A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 1;
				continue;
			case 1:
				if (this.ᜃ <= 36)
				{
					num = 3;
					continue;
				}
				goto IL_0051;
			case 3:
				goto IL_004F;
			}
			if (A_0 < 2)
			{
				goto IL_0051;
			}
			num = 0;
		}
		IL_004F:
		return A_0 % 2 == 0;
		IL_0051:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_004F;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			return false;
		}
	}

	// Token: 0x06000DDD RID: 3549 RVA: 0x000E4D38 File Offset: 0x000E3D38
	internal override void ᜀ(BinaryWriter A_0)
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
		A_0.Write((short)this.ᜁ);
		A_0.Write((short)this.ᜂ);
		A_0.Write((short)this.ᜃ);
		A_0.Write(this.ᜄ);
	}

	// Token: 0x06000DDE RID: 3550 RVA: 0x000E4DA8 File Offset: 0x000E3DA8
	internal spr\u2143[] ᜅ()
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			for (;;)
			{
				MemoryStream memoryStream;
				switch (num)
				{
				case 1:
					goto IL_0040;
				case 2:
					if (true)
					{
					}
					try
					{
						for (;;)
						{
							BinaryReader binaryReader = new BinaryReader(memoryStream);
							spr\u2143[] array = new spr\u2143[this.ᜁ];
							int num2 = 0;
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00BC;
								case 1:
								{
									spr\u2143[] array2 = array;
									num = 4;
									continue;
								}
								case 2:
									if (num2 >= array.Length)
									{
										num = 1;
										continue;
									}
									array[num2] = new spr\u2143
									{
										ᜀ = spr\u20D8.ᜀ(binaryReader.ReadInt32()),
										ᜁ = binaryReader.ReadInt32()
									};
									num2++;
									num = 3;
									continue;
								case 3:
									goto IL_00BC;
								case 4:
									goto IL_00E8;
								}
								break;
								IL_00BC:
								num = 2;
							}
						}
						IL_00E8:
						goto IL_014F;
					}
					finally
					{
						num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0125;
							case 2:
								((IDisposable)memoryStream).Dispose();
								num = 0;
								continue;
							}
							if (memoryStream == null)
							{
								break;
							}
							num = 2;
						}
						IL_0125:;
					}
					goto IL_0128;
				}
				if (this.ᜁ == 0)
				{
					num = 1;
					continue;
				}
				IL_0128:
				memoryStream = new MemoryStream(this.ᜄ);
				num = 2;
			}
			IL_0040:
			IL_014D:
			return null;
			IL_014F:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_014D;
			default:
			{
				if (false)
				{
				}
				spr\u2143[] array2;
				return array2;
			}
			}
			break;
		}
		}
	}

	// Token: 0x06000DDF RID: 3551 RVA: 0x000E4F3C File Offset: 0x000E3F3C
	internal sprᠣ[] ᜃ()
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			for (;;)
			{
				MemoryStream memoryStream;
				switch (num)
				{
				case 0:
					goto IL_0048;
				case 1:
					try
					{
						for (;;)
						{
							BinaryReader binaryReader = new BinaryReader(memoryStream);
							sprᠣ[] array = new sprᠣ[this.ᜁ];
							int num2 = 0;
							num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									sprᠣ[] array2 = array;
									num = 4;
									continue;
								}
								case 1:
									goto IL_00CC;
								case 2:
									if (num2 >= array.Length)
									{
										num = 0;
										continue;
									}
									array[num2] = new sprᠣ
									{
										ᜀ = binaryReader.ReadInt32(),
										ᜁ = binaryReader.ReadInt32(),
										ᜂ = binaryReader.ReadInt32()
									};
									num2++;
									num = 1;
									continue;
								case 3:
									goto IL_00CC;
								case 4:
									goto IL_00FB;
								}
								break;
								IL_00CC:
								num = 2;
							}
						}
						IL_00FB:
						goto IL_015A;
					}
					finally
					{
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 1:
								goto IL_0138;
							case 2:
								((IDisposable)memoryStream).Dispose();
								num = 1;
								continue;
							}
							if (memoryStream == null)
							{
								break;
							}
							num = 2;
						}
						IL_0138:;
					}
					goto IL_013B;
				}
				if (true)
				{
				}
				if (this.ᜁ == 0)
				{
					num = 0;
					continue;
				}
				IL_013B:
				memoryStream = new MemoryStream(this.ᜄ);
				num = 1;
			}
			IL_0048:
			IL_0158:
			return null;
			IL_015A:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0158;
			default:
			{
				if (false)
				{
				}
				sprᠣ[] array2;
				return array2;
			}
			}
			break;
		}
		}
	}

	// Token: 0x06000DE0 RID: 3552 RVA: 0x000E50DC File Offset: 0x000E40DC
	internal spr\u2055[] ᜈ()
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				MemoryStream memoryStream;
				switch (num2)
				{
				case 0:
					try
					{
						for (;;)
						{
							BinaryReader binaryReader = new BinaryReader(memoryStream);
							spr\u2055[] array = new spr\u2055[this.ᜁ];
							int num3 = this.ᜃ;
							num2 = 4;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0168;
								case 1:
								{
									int num4;
									if (num4 >= array.Length)
									{
										num2 = 9;
										continue;
									}
									int num5 = binaryReader.ReadInt32();
									int num6 = binaryReader.ReadInt32();
									array[num4] = new spr\u2055(spr᭙.ᜁ(num5), spr᭙.ᜁ(num6));
									num4++;
									num2 = 6;
									continue;
								}
								case 2:
									goto IL_0213;
								case 3:
									goto IL_0213;
								case 4:
								{
									if (num3 != 4)
									{
										num2 = 15;
										continue;
									}
									int num7 = 0;
									num2 = 10;
									continue;
								}
								case 5:
									num2 = 2;
									continue;
								case 6:
									goto IL_0168;
								case 7:
								{
									int num7;
									if (num7 >= array.Length)
									{
										num2 = 5;
										continue;
									}
									int num8 = (int)binaryReader.ReadInt16();
									int num9 = (int)binaryReader.ReadInt16();
									array[num7] = new spr\u2055(num8, num9);
									num7++;
									num2 = 12;
									continue;
								}
								case 8:
									goto IL_00E2;
								case 9:
									num2 = 3;
									continue;
								case 10:
									goto IL_01DC;
								case 11:
									num2 = 8;
									continue;
								case 12:
									goto IL_01DC;
								case 13:
									goto IL_0222;
								case 14:
								{
									if (num3 != 8)
									{
										num2 = 11;
										continue;
									}
									int num4 = 0;
									num2 = 0;
									continue;
								}
								case 15:
									num2 = 14;
									continue;
								}
								break;
								IL_0168:
								num2 = 1;
								continue;
								IL_01DC:
								num2 = 7;
								continue;
								IL_0213:
								spr\u2055[] array2 = array;
								num2 = 13;
							}
						}
						IL_00E2:
						throw new InvalidOperationException(ClipboardData.b("⁴\u1976ቸᕺቼࡾ\uef80ꎂ\ue384\ue886ﮈ\ue68a\uec8cﮎ놐\uf592杖\ue596릘\ue89a\uf59cﺞ토욢薤\ud7a6좨\udfaa얬膮", num));
						IL_0222:
						goto IL_0281;
					}
					finally
					{
						num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 1:
								goto IL_025F;
							case 2:
								((IDisposable)memoryStream).Dispose();
								num2 = 1;
								continue;
							}
							if (memoryStream == null)
							{
								break;
							}
							num2 = 2;
						}
						IL_025F:;
					}
					goto IL_0262;
				case 1:
					goto IL_0051;
				}
				if (true)
				{
				}
				if (this.ᜁ == 0)
				{
					num2 = 1;
					continue;
				}
				IL_0262:
				memoryStream = new MemoryStream(this.ᜄ);
				num2 = 0;
			}
			IL_0051:
			IL_027F:
			return null;
			IL_0281:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_027F;
			default:
			{
				if (false)
				{
				}
				spr\u2055[] array2;
				return array2;
			}
			}
			break;
		}
		}
	}

	// Token: 0x06000DE1 RID: 3553 RVA: 0x000E53B0 File Offset: 0x000E43B0
	internal sprᥴ[] ᜉ()
	{
		switch (0)
		{
		default:
		{
			int num = 1;
			for (;;)
			{
				MemoryStream memoryStream;
				switch (num)
				{
				case 0:
					goto IL_0040;
				case 2:
					try
					{
						for (;;)
						{
							BinaryReader binaryReader = new BinaryReader(memoryStream);
							sprᥴ[] array = new sprᥴ[this.ᜁ];
							int num2 = 0;
							num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									sprᥴ[] array2 = array;
									num = 2;
									continue;
								}
								case 1:
									goto IL_01FA;
								case 2:
									goto IL_022C;
								case 3:
								{
									if (num2 >= array.Length)
									{
										num = 0;
										continue;
									}
									sprᥴ sprᥴ = new sprᥴ();
									int num3 = binaryReader.ReadInt32();
									sprᥴ.ᜀ = (num3 & 8192) != 0;
									sprᥴ.ᜁ = (num3 & 32) != 0;
									sprᥴ.ᜂ = (num3 & 16) != 0;
									sprᥴ.ᜃ = (num3 & 8) != 0;
									sprᥴ.ᜄ = (num3 & 4) != 0;
									sprᥴ.ᜆ = (num3 & 2) != 0;
									sprᥴ.ᜅ = (num3 & 1) != 0;
									sprᥴ.ᜇ = new sprᶂ(spr᭙.ᜀ(binaryReader, true).ᜂ());
									sprᥴ.ᜈ = new sprᶂ(spr᭙.ᜀ(binaryReader, true).ᜂ());
									sprᥴ.ᜉ = spr᭙.ᜀ(binaryReader, (num3 & 2048) != 0);
									sprᥴ.ᜊ = spr᭙.ᜀ(binaryReader, (num3 & 4096) != 0);
									sprᥴ.ᜋ = spr᭙.ᜀ(binaryReader, (num3 & 128) != 0);
									sprᥴ.ᜌ = spr᭙.ᜀ(binaryReader, (num3 & 256) != 0);
									sprᥴ.ᜍ = spr᭙.ᜀ(binaryReader, (num3 & 512) != 0);
									sprᥴ.ᜎ = spr᭙.ᜀ(binaryReader, (num3 & 1024) != 0);
									array[num2] = sprᥴ;
									num2++;
									num = 1;
									continue;
								}
								case 4:
									goto IL_01FA;
								}
								break;
								IL_01FA:
								num = 3;
							}
						}
						IL_022C:
						goto IL_0293;
					}
					finally
					{
						num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0269;
							case 2:
								((IDisposable)memoryStream).Dispose();
								num = 0;
								continue;
							}
							if (memoryStream == null)
							{
								break;
							}
							num = 2;
						}
						IL_0269:;
					}
					goto IL_026C;
				}
				if (this.ᜁ == 0)
				{
					num = 0;
					continue;
				}
				IL_026C:
				memoryStream = new MemoryStream(this.ᜄ);
				if (true)
				{
				}
				num = 2;
			}
			IL_0040:
			IL_0291:
			return null;
			IL_0293:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0291;
			default:
			{
				if (false)
				{
				}
				sprᥴ[] array2;
				return array2;
			}
			}
			break;
		}
		}
	}

	// Token: 0x06000DE2 RID: 3554 RVA: 0x000E5694 File Offset: 0x000E4694
	private static sprṚ ᜀ(BinaryReader A_0, bool A_1)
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
		int num = A_0.ReadInt32();
		return new sprṚ(num, A_1);
	}

	// Token: 0x06000DE3 RID: 3555 RVA: 0x000E56E0 File Offset: 0x000E46E0
	internal spr\u1D34[] ᜆ()
	{
		switch (0)
		{
		default:
		{
			int num = 1;
			for (;;)
			{
				MemoryStream memoryStream;
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					try
					{
						spr\u1D34[] array2;
						for (;;)
						{
							spr\u1D34[] array = new spr\u1D34[this.ᜁ];
							int num2 = 0;
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00E8;
								case 1:
									goto IL_00E8;
								case 2:
									goto IL_011D;
								case 3:
								{
									if (num2 >= this.ᜁ)
									{
										num = 4;
										continue;
									}
									BinaryReader binaryReader = new BinaryReader(memoryStream);
									array[num2] = new spr\u1D34
									{
										ᜀ = spr᭙.ᜁ(binaryReader.ReadInt32()),
										ᜁ = spr᭙.ᜁ(binaryReader.ReadInt32()),
										ᜂ = spr᭙.ᜁ(binaryReader.ReadInt32()),
										ᜃ = spr᭙.ᜁ(binaryReader.ReadInt32())
									};
									num2++;
									num = 1;
									continue;
								}
								case 4:
									array2 = array;
									num = 2;
									continue;
								}
								break;
								IL_00E8:
								num = 3;
							}
						}
						IL_011D:
						return array2;
					}
					finally
					{
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									((IDisposable)memoryStream).Dispose();
									num = 2;
									continue;
								}
								break;
							case 2:
								goto IL_0179;
							}
							if (memoryStream == null)
							{
								break;
							}
							num = 1;
						}
						IL_0179:;
					}
					goto IL_017C;
				case 2:
					goto IL_0040;
				}
				if (this.ᜃ == 0)
				{
					num = 2;
					continue;
				}
				IL_017C:
				memoryStream = new MemoryStream(this.ᜄ);
				num = 0;
			}
			IL_0040:
			return null;
		}
		}
	}

	// Token: 0x06000DE4 RID: 3556 RVA: 0x000E58AC File Offset: 0x000E48AC
	internal static int ᜀ(sprṚ A_0)
	{
		int num;
		for (;;)
		{
			num = A_0.ᜂ();
			int num2 = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					return num;
				case 1:
					goto IL_0057;
				case 2:
					if (A_0.ᜁ())
					{
						num2 = 1;
						continue;
					}
					return num;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0057;
					default:
						if (false)
						{
						}
						if (spr᭙.ᜀ(num))
						{
							num2 = 4;
							continue;
						}
						return num;
					}
					break;
				case 4:
					num |= int.MinValue;
					num2 = 0;
					continue;
				}
				break;
				IL_0057:
				num2 = 3;
			}
		}
		return num;
	}

	// Token: 0x06000DE5 RID: 3557 RVA: 0x000E5954 File Offset: 0x000E4954
	internal static sprṚ ᜁ(int A_0)
	{
		int num = 2;
		int num2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (spr᭙.ᜀ(num2))
				{
					num = 1;
					continue;
				}
				goto IL_008B;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0055;
				default:
					goto IL_0083;
				}
				break;
			case 3:
				num2 = A_0 & int.MaxValue;
				goto IL_0055;
			}
			if ((A_0 & -2147483648) != 0)
			{
				if (true)
				{
				}
				num = 3;
				continue;
			}
			goto IL_008B;
			IL_0055:
			num = 0;
		}
		IL_0083:
		if (false)
		{
		}
		return new sprṚ(num2, true);
		IL_008B:
		return new sprṚ(A_0, false);
	}

	// Token: 0x06000DE6 RID: 3558 RVA: 0x000E59F4 File Offset: 0x000E49F4
	private static bool ᜀ(int A_0)
	{
		if (A_0 < 0)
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
				return false;
			}
		}
		if (true)
		{
		}
		return A_0 <= 127;
	}

	// Token: 0x06000DE7 RID: 3559 RVA: 0x000E5A40 File Offset: 0x000E4A40
	internal spr\u2528[] ᜀ()
	{
		switch (0)
		{
		default:
		{
			int num = 1;
			for (;;)
			{
				MemoryStream memoryStream;
				switch (num)
				{
				case 0:
					try
					{
						spr\u2528[] array2;
						for (;;)
						{
							BinaryReader binaryReader = new BinaryReader(memoryStream);
							spr\u2528[] array = new spr\u2528[this.ᜁ];
							int num2 = 0;
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_00E9;
								case 1:
									if (num2 >= array.Length)
									{
										num = 3;
										continue;
									}
									array[num2] = new spr\u2528
									{
										ᜀ = (Operation)binaryReader.ReadByte(),
										ᜁ = (int)binaryReader.ReadByte(),
										ᜂ = (int)binaryReader.ReadInt16(),
										ᜃ = (int)binaryReader.ReadInt16(),
										ᜄ = (int)binaryReader.ReadInt16()
									};
									num2++;
									num = 2;
									continue;
								case 2:
									goto IL_00E9;
								case 3:
									array2 = array;
									num = 4;
									continue;
								case 4:
									goto IL_0118;
								}
								break;
								IL_00E9:
								num = 1;
							}
						}
						IL_0118:
						return array2;
					}
					finally
					{
						num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									((IDisposable)memoryStream).Dispose();
									num = 2;
									continue;
								}
								break;
							case 2:
								goto IL_0174;
							}
							if (memoryStream == null)
							{
								break;
							}
							num = 0;
						}
						IL_0174:;
					}
					goto IL_0177;
				case 2:
					goto IL_0048;
				}
				if (true)
				{
				}
				if (this.ᜁ == 0)
				{
					num = 2;
					continue;
				}
				IL_0177:
				memoryStream = new MemoryStream(this.ᜄ);
				num = 0;
			}
			IL_0048:
			return null;
		}
		}
	}

	// Token: 0x06000DE8 RID: 3560 RVA: 0x000E5C00 File Offset: 0x000E4C00
	internal sprỬ[] ᜇ()
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			for (;;)
			{
				MemoryStream memoryStream;
				switch (num)
				{
				case 1:
					try
					{
						sprỬ[] array2;
						for (;;)
						{
							BinaryReader binaryReader = new BinaryReader(memoryStream);
							sprỬ[] array = new sprỬ[this.ᜁ];
							int num2 = 0;
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									if (num2 >= array.Length)
									{
										num = 4;
										continue;
									}
									int num3 = (int)binaryReader.ReadUInt16();
									array[num2] = spr\u1DC6.ᜀ(num3);
									num2++;
									num = 1;
									continue;
								}
								case 1:
									goto IL_00AB;
								case 2:
									goto IL_00AB;
								case 3:
									goto IL_00D4;
								case 4:
									array2 = array;
									num = 3;
									continue;
								}
								break;
								IL_00AB:
								num = 0;
							}
						}
						IL_00D4:
						return array2;
					}
					finally
					{
						num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0130;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									((IDisposable)memoryStream).Dispose();
									num = 0;
									continue;
								}
								break;
							}
							if (memoryStream == null)
							{
								break;
							}
							num = 2;
						}
						IL_0130:;
					}
					goto IL_0133;
				case 2:
					goto IL_0040;
				}
				if (this.ᜁ == 0)
				{
					num = 2;
					continue;
				}
				IL_0133:
				memoryStream = new MemoryStream(this.ᜄ);
				num = 1;
			}
			IL_0040:
			if (true)
			{
			}
			return null;
		}
		}
	}

	// Token: 0x06000DE9 RID: 3561 RVA: 0x000E5D7C File Offset: 0x000E4D7C
	internal int[] ᜄ()
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			int num = 1;
			for (;;)
			{
				MemoryStream memoryStream;
				switch (num)
				{
				case 0:
					try
					{
						int[] array2;
						for (;;)
						{
							BinaryReader binaryReader = new BinaryReader(memoryStream);
							int[] array = new int[this.ᜁ];
							int num2 = 0;
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (num2 >= array.Length)
									{
										num = 3;
										continue;
									}
									array[num2] = binaryReader.ReadInt32();
									num2++;
									num = 2;
									continue;
								case 1:
									goto IL_00A2;
								case 2:
									goto IL_00A2;
								case 3:
									array2 = array;
									num = 4;
									continue;
								case 4:
									goto IL_00C8;
								}
								break;
								IL_00A2:
								num = 0;
							}
						}
						IL_00C8:
						return array2;
					}
					finally
					{
						num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									((IDisposable)memoryStream).Dispose();
									num = 1;
									continue;
								}
								break;
							case 1:
								goto IL_0124;
							}
							if (memoryStream == null)
							{
								break;
							}
							num = 0;
						}
						IL_0124:;
					}
					goto IL_0127;
				case 2:
					goto IL_0048;
				}
				if (this.ᜁ == 0)
				{
					num = 2;
					continue;
				}
				IL_0127:
				memoryStream = new MemoryStream(this.ᜄ);
				num = 0;
			}
			IL_0048:
			return null;
		}
		}
	}

	// Token: 0x04001732 RID: 5938
	private new const int ᜀ = -2147483648;

	// Token: 0x04001733 RID: 5939
	private int ᜁ;

	// Token: 0x04001734 RID: 5940
	private int ᜂ;

	// Token: 0x04001735 RID: 5941
	private int ᜃ;

	// Token: 0x04001736 RID: 5942
	private byte[] ᜄ;
}
