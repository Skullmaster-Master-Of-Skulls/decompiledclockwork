using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x0200036E RID: 878
	public class Table_hdmx : OpenTypeTable
	{
		// Token: 0x06001498 RID: 5272 RVA: 0x001051F4 File Offset: 0x001041F4
		public Table_hdmx(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
			this.m_numGlyphs = 0;
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x00105210 File Offset: 0x00104210
		public Table_hdmx(OTTag tag, MBOBuffer buf, ushort nNumGlyphs)
			: base(tag, buf)
		{
			this.m_numGlyphs = nNumGlyphs;
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x0010522C File Offset: 0x0010422C
		public override OpenTypeTable.DataCache GetCache()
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
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.m_cache = new Table_hdmx.hdmx_cache(this);
						num = 2;
						continue;
					case 1:
						if (true)
						{
						}
						break;
					case 2:
						goto IL_0070;
					}
					if (this.m_cache != null)
					{
						break;
					}
					num = 0;
				}
				IL_0070:
				break;
			}
			}
			return this.m_cache;
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x001052B4 File Offset: 0x001042B4
		public Table_hdmx.DeviceRecord GetDeviceRecord(uint i, ushort numGlyphs)
		{
			Table_hdmx.DeviceRecord deviceRecord;
			for (;;)
			{
				for (;;)
				{
					deviceRecord = null;
					if (true)
					{
					}
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if ((ulong)i < (ulong)((long)this.NumberDeviceRecords))
							{
								num = 2;
								continue;
							}
							return deviceRecord;
						case 1:
							return deviceRecord;
						case 2:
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
								uint num2 = (uint)(8UL + (ulong)i * (ulong)((long)this.SizeofDeviceRecord));
								deviceRecord = new Table_hdmx.DeviceRecord(num2, this.m_bufTable, numGlyphs);
								num = 1;
								continue;
							}
							}
							break;
						}
						break;
					}
				}
			}
			return deviceRecord;
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x0010534C File Offset: 0x0010434C
		protected ushort GetNumGlyphs(OTFont fontOwner)
		{
			int num = 0;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			case 1:
				goto IL_0029;
			default:
				goto IL_0029;
			}
			int num2;
			for (;;)
			{
				IL_0039:
				switch (num2)
				{
				case 0:
				{
					Table_maxp table_maxp = (Table_maxp)fontOwner.GetTable(PdfNamedAction.b("\u137d\ue17f嬨\uf483", num));
					num2 = 4;
					continue;
				}
				case 2:
				{
					Table_maxp table_maxp;
					this.m_numGlyphs = table_maxp.NumGlyphs;
					num2 = 3;
					continue;
				}
				case 3:
					goto IL_0079;
				case 4:
				{
					if (true)
					{
					}
					Table_maxp table_maxp;
					if (table_maxp != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_00B7;
				}
				}
				if (this.m_numGlyphs != 0)
				{
					break;
				}
				num2 = 0;
			}
			IL_0079:
			IL_00B7:
			return this.m_numGlyphs;
			IL_0029:
			if (false)
			{
			}
			num2 = 1;
			goto IL_0039;
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x0600149D RID: 5277 RVA: 0x00105418 File Offset: 0x00104418
		public short NumberDeviceRecords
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
				return this.m_bufTable.GetShort(2U);
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x0600149E RID: 5278 RVA: 0x00105460 File Offset: 0x00104460
		// (set) Token: 0x0600149F RID: 5279 RVA: 0x001054A4 File Offset: 0x001044A4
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
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x060014A0 RID: 5280 RVA: 0x001054E8 File Offset: 0x001044E8
		public int SizeofDeviceRecord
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
				return this.m_bufTable.GetInt(4U);
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x060014A1 RID: 5281 RVA: 0x00105530 File Offset: 0x00104530
		public ushort TableVersionNumber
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
				return this.m_bufTable.GetUshort(0U);
			}
		}

		// Token: 0x04001435 RID: 5173
		protected ushort m_numGlyphs;

		// Token: 0x0200036F RID: 879
		public class DeviceRecord
		{
			// Token: 0x060014A2 RID: 5282 RVA: 0x00105578 File Offset: 0x00104578
			public DeviceRecord(uint offset, MBOBuffer bufTable, ushort numGlyphs)
			{
				this.ᜂ = offset;
				this.ᜀ = bufTable;
				this.ᜁ = numGlyphs;
			}

			// Token: 0x060014A3 RID: 5283 RVA: 0x001055A0 File Offset: 0x001045A0
			public uint GetNumPadBytes()
			{
				uint num;
				for (;;)
				{
					IL_0038:
					num = 0U;
					uint num2 = (uint)(this.ᜁ + 2);
					for (;;)
					{
						IL_0043:
						int num3 = 2;
						for (;;)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0043;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								switch (num3)
								{
								case 0:
									return num;
								case 1:
									num = 4U - num2 % 4U;
									num3 = 0;
									continue;
								case 2:
									if ((num2 & 3U) != 0U)
									{
										num3 = 1;
										continue;
									}
									return num;
								}
								goto IL_0038;
							}
						}
					}
				}
				return num;
			}

			// Token: 0x060014A4 RID: 5284 RVA: 0x00105624 File Offset: 0x00104624
			public uint GetPadByte(uint i)
			{
				int num = 3;
				uint num2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00A1;
					case 1:
						goto IL_0043;
					case 2:
						if (num2 <= this.ᜀ.GetLength())
						{
							num = 0;
							continue;
						}
						return 1U;
					}
					if (i >= this.GetNumPadBytes())
					{
						if (true)
						{
						}
						num = 1;
					}
					else
					{
						num2 = this.ᜂ + 2U + (uint)this.ᜁ + i;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0043;
						default:
							if (false)
							{
							}
							num = 2;
							break;
						}
					}
				}
				IL_0043:
				throw new ArgumentOutOfRangeException();
				IL_00A1:
				return (uint)this.ᜀ.GetByte(num2);
			}

			// Token: 0x060014A5 RID: 5285 RVA: 0x001056DC File Offset: 0x001046DC
			public byte GetWidth(uint i)
			{
				if (i < (uint)this.ᜁ)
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
						return this.ᜀ.GetByte(this.ᜂ + 2U + i);
					}
				}
				throw new ArgumentOutOfRangeException();
			}

			// Token: 0x170006CF RID: 1743
			// (get) Token: 0x060014A6 RID: 5286 RVA: 0x00105740 File Offset: 0x00104740
			public byte MaxWidth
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
					return this.ᜀ.GetByte(this.ᜂ + 1U);
				}
			}

			// Token: 0x170006D0 RID: 1744
			// (get) Token: 0x060014A7 RID: 5287 RVA: 0x00105790 File Offset: 0x00104790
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
					return this.ᜁ;
				}
			}

			// Token: 0x170006D1 RID: 1745
			// (get) Token: 0x060014A8 RID: 5288 RVA: 0x001057D4 File Offset: 0x001047D4
			public byte PixelSize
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
					return this.ᜀ.GetByte(this.ᜂ);
				}
			}

			// Token: 0x04001436 RID: 5174
			private MBOBuffer ᜀ;

			// Token: 0x04001437 RID: 5175
			private ushort ᜁ;

			// Token: 0x04001438 RID: 5176
			private uint ᜂ;

			// Token: 0x02000370 RID: 880
			public enum FieldOffsets
			{
				// Token: 0x0400143A RID: 5178
				PixelSize,
				// Token: 0x0400143B RID: 5179
				MaxWidth,
				// Token: 0x0400143C RID: 5180
				Widths
			}
		}

		// Token: 0x02000371 RID: 881
		public enum FieldOffsets
		{
			// Token: 0x0400143E RID: 5182
			DeviceRecord = 8,
			// Token: 0x0400143F RID: 5183
			NumberDeviceRecords = 2,
			// Token: 0x04001440 RID: 5184
			SizeofDeviceRecord = 4,
			// Token: 0x04001441 RID: 5185
			TableVersionNumber = 0
		}

		// Token: 0x02000372 RID: 882
		public class hdmx_cache : OpenTypeTable.DataCache
		{
			// Token: 0x060014A9 RID: 5289 RVA: 0x00105820 File Offset: 0x00104820
			public hdmx_cache(Table_hdmx OwnerTable)
			{
				this.m_TableVersionNumber = OwnerTable.TableVersionNumber;
				this.m_NumberDeviceRecords = OwnerTable.NumberDeviceRecords;
				this.m_NumGlyphs = OwnerTable.numGlyphs;
				this.m_DeviceRecords = new ArrayList((int)this.m_NumberDeviceRecords);
				for (short num = 0; num < this.m_NumberDeviceRecords; num += 1)
				{
					Table_hdmx.hdmx_cache.ᜀ ᜀ = new Table_hdmx.hdmx_cache.ᜀ(OwnerTable.GetDeviceRecord((uint)num, this.m_NumGlyphs));
					this.m_DeviceRecords.Add(ᜀ);
				}
			}

			// Token: 0x060014AA RID: 5290 RVA: 0x001058A0 File Offset: 0x001048A0
			public bool addDeviceRecord(ushort nIndex, byte bPixelSize, byte bMaxWidth, byte[] bWidths)
			{
				int num = 19;
				bool flag;
				for (;;)
				{
					IL_003D:
					if (true)
					{
					}
					flag = true;
					int num2 = 1;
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
							case 0:
								if (bWidths.Length != (int)this.m_NumGlyphs)
								{
									num2 = 3;
									continue;
								}
								goto IL_00B9;
							case 1:
								if (nIndex > (ushort)this.m_NumberDeviceRecords)
								{
									goto IL_0058;
								}
								num2 = 0;
								continue;
							case 2:
								goto IL_0060;
							case 3:
								goto IL_00A1;
							}
							goto IL_003D;
						}
						IL_0058:
						num2 = 2;
					}
				}
				IL_0060:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ud890ﶒ\uf194\uf296\ue198뮚\uf49c\uec9e膠쒢\ud7a4슦좨\udfaa좬\uddae醰잲\uddb4횶ힸ鮺펼쪾곀ꇂꃄ뗆\ue9c8\ua4caꯌ\uefce菐뛒뛔룖ꯘ뿚껜\uf1de", num));
				IL_00A1:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf390쒒ﲔ\uf396\ued98\uf39a욜슞膠슢\ud7a4햦좨튪趬\udcae\ud8b0즲킴鞶ힸ\udeba\ud8bc\udbbe닀\ue3c2뇄\ua8c6\ue9c8ꛊ곌믎닐믒\uf5d4ꏖ뇘뻚\ufddc뇞铠転蟤苦鯨쯪苬觮퇰铲駴軶觸鏺軼퇾", num));
				IL_00B9:
				this.m_NumberDeviceRecords += 1;
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x060014AB RID: 5291 RVA: 0x00105980 File Offset: 0x00104980
			public bool addGylphWidthToDeviceRecords(ushort nIndex, byte[] bWidthsPerRecord)
			{
				int num = 2;
				bool flag;
				for (;;)
				{
					IL_0031:
					flag = true;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (bWidthsPerRecord.Length != (int)this.m_NumberDeviceRecords)
							{
								num2 = 5;
								continue;
							}
							ushort num3 = 0;
							num2 = 3;
							continue;
						}
						case 1:
							if (nIndex != this.m_NumGlyphs + 1)
							{
								num2 = 2;
								continue;
							}
							num2 = 0;
							continue;
						case 2:
							goto IL_0051;
						case 3:
							goto IL_00BA;
						case 4:
							goto IL_00D9;
						case 5:
							goto IL_0118;
						case 6:
						{
							ushort num3;
							if (num3 >= (ushort)this.m_NumberDeviceRecords)
							{
								num2 = 4;
								continue;
							}
							((Table_hdmx.hdmx_cache.ᜀ)this.m_DeviceRecords[(int)nIndex]).ᜀ(nIndex, bWidthsPerRecord[(int)num3]);
							num3 += 1;
							if (true)
							{
							}
							num2 = 7;
							continue;
						}
						case 7:
							goto IL_00BA;
						}
						goto IL_0031;
						IL_00BA:
						num2 = 6;
					}
					IL_00D9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00EF;
					}
				}
				IL_0051:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("쥿\uec81\ue083\ue385\uf087ꪉ\ue58bﶍ낏\uf591\ue693\uf395聯\uee99鍊\uec9d肟횡첣장욧誩슫\udbad\uddaf킱톳쒵颷햹\udabb麽螿껁뷃뛅ꃇ막\ueccb\ue5cd\uf0cf\ue3d1䀘", num));
				IL_00EF:
				if (false)
				{
				}
				this.m_NumGlyphs += 1;
				this.m_bDirty = true;
				return flag;
				IL_0118:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue27f햁\ued83\ue285ﲇ\ue289힋펍낏\uf391\ue693\ue495聯\ue399벛\ued9d즟\ud8a1솣蚥욧쾩즫쪭쎯銱삳\ud9b5颷ힹ\uddbb쪽ꎿ\uaac1\ue4c3닅ꃇ꿉\ueccbꃍꗏ뿑뛓돕\uaad7龎돛룝샟ꛡ臣郥臧觩觫컭ꋯ韱音駵諷黹迻탽", num));
			}

			// Token: 0x060014AC RID: 5292 RVA: 0x00105AD0 File Offset: 0x00104AD0
			public override OpenTypeTable GenerateTable()
			{
				int num = 10;
				switch (0)
				{
				default:
				{
					MBOBuffer mbobuffer;
					for (;;)
					{
						mbobuffer = new MBOBuffer((uint)(8 + this.SizeofDeviceRecord * (int)this.m_NumberDeviceRecords));
						mbobuffer.SetUshort(this.m_TableVersionNumber, 0U);
						mbobuffer.SetShort(this.m_NumberDeviceRecords, 2U);
						mbobuffer.SetInt(this.SizeofDeviceRecord, 4U);
						short num2 = 0;
						int num3 = 11;
						for (;;)
						{
							uint num5;
							switch (num3)
							{
							case 0:
								goto IL_01F6;
							case 1:
								goto IL_009C;
							case 2:
								goto IL_009C;
							case 3:
								goto IL_0211;
							case 4:
							{
								ushort num4;
								if (num4 >= this.m_NumGlyphs)
								{
									num3 = 0;
									continue;
								}
								mbobuffer.SetByte(((Table_hdmx.hdmx_cache.ᜀ)this.m_DeviceRecords[(int)num2]).ᜁ(num4), (uint)(8 + (int)num2 * this.SizeofDeviceRecord + (int)(2 + num4)));
								num4 += 1;
								num3 = 5;
								continue;
							}
							case 5:
								goto IL_0211;
							case 6:
								num2 += 1;
								num3 = 8;
								continue;
							case 7:
								goto IL_017D;
							case 8:
								goto IL_0159;
							case 9:
							{
								if (num2 >= this.m_NumberDeviceRecords)
								{
									num3 = 7;
									continue;
								}
								mbobuffer.SetByte(((Table_hdmx.hdmx_cache.ᜀ)this.m_DeviceRecords[(int)num2]).ᜀ(), (uint)(8 + (int)num2 * this.SizeofDeviceRecord));
								mbobuffer.SetByte(((Table_hdmx.hdmx_cache.ᜀ)this.m_DeviceRecords[(int)num2]).ᜁ(), (uint)(8 + (int)num2 * this.SizeofDeviceRecord + 1));
								ushort num4 = 0;
								num3 = 3;
								continue;
							}
							case 10:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_01F6;
								default:
									if (false)
									{
									}
									if ((ulong)num5 >= (ulong)((long)this.ᜀ()))
									{
										num3 = 6;
										continue;
									}
									mbobuffer.SetByte(0, (uint)(8 + (int)num2 * this.SizeofDeviceRecord + 2 + (int)this.m_NumGlyphs + (int)num5));
									num5 += 1U;
									num3 = 1;
									continue;
								}
								break;
							case 11:
								goto IL_0159;
							}
							break;
							IL_009C:
							num3 = 10;
							continue;
							IL_0159:
							num3 = 9;
							continue;
							IL_01F6:
							num5 = 0U;
							if (true)
							{
							}
							num3 = 2;
							continue;
							IL_0211:
							num3 = 4;
						}
					}
					IL_017D:
					return new Table_hdmx(PdfNamedAction.b("\ue087\uee89\ue18b\uf68d", num), mbobuffer);
				}
				}
			}

			// Token: 0x060014AD RID: 5293 RVA: 0x00105D30 File Offset: 0x00104D30
			public byte getDeviceRecordMaxWidth(ushort nIndex)
			{
				int num = 0;
				if (nIndex >= (ushort)this.m_NumberDeviceRecords)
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
						break;
					}
					if (true)
					{
					}
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("㝽\uee7f\ue681\ue183ﺅꢇ\ue389ﾋ꺍\uf78f\ue091\uf193\uf795\uec97ﾙ\uee9b뺝풟쪡얣좥袧쒩\ud9ab쎭튯ힱ욳隵ힷ\udcb9鲻\uecbdꖿꇁꯃ듅곇막\ue2cb", num));
				}
				return ((Table_hdmx.hdmx_cache.ᜀ)this.m_DeviceRecords[(int)nIndex]).ᜁ();
			}

			// Token: 0x060014AE RID: 5294 RVA: 0x00105DAC File Offset: 0x00104DAC
			public byte getDeviceRecordPixelSize(ushort nIndex)
			{
				int num = 11;
				if (nIndex >= (ushort)this.m_NumberDeviceRecords)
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
						break;
					}
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("삈\ue58a\ue98c\uea8e\ue990뎒ﲔ\ue496릘ﲚ\uef9c爵삠힢삤햦覨\udfaa얬캮\udfb0鎲\udbb4슶풸\ud9ba\ud8bc춾\ue1c0곂ꏄ\ue7c6鯈껊껌ꃎꏐ럒ꛔ淪", num));
				}
				return ((Table_hdmx.hdmx_cache.ᜀ)this.m_DeviceRecords[(int)nIndex]).ᜀ();
			}

			// Token: 0x060014AF RID: 5295 RVA: 0x00105E28 File Offset: 0x00104E28
			private int ᜀ()
			{
				int num;
				for (;;)
				{
					num = 0;
					int num2 = (int)(this.m_NumGlyphs + 2);
					if (true)
					{
					}
					int num3 = 2;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_002F;
							default:
								goto IL_006C;
							}
							break;
						case 1:
							num = 4 - num2 % 4;
							num3 = 0;
							continue;
						case 2:
							goto IL_002F;
						}
						break;
						IL_002F:
						if ((num2 & 3) == 0)
						{
							return num;
						}
						num3 = 1;
					}
				}
				IL_006C:
				if (false)
				{
				}
				return num;
			}

			// Token: 0x060014B0 RID: 5296 RVA: 0x00105EAC File Offset: 0x00104EAC
			public bool removeDeviceRecord(ushort nIndex)
			{
				int num = 11;
				bool flag;
				for (;;)
				{
					flag = true;
					if (nIndex < (ushort)this.m_NumberDeviceRecords)
					{
						goto IL_005A;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_002A;
					}
				}
				IL_002A:
				if (true)
				{
				}
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("삈\ue58a\ue98c\uea8e\ue990뎒ﲔ\ue496릘ﲚ\uef9c爵삠힢삤햦覨\udfaa얬캮\udfb0鎲\udbb4슶풸\ud9ba\ud8bc춾\ue1c0곂ꏄ\ue7c6鯈껊껌ꃎꏐ럒ꛔ淪", num));
				IL_005A:
				this.m_NumberDeviceRecords -= 1;
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x060014B1 RID: 5297 RVA: 0x00105F2C File Offset: 0x00104F2C
			public bool removeGlyphWidthFromDeviceRecords(ushort nIndex)
			{
				int num = 16;
				bool flag;
				for (;;)
				{
					flag = true;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00A0;
						case 1:
						{
							if (nIndex >= this.m_NumGlyphs)
							{
								num2 = 5;
								continue;
							}
							ushort num3 = 0;
							num2 = 3;
							continue;
						}
						case 2:
						{
							ushort num3;
							if (num3 >= (ushort)this.m_NumberDeviceRecords)
							{
								num2 = 4;
								continue;
							}
							((Table_hdmx.hdmx_cache.ᜀ)this.m_DeviceRecords[(int)nIndex]).ᜀ(nIndex);
							num3 += 1;
							num2 = 0;
							continue;
						}
						case 3:
							goto IL_00A0;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								goto IL_00D5;
							}
							break;
						case 5:
							goto IL_004E;
						}
						break;
						IL_00A0:
						num2 = 2;
					}
				}
				IL_004E:
				if (true)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("잍ﺏ\uf691\uf193\uee95뢗\uf399\uef9b뺝잟킡솣장\udca7쾩\udeab躭쒯\udab1햳\ud8b5颷풹즻펽ꊿꟁ뛃\ue6c5Ꟈ곉\ueccb觍볏ꯑꓓ뻕ꯗ\uf4d9", num));
				IL_00D5:
				if (false)
				{
				}
				this.m_NumGlyphs -= 1;
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x060014B2 RID: 5298 RVA: 0x00106030 File Offset: 0x00105030
			public bool setDeviceRecordMaxWidth(ushort nIndex, byte bMaxWidth)
			{
				int num = 0;
				bool flag;
				for (;;)
				{
					flag = true;
					if (nIndex < (ushort)this.m_NumberDeviceRecords)
					{
						goto IL_005A;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0032;
					}
				}
				IL_0032:
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("㝽\uee7f\ue681\ue183ﺅꢇ\ue389ﾋ꺍\uf78f\ue091\uf193\uf795\uec97ﾙ\uee9b뺝풟쪡얣좥袧쒩\ud9ab쎭튯ힱ욳隵ힷ\udcb9鲻\uecbdꖿꇁꯃ듅곇막\ue2cb", num));
				IL_005A:
				((Table_hdmx.hdmx_cache.ᜀ)this.m_DeviceRecords[(int)nIndex]).ᜁ(bMaxWidth);
				return flag;
			}

			// Token: 0x060014B3 RID: 5299 RVA: 0x001060B0 File Offset: 0x001050B0
			public bool setDeviceRecordPixelSize(ushort nIndex, byte bPixelSize)
			{
				int num = 15;
				bool flag;
				for (;;)
				{
					flag = true;
					if (nIndex < (ushort)this.m_NumberDeviceRecords)
					{
						goto IL_005A;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_002A;
					}
				}
				IL_002A:
				if (false)
				{
				}
				if (true)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("쒌\ue18e\uf590\uf692\ued94랖\uf098\ue89a붜\uf89e펠욢쒤펦첨\ud9aa趬\udbae\ud9b0튲\udbb4鞶ힸ캺킼\uddbe꓀뇂\ue5c4\ua8c6꿈\uebca鿌\uaace닐볒\ua7d4돖\uaad8\uf5da", num));
				IL_005A:
				((Table_hdmx.hdmx_cache.ᜀ)this.m_DeviceRecords[(int)nIndex]).ᜀ(bPixelSize);
				return flag;
			}

			// Token: 0x170006D2 RID: 1746
			// (get) Token: 0x060014B4 RID: 5300 RVA: 0x00106130 File Offset: 0x00105130
			public short NumberDeviceRecords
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
					return this.m_NumberDeviceRecords;
				}
			}

			// Token: 0x170006D3 RID: 1747
			// (get) Token: 0x060014B5 RID: 5301 RVA: 0x00106174 File Offset: 0x00105174
			public int SizeofDeviceRecord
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
					return (int)(2 + this.m_NumGlyphs) + this.ᜀ();
				}
			}

			// Token: 0x170006D4 RID: 1748
			// (get) Token: 0x060014B6 RID: 5302 RVA: 0x001061C0 File Offset: 0x001051C0
			// (set) Token: 0x060014B7 RID: 5303 RVA: 0x00106204 File Offset: 0x00105204
			public ushort TableVersionNumber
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
					return this.m_TableVersionNumber;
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
					this.m_TableVersionNumber = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x04001442 RID: 5186
			protected ArrayList m_DeviceRecords;

			// Token: 0x04001443 RID: 5187
			protected short m_NumberDeviceRecords;

			// Token: 0x04001444 RID: 5188
			protected ushort m_NumGlyphs;

			// Token: 0x04001445 RID: 5189
			protected ushort m_TableVersionNumber;

			// Token: 0x02000373 RID: 883
			private class ᜀ
			{
				// Token: 0x060014B8 RID: 5304 RVA: 0x00106250 File Offset: 0x00105250
				public ᜀ(Table_hdmx.DeviceRecord A_0)
				{
					this.ᜁ = A_0.PixelSize;
					this.ᜀ = A_0.MaxWidth;
					this.ᜂ = new ArrayList((int)A_0.numGlyphs);
					for (ushort num = 0; num < A_0.numGlyphs; num += 1)
					{
						this.ᜂ.Add(A_0.GetWidth((uint)num));
					}
				}

				// Token: 0x060014B9 RID: 5305 RVA: 0x001062BC File Offset: 0x001052BC
				public void ᜀ(ushort A_0, byte A_1)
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
					this.ᜂ.Insert((int)A_0, A_1);
				}

				// Token: 0x060014BA RID: 5306 RVA: 0x0010630C File Offset: 0x0010530C
				public byte ᜁ(ushort A_0)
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
					return (byte)this.ᜂ[(int)A_0];
				}

				// Token: 0x060014BB RID: 5307 RVA: 0x00106358 File Offset: 0x00105358
				public void ᜀ(ushort A_0)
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
					this.ᜂ.RemoveAt((int)A_0);
				}

				// Token: 0x060014BC RID: 5308 RVA: 0x001063A0 File Offset: 0x001053A0
				public void ᜁ(ushort A_0, byte A_1)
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
					this.ᜂ[(int)A_0] = A_1;
				}

				// Token: 0x060014BD RID: 5309 RVA: 0x001063F0 File Offset: 0x001053F0
				public byte ᜁ()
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

				// Token: 0x060014BE RID: 5310 RVA: 0x00106434 File Offset: 0x00105434
				public void ᜁ(byte A_0)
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

				// Token: 0x060014BF RID: 5311 RVA: 0x00106478 File Offset: 0x00105478
				public byte ᜀ()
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

				// Token: 0x060014C0 RID: 5312 RVA: 0x001064BC File Offset: 0x001054BC
				public void ᜀ(byte A_0)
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
					this.ᜁ = A_0;
				}

				// Token: 0x04001446 RID: 5190
				private byte ᜀ;

				// Token: 0x04001447 RID: 5191
				private byte ᜁ;

				// Token: 0x04001448 RID: 5192
				private ArrayList ᜂ;
			}
		}
	}
}
