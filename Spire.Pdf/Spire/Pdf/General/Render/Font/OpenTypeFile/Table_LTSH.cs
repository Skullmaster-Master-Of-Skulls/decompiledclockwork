using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000264 RID: 612
	public class Table_LTSH : OpenTypeTable
	{
		// Token: 0x06001041 RID: 4161 RVA: 0x000E7228 File Offset: 0x000E6228
		public Table_LTSH(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x000E7240 File Offset: 0x000E6240
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0070;
				case 2:
					for (;;)
					{
						this.m_cache = new Table_LTSH.LTSH_cache(this);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0058;
						}
					}
					IL_0058:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				if (true)
				{
				}
				if (this.m_cache != null)
				{
					break;
				}
				num = 2;
			}
			IL_0070:
			return this.m_cache;
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x000E72C8 File Offset: 0x000E62C8
		public byte GetYPel(uint iGlyph)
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
			return this.m_bufTable.GetByte(4U + iGlyph);
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06001044 RID: 4164 RVA: 0x000E7314 File Offset: 0x000E6314
		public ushort numGlyphs
		{
			get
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
				return this.m_bufTable.GetUshort(2U);
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06001045 RID: 4165 RVA: 0x000E735C File Offset: 0x000E635C
		public ushort version
		{
			get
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
				return this.m_bufTable.GetUshort(0U);
			}
		}

		// Token: 0x02000265 RID: 613
		public enum FieldOffsets
		{
			// Token: 0x040010A4 RID: 4260
			numGlyphs = 2,
			// Token: 0x040010A5 RID: 4261
			version = 0,
			// Token: 0x040010A6 RID: 4262
			yPels = 4
		}

		// Token: 0x02000266 RID: 614
		public class LTSH_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06001046 RID: 4166 RVA: 0x000E73A4 File Offset: 0x000E63A4
			public LTSH_cache(Table_LTSH OwnerTable)
			{
				this.m_version = OwnerTable.version;
				this.m_numGlyphs = OwnerTable.numGlyphs;
				this.m_yPels = new byte[(int)this.m_numGlyphs];
				for (ushort num = 0; num < this.m_numGlyphs; num += 1)
				{
					this.m_yPels[(int)num] = OwnerTable.GetYPel((uint)num);
				}
			}

			// Token: 0x06001047 RID: 4167 RVA: 0x000E7408 File Offset: 0x000E6408
			public bool addYPel(ushort nIndex, byte nYPel)
			{
				int num = 14;
				switch (0)
				{
				default:
				{
					bool flag;
					byte[] array;
					for (;;)
					{
						flag = true;
						int num2 = 5;
						for (;;)
						{
							ushort num3;
							ushort num4;
							switch (num2)
							{
							case 0:
								goto IL_00F6;
							case 1:
								goto IL_00F6;
							case 2:
								goto IL_0121;
							case 3:
								this.m_numGlyphs += 1;
								array = new byte[(int)this.m_numGlyphs];
								num3 = 0;
								num4 = 0;
								num2 = 1;
								continue;
							case 4:
								if (num3 >= this.m_numGlyphs)
								{
									num2 = 2;
									continue;
								}
								num2 = 6;
								continue;
							case 5:
								if (nIndex <= this.m_numGlyphs)
								{
									num2 = 3;
									continue;
								}
								goto IL_015B;
							case 6:
								if (num3 != nIndex)
								{
									num2 = 8;
									continue;
								}
								array[(int)num3] = nYPel;
								num3 += 1;
								num2 = 7;
								continue;
							case 7:
								goto IL_006A;
							case 8:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0121;
								default:
									if (false)
									{
									}
									array[(int)num3] = this.m_yPels[(int)num4];
									num2 = 9;
									continue;
								}
								break;
							case 9:
								goto IL_006A;
							}
							break;
							IL_006A:
							num3 += 1;
							num4 += 1;
							if (true)
							{
							}
							num2 = 0;
							continue;
							IL_00F6:
							num2 = 4;
						}
					}
					IL_0121:
					this.m_yPels = array;
					this.m_bDirty = true;
					return flag;
					IL_015B:
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ud88bﲍ憐\uf791\uf093뚕\uec97\uf599벛ﾝ쒟욡蒣장袧펩ﲫ쮭\udcaf銱삳\ud9b5颷\udbb9鲻캽꾿뇁귃닅ꇇꗉꋋ\ueecd럏ꃑ뇓럕곗뿙껛ﻝ铟諡藣裥죧黩蓫语탯鳱至鯵髷鿹軻\udefd濿搁␃䄅搇猉簋昍挏㈑㼓㘕⤗㐙", num));
				}
				}
			}

			// Token: 0x06001048 RID: 4168 RVA: 0x000E7588 File Offset: 0x000E6588
			public override OpenTypeTable GenerateTable()
			{
				int num = 7;
				MBOBuffer mbobuffer;
				for (;;)
				{
					mbobuffer = new MBOBuffer((uint)(4 + this.m_numGlyphs));
					mbobuffer.SetUshort(this.m_version, 0U);
					mbobuffer.SetUshort(this.m_numGlyphs, 2U);
					int num2 = 0;
					int num3 = 3;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (num2 >= (int)this.m_numGlyphs)
							{
								num3 = 2;
								continue;
							}
							mbobuffer.SetByte(this.m_yPels[num2], (uint)(4 + num2));
							num2++;
							num3 = 1;
							continue;
						case 1:
							goto IL_005D;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_005D;
							default:
								goto IL_0096;
							}
							break;
						case 3:
							if (true)
							{
							}
							goto IL_005D;
						}
						break;
						IL_005D:
						num3 = 0;
					}
				}
				IL_0096:
				if (false)
				{
				}
				return new Table_LTSH(PdfNamedAction.b("즄펆\uda88쎊", num), mbobuffer);
			}

			// Token: 0x06001049 RID: 4169 RVA: 0x000E7670 File Offset: 0x000E6670
			public byte GetYPel(ushort nIndex)
			{
				int num = 18;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0038;
				}
				if (false)
				{
				}
				if (nIndex < this.m_numGlyphs)
				{
					return this.m_yPels[(int)nIndex];
				}
				IL_0038:
				if (true)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("쒏\ue091ﶓ\uf395ﲗ몙\ue89b\uf19d肟쎡잣얥춧\ud9a9\udfab躭톯銱춳\ue6b5\uddb7횹鲻쪽\ua8bfꏁ냃\ue6c5곇ꏉ\ua8cb\ueecd뻏뷑ꃓ\uf6d5뷗ꋙ뗛귝铟쳡", num));
			}

			// Token: 0x0600104A RID: 4170 RVA: 0x000E76DC File Offset: 0x000E66DC
			public bool removeYPel(ushort nIndex)
			{
				int num = 0;
				switch (0)
				{
				default:
				{
					bool flag;
					byte[] array;
					for (;;)
					{
						flag = true;
						int num2 = 5;
						for (;;)
						{
							ushort num3;
							ushort num4;
							switch (num2)
							{
							case 0:
								if (num3 != nIndex)
								{
									num2 = 9;
									continue;
								}
								num3 += 1;
								num2 = 7;
								continue;
							case 1:
								goto IL_0112;
							case 2:
								goto IL_006A;
							case 3:
								goto IL_00E7;
							case 4:
								if (num4 >= this.m_numGlyphs)
								{
									num2 = 1;
									continue;
								}
								num2 = 0;
								continue;
							case 5:
								if (nIndex < this.m_numGlyphs)
								{
									num2 = 8;
									continue;
								}
								goto IL_0154;
							case 6:
								goto IL_00E7;
							case 7:
								goto IL_006A;
							case 8:
								this.m_numGlyphs -= 1;
								array = new byte[(int)this.m_numGlyphs];
								num4 = 0;
								num3 = 0;
								num2 = 3;
								continue;
							case 9:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0112;
								default:
									if (true)
									{
									}
									if (false)
									{
									}
									array[(int)num4] = this.m_yPels[(int)num3];
									num2 = 2;
									continue;
								}
								break;
							}
							break;
							IL_006A:
							num4 += 1;
							num3 += 1;
							num2 = 6;
							continue;
							IL_00E7:
							num2 = 4;
						}
					}
					IL_0112:
					this.m_yPels = array;
					this.m_bDirty = true;
					return flag;
					IL_0154:
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("⩽\uf27f\ueb81\ue183\ue285ꢇﺉ\ue38b꺍\ue28f\uf791煉秊\uee97ﾙ벛ﾝ肟\udba1\uf4a3쎥쒧誩\ud8ab욭톯욱钳튵톷\udeb9鲻킽꾿뛁\ue4c3ꏅ냇ꏉ뿋뫍ﻏ", num));
				}
				}
			}

			// Token: 0x0600104B RID: 4171 RVA: 0x000E7854 File Offset: 0x000E6854
			public bool SetYPel(ushort nIndex, byte nYPel)
			{
				int num = 9;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0038;
				}
				if (false)
				{
				}
				if (nIndex < this.m_numGlyphs)
				{
					this.m_yPels[(int)nIndex] = nYPel;
					return true;
				}
				IL_0038:
				if (true)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("펆ﮈ\ue28a\ue88c\ueb8e놐\ue792杖랖\uf898\uf89aﺜ爵튠킢薤욦覨튪ﶬ쪮\uddb0鎲솴\udfb6\ud8b8쾺鶼\udbbe\ua8c0Ꟃ\ue5c4꧆ꛈ뿊\uedcc\uaace꧐뫒ꛔꏖ\uf7d8", num));
			}

			// Token: 0x17000547 RID: 1351
			// (get) Token: 0x0600104C RID: 4172 RVA: 0x000E78C4 File Offset: 0x000E68C4
			// (set) Token: 0x0600104D RID: 4173 RVA: 0x000E7908 File Offset: 0x000E6908
			public ushort numGlyphs
			{
				get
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
					return this.m_numGlyphs;
				}
				set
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
					this.m_numGlyphs = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000548 RID: 1352
			// (get) Token: 0x0600104E RID: 4174 RVA: 0x000E7954 File Offset: 0x000E6954
			// (set) Token: 0x0600104F RID: 4175 RVA: 0x000E7998 File Offset: 0x000E6998
			public ushort version
			{
				get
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
					return this.m_version;
				}
				set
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
					this.m_version = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x040010A7 RID: 4263
			protected ushort m_numGlyphs;

			// Token: 0x040010A8 RID: 4264
			private string[] \u25D8\u00A0\u0099\u0087;

			// Token: 0x040010A9 RID: 4265
			private bool \u25D9\u0081\u008C\u0094;

			// Token: 0x040010AA RID: 4266
			protected ushort m_version;

			// Token: 0x040010AB RID: 4267
			protected byte[] m_yPels;
		}
	}
}
