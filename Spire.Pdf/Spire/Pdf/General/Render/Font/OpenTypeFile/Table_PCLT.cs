using System;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000285 RID: 645
	public class Table_PCLT : OpenTypeTable
	{
		// Token: 0x060010C5 RID: 4293 RVA: 0x000EA96C File Offset: 0x000E996C
		public Table_PCLT(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x000EA984 File Offset: 0x000E9984
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_005C;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005C;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						break;
					}
					break;
				case 2:
					goto IL_0070;
				}
				if (this.m_cache == null)
				{
					num = 0;
					continue;
				}
				break;
				IL_005C:
				this.m_cache = new Table_PCLT.PCLT_cache(this);
				num = 2;
			}
			IL_0070:
			return this.m_cache;
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x000EAA0C File Offset: 0x000E9A0C
		public string GetCharacterComplement()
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
			char[] array = new char[8];
			ASCIIEncoding asciiencoding = new ASCIIEncoding();
			asciiencoding.GetDecoder().GetChars(this.CharacterComplement, 0, 8, array, 0);
			return new string(array);
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x000EAA70 File Offset: 0x000E9A70
		public string GetFileName()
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
			char[] array = new char[6];
			ASCIIEncoding asciiencoding = new ASCIIEncoding();
			asciiencoding.GetDecoder().GetChars(this.FileName, 0, 6, array, 0);
			return new string(array);
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x000EAAD4 File Offset: 0x000E9AD4
		public string GetTypeface()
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
			char[] array = new char[16];
			ASCIIEncoding asciiencoding = new ASCIIEncoding();
			asciiencoding.GetDecoder().GetChars(this.Typeface, 0, 16, array, 0);
			return new string(array);
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x060010CA RID: 4298 RVA: 0x000EAB3C File Offset: 0x000E9B3C
		public ushort CapHeight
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
				return this.m_bufTable.GetUshort(16U);
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x060010CB RID: 4299 RVA: 0x000EAB84 File Offset: 0x000E9B84
		public byte[] CharacterComplement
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
				byte[] array = new byte[8];
				Buffer.BlockCopy(this.m_bufTable.GetBuffer(), 36, array, 0, 8);
				return array;
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x060010CC RID: 4300 RVA: 0x000EABDC File Offset: 0x000E9BDC
		public byte[] FileName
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
				byte[] array = new byte[6];
				Buffer.BlockCopy(this.m_bufTable.GetBuffer(), 44, array, 0, 6);
				return array;
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x060010CD RID: 4301 RVA: 0x000EAC34 File Offset: 0x000E9C34
		public uint FontNumber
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
				return this.m_bufTable.GetUint(4U);
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x060010CE RID: 4302 RVA: 0x000EAC7C File Offset: 0x000E9C7C
		public ushort Pitch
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
				return this.m_bufTable.GetUshort(8U);
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x000EACC4 File Offset: 0x000E9CC4
		public byte Reserved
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
				return this.m_bufTable.GetByte(53U);
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x060010D0 RID: 4304 RVA: 0x000EAD0C File Offset: 0x000E9D0C
		public byte SerifStyle
		{
			get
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
				return this.m_bufTable.GetByte(52U);
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x060010D1 RID: 4305 RVA: 0x000EAD54 File Offset: 0x000E9D54
		public sbyte StrokeWeight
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
				return (sbyte)this.m_bufTable.GetByte(50U);
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x060010D2 RID: 4306 RVA: 0x000EADA0 File Offset: 0x000E9DA0
		public ushort Style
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
				return this.m_bufTable.GetUshort(12U);
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x060010D3 RID: 4307 RVA: 0x000EADE8 File Offset: 0x000E9DE8
		public ushort SymbolSet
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
				return this.m_bufTable.GetUshort(18U);
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x060010D4 RID: 4308 RVA: 0x000EAE30 File Offset: 0x000E9E30
		public byte[] Typeface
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
				byte[] array = new byte[16];
				Buffer.BlockCopy(this.m_bufTable.GetBuffer(), 20, array, 0, 16);
				return array;
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x060010D5 RID: 4309 RVA: 0x000EAE8C File Offset: 0x000E9E8C
		public ushort TypeFamily
		{
			get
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
				return this.m_bufTable.GetUshort(14U);
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x060010D6 RID: 4310 RVA: 0x000EAED4 File Offset: 0x000E9ED4
		public OTFixed Version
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
				return this.m_bufTable.GetFixed(0U);
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x060010D7 RID: 4311 RVA: 0x000EAF1C File Offset: 0x000E9F1C
		public sbyte WidthType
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
				return (sbyte)this.m_bufTable.GetByte(51U);
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x060010D8 RID: 4312 RVA: 0x000EAF68 File Offset: 0x000E9F68
		public ushort xHeight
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
				return this.m_bufTable.GetUshort(10U);
			}
		}

		// Token: 0x02000286 RID: 646
		public enum FieldOffsets
		{
			// Token: 0x04001104 RID: 4356
			CapHeight = 16,
			// Token: 0x04001105 RID: 4357
			CharacterComplement = 36,
			// Token: 0x04001106 RID: 4358
			FileName = 44,
			// Token: 0x04001107 RID: 4359
			FontNumber = 4,
			// Token: 0x04001108 RID: 4360
			Pitch = 8,
			// Token: 0x04001109 RID: 4361
			Reserved = 53,
			// Token: 0x0400110A RID: 4362
			SerifStyle = 52,
			// Token: 0x0400110B RID: 4363
			StrokeWeight = 50,
			// Token: 0x0400110C RID: 4364
			Style = 12,
			// Token: 0x0400110D RID: 4365
			SymbolSet = 18,
			// Token: 0x0400110E RID: 4366
			Typeface = 20,
			// Token: 0x0400110F RID: 4367
			TypeFamily = 14,
			// Token: 0x04001110 RID: 4368
			Version = 0,
			// Token: 0x04001111 RID: 4369
			WidthType = 51,
			// Token: 0x04001112 RID: 4370
			xHeight = 10
		}

		// Token: 0x02000287 RID: 647
		public class PCLT_cache : OpenTypeTable.DataCache
		{
			// Token: 0x060010D9 RID: 4313 RVA: 0x000EAFB0 File Offset: 0x000E9FB0
			public PCLT_cache(Table_PCLT OwnerTable)
			{
				this.m_Version = OwnerTable.Version;
				this.m_FontNumber = OwnerTable.FontNumber;
				this.m_Pitch = OwnerTable.Pitch;
				this.m_xHeight = OwnerTable.xHeight;
				this.m_Style = OwnerTable.Style;
				this.m_TypeFamily = OwnerTable.TypeFamily;
				this.m_CapHeight = OwnerTable.CapHeight;
				this.m_SymbolSet = OwnerTable.SymbolSet;
				this.m_Typeface = OwnerTable.Typeface;
				this.m_CharacterComplement = OwnerTable.CharacterComplement;
				this.m_FileName = OwnerTable.FileName;
				this.m_StrokeWeight = OwnerTable.StrokeWeight;
				this.m_WidthType = OwnerTable.WidthType;
				this.m_SerifStyle = OwnerTable.SerifStyle;
				this.m_Reserved = OwnerTable.Reserved;
			}

			// Token: 0x060010DA RID: 4314 RVA: 0x000EB078 File Offset: 0x000EA078
			public override OpenTypeTable GenerateTable()
			{
				int num = 17;
				switch (0)
				{
				default:
				{
					MBOBuffer mbobuffer;
					for (;;)
					{
						mbobuffer = new MBOBuffer(54U);
						mbobuffer.SetFixed(this.m_Version, 0U);
						mbobuffer.SetUint(this.m_FontNumber, 4U);
						mbobuffer.SetUshort(this.m_Pitch, 8U);
						mbobuffer.SetUshort(this.m_xHeight, 10U);
						mbobuffer.SetUshort(this.m_Style, 12U);
						mbobuffer.SetUshort(this.m_TypeFamily, 14U);
						mbobuffer.SetUshort(this.m_CapHeight, 16U);
						mbobuffer.SetUshort(this.m_SymbolSet, 18U);
						uint num2 = 0U;
						int num3 = 0;
						for (;;)
						{
							uint num4;
							switch (num3)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0128;
								default:
									if (false)
									{
									}
									goto IL_012A;
								}
								break;
							case 1:
								goto IL_014C;
							case 2:
								goto IL_0168;
							case 3:
								if (num4 >= 6U)
								{
									num3 = 2;
									continue;
								}
								mbobuffer.SetByte(this.m_FileName[(int)((UIntPtr)num4)], 44U + num4);
								num4 += 1U;
								num3 = 1;
								continue;
							case 4:
							{
								uint num5;
								if (num5 >= 8U)
								{
									num3 = 10;
									continue;
								}
								mbobuffer.SetByte(this.m_CharacterComplement[(int)((UIntPtr)num5)], 36U + num5);
								num5 += 1U;
								num3 = 11;
								continue;
							}
							case 5:
								goto IL_0109;
							case 6:
								goto IL_012A;
							case 7:
							{
								uint num5 = 0U;
								num3 = 5;
								continue;
							}
							case 8:
								if (num2 >= 16U)
								{
									num3 = 7;
									continue;
								}
								mbobuffer.SetByte(this.m_Typeface[(int)((UIntPtr)num2)], 20U + num2);
								num2 += 1U;
								num3 = 6;
								continue;
							case 9:
								goto IL_014C;
							case 10:
								goto IL_0128;
							case 11:
								goto IL_0109;
							}
							break;
							IL_0128:
							num4 = 0U;
							if (true)
							{
							}
							num3 = 9;
							continue;
							IL_0109:
							num3 = 4;
							continue;
							IL_012A:
							num3 = 8;
							continue;
							IL_014C:
							num3 = 3;
						}
					}
					IL_0168:
					mbobuffer.SetShort((short)this.m_StrokeWeight, 50U);
					mbobuffer.SetShort((short)this.m_WidthType, 51U);
					mbobuffer.SetByte(this.m_SerifStyle, 52U);
					mbobuffer.SetByte(this.m_Reserved, 53U);
					return new Table_PCLT(PdfNamedAction.b("\udf8e튐\udf92솔", num), mbobuffer);
				}
				}
			}

			// Token: 0x060010DB RID: 4315 RVA: 0x000EB2D4 File Offset: 0x000EA2D4
			public string getCharacterComplement()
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
				char[] array = new char[8];
				ASCIIEncoding asciiencoding = new ASCIIEncoding();
				asciiencoding.GetDecoder().GetChars(this.m_CharacterComplement, 0, 8, array, 0);
				return new string(array);
			}

			// Token: 0x060010DC RID: 4316 RVA: 0x000EB338 File Offset: 0x000EA338
			public string getFileName()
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
				char[] array = new char[6];
				ASCIIEncoding asciiencoding = new ASCIIEncoding();
				asciiencoding.GetDecoder().GetChars(this.m_FileName, 0, 6, array, 0);
				return new string(array);
			}

			// Token: 0x060010DD RID: 4317 RVA: 0x000EB39C File Offset: 0x000EA39C
			public string getTypeface()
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
				char[] array = new char[16];
				ASCIIEncoding asciiencoding = new ASCIIEncoding();
				asciiencoding.GetDecoder().GetChars(this.m_Typeface, 0, 6, array, 0);
				return new string(array);
			}

			// Token: 0x060010DE RID: 4318 RVA: 0x000EB404 File Offset: 0x000EA404
			public bool setCharacterComplement(string sCharacterComplement)
			{
				int num = 4;
				bool flag = true;
				UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
				if (unicodeEncoding.GetByteCount(sCharacterComplement) != 8)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0061;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					throw new ArrayTypeMismatchException(PdfNamedAction.b("솁\uec83\ue785慎\ueb89\uef8b揄\uf58f\ue091힓秊\uf597\uea99\uf09bﮝ춟잡쪣튥袧\ud9a9쒫솭얯\udeb1킳隵킷\udbb9쪻\udbbd\ue0bfꏁ\ue4c3\uaac5귇\ua4c9ꯋ뫍룏\uf2d1믓냕\uf8d7\ue2d9ﳛ뷝裟菡難蟥诧黩觫鳭華\udcf1", num));
				}
				IL_0061:
				this.m_CharacterComplement = unicodeEncoding.GetBytes(sCharacterComplement);
				return flag;
			}

			// Token: 0x060010DF RID: 4319 RVA: 0x000EB480 File Offset: 0x000EA480
			public bool setFileName(string sFileName)
			{
				int num = 6;
				bool flag = true;
				UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
				if (unicodeEncoding.GetByteCount(sFileName) != 6)
				{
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
						throw new ArrayTypeMismatchException(PdfNamedAction.b("슃\uef85\ue487\uef89슋\uef8dﶏ\uf791뒓ﾕ\ueb97몙\uef9b\uf69d쾟힡좣슥袧슩춫\ud8ad햯銱햳隵풷\udfb9튻\ud9bd뒿\uaac1\ue4c3꧅껇\ueac9頋\ueecd돏뫑뗓ꓕ맗맙\ua8db믝鋟釡쫣", num));
					}
				}
				this.m_FileName = unicodeEncoding.GetBytes(sFileName);
				return flag;
			}

			// Token: 0x060010E0 RID: 4320 RVA: 0x000EB4FC File Offset: 0x000EA4FC
			public bool setTypeface(string sTypeface)
			{
				int num = 14;
				bool flag = true;
				UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
				if (unicodeEncoding.GetByteCount(sTypeface) != 6)
				{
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
						throw new ArrayTypeMismatchException(PdfNamedAction.b("\ud88b\uf78d\ue08f\uf791\uf293\uf795ﮗﾙ벛\ued9d좟춡톣쪥첧誩쒫쾭욯ힱ钳ힵ颷횹\ud9bb킽ꞿ뛁곃\ue6c5Ꟈ곉\ueccbￍ\ue6cf\uf2d1럓뻕맗꣙뷛뷝铟蟡難闥웧", num));
					}
				}
				this.m_Typeface = unicodeEncoding.GetBytes(sTypeface);
				return flag;
			}

			// Token: 0x17000583 RID: 1411
			// (get) Token: 0x060010E1 RID: 4321 RVA: 0x000EB578 File Offset: 0x000EA578
			// (set) Token: 0x060010E2 RID: 4322 RVA: 0x000EB5BC File Offset: 0x000EA5BC
			public ushort CapHeight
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
					return this.m_CapHeight;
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
					this.m_CapHeight = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000584 RID: 1412
			// (get) Token: 0x060010E3 RID: 4323 RVA: 0x000EB608 File Offset: 0x000EA608
			// (set) Token: 0x060010E4 RID: 4324 RVA: 0x000EB65C File Offset: 0x000EA65C
			public byte[] CharacterComplement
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
					byte[] array = new byte[8];
					Buffer.BlockCopy(this.m_CharacterComplement, 0, array, 0, 8);
					return array;
				}
				set
				{
					int num = 1;
					if (true)
					{
					}
					if (this.CharacterComplement.Length != 8)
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
							throw new ArrayTypeMismatchException(PdfNamedAction.b("㱾\ue980\ue282\uf784\ue686\uea88ﾊ\ue88cﶎ튐ﲒ\uf894\ue796\uf598ﺚ\uf09c爵쾠힢薤풦솨쒪\ud8ac쎮햰鎲ힴ튶馸\udaba鶼\uddbe룀럂ꃄ鳆\uf1c8雊\uedcc껎ꏐꇒ듔껖\uf7d8", num));
						}
					}
					Buffer.BlockCopy(value, 0, this.m_CharacterComplement, 0, 8);
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000585 RID: 1413
			// (get) Token: 0x060010E5 RID: 4325 RVA: 0x000EB6D8 File Offset: 0x000EA6D8
			// (set) Token: 0x060010E6 RID: 4326 RVA: 0x000EB72C File Offset: 0x000EA72C
			public byte[] FileName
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
					byte[] array = new byte[6];
					Buffer.BlockCopy(this.m_FileName, 0, array, 0, 6);
					return array;
				}
				set
				{
					int num = 4;
					if (this.FileName.Length != 6)
					{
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
							throw new ArrayTypeMismatchException(PdfNamedAction.b("쒁\ued83\uea85\ued87쒉\ued8b\ue38d\uf58f늑\ue793ﺕ\uf797\uef99\uf09b瞧肟삡솣蚥즧誩캫\ud7ad쒯ힱ\uefb3肵\ue5b7骹\uddbb첽늿ꏁ뷃\ue8c5", num));
						}
					}
					Buffer.BlockCopy(value, 0, this.m_FileName, 0, 6);
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000586 RID: 1414
			// (get) Token: 0x060010E7 RID: 4327 RVA: 0x000EB7A8 File Offset: 0x000EA7A8
			// (set) Token: 0x060010E8 RID: 4328 RVA: 0x000EB7EC File Offset: 0x000EA7EC
			public uint FontNumber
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
					return this.m_FontNumber;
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
					this.m_FontNumber = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000587 RID: 1415
			// (get) Token: 0x060010E9 RID: 4329 RVA: 0x000EB838 File Offset: 0x000EA838
			// (set) Token: 0x060010EA RID: 4330 RVA: 0x000EB87C File Offset: 0x000EA87C
			public ushort Pitch
			{
				get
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
					return this.m_Pitch;
				}
				set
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
					this.m_Pitch = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000588 RID: 1416
			// (get) Token: 0x060010EB RID: 4331 RVA: 0x000EB8C8 File Offset: 0x000EA8C8
			// (set) Token: 0x060010EC RID: 4332 RVA: 0x000EB90C File Offset: 0x000EA90C
			public byte Reserved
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
					return this.m_Reserved;
				}
				set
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
					this.m_Reserved = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000589 RID: 1417
			// (get) Token: 0x060010ED RID: 4333 RVA: 0x000EB958 File Offset: 0x000EA958
			// (set) Token: 0x060010EE RID: 4334 RVA: 0x000EB99C File Offset: 0x000EA99C
			public byte SerifStyle
			{
				get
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
					return this.m_SerifStyle;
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
					this.m_SerifStyle = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700058A RID: 1418
			// (get) Token: 0x060010EF RID: 4335 RVA: 0x000EB9E8 File Offset: 0x000EA9E8
			// (set) Token: 0x060010F0 RID: 4336 RVA: 0x000EBA2C File Offset: 0x000EAA2C
			public sbyte StrokeWeight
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
					return this.m_StrokeWeight;
				}
				set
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
					this.m_StrokeWeight = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700058B RID: 1419
			// (get) Token: 0x060010F1 RID: 4337 RVA: 0x000EBA78 File Offset: 0x000EAA78
			// (set) Token: 0x060010F2 RID: 4338 RVA: 0x000EBABC File Offset: 0x000EAABC
			public ushort Style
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
					return this.m_Style;
				}
				set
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
					this.m_Style = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700058C RID: 1420
			// (get) Token: 0x060010F3 RID: 4339 RVA: 0x000EBB08 File Offset: 0x000EAB08
			// (set) Token: 0x060010F4 RID: 4340 RVA: 0x000EBB4C File Offset: 0x000EAB4C
			public ushort SymbolSet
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
					return this.m_SymbolSet;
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
					this.m_SymbolSet = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700058D RID: 1421
			// (get) Token: 0x060010F5 RID: 4341 RVA: 0x000EBB98 File Offset: 0x000EAB98
			// (set) Token: 0x060010F6 RID: 4342 RVA: 0x000EBBEC File Offset: 0x000EABEC
			public byte[] Typeface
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
					byte[] array = new byte[16];
					Buffer.BlockCopy(this.m_Typeface, 0, array, 0, 16);
					return array;
				}
				set
				{
					int num = 4;
					if (this.Typeface.Length != 16)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003D;
						}
						if (false)
						{
						}
						IL_003D:
						if (true)
						{
						}
						throw new ArrayTypeMismatchException(PdfNamedAction.b("횁ﶃ\uf685\ued87\uec89\ued8b\ued8d\uf58f늑ﶓ\ue595뢗\ue999\uf49b\uf19d햟캡삣蚥쪧쾩貫쾭邯킱춳습\uddb7\ue1b9趻袽鶿\ue2c1ꗃ듅뫇ꯉ뗋\ue0cd", num));
					}
					Buffer.BlockCopy(value, 0, this.m_Typeface, 0, 16);
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700058E RID: 1422
			// (get) Token: 0x060010F7 RID: 4343 RVA: 0x000EBC6C File Offset: 0x000EAC6C
			// (set) Token: 0x060010F8 RID: 4344 RVA: 0x000EBCB0 File Offset: 0x000EACB0
			public ushort TypeFamily
			{
				get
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
					return this.m_TypeFamily;
				}
				set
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
					this.m_TypeFamily = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700058F RID: 1423
			// (get) Token: 0x060010F9 RID: 4345 RVA: 0x000EBCFC File Offset: 0x000EACFC
			// (set) Token: 0x060010FA RID: 4346 RVA: 0x000EBD40 File Offset: 0x000EAD40
			public OTFixed Version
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
					return this.m_Version;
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
					this.m_Version = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000590 RID: 1424
			// (get) Token: 0x060010FB RID: 4347 RVA: 0x000EBD8C File Offset: 0x000EAD8C
			// (set) Token: 0x060010FC RID: 4348 RVA: 0x000EBDD0 File Offset: 0x000EADD0
			public sbyte WidthType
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
					return this.m_WidthType;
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
					this.m_WidthType = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000591 RID: 1425
			// (get) Token: 0x060010FD RID: 4349 RVA: 0x000EBE1C File Offset: 0x000EAE1C
			// (set) Token: 0x060010FE RID: 4350 RVA: 0x000EBE60 File Offset: 0x000EAE60
			public ushort xHeight
			{
				get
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
					return this.m_xHeight;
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
					this.m_xHeight = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x04001113 RID: 4371
			private byte \u2609\u0085\u00A6\u0098;

			// Token: 0x04001114 RID: 4372
			protected ushort m_CapHeight;

			// Token: 0x04001115 RID: 4373
			private string[] \u2593\u00A5\u0098\u0088;

			// Token: 0x04001116 RID: 4374
			protected byte[] m_CharacterComplement;

			// Token: 0x04001117 RID: 4375
			protected byte[] m_FileName;

			// Token: 0x04001118 RID: 4376
			protected uint m_FontNumber;

			// Token: 0x04001119 RID: 4377
			protected ushort m_Pitch;

			// Token: 0x0400111A RID: 4378
			protected byte m_Reserved;

			// Token: 0x0400111B RID: 4379
			protected byte m_SerifStyle;

			// Token: 0x0400111C RID: 4380
			protected sbyte m_StrokeWeight;

			// Token: 0x0400111D RID: 4381
			protected ushort m_Style;

			// Token: 0x0400111E RID: 4382
			protected ushort m_SymbolSet;

			// Token: 0x0400111F RID: 4383
			protected byte[] m_Typeface;

			// Token: 0x04001120 RID: 4384
			protected ushort m_TypeFamily;

			// Token: 0x04001121 RID: 4385
			protected OTFixed m_Version;

			// Token: 0x04001122 RID: 4386
			protected sbyte m_WidthType;

			// Token: 0x04001123 RID: 4387
			protected ushort m_xHeight;
		}
	}
}
