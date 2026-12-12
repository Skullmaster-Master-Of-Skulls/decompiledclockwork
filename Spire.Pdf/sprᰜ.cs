using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x020009DD RID: 2525
internal class sprᰜ
{
	// Token: 0x06004DA1 RID: 19873 RVA: 0x003EE538 File Offset: 0x003ED538
	public sprᰜ(Stream A_0, sprᰅ A_1)
	{
		this.ᜃ = A_1;
		this.ᜂ = new sprὯ(A_0);
		this.ᜀ = new spr\u251E(this.ᜂ, this.ᜃ);
		this.ᜁ = new spr\u24EB(this.ᜂ, this.ᜃ);
	}

	// Token: 0x06004DA2 RID: 19874 RVA: 0x003EE58C File Offset: 0x003ED58C
	public object ᜀ(EmfPlusObjectType A_0, int A_1)
	{
		object obj;
		try
		{
			for (;;)
			{
				long num = this.ᜂ.BaseStream.Position + (long)A_1;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0147;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0099;
						default:
							goto IL_00C1;
						}
						break;
					case 2:
						switch (A_0)
						{
						case EmfPlusObjectType.ObjectTypeInvalid:
							obj = null;
							num2 = 6;
							continue;
						case EmfPlusObjectType.ObjectTypeBrush:
							obj = this.ᜃ(num);
							num2 = 12;
							continue;
						case EmfPlusObjectType.ObjectTypePen:
							obj = this.ᜁ(num);
							num2 = 8;
							continue;
						case EmfPlusObjectType.ObjectTypePath:
							obj = this.ᜑ();
							num2 = 5;
							continue;
						case EmfPlusObjectType.ObjectTypeRegion:
							if (true)
							{
							}
							obj = this.ᜍ();
							num2 = 4;
							continue;
						case EmfPlusObjectType.ObjectTypeImage:
							obj = this.ᜂ(num);
							num2 = 3;
							continue;
						case EmfPlusObjectType.ObjectTypeFont:
							goto IL_0099;
						case EmfPlusObjectType.ObjectTypeStringFormat:
							obj = this.ᜎ();
							num2 = 11;
							continue;
						case EmfPlusObjectType.ObjectTypeImageAttributes:
							obj = this.ᜐ();
							num2 = 10;
							continue;
						case EmfPlusObjectType.ObjectTypeCustomLineCap:
							obj = this.ᜏ();
							num2 = 0;
							continue;
						default:
							num2 = 13;
							continue;
						}
						break;
					case 3:
						goto IL_0185;
					case 4:
						goto IL_00E6;
					case 5:
						goto IL_015B;
					case 6:
						goto IL_00F8;
					case 7:
						goto IL_01A9;
					case 8:
						goto IL_019A;
					case 9:
						obj = null;
						num2 = 7;
						continue;
					case 10:
						goto IL_010F;
					case 11:
						goto IL_0133;
					case 12:
						goto IL_0170;
					case 13:
						num2 = 9;
						continue;
					}
					break;
					IL_0099:
					obj = this.ᜌ();
					num2 = 1;
				}
			}
			IL_00C1:
			if (false)
			{
			}
			IL_00E6:
			IL_00F8:
			IL_010F:
			IL_0133:
			IL_0147:
			IL_015B:
			IL_0170:
			IL_0185:
			IL_019A:
			IL_01A9:;
		}
		catch (Exception)
		{
			obj = null;
		}
		return obj;
	}

	// Token: 0x06004DA3 RID: 19875 RVA: 0x003EE770 File Offset: 0x003ED770
	public object ᜏ()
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
		return null;
	}

	// Token: 0x06004DA4 RID: 19876 RVA: 0x003EE7AC File Offset: 0x003ED7AC
	public object ᜐ()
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
		return null;
	}

	// Token: 0x06004DA5 RID: 19877 RVA: 0x003EE7E8 File Offset: 0x003ED7E8
	public spr\u2382 ᜎ()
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
		return spr\u2382.ᜀ(this.ᜂ);
	}

	// Token: 0x06004DA6 RID: 19878 RVA: 0x003EE830 File Offset: 0x003ED830
	public sprᝊ ᜌ()
	{
		int num = 18;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜂ.ReadInt32();
		float num2 = this.ᜂ.ReadSingle();
		EmfPlusUnitType emfPlusUnitType = (EmfPlusUnitType)this.ᜂ.ReadInt32();
		FontStyle fontStyle = (FontStyle)this.ᜂ.ReadInt32();
		this.ᜂ.ReadInt32();
		int num3 = this.ᜂ.ReadInt32();
		string text = this.ᜂ.ᜀ(num3);
		text = spr\u1CC6.ᜀ(text);
		float num4 = (float)this.ᜃ.ᜁ().ᜀ((double)num2, emfPlusUnitType);
		return spr\u1ABE.ᜁ().ᜀ(text, num4, fontStyle, PdfNamedAction.b("\udd8fﮑ\uf793\ue495\uf797\ue999\uf39b\uf89d풟芡\uf7a3장욧\ud9a9貫ﶭ햯삱\uddb3킵", num));
	}

	// Token: 0x06004DA7 RID: 19879 RVA: 0x003EE908 File Offset: 0x003ED908
	public sprᡐ ᜂ(long A_0)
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
		return this.ᜀ.ᜃ(A_0);
	}

	// Token: 0x06004DA8 RID: 19880 RVA: 0x003EE950 File Offset: 0x003ED950
	public Region ᜍ()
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
		this.ᜂ.ReadInt32();
		this.ᜂ.ReadInt32();
		return this.ᜋ();
	}

	// Token: 0x06004DA9 RID: 19881 RVA: 0x003EE9AC File Offset: 0x003ED9AC
	private Region ᜋ()
	{
		switch (0)
		{
		default:
		{
			EmfPlusRegionNodeDataType emfPlusRegionNodeDataType;
			for (;;)
			{
				emfPlusRegionNodeDataType = (EmfPlusRegionNodeDataType)this.ᜂ.ReadInt32();
				EmfPlusRegionNodeDataType emfPlusRegionNodeDataType2 = emfPlusRegionNodeDataType;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 3;
						continue;
					case 1:
						if (true)
						{
						}
						switch (emfPlusRegionNodeDataType2)
						{
						case EmfPlusRegionNodeDataType.And:
						case EmfPlusRegionNodeDataType.Or:
						case EmfPlusRegionNodeDataType.Xor:
						case EmfPlusRegionNodeDataType.Exclude:
						case EmfPlusRegionNodeDataType.Complement:
							goto IL_00C0;
						default:
							num = 4;
							continue;
						}
						break;
					case 2:
						switch (emfPlusRegionNodeDataType2)
						{
						case EmfPlusRegionNodeDataType.Rect:
							goto IL_011B;
						case EmfPlusRegionNodeDataType.Path:
							goto IL_0073;
						case EmfPlusRegionNodeDataType.Empty:
							goto IL_012E;
						case EmfPlusRegionNodeDataType.Infinite:
							goto IL_009F;
						default:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0071;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						}
						break;
					case 3:
						goto IL_00BB;
					case 4:
						goto IL_0071;
					}
					break;
					IL_0071:
					num = 2;
				}
			}
			IL_0073:
			this.ᜂ.ReadInt32();
			spr\u1B70 spr_u1B = this.ᜑ();
			spr\u22F8 spr_u22F = new spr\u22F8();
			spr_u1B.ᜀ(spr_u22F);
			return new Region(spr_u22F.ᜀ());
			IL_009F:
			return new Region();
			IL_00BB:
			return new Region();
			IL_00C0:
			return this.ᜀ(emfPlusRegionNodeDataType);
			IL_011B:
			RectangleF rectangleF = this.ᜂ.ᜋ();
			return new Region(rectangleF);
			IL_012E:
			return new Region(new RectangleF(0f, 0f, 0f, 0f));
		}
		}
	}

	// Token: 0x06004DAA RID: 19882 RVA: 0x003EEB0C File Offset: 0x003EDB0C
	private Region ᜀ(EmfPlusRegionNodeDataType A_0)
	{
		Region region2;
		for (;;)
		{
			Region region = this.ᜋ();
			region2 = this.ᜋ();
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return region2;
				case 1:
					return region2;
				case 2:
					num = 0;
					continue;
				case 3:
					for (;;)
					{
						switch (A_0)
						{
						case EmfPlusRegionNodeDataType.And:
							goto IL_00E7;
						case EmfPlusRegionNodeDataType.Or:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								goto IL_007C;
							}
							break;
						case EmfPlusRegionNodeDataType.Xor:
							goto IL_00CB;
						case EmfPlusRegionNodeDataType.Exclude:
							goto IL_0096;
						case EmfPlusRegionNodeDataType.Complement:
							goto IL_00B7;
						}
						break;
					}
					num = 2;
					continue;
					IL_007C:
					if (false)
					{
					}
					region2.Union(region);
					num = 1;
					continue;
					IL_0096:
					region2.Complement(region);
					num = 7;
					continue;
					IL_00B7:
					region2.Exclude(region);
					num = 5;
					continue;
					IL_00CB:
					region2.Xor(region);
					if (true)
					{
					}
					num = 6;
					continue;
					IL_00E7:
					region2.Intersect(region);
					num = 4;
					continue;
				case 4:
					return region2;
				case 5:
					return region2;
				case 6:
					return region2;
				case 7:
					return region2;
				}
				break;
			}
		}
		return region2;
	}

	// Token: 0x06004DAB RID: 19883 RVA: 0x003EEC20 File Offset: 0x003EDC20
	public spr\u1B70 ᜑ()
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
		return this.ᜁ.ᜃ();
	}

	// Token: 0x06004DAC RID: 19884 RVA: 0x003EEC68 File Offset: 0x003EDC68
	public spr\u23F1 ᜁ(long A_0)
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
		this.ᜂ.ReadInt32();
		this.ᜂ.ReadInt32();
		spr\u23F1 spr_u23F = this.ᜊ();
		spr_u23F.ᜀ(this.ᜃ(A_0));
		return spr_u23F;
	}

	// Token: 0x06004DAD RID: 19885 RVA: 0x003EECD0 File Offset: 0x003EDCD0
	public sprᤕ ᜃ(long A_0)
	{
		for (;;)
		{
			this.ᜂ.ReadInt32();
			EmfPlusBrushType emfPlusBrushType = (EmfPlusBrushType)this.ᜂ.ReadInt32();
			EmfPlusBrushType emfPlusBrushType2 = emfPlusBrushType;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00BC;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00A4;
					case 1:
						switch (emfPlusBrushType2)
						{
						case EmfPlusBrushType.BrushTypeSolidColor:
							goto IL_00AD;
						case EmfPlusBrushType.BrushTypeHatchFill:
							goto IL_0092;
						case EmfPlusBrushType.BrushTypeTextureFill:
							goto IL_00B4;
						case EmfPlusBrushType.BrushTypePathGradient:
							goto IL_008B;
						case EmfPlusBrushType.BrushTypeLinearGradient:
							goto IL_00A6;
						default:
							num = 2;
							continue;
						}
						break;
					case 2:
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
			}
		}
		IL_008B:
		return this.ᜄ();
		IL_0092:
		return this.ᜁ();
		IL_00A4:
		goto IL_00BC;
		IL_00A6:
		return this.ᜅ();
		IL_00AD:
		return this.ᜀ();
		IL_00B4:
		return this.ᜀ(A_0);
		IL_00BC:
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x06004DAE RID: 19886 RVA: 0x003EEDA0 File Offset: 0x003EDDA0
	private spr\u23F1 ᜊ()
	{
		switch (0)
		{
		default:
		{
			spr\u23F1 spr_u23F;
			for (;;)
			{
				int num = this.ᜂ.ReadInt32();
				EmfPlusUnitType emfPlusUnitType = (EmfPlusUnitType)this.ᜂ.ReadInt32();
				float num2 = this.ᜂ.ReadSingle();
				spr_u23F = new spr\u23F1();
				spr_u23F.ᜂ((float)this.ᜃ.ᜁ().ᜀ((double)num2, emfPlusUnitType));
				int num3 = 13;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0460;
						default:
							if (false)
							{
							}
							if ((num & 512) != 0)
							{
								num3 = 19;
								continue;
							}
							goto IL_0465;
						}
						break;
					case 1:
						goto IL_0460;
					case 2:
						spr_u23F.ᜁ(this.ᜂ.ReadSingle());
						num3 = 11;
						continue;
					case 3:
						return spr_u23F;
					case 4:
						if ((num & 32) != 0)
						{
							num3 = 15;
							continue;
						}
						goto IL_03CB;
					case 5:
						spr_u23F.ᜀ((LineJoin)this.ᜂ.ReadInt32());
						num3 = 33;
						continue;
					case 6:
						if ((num & 8) != 0)
						{
							num3 = 5;
							continue;
						}
						goto IL_041A;
					case 7:
						goto IL_027D;
					case 8:
						goto IL_03CB;
					case 9:
						if ((num & 16) != 0)
						{
							num3 = 36;
							continue;
						}
						goto IL_02BD;
					case 10:
						goto IL_032F;
					case 11:
						goto IL_03F1;
					case 12:
						goto IL_0164;
					case 13:
						if ((num & 1) != 0)
						{
							num3 = 28;
							continue;
						}
						goto IL_0440;
					case 14:
						this.ᜉ();
						num3 = 3;
						continue;
					case 15:
						spr_u23F.ᜀ((DashStyle)this.ᜂ.ReadInt32());
						num3 = 8;
						continue;
					case 16:
						if ((num & 256) != 0)
						{
							num3 = 27;
							continue;
						}
						goto IL_011F;
					case 17:
						goto IL_020B;
					case 18:
						if ((num & 4) != 0)
						{
							num3 = 29;
							continue;
						}
						goto IL_030A;
					case 19:
						spr_u23F.ᜀ((PenAlignment)this.ᜂ.ReadInt32());
						num3 = 30;
						continue;
					case 20:
						if ((num & 64) != 0)
						{
							num3 = 31;
							continue;
						}
						goto IL_0164;
					case 21:
						if ((num & 2048) != 0)
						{
							num3 = 25;
							continue;
						}
						goto IL_020B;
					case 22:
						spr_u23F.ᜀ(this.ᜇ());
						num3 = 7;
						continue;
					case 23:
						if ((num & 128) != 0)
						{
							num3 = 2;
							continue;
						}
						goto IL_03F1;
					case 24:
						goto IL_011F;
					case 25:
						this.ᜈ();
						num3 = 17;
						continue;
					case 26:
						goto IL_030A;
					case 27:
						spr_u23F.ᜁ(this.ᜆ());
						num3 = 24;
						continue;
					case 28:
						this.ᜂ.ᜈ();
						num3 = 38;
						continue;
					case 29:
						spr_u23F.ᜁ((LineCap)this.ᜂ.ReadInt32());
						num3 = 26;
						continue;
					case 30:
						goto IL_0465;
					case 31:
						spr_u23F.ᜀ((DashCap)this.ᜂ.ReadInt32());
						num3 = 12;
						continue;
					case 32:
						goto IL_02BD;
					case 33:
						goto IL_041A;
					case 34:
						if ((num & 4096) != 0)
						{
							num3 = 14;
							continue;
						}
						return spr_u23F;
					case 35:
						if ((num & 2) != 0)
						{
							num3 = 1;
							continue;
						}
						goto IL_032F;
					case 36:
						spr_u23F.ᜀ(this.ᜂ.ReadSingle());
						num3 = 32;
						continue;
					case 37:
						if ((num & 1024) != 0)
						{
							num3 = 22;
							continue;
						}
						goto IL_027D;
					case 38:
						goto IL_0440;
					}
					break;
					IL_011F:
					num3 = 0;
					continue;
					IL_0164:
					num3 = 23;
					continue;
					IL_020B:
					if (true)
					{
					}
					num3 = 34;
					continue;
					IL_027D:
					num3 = 21;
					continue;
					IL_02BD:
					num3 = 4;
					continue;
					IL_030A:
					num3 = 6;
					continue;
					IL_032F:
					num3 = 18;
					continue;
					IL_03CB:
					num3 = 20;
					continue;
					IL_03F1:
					num3 = 16;
					continue;
					IL_041A:
					num3 = 9;
					continue;
					IL_0440:
					num3 = 35;
					continue;
					IL_0460:
					spr_u23F.ᜀ((LineCap)this.ᜂ.ReadInt32());
					num3 = 10;
					continue;
					IL_0465:
					num3 = 37;
				}
			}
			return spr_u23F;
		}
		}
	}

	// Token: 0x06004DAF RID: 19887 RVA: 0x003EF260 File Offset: 0x003EE260
	private void ᜉ()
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
		int num = this.ᜂ.ReadInt32();
		this.ᜂ.BaseStream.Position += (long)num;
	}

	// Token: 0x06004DB0 RID: 19888 RVA: 0x003EF2C0 File Offset: 0x003EE2C0
	private void ᜈ()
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
		int num = this.ᜂ.ReadInt32();
		this.ᜂ.BaseStream.Position += (long)num;
	}

	// Token: 0x06004DB1 RID: 19889 RVA: 0x003EF320 File Offset: 0x003EE320
	private float[] ᜇ()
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
		int num = this.ᜂ.ReadInt32();
		return this.ᜂ.ᜇ(num);
	}

	// Token: 0x06004DB2 RID: 19890 RVA: 0x003EF374 File Offset: 0x003EE374
	private float[] ᜆ()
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
		int num = this.ᜂ.ReadInt32();
		return this.ᜂ.ᜇ(num);
	}

	// Token: 0x06004DB3 RID: 19891 RVA: 0x003EF3C8 File Offset: 0x003EE3C8
	private sprᤕ ᜅ()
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
		int num = this.ᜂ.ReadInt32();
		WrapMode wrapMode = (WrapMode)this.ᜂ.ReadInt32();
		RectangleF rectangleF = this.ᜂ.ᜋ();
		spr\u2262 spr_u = this.ᜂ.ᜄ();
		spr\u2262 spr_u2 = this.ᜂ.ᜄ();
		this.ᜂ.ReadInt32();
		this.ᜂ.ReadInt32();
		spr\u201C spr_u201C = new spr\u201C(rectangleF, spr_u, spr_u2);
		this.ᜀ(num, spr_u201C);
		spr_u201C.ᜀ(wrapMode);
		return spr_u201C;
	}

	// Token: 0x06004DB4 RID: 19892 RVA: 0x003EF478 File Offset: 0x003EE478
	private sprᤕ ᜄ()
	{
		switch (0)
		{
		default:
		{
			WrapMode wrapMode;
			spr\u1D5C spr_u1D5C;
			for (;;)
			{
				if (true)
				{
				}
				int num = this.ᜂ.ReadInt32();
				wrapMode = (WrapMode)this.ᜂ.ReadInt32();
				spr\u2262 spr_u = this.ᜂ.ᜄ();
				PointF pointF = this.ᜂ.ᜃ();
				int num2 = this.ᜂ.ReadInt32();
				spr\u2262[] array = new spr\u2262[num2];
				int num3 = 0;
				int num4 = 6;
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						spr\u1B70 spr_u1B = this.ᜀ(num);
						spr_u1D5C = new spr\u1D5C(spr_u1B, pointF);
						spr_u1D5C.ᜀ(array);
						spr_u1D5C.ᜀ(spr_u);
						this.ᜀ(num, spr_u1D5C);
						num4 = 1;
						continue;
					}
					case 1:
						if ((num & 64) == 0)
						{
							goto IL_0160;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0128;
						default:
							if (false)
							{
							}
							num4 = 4;
							continue;
						}
						break;
					case 2:
						if (num3 >= num2)
						{
							num4 = 0;
							continue;
						}
						goto IL_0128;
					case 3:
						goto IL_015E;
					case 4:
						this.ᜃ();
						num4 = 3;
						continue;
					case 5:
						goto IL_00FB;
					case 6:
						goto IL_00FB;
					}
					break;
					IL_00FB:
					num4 = 2;
					continue;
					IL_0128:
					array[num3] = this.ᜂ.ᜄ();
					num3++;
					num4 = 5;
				}
			}
			IL_015E:
			IL_0160:
			spr_u1D5C.ᜀ(wrapMode);
			return spr_u1D5C;
		}
		}
	}

	// Token: 0x06004DB5 RID: 19893 RVA: 0x003EF5F0 File Offset: 0x003EE5F0
	private void ᜀ(int A_0, spr\u1F58 A_1)
	{
		int num = 14;
		for (;;)
		{
			int num3;
			int num4;
			switch (num)
			{
			case 0:
				goto IL_00B5;
			case 1:
			{
				int num2;
				if (num2 >= num3)
				{
					num = 2;
					continue;
				}
				A_1.ᜈ()[num2] = this.ᜂ.ReadSingle();
				num2++;
				num = 10;
				continue;
			}
			case 2:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B3;
				default:
					goto IL_016B;
				}
				break;
			case 3:
				goto IL_0129;
			case 4:
				num = 13;
				continue;
			case 5:
				goto IL_00D3;
			case 6:
				if ((A_0 & 4) != 0)
				{
					num = 5;
					continue;
				}
				num = 15;
				continue;
			case 7:
				goto IL_00B3;
			case 8:
				goto IL_0082;
			case 9:
				goto IL_0066;
			case 10:
				goto IL_0129;
			case 11:
				if (num4 >= num3)
				{
					num = 12;
					continue;
				}
				A_1.ᜆ()[num4] = this.ᜂ.ReadSingle();
				num4++;
				num = 9;
				continue;
			case 12:
			{
				int num2 = 0;
				num = 3;
				continue;
			}
			case 13:
				if ((A_0 & 16) != 0)
				{
					num = 8;
					continue;
				}
				return;
			case 15:
				if ((A_0 & 8) == 0)
				{
					num = 4;
					continue;
				}
				goto IL_0082;
			case 16:
				A_1.ᜀ(this.ᜂ.ᜈ());
				num = 0;
				continue;
			}
			if ((A_0 & 2) != 0)
			{
				num = 16;
				continue;
			}
			goto IL_00B5;
			IL_0066:
			num = 11;
			continue;
			IL_00B3:
			goto IL_0066;
			IL_0082:
			num3 = this.ᜂ.ReadInt32();
			A_1.ᜀ(new float[num3]);
			A_1.ᜁ(new float[num3]);
			num4 = 0;
			num = 7;
			continue;
			IL_00B5:
			num = 6;
			continue;
			IL_0129:
			num = 1;
		}
		IL_00D3:
		A_1.ᜀ(this.ᜂ());
		return;
		IL_016B:
		if (false)
		{
		}
	}

	// Token: 0x06004DB6 RID: 19894 RVA: 0x003EF7E8 File Offset: 0x003EE7E8
	private void ᜃ()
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
		this.ᜂ.ReadInt32();
		this.ᜂ.ReadSingle();
		this.ᜂ.ReadSingle();
	}

	// Token: 0x06004DB7 RID: 19895 RVA: 0x003EF848 File Offset: 0x003EE848
	private sprᨂ[] ᜂ()
	{
		switch (0)
		{
		default:
		{
			sprᨂ[] array;
			for (;;)
			{
				int num = this.ᜂ.ReadInt32();
				array = new sprᨂ[num];
				int num2 = 0;
				int num3 = 6;
				for (;;)
				{
					if (true)
					{
					}
					int num5;
					switch (num3)
					{
					case 0:
						goto IL_0087;
					case 1:
						goto IL_00C6;
					case 2:
						if (num2 >= num)
						{
							num3 = 8;
							continue;
						}
						array[num2] = new sprᨂ();
						num2++;
						num3 = 9;
						continue;
					case 3:
					{
						int num4;
						if (num4 >= num)
						{
							num3 = 5;
							continue;
						}
						array[num4].ᜀ(this.ᜂ.ᜄ());
						num4++;
						num3 = 4;
						continue;
					}
					case 4:
						goto IL_00C6;
					case 5:
						return array;
					case 6:
						goto IL_00A5;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0090;
						default:
							if (false)
							{
							}
							goto IL_0087;
						}
						break;
					case 8:
						num5 = 0;
						num3 = 7;
						continue;
					case 9:
						goto IL_00A5;
					case 10:
						goto IL_0090;
					case 11:
					{
						int num4 = 0;
						num3 = 1;
						continue;
					}
					}
					break;
					IL_0087:
					num3 = 10;
					continue;
					IL_0090:
					if (num5 >= num)
					{
						num3 = 11;
						continue;
					}
					array[num5].ᜀ(this.ᜂ.ReadSingle());
					num5++;
					num3 = 0;
					continue;
					IL_00A5:
					num3 = 2;
					continue;
					IL_00C6:
					num3 = 3;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06004DB8 RID: 19896 RVA: 0x003EF9D8 File Offset: 0x003EE9D8
	private spr\u1B70 ᜀ(int A_0)
	{
		while ((A_0 & 1) != 0)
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
				if (true)
				{
				}
				int num = this.ᜂ.ReadInt32();
				long position = this.ᜂ.BaseStream.Position;
				spr\u1B70 spr_u1B = this.ᜁ.ᜃ();
				this.ᜂ.BaseStream.Position = position + (long)num;
				return spr_u1B;
			}
			}
		}
		return this.ᜁ.ᜂ();
	}

	// Token: 0x06004DB9 RID: 19897 RVA: 0x003EFA64 File Offset: 0x003EEA64
	private spr\u1BE7 ᜀ(long A_0)
	{
		switch (0)
		{
		default:
		{
			WrapMode wrapMode;
			spr\u25FD spr_u25FD;
			for (;;)
			{
				IL_0023:
				int num = this.ᜂ.ReadInt32();
				bool flag = (num & 2) != 0;
				wrapMode = (WrapMode)this.ᜂ.ReadInt32();
				spr_u25FD = null;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_009C;
					case 1:
						if (flag)
						{
							num2 = 2;
							continue;
						}
						goto IL_009E;
					case 2:
						spr_u25FD = this.ᜂ.ᜈ();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0023;
						}
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				}
			}
			IL_009C:
			IL_009E:
			if (true)
			{
			}
			sprᡐ sprᡐ = this.ᜀ.ᜃ(A_0);
			spr\u1BE7 spr_u1BE = new spr\u1BE7(sprᡐ.ᜃ(), wrapMode);
			spr_u1BE.ᜀ(spr_u25FD);
			return spr_u1BE;
		}
		}
	}

	// Token: 0x06004DBA RID: 19898 RVA: 0x003EFB40 File Offset: 0x003EEB40
	private spr᮷ ᜁ()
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
		HatchStyle hatchStyle = (HatchStyle)this.ᜂ.ReadInt32();
		spr\u2262 spr_u = this.ᜂ.ᜄ();
		spr\u2262 spr_u2 = this.ᜂ.ᜄ();
		return new spr᮷(hatchStyle, spr_u, spr_u2);
	}

	// Token: 0x06004DBB RID: 19899 RVA: 0x003EFBA8 File Offset: 0x003EEBA8
	private spr\u253E ᜀ()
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
		spr\u2262 spr_u = this.ᜂ.ᜄ();
		return new spr\u253E(spr_u);
	}

	// Token: 0x04003843 RID: 14403
	private readonly spr\u251E ᜀ;

	// Token: 0x04003844 RID: 14404
	private readonly spr\u24EB ᜁ;

	// Token: 0x04003845 RID: 14405
	private readonly sprὯ ᜂ;

	// Token: 0x04003846 RID: 14406
	private readonly sprᰅ ᜃ;
}
