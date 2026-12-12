using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Security;

namespace Spire.Xls.Core.Parser.Biff_Records
{
	// Token: 0x0200025C RID: 604
	public abstract class BiffRecordRaw : ICloneable, IRecordStorage
	{
		// Token: 0x0600240D RID: 9229 RVA: 0x0014F840 File Offset: 0x0014E840
		public static int SkipBeginEndBlock(IList<BiffRecordRaw> recordList, int iPos)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00C9:
				num = 1;
				break;
			default:
				if (false)
				{
				}
				goto IL_0048;
			}
			int num2;
			BiffRecordRaw biffRecordRaw;
			for (;;)
			{
				IL_001E:
				switch (num)
				{
				case 0:
				{
					if (num2 <= 0)
					{
						num = 2;
						continue;
					}
					biffRecordRaw = recordList[iPos];
					TBIFFRecord typeCode = biffRecordRaw.TypeCode;
					num = 3;
					continue;
				}
				case 1:
					num = 4;
					continue;
				case 2:
					return iPos;
				case 3:
				{
					TBIFFRecord typeCode;
					switch (typeCode)
					{
					case TBIFFRecord.Begin:
						num2++;
						num = 7;
						continue;
					case TBIFFRecord.End:
						num2--;
						num = 8;
						continue;
					}
					goto IL_00C9;
				}
				case 4:
					goto IL_007E;
				case 5:
					if (true)
					{
					}
					goto IL_00D6;
				case 6:
					goto IL_00D6;
				case 7:
					goto IL_007E;
				case 8:
					goto IL_007E;
				}
				goto IL_0048;
				IL_007E:
				iPos++;
				num = 6;
				continue;
				IL_00D6:
				num = 0;
			}
			return iPos;
			IL_0048:
			biffRecordRaw = recordList[iPos];
			biffRecordRaw.CheckTypeCode(TBIFFRecord.Begin);
			num2 = 1;
			iPos++;
			num = 5;
			goto IL_001E;
		}

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x0600240E RID: 9230 RVA: 0x0014F964 File Offset: 0x0014E964
		public TBIFFRecord TypeCode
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
				return (TBIFFRecord)this.m_iCode;
			}
		}

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x0600240F RID: 9231 RVA: 0x0014F9A8 File Offset: 0x0014E9A8
		public int RecordCode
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
				return this.m_iCode;
			}
		}

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x06002410 RID: 9232 RVA: 0x0014F9EC File Offset: 0x0014E9EC
		// (set) Token: 0x06002411 RID: 9233 RVA: 0x0014FA30 File Offset: 0x0014EA30
		public int Length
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
				return this.m_iLength;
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
				this.m_iLength = value;
			}
		}

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x06002412 RID: 9234 RVA: 0x0014FA74 File Offset: 0x0014EA74
		// (set) Token: 0x06002413 RID: 9235 RVA: 0x0014FADC File Offset: 0x0014EADC
		public virtual byte[] Data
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
				this.m_iLength = this.GetStoreSize(ExcelVersion.Version97to2003);
				byte[] array = new byte[this.m_iLength];
				spr\u24E5 spr_u24E = new spr\u24E5(array);
				this.InfillInternalData(spr_u24E, 0, ExcelVersion.Version97to2003);
				return array;
			}
			set
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
					{
						for (;;)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_0047;
							}
						}
						IL_0047:
						if (false)
						{
						}
						int num2 = value.Length;
						this.ParseStructure(new spr\u24E5(value), 0, num2, ExcelVersion.Version97to2003);
						num = 0;
						continue;
					}
					}
					if (true)
					{
					}
					if (value == null)
					{
						break;
					}
					num = 1;
				}
			}
		}

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06002414 RID: 9236 RVA: 0x0014FB60 File Offset: 0x0014EB60
		// (set) Token: 0x06002415 RID: 9237 RVA: 0x0014FBA0 File Offset: 0x0014EBA0
		public virtual bool AutoGrowData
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
				throw new NotImplementedException();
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
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x06002416 RID: 9238 RVA: 0x0014FBE0 File Offset: 0x0014EBE0
		// (set) Token: 0x06002417 RID: 9239 RVA: 0x0014FC20 File Offset: 0x0014EC20
		public virtual long StreamPos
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
				return -1L;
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
			}
		}

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x06002418 RID: 9240 RVA: 0x0014FC5C File Offset: 0x0014EC5C
		public virtual int MinimumRecordSize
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
				return 0;
			}
		}

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x06002419 RID: 9241 RVA: 0x0014FC98 File Offset: 0x0014EC98
		public virtual int MaximumRecordSize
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
				return 8224;
			}
		}

		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x0600241A RID: 9242 RVA: 0x0014FCD8 File Offset: 0x0014ECD8
		public virtual int MaximumMemorySize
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
				return int.MaxValue;
			}
		}

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x0600241B RID: 9243 RVA: 0x0014FD18 File Offset: 0x0014ED18
		// (set) Token: 0x0600241C RID: 9244 RVA: 0x0014FD5C File Offset: 0x0014ED5C
		public bool NeedInfill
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
				return this.ᜅ;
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
				this.ᜅ = value;
			}
		}

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x0600241D RID: 9245 RVA: 0x0014FDA0 File Offset: 0x0014EDA0
		public virtual bool NeedDataArray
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
				return false;
			}
		}

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x0600241E RID: 9246 RVA: 0x0014FDDC File Offset: 0x0014EDDC
		public virtual bool IsAllowShortData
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
				return false;
			}
		}

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x0600241F RID: 9247 RVA: 0x0014FE18 File Offset: 0x0014EE18
		public virtual bool NeedDecoding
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
				return true;
			}
		}

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x06002420 RID: 9248 RVA: 0x0014FE54 File Offset: 0x0014EE54
		public virtual int StartDecodingOffset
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
				return 0;
			}
		}

		// Token: 0x06002421 RID: 9249 RVA: 0x0014FE90 File Offset: 0x0014EE90
		internal static ushort ᜀ(ushort A_0, ushort A_1)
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
			return A_0 & A_1;
		}

		// Token: 0x06002422 RID: 9250 RVA: 0x0014FED0 File Offset: 0x0014EED0
		internal static void ᜀ(ref ushort A_0, ushort A_1, ushort A_2)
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
			A_0 &= ~A_1;
			A_0 += A_2 & A_1;
		}

		// Token: 0x06002423 RID: 9251 RVA: 0x0014FF20 File Offset: 0x0014EF20
		internal static uint ᜀ(uint A_0, uint A_1)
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
			return A_0 & A_1;
		}

		// Token: 0x06002424 RID: 9252 RVA: 0x0014FF60 File Offset: 0x0014EF60
		internal static void ᜀ(ref uint A_0, uint A_1, uint A_2)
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
			A_0 &= ~A_1;
			A_0 += A_2 & A_1;
		}

		// Token: 0x06002425 RID: 9253 RVA: 0x0014FFAC File Offset: 0x0014EFAC
		protected BiffRecordRaw()
		{
			Type type = base.GetType();
			object[] customAttributes = type.GetCustomAttributes(typeof(spr\u2593), true);
			if (customAttributes.Length != 0)
			{
				spr\u2593 spr_u = (spr\u2593)customAttributes[0];
				this.m_iCode = (int)spr_u.ᜀ();
			}
		}

		// Token: 0x06002426 RID: 9254 RVA: 0x0015000C File Offset: 0x0014F00C
		protected BiffRecordRaw(Stream stream, out int itemSize)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06002427 RID: 9255 RVA: 0x0015003C File Offset: 0x0014F03C
		protected BiffRecordRaw(BinaryReader reader, out int itemSize)
		{
			this.FillRecord(reader, null, null, null);
			itemSize = this.m_iLength;
		}

		// Token: 0x06002428 RID: 9256 RVA: 0x00150078 File Offset: 0x0014F078
		protected BiffRecordRaw(int iReserve)
		{
		}

		// Token: 0x06002429 RID: 9257 RVA: 0x001500A0 File Offset: 0x0014F0A0
		public virtual int FillRecord(BinaryReader reader, DataProvider provider, IDecryptor decryptor, byte[] arrBuffer)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num2 = 2;
				int num4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						try
						{
							for (;;)
							{
								long length;
								long position;
								long num3 = length - position - 4L;
								num2 = 7;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										this.m_iLength = this.MaximumRecordSize;
										num2 = 16;
										continue;
									case 1:
										if (this.NeedDecoding)
										{
											num2 = 3;
											continue;
										}
										goto IL_0115;
									case 2:
										if (this.m_iCode == 0)
										{
											num2 = 6;
											continue;
										}
										num2 = 9;
										continue;
									case 3:
									{
										int startDecodingOffset = this.StartDecodingOffset;
										decryptor.Decrypt(provider, startDecodingOffset, this.m_iLength - startDecodingOffset, (long)((int)(position + 4L + (long)startDecodingOffset)));
										num2 = 11;
										continue;
									}
									case 4:
										num2 = 14;
										continue;
									case 5:
										goto IL_032B;
									case 6:
										goto IL_00EB;
									case 7:
										if (num3 < 0L)
										{
											num2 = 8;
											continue;
										}
										num2 = 2;
										continue;
									case 8:
										goto IL_00C6;
									case 9:
										if (this.m_iLength < this.MinimumRecordSize)
										{
											num2 = 4;
											continue;
										}
										goto IL_014A;
									case 10:
										goto IL_0172;
									case 11:
										goto IL_0115;
									case 12:
										if (this.m_iLength > this.MaximumRecordSize)
										{
											num2 = 0;
											continue;
										}
										goto IL_0305;
									case 13:
										num2 = 1;
										continue;
									case 14:
										if (!this.IsAllowShortData)
										{
											num2 = 17;
											continue;
										}
										goto IL_014A;
									case 15:
										if (decryptor != null)
										{
											num2 = 13;
											continue;
										}
										goto IL_0115;
									case 16:
										goto IL_0305;
									case 17:
										goto IL_0214;
									case 18:
										if (num3 - (long)this.m_iLength < 0L)
										{
											num2 = 10;
											continue;
										}
										provider.Read(reader, 0, this.m_iLength, null);
										num2 = 15;
										continue;
									}
									break;
									IL_0115:
									this.StreamPos = position;
									num2 = 12;
									continue;
									IL_014A:
									num2 = 18;
									continue;
									IL_0305:
									this.ParseStructure(provider, 0, this.m_iLength, ExcelVersion.Version97to2003);
									Stream baseStream;
									num4 = (int)(baseStream.Position - position);
									num2 = 5;
								}
							}
							IL_00C6:
							throw new ApplicationException(RecordTableEnumerator.b("ᙂ⭄≆ㅈ㭊⡌ⱎ═㙒ㅔ睖㱘㕚㥜罞\u0e60բ䕤ᕦ౨ࡪɬᵮᕰr啴Ѷ൸ॺ\u187cṾ\uec80ꎂꢄꞆﮈ\uee8a\uec8c\uec8e戀\uf692\uf194랖ﲘ\uf59a列뾞캠얢薤풦\udda8\ud9aa좬캮\udcb0鶲", num));
							IL_00EB:
							throw new ApplicationException(RecordTableEnumerator.b("łⱄⅆ⽈歊㽌⩎㉐㱒❔㍖祘㉚㥜㩞འᝢ\u0c64Ŧhࡪ౬\u1b6eᡰᱲ᭴坶\u1a78ᑺ\u197c\u1a7eꆀ\uea82\uf684Ꞇﺈ力\ue28c\ue18e\uf690붒", num));
							IL_0172:
							throw new ApplicationException(RecordTableEnumerator.b("ᙂ⭄≆ㅈ㭊⡌ⱎ═㙒ㅔ睖㱘㕚㥜罞\u0e60բ䕤ᕦ౨ࡪɬᵮᕰr啴Ѷ൸ॺ\u187cṾ\uec80궂ꖄ햆\uec88\ue88a\ue28cﶎ\uf590뎒\uf194\uf696\ued98漢붜ﲞ삠춢쮤좦\udda8讪쾬쪮醰솲킴횶\uddb8\udeba\ud9bc龾\uecc0\ue3c2럄ꋆ\ua8c8\ua8caꗌ\uaace뗐\uf3d2냔맖뷘ﯚ닜맞쇠郢釤闦賨諪胬쇮", num));
							IL_0214:
							throw new spr\u1AEA(string.Concat(new object[]
							{
								RecordTableEnumerator.b("B⩄⍆ⱈ歊睌", num),
								((TBIFFRecord)this.m_iCode).ToString(),
								RecordTableEnumerator.b("䥂敄ᕆⱈ⩊⅌潎≐㩒⽔㉖捘筚", num),
								this.m_iLength,
								RecordTableEnumerator.b("浂敄Ɇㅈ㭊⡌ⱎ═㙒ㅔ睖⩘㉚❜㩞孠䍢", num),
								this.MinimumRecordSize.ToString()
							}));
							IL_032B:
							goto IL_03B5;
						}
						catch (ApplicationException)
						{
							long position;
							Stream baseStream;
							baseStream.Position = position;
							throw;
						}
						goto IL_033A;
					case 1:
						goto IL_004E;
					}
					if (reader == null)
					{
						num2 = 1;
						continue;
					}
					IL_033A:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004E;
					default:
					{
						if (false)
						{
						}
						Stream baseStream = reader.BaseStream;
						long position = baseStream.Position;
						long length = baseStream.Length;
						provider.Read(reader, 0, 4, arrBuffer);
						this.m_iCode = (int)provider.ReadInt16(0);
						this.m_iLength = (int)provider.ReadInt16(2);
						num2 = 0;
						break;
					}
					}
				}
				IL_004E:
				throw new ArgumentNullException(RecordTableEnumerator.b("ㅂ⁄♆ⵈ⹊㽌", num));
				IL_03B5:
				if (true)
				{
				}
				return num4;
			}
			}
		}

		// Token: 0x0600242A RID: 9258 RVA: 0x00150488 File Offset: 0x0014F488
		public virtual int FillStream(BinaryWriter writer, DataProvider provider, IEncryptor encryptor, int streamPosition)
		{
			int num = 5;
			int num2 = 6;
			int num3;
			byte[] array;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0054;
				case 1:
					goto IL_01B5;
				case 2:
				{
					int startDecodingOffset = this.StartDecodingOffset;
					encryptor.Encrypt(provider, 4 + startDecodingOffset, this.m_iLength - startDecodingOffset, (long)(streamPosition + 4 + startDecodingOffset));
					num2 = 1;
					continue;
				}
				case 3:
					if (this.m_iLength < 0)
					{
						num2 = 9;
						continue;
					}
					provider.WriteInt16(0, (short)this.m_iCode);
					provider.WriteInt16(2, (short)this.m_iLength);
					num3 = this.m_iLength + 4;
					num2 = 4;
					continue;
				case 4:
					if (this.m_iLength > 0)
					{
						num2 = 10;
						continue;
					}
					goto IL_0059;
				case 5:
					goto IL_0059;
				case 7:
					if (this.NeedDecoding)
					{
						num2 = 2;
						continue;
					}
					goto IL_01B5;
				case 8:
					num2 = 7;
					continue;
				case 9:
					goto IL_00C2;
				case 10:
					this.InfillInternalData(provider, 4, ExcelVersion.Version97to2003);
					goto IL_0089;
				case 11:
					if (encryptor != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_01B5;
				}
				if (writer == null)
				{
					num2 = 0;
					continue;
				}
				this.m_iLength = this.GetStoreSize(ExcelVersion.Version97to2003);
				num2 = 3;
				continue;
				IL_0059:
				array = ((spr\u24E5)provider).ᜅ();
				num2 = 11;
				continue;
				IL_0089:
				num2 = 5;
				continue;
				IL_01B5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0089;
				default:
					goto IL_01CB;
				}
			}
			IL_0054:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰺似嘾㕀♂㝄", num));
			IL_00C2:
			if (true)
			{
			}
			throw new ApplicationException(RecordTableEnumerator.b("氺似倾⽀⑂敄ᕆⱈ⡊≌㵎㕐獒ㅔ㙖ⵘ㩚絜㙞འբ\u0c64୦ը䕪䵬", num) + this.TypeCode.ToString());
			IL_01CB:
			if (false)
			{
			}
			provider.WriteInto(writer, 0, num3, array);
			return num3;
		}

		// Token: 0x0600242B RID: 9259 RVA: 0x00150674 File Offset: 0x0014F674
		public virtual void UpdateOffsets(List<BiffRecordRaw> records)
		{
			int num = 1;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ApplicationException(RecordTableEnumerator.b("琶唸娺丼䰾慀⹂⑄㕆≈⹊⥌潎ぐ⁒畔㡖㽘㵚⹜㩞ᕠ䍢٤ࡦݨὪ౬ٮὰr啴ᅶၸṺᅼ᭾ꆀ\ue182\uf084\uf386ꦈ\uef8a\ue28c\uea8e\ue290뎒ﮔ\uf896\ued98뮚\ued9c\ued9e캠햢첤쎦첨讪슬\ud9ae풰솲잴\udeb6\uddb8\udeba鶼킾Ꟁ\ue3c2郄럆귈\uaaca만\uaace黐뗒돔ꓖ볘꿚\ufddc닞蓠韢跤裦跨엪췬ꃮ菰폲賴飶賸\udbfa觼跾砀⌂焄栆⤈栊氌挎紐㌒攔瘖欘縚猜欞Ġ䀢䤤䘦娨堪ബ央堰䄲䄴䈶堸场ᴼ刾⑀㝂ⵄ⡆ⵈ敊浌\u1f4e㵐㙒㑔\u2456㱘筚㹜㝞Ѡb\u0e64䝦੨Ѫ६੮彰", num));
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x001506CC File Offset: 0x0014F6CC
		public virtual void ParseStructure(DataProvider arrData, int iOffset, int iLength, ExcelVersion version)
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
			throw new NotImplementedException(this.TypeCode.ToString());
		}

		// Token: 0x0600242D RID: 9261 RVA: 0x0015071C File Offset: 0x0014F71C
		public virtual void InfillInternalData(DataProvider provider, int iOffset, ExcelVersion version)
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
			throw new NotImplementedException(this.TypeCode.ToString());
		}

		// Token: 0x0600242E RID: 9262 RVA: 0x0015076C File Offset: 0x0014F76C
		public virtual int GetStoreSize(ExcelVersion version)
		{
			int num = 7;
			int minimumRecordSize;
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
				minimumRecordSize = this.MinimumRecordSize;
				if (minimumRecordSize != this.MaximumRecordSize)
				{
					throw new ApplicationException(RecordTableEnumerator.b("渼䬾⹀ㅂ⁄ᑆ⁈ㅊ⡌潎≐㭒㩔≖㕘㽚絜㵞Ѡ䍢\u0a64ᅦ౨ᥪŬnၰ\u1772\u1074፶奸", num) + this.TypeCode.ToString());
				}
				break;
			}
			return minimumRecordSize;
		}

		// Token: 0x0600242F RID: 9263 RVA: 0x001507EC File Offset: 0x0014F7EC
		public static void CheckOffsetAndLength(byte[] arrData, int offset, int length)
		{
			int num = 5;
			for (;;)
			{
				int num2 = arrData.Length;
				int num3 = 3;
				for (;;)
				{
					if (true)
					{
					}
					switch (num3)
					{
					case 0:
						num3 = 4;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B3;
						default:
							if (false)
							{
							}
							if (offset > num2)
							{
								num3 = 7;
								continue;
							}
							num3 = 9;
							continue;
						}
						break;
					case 2:
						num3 = 1;
						continue;
					case 3:
						if (offset >= 0)
						{
							num3 = 2;
							continue;
						}
						goto IL_009A;
					case 4:
						if (length > num2)
						{
							num3 = 5;
							continue;
						}
						num3 = 8;
						continue;
					case 5:
						goto IL_0098;
					case 6:
						goto IL_0129;
					case 7:
						goto IL_010B;
					case 8:
						if (length + offset > num2)
						{
							num3 = 6;
							continue;
						}
						return;
					case 9:
						if (length >= 0)
						{
							num3 = 0;
							continue;
						}
						goto IL_005B;
					}
					break;
				}
			}
			IL_005B:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("场堼儾♀㝂ⵄ", num), "");
			IL_0098:
			goto IL_005B;
			IL_009A:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("吺嬼夾㉀♂ㅄ", num), "");
			IL_00B3:
			throw new ArgumentException(RecordTableEnumerator.b("眺堼儾♀㝂ⵄ杆♈㥊浌⁎㝐㕒♔㉖ⵘ筚㕜㹞በ䍢ቤᕦ٨ժ੬佮ݰቲᥴɶᱸ啺", num), RecordTableEnumerator.b("场堼儾♀㝂ⵄ杆潈歊≌⥎㝐⁒ご⍖", num));
			IL_010B:
			goto IL_009A;
			IL_0129:
			goto IL_00B3;
		}

		// Token: 0x06002430 RID: 9264 RVA: 0x00150948 File Offset: 0x0014F948
		public static byte[] GetBytes(byte[] arrData, int offset, int length)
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
			BiffRecordRaw.CheckOffsetAndLength(arrData, offset, length);
			byte[] array = new byte[length];
			Buffer.BlockCopy(arrData, offset, array, 0, length);
			return array;
		}

		// Token: 0x06002431 RID: 9265 RVA: 0x001509A0 File Offset: 0x0014F9A0
		public static byte GetByte(byte[] arrData, int offset)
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
			BiffRecordRaw.CheckOffsetAndLength(arrData, offset, 1);
			return arrData[offset];
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x001509E8 File Offset: 0x0014F9E8
		[CLSCompliant(false)]
		public static ushort GetUInt16(byte[] arrData, int offset)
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
			BiffRecordRaw.CheckOffsetAndLength(arrData, offset, 2);
			return BitConverter.ToUInt16(arrData, offset);
		}

		// Token: 0x06002433 RID: 9267 RVA: 0x00150A34 File Offset: 0x0014FA34
		[CLSCompliant(false)]
		public static short GetInt16(byte[] arrData, int offset)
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
			BiffRecordRaw.CheckOffsetAndLength(arrData, offset, 2);
			return BitConverter.ToInt16(arrData, offset);
		}

		// Token: 0x06002434 RID: 9268 RVA: 0x00150A80 File Offset: 0x0014FA80
		public static int GetInt32(byte[] arrData, int offset)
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
			BiffRecordRaw.CheckOffsetAndLength(arrData, offset, 4);
			return BitConverter.ToInt32(arrData, offset);
		}

		// Token: 0x06002435 RID: 9269 RVA: 0x00150ACC File Offset: 0x0014FACC
		[CLSCompliant(false)]
		public static uint GetUInt32(byte[] arrData, int offset)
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
			BiffRecordRaw.CheckOffsetAndLength(arrData, offset, 4);
			return BitConverter.ToUInt32(arrData, offset);
		}

		// Token: 0x06002436 RID: 9270 RVA: 0x00150B18 File Offset: 0x0014FB18
		public static long GetInt64(byte[] arrData, int offset)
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
			BiffRecordRaw.CheckOffsetAndLength(arrData, offset, 28);
			return BitConverter.ToInt64(arrData, offset);
		}

		// Token: 0x06002437 RID: 9271 RVA: 0x00150B64 File Offset: 0x0014FB64
		[CLSCompliant(false)]
		public static ulong GetUInt64(byte[] arrData, int offset)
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
			BiffRecordRaw.CheckOffsetAndLength(arrData, offset, 8);
			return BitConverter.ToUInt64(arrData, offset);
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x00150BB0 File Offset: 0x0014FBB0
		public static float GetFloat(byte[] arrData, int offset)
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
			BiffRecordRaw.CheckOffsetAndLength(arrData, offset, 4);
			return BitConverter.ToSingle(arrData, offset);
		}

		// Token: 0x06002439 RID: 9273 RVA: 0x00150BFC File Offset: 0x0014FBFC
		public static double GetDouble(byte[] arrData, int offset)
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
			BiffRecordRaw.CheckOffsetAndLength(arrData, offset, 8);
			return BitConverter.ToDouble(arrData, offset);
		}

		// Token: 0x0600243A RID: 9274 RVA: 0x00150C48 File Offset: 0x0014FC48
		public static bool GetBit(byte[] arrData, int offset, int bitPos)
		{
			int num = 19;
			for (;;)
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0062;
					case 2:
						num2 = 3;
						continue;
					case 3:
						if (bitPos > 7)
						{
							num2 = 5;
							continue;
						}
						num2 = 4;
						continue;
					case 4:
						if (arrData.Length <= offset)
						{
							num2 = 0;
							continue;
						}
						goto IL_00DA;
					case 5:
						goto IL_00C4;
					}
					if (bitPos < 0)
					{
						goto IL_0088;
					}
					num2 = 2;
				}
				IL_0062:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0078;
				}
			}
			IL_0078:
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("♈ⵊ⭌㱎㑐❒", num));
			IL_0088:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭈≊㥌\u1f4e㹐⁒", num), RecordTableEnumerator.b("\u0b48≊㥌潎Ő㱒♔㹖ⵘ㉚㉜ㅞ䅠bѤ०ݨѪᥬ佮፰ᙲ啴᭶ᱸࡺ\u0e7c彾\uf580\ueb82\ue484\ue986ꦈ뮊권\ue08e\ue390뎒\uf294\ue596ﲘ漢\ue99c爵펠莢톤쾦좨얪趬颮龰", num));
			IL_00C4:
			goto IL_0088;
			IL_00DA:
			return ((int)arrData[offset] & (1 << bitPos)) == 1 << bitPos;
		}

		// Token: 0x0600243B RID: 9275 RVA: 0x00150D44 File Offset: 0x0014FD44
		public static bool GetBit(IntPtr ptrData, int offset, int bitPos)
		{
			int num = 12;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (bitPos > 7)
					{
						num2 = 3;
						continue;
					}
					goto IL_009D;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0041;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 3:
					goto IL_009B;
				}
				if (bitPos < 0)
				{
					break;
				}
				num2 = 1;
			}
			IL_0041:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⁁ⵃ㉅ᡇ╉㽋", num), RecordTableEnumerator.b("Aⵃ㉅桇ᩉ⍋㵍㥏♑㵓㥕㙗穙㽛㽝\u0e5fౡ\u0b63ብ䡧ࡩ५乭ᱯ\u1771ݳյ塷\u0e79ᑻώ\uee7fꊁ뒃ꚅ\ue787\uf889겋\ue98d\ue28f\uf791\uf593\ue295ﶗ\ue899벛\uea9d좟쎡쪣蚥龧蒩", num));
			IL_009B:
			goto IL_0041;
			IL_009D:
			byte b = Marshal.ReadByte(ptrData, offset);
			return ((int)b & (1 << bitPos)) == 1 << bitPos;
		}

		// Token: 0x0600243C RID: 9276 RVA: 0x00150E08 File Offset: 0x0014FE08
		public static string GetString16BitUpdateOffset(byte[] arrData, ref int offset)
		{
			int @uint;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				@uint = (int)BiffRecordRaw.GetUInt16(arrData, offset);
				offset += 2;
				if (@uint <= 0)
				{
					return string.Empty;
				}
				if (true)
				{
				}
				break;
			}
			int num;
			string @string = BiffRecordRaw.GetString(arrData, offset, @uint, out num);
			offset += num;
			return @string;
		}

		// Token: 0x0600243D RID: 9277 RVA: 0x00150E74 File Offset: 0x0014FE74
		public static string GetStringUpdateOffset(byte[] arrData, ref int offset, int iStrLen)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0034;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			if (iStrLen <= 0)
			{
				return string.Empty;
			}
			IL_0034:
			int num;
			string @string = BiffRecordRaw.GetString(arrData, offset, iStrLen, out num);
			offset += num;
			return @string;
		}

		// Token: 0x0600243E RID: 9278 RVA: 0x00150ED0 File Offset: 0x0014FED0
		public static string GetStringByteLen(byte[] arrData, int offset)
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
			int @byte = (int)BiffRecordRaw.GetByte(arrData, offset);
			return BiffRecordRaw.GetString(arrData, offset + 1, @byte);
		}

		// Token: 0x0600243F RID: 9279 RVA: 0x00150F20 File Offset: 0x0014FF20
		public static string GetString(byte[] arrData, int offset, int iStrLen)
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
			int num;
			return BiffRecordRaw.GetString(arrData, offset, iStrLen, out num);
		}

		// Token: 0x06002440 RID: 9280 RVA: 0x00150F68 File Offset: 0x0014FF68
		public static string GetString(byte[] arrData, int offset, int iStrLen, out int iBytesInString, bool isByteCounted)
		{
			int num = 2;
			for (;;)
			{
				byte @byte = BiffRecordRaw.GetByte(arrData, offset);
				int num2 = 4;
				for (;;)
				{
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
						num3 = 2 * iStrLen;
						goto IL_0110;
					case 1:
						if (true)
						{
						}
						num2 = 2;
						continue;
					case 2:
						if (isByteCounted)
						{
							num2 = 3;
							continue;
						}
						num2 = 0;
						continue;
					case 3:
						goto IL_00B6;
					case 4:
						if (@byte != 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_00B6;
					case 5:
						if (num4 > arrData.Length)
						{
							num2 = 6;
							continue;
						}
						num2 = 10;
						continue;
					case 6:
						goto IL_0136;
					case 7:
						goto IL_006E;
					case 8:
						goto IL_00F6;
					case 9:
						iBytesInString = iStrLen;
						num2 = 8;
						continue;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0136;
						default:
							if (false)
							{
							}
							if (@byte == 0)
							{
								num2 = 9;
								continue;
							}
							num2 = 7;
							continue;
						}
						break;
					case 11:
						num3 = iStrLen;
						goto IL_0110;
					}
					break;
					IL_00B6:
					num2 = 11;
					continue;
					IL_0110:
					num4 = num3;
					num4 += offset + 1;
					num2 = 5;
				}
			}
			IL_006E:
			iBytesInString = (isByteCounted ? iStrLen : (iStrLen * 2));
			return Encoding.Unicode.GetString(BiffRecordRaw.GetBytes(arrData, offset + 1, iBytesInString), 0, iBytesInString);
			IL_00F6:
			return BiffRecordRaw.LatinEncoding.GetString(BiffRecordRaw.GetBytes(arrData, offset + 1, iStrLen), 0, iStrLen);
			IL_0136:
			throw new sprῩ(string.Format(RecordTableEnumerator.b("欷丹主圽⸿╁摃❅♇⹉汋⽍≏⁑ၓ㝕ⱗ㭙籛㽝\u125fၡգὥ䡧\u0e69\u036b乭ṯᵱs噵ṷ፹ࡻ幽\ue57f\ue381\ue783\uee85ꢇ\ue589\uf88b\ue68d\uf58f\ue091뒓\ued95ꢗ\ue799늛", num), new object[0]));
		}

		// Token: 0x06002441 RID: 9281 RVA: 0x001510F8 File Offset: 0x001500F8
		public static string GetUnkTypeString(byte[] arrData, int offset, int[] continuePos, out int length, out byte[] rich, out byte[] extended)
		{
			switch (0)
			{
			default:
			{
				string text;
				int num;
				for (;;)
				{
					text = string.Empty;
					num = 3;
					rich = null;
					extended = null;
					ushort @uint = BiffRecordRaw.GetUInt16(arrData, offset);
					byte @byte = BiffRecordRaw.GetByte(arrData, offset + 2);
					bool flag = (@byte & 1) == 1;
					int num2 = 37;
					for (;;)
					{
						int num4;
						int num3;
						bool flag2;
						int num5;
						bool flag3;
						int num6;
						int num7;
						bool flag4;
						bool flag5;
						bool flag6;
						short num8;
						int num9;
						bool flag7;
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0214;
							default:
								if (false)
								{
								}
								num2 = 42;
								continue;
							}
							break;
						case 1:
							num3 = ((int)@uint - num4) * 2;
							goto IL_0369;
						case 2:
							num2 = 18;
							continue;
						case 3:
							goto IL_0523;
						case 4:
							num2 = 17;
							continue;
						case 5:
							num2 = 11;
							continue;
						case 6:
							flag2 = @byte == 9;
							goto IL_014C;
						case 7:
							if (num5 > 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_049E;
						case 8:
							goto IL_04E5;
						case 9:
							flag2 = true;
							goto IL_014C;
						case 10:
							if (flag3)
							{
								num2 = 35;
								continue;
							}
							goto IL_0588;
						case 11:
							text += (flag ? Encoding.Unicode.GetString(BiffRecordRaw.GetBytes(arrData, num6, num7), 0, num7) : BiffRecordRaw.LatinEncoding.GetString(BiffRecordRaw.GetBytes(arrData, num6, num7), 0, num7));
							num += num7;
							num2 = 15;
							continue;
						case 12:
							if (flag4)
							{
								num2 = 33;
								continue;
							}
							if (true)
							{
							}
							num2 = 26;
							continue;
						case 13:
							goto IL_0214;
						case 14:
							num2 = 20;
							continue;
						case 15:
							goto IL_0545;
						case 16:
							flag5 = true;
							goto IL_018F;
						case 17:
							flag5 = @byte == 5;
							goto IL_018F;
						case 18:
							text += (flag ? Encoding.Unicode.GetString(BiffRecordRaw.GetBytes(arrData, num6, num5), 0, num5) : BiffRecordRaw.LatinEncoding.GetString(BiffRecordRaw.GetBytes(arrData, num6, num5), 0, num5));
							num2 = 25;
							continue;
						case 19:
							num3 = (int)@uint - num4;
							goto IL_0369;
						case 20:
							if (arrData[num6 + num5] == 1)
							{
								num2 = 8;
								continue;
							}
							goto IL_0509;
						case 21:
							goto IL_0308;
						case 22:
							goto IL_0545;
						case 23:
							if (@byte != 4)
							{
								num2 = 4;
								continue;
							}
							num2 = 16;
							continue;
						case 24:
							if (num7 <= num5)
							{
								num2 = 5;
								continue;
							}
							num2 = 7;
							continue;
						case 25:
							num4 += (flag ? (num5 / 2) : num5);
							num2 = 32;
							continue;
						case 26:
							if (flag6)
							{
								num2 = 27;
								continue;
							}
							goto IL_0308;
						case 27:
						{
							num8 = BiffRecordRaw.GetInt16(arrData, offset + 3);
							int @int = BiffRecordRaw.GetInt32(arrData, offset + 5);
							num9 = 9;
							num += 6;
							rich = BiffRecordRaw.GetBytes(arrData, num, (int)(num8 * 4));
							num += (int)(num8 * 4);
							extended = BiffRecordRaw.GetBytes(arrData, num, @int);
							num += @int;
							num2 = 34;
							continue;
						}
						case 28:
							goto IL_0586;
						case 29:
							goto IL_0308;
						case 30:
							goto IL_0509;
						case 31:
							if (num4 >= (int)@uint)
							{
								num2 = 22;
								continue;
							}
							num2 = 39;
							continue;
						case 32:
							goto IL_049E;
						case 33:
						{
							int int2 = BiffRecordRaw.GetInt32(arrData, offset + 3);
							num9 = 7;
							rich = null;
							num += 4;
							extended = BiffRecordRaw.GetBytes(arrData, num, int2);
							num += int2;
							num2 = 21;
							continue;
						}
						case 34:
							goto IL_0308;
						case 35:
							rich = BiffRecordRaw.GetBytes(arrData, offset + num, (int)(num8 * 4));
							num += (int)(num8 * 4);
							num2 = 28;
							continue;
						case 36:
							num2 = 19;
							continue;
						case 37:
							if (@byte != 8)
							{
								num2 = 43;
								continue;
							}
							num2 = 9;
							continue;
						case 38:
							if (@byte != 12)
							{
								num2 = 0;
								continue;
							}
							num2 = 44;
							continue;
						case 39:
							if (!flag)
							{
								num2 = 36;
								continue;
							}
							num2 = 1;
							continue;
						case 40:
							if (flag3)
							{
								num2 = 13;
								continue;
							}
							num2 = 12;
							continue;
						case 41:
							if (arrData[num6 + num5] != 0)
							{
								num2 = 14;
								continue;
							}
							goto IL_04E5;
						case 42:
							flag7 = @byte == 13;
							goto IL_01F0;
						case 43:
							num2 = 6;
							continue;
						case 44:
							flag7 = true;
							goto IL_01F0;
						case 45:
							goto IL_0523;
						}
						break;
						IL_014C:
						flag3 = flag2;
						num2 = 23;
						continue;
						IL_018F:
						flag4 = flag5;
						num2 = 38;
						continue;
						IL_01F0:
						flag6 = flag7;
						num9 = 3;
						num8 = 0;
						num2 = 40;
						continue;
						IL_0214:
						num8 = BiffRecordRaw.GetInt16(arrData, offset + 3);
						num9 = 5;
						extended = null;
						num += 2;
						num2 = 29;
						continue;
						IL_0308:
						num6 = offset + num9;
						num4 = 0;
						int num10 = 0;
						num2 = 3;
						continue;
						IL_0369:
						num7 = num3;
						int num11 = BiffRecordRaw.FindNextBreak(continuePos, continuePos.Length, num6, ref num10);
						num5 = num11 - num6;
						num2 = 24;
						continue;
						IL_049E:
						num2 = 41;
						continue;
						IL_04E5:
						flag = arrData[num6 + num5] == 1;
						num6++;
						num++;
						num2 = 30;
						continue;
						IL_0509:
						num6 += num5;
						num += num5;
						num2 = 45;
						continue;
						IL_0523:
						num2 = 31;
						continue;
						IL_0545:
						num2 = 10;
					}
				}
				IL_0586:
				IL_0588:
				length = num;
				return text;
			}
			}
		}

		// Token: 0x06002442 RID: 9282 RVA: 0x00151694 File Offset: 0x00150694
		[CLSCompliant(false)]
		public static TAddr GetAddr(byte[] arrData, int offset)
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
			return new TAddr
			{
				FirstRow = (int)BiffRecordRaw.GetUInt16(arrData, offset),
				LastRow = (int)BiffRecordRaw.GetUInt16(arrData, offset + 2),
				FirstCol = (int)BiffRecordRaw.GetUInt16(arrData, offset + 4),
				LastCol = (int)BiffRecordRaw.GetUInt16(arrData, offset + 6)
			};
		}

		// Token: 0x06002443 RID: 9283 RVA: 0x00151718 File Offset: 0x00150718
		public static byte[] GetRPNData(byte[] arrData, int offset, int length)
		{
			switch (0)
			{
			default:
			{
				int num = 8;
				List<byte> list;
				for (;;)
				{
					byte b;
					int num2;
					int num4;
					int num5;
					switch (num)
					{
					case 0:
						if (b == 96)
						{
							num = 12;
							continue;
						}
						goto IL_02C0;
					case 1:
						num = 4;
						continue;
					case 2:
						num2 += 3;
						num = 20;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0082;
						}
						if (false)
						{
						}
						goto IL_01D7;
					case 4:
						if (b != 64)
						{
							num = 13;
							continue;
						}
						goto IL_0248;
					case 5:
					{
						int num3 = offset + num4;
						num = 6;
						continue;
					}
					case 6:
						goto IL_01D7;
					case 7:
					{
						if (num5 <= 0)
						{
							num = 5;
							continue;
						}
						byte @byte = BiffRecordRaw.GetByte(arrData, offset + length + num2);
						num = 15;
						continue;
					}
					case 9:
						num2 += (int)(BiffRecordRaw.GetInt16(arrData, offset + length + num2 + 1) + 4);
						num = 17;
						continue;
					case 10:
						if (true)
						{
						}
						goto IL_0090;
					case 11:
						if (b != 32)
						{
							num = 1;
							continue;
						}
						goto IL_0248;
					case 12:
						goto IL_0248;
					case 13:
						num = 0;
						continue;
					case 14:
						goto IL_01FC;
					case 15:
					{
						byte @byte;
						if (@byte == 2)
						{
							num = 9;
							continue;
						}
						num = 19;
						continue;
					}
					case 16:
						goto IL_008B;
					case 17:
						goto IL_0170;
					case 18:
					{
						int num3;
						if (num3 >= offset + length + num2)
						{
							num = 14;
							continue;
						}
						list.Add(arrData[num3]);
						num3++;
						num = 3;
						continue;
					}
					case 19:
					{
						byte @byte;
						if (@byte == 4)
						{
							num = 2;
							continue;
						}
						num2 += 9;
						num = 21;
						continue;
					}
					case 20:
						goto IL_0170;
					case 21:
						goto IL_0170;
					case 22:
						goto IL_0090;
					}
					goto IL_007C;
					IL_0082:
					num = 16;
					continue;
					IL_007C:
					if (length == 0)
					{
						goto IL_0082;
					}
					list = new List<byte>(length * 2);
					num4 = 0;
					byte byte2 = BiffRecordRaw.GetByte(arrData, offset + num4);
					b = byte2;
					num = 11;
					continue;
					IL_0090:
					num = 7;
					continue;
					IL_0170:
					num5--;
					num = 22;
					continue;
					IL_01D7:
					num = 18;
					continue;
					IL_0248:
					num5 = (int)((short)(BiffRecordRaw.GetByte(arrData, offset + num4 + 1) + 1) * (BiffRecordRaw.GetInt16(arrData, offset + num4 + 2) + 1) + 1);
					num2 = 0;
					num = 10;
				}
				IL_008B:
				return new byte[0];
				IL_01FC:
				return list.ToArray();
				IL_02C0:
				return BiffRecordRaw.GetBytes(arrData, offset, length);
			}
			}
		}

		// Token: 0x06002444 RID: 9284 RVA: 0x001519F0 File Offset: 0x001509F0
		protected static int FindNextBreak(IList<int> arrBreaks, int iCount, int curPos, ref int iStartIndex)
		{
			int num;
			int num3;
			for (;;)
			{
				num = iStartIndex;
				int num2 = 5;
				for (;;)
				{
					IL_0002:
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						goto IL_008F;
					case 1:
						return -1;
					case 2:
						if (num >= iCount)
						{
							num2 = 1;
							continue;
						}
						num3 = arrBreaks[num];
						num2 = 4;
						continue;
					case 3:
						goto IL_008D;
					case 4:
						while (curPos > num3)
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
								num++;
								num2 = 0;
								goto IL_0002;
							}
						}
						num2 = 3;
						continue;
					case 5:
						goto IL_008F;
					}
					break;
					IL_008F:
					num2 = 2;
				}
			}
			IL_008D:
			iStartIndex = num;
			return num3;
		}

		// Token: 0x06002445 RID: 9285 RVA: 0x00151AAC File Offset: 0x00150AAC
		[CLSCompliant(false)]
		public static void SetUInt16(byte[] arrData, int offset, ushort value)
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
			byte b = (byte)(value & 255);
			byte b2 = (byte)((value >> 8) & 255);
			arrData[offset] = b;
			arrData[offset + 1] = b2;
		}

		// Token: 0x06002446 RID: 9286 RVA: 0x00151B08 File Offset: 0x00150B08
		public static void SetBit(byte[] arrData, int offset, bool value, int bitPos)
		{
			int num = 3;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005E;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 1:
					goto IL_004E;
				case 2:
					if (bitPos > 7)
					{
						num2 = 4;
						continue;
					}
					num2 = 6;
					continue;
				case 3:
					goto IL_0066;
				case 4:
					goto IL_007C;
				case 5:
					if (bitPos >= 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_00E6;
				case 6:
					if (value)
					{
						goto IL_005E;
					}
					goto IL_0108;
				}
				if (arrData == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 5;
				continue;
				IL_005E:
				num2 = 3;
			}
			IL_004E:
			throw new ArgumentNullException(RecordTableEnumerator.b("堸䤺似笾\u2040㝂⑄", num));
			IL_0066:
			arrData[offset] |= (byte)(1 << bitPos);
			return;
			IL_007C:
			IL_00E6:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("嬸刺䤼漾⹀あ", num), RecordTableEnumerator.b("笸刺䤼Ἶᅀⱂ㙄⹆㵈≊≌ⅎ煐げ㑔㥖祘㥚㡜罞᭠٢ᝤࡦ䥨ѪὬ佮ᙰŲ\u1074ᙶ൸Ṻ\u0f7c彾\uf580\ueb82\ue484\ue986ꦈ벊ꎌ", num));
			IL_0108:
			if (true)
			{
			}
			arrData[offset] &= (byte)(~(byte)(1 << bitPos));
		}

		// Token: 0x06002447 RID: 9287 RVA: 0x00151C44 File Offset: 0x00150C44
		public static void SetInt16(byte[] arrData, int offset, short value)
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
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, arrData, offset, 2);
		}

		// Token: 0x06002448 RID: 9288 RVA: 0x00151C90 File Offset: 0x00150C90
		public static void SetInt32(byte[] arrData, int offset, int value)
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
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, arrData, offset, 4);
		}

		// Token: 0x06002449 RID: 9289 RVA: 0x00151CDC File Offset: 0x00150CDC
		[CLSCompliant(false)]
		public static void SetUInt32(byte[] arrData, int offset, uint value)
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
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, arrData, offset, 4);
		}

		// Token: 0x0600244A RID: 9290 RVA: 0x00151D28 File Offset: 0x00150D28
		public static void SetDouble(byte[] arrData, int offset, double value)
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
			Buffer.BlockCopy(BitConverter.GetBytes(value), 0, arrData, offset, 8);
		}

		// Token: 0x0600244B RID: 9291 RVA: 0x00151D74 File Offset: 0x00150D74
		public static void SetStringNoLenUpdateOffset(byte[] arrData, ref int offset, string value)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_006C;
				case 1:
					if (value.Length == 0)
					{
						num = 0;
						continue;
					}
					goto IL_0076;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0076;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				}
				if (value == null)
				{
					break;
				}
				num = 2;
			}
			return;
			IL_006C:
			if (true)
			{
			}
			return;
			IL_0076:
			byte[] bytes = Encoding.Unicode.GetBytes(value);
			arrData[offset] = 1;
			BiffRecordRaw.SetBytes(arrData, offset + 1, bytes, 0, bytes.Length);
			offset += bytes.Length + 1;
		}

		// Token: 0x0600244C RID: 9292 RVA: 0x00151E24 File Offset: 0x00150E24
		public static void SetStringByteLen(byte[] arrData, int offset, string value)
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
			arrData[offset] = (byte)value.Length;
			BiffRecordRaw.SetStringNoLen(arrData, offset + 1, value);
		}

		// Token: 0x0600244D RID: 9293 RVA: 0x00151E74 File Offset: 0x00150E74
		protected internal static void SetBytes(byte[] arrBuffer, int offset, byte[] value, int pos, int length)
		{
			int num = 16;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_004C;
				case 1:
					if (true)
					{
					}
					break;
				case 2:
					goto IL_0092;
				case 3:
					if (pos >= 0)
					{
						num2 = 4;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008A;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				case 4:
					if (length < 0)
					{
						goto IL_008A;
					}
					num2 = 7;
					continue;
				case 5:
					goto IL_0121;
				case 6:
					goto IL_00CA;
				case 7:
					if (pos + length > value.Length)
					{
						num2 = 5;
						continue;
					}
					goto IL_0145;
				}
				if (value == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 3;
				continue;
				IL_008A:
				num2 = 2;
			}
			IL_004C:
			throw new ArgumentNullException(RecordTableEnumerator.b("ぅ⥇♉㥋⭍", num));
			IL_0092:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⩅ⵇ⑉⭋㩍㡏", num), RecordTableEnumerator.b("\u0a45ⵇ⑉⭋㩍㡏牑㭓さ硗㹙㵛⩝ş䉡\u1063॥䡧३\u036bṭ९剱ᥳ\u0375୷\u0e79屻ᱽ\ue57fꊁ\ue383\uf485\ued87\ueb89\uf88b\ueb8d\ue28f늑\ue093ﺕﶗ\uf499벛\ue49d얟킡쮣袥", num));
			IL_00CA:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㙅❇㥉", num), RecordTableEnumerator.b("ᙅ❇㥉╋㩍㥏㵑㩓癕㭗㭙㉛そཟᙡ䑣ѥ൧䩩ᙫ୭ɯᵱᡳ፵୷ॹ剻", num));
			IL_0121:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ぅ⥇♉㥋⭍", num), RecordTableEnumerator.b("ᙅ❇㥉╋㩍㥏㵑㩓癕㝗⡙籛㉝՟ౡ\u0363ብg䩩ѫ\u0f6d\u036f剱ͳѵ\u1777ᑹ᭻幽\uf67f\ue381\ue883\uf385\ued87ꒉ", num));
			IL_0145:
			Buffer.BlockCopy(value, pos, arrBuffer, offset, length);
		}

		// Token: 0x0600244E RID: 9294 RVA: 0x00151FD4 File Offset: 0x00150FD4
		[CLSCompliant(false)]
		protected internal void SetBitInVar(ref ushort variable, bool value, int bitPos)
		{
			int num = 10;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					if (true)
					{
					}
					if (value)
					{
						num2 = 5;
						continue;
					}
					goto IL_00CF;
				case 2:
					if (bitPos > 15)
					{
						num2 = 4;
						continue;
					}
					num2 = 1;
					continue;
				case 3:
					num2 = 2;
					continue;
				case 4:
					goto IL_00BF;
				case 5:
					goto IL_0076;
				}
				if (bitPos < 0)
				{
					goto IL_0078;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0076;
				default:
					if (false)
					{
					}
					num2 = 3;
					break;
				}
			}
			IL_0076:
			variable |= (ushort)(1 << bitPos);
			return;
			IL_0078:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("∿⭁ぃᙅ❇㥉", num), RecordTableEnumerator.b("ȿ⭁ぃ晅ᡇ╉㽋❍\u244f㭑㭓㡕硗㥙㵛そ䁟aţ䙥ቧཀྵṫŭ偯ᵱٳ噵ίࡹ\u197bώ\uf47f\ue781\uf683ꚅﲇ\ue289\ued8b\ue08d낏ꖑ몓", num));
			IL_00BF:
			goto IL_0078;
			IL_00CF:
			variable &= (ushort)(~(ushort)(1 << bitPos));
		}

		// Token: 0x0600244F RID: 9295 RVA: 0x001520C0 File Offset: 0x001510C0
		[CLSCompliant(false)]
		protected internal void SetBitInVar(ref uint variable, bool value, int bitPos)
		{
			int num = 11;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 5;
					continue;
				case 2:
					goto IL_00BF;
				case 3:
					if (value)
					{
						num2 = 4;
						continue;
					}
					goto IL_00CD;
				case 4:
					goto IL_006E;
				case 5:
					if (true)
					{
					}
					if (bitPos > 31)
					{
						num2 = 2;
						continue;
					}
					num2 = 3;
					continue;
				}
				if (bitPos < 0)
				{
					goto IL_0070;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006E;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
			}
			IL_006E:
			variable |= 1U << bitPos;
			return;
			IL_0070:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⍀⩂ㅄᝆ♈㡊", num), RecordTableEnumerator.b("\u0340⩂ㅄ杆᥈⑊㹌♎═㩒㩔㥖祘㡚㱜ㅞ䅠Ţd䝦፨\u0e6aὬn兰ᱲݴ坶Ṹॺ\u187cṾ\uf580\ue682\uf784Ꞇﶈ\ue38a\uec8c\ue18e놐꒒뮔", num));
			IL_00BF:
			goto IL_0070;
			IL_00CD:
			variable &= ~(1U << bitPos);
		}

		// Token: 0x06002450 RID: 9296 RVA: 0x001521A8 File Offset: 0x001511A8
		public int Get16BitStringSize(string strValue, bool isCompressed)
		{
			int num = 5;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (strValue.Length == 0)
					{
						num = 4;
						continue;
					}
					num = 7;
					continue;
				case 1:
					goto IL_006C;
				case 2:
					goto IL_00C0;
				case 3:
					goto IL_0093;
				case 4:
					goto IL_00B3;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0093;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 7:
					if (!isCompressed)
					{
						num = 3;
						continue;
					}
					num = 2;
					continue;
				}
				if (strValue != null)
				{
					num = 6;
					continue;
				}
				return 2;
				IL_0093:
				num = 1;
			}
			IL_006C:
			Encoding encoding = Encoding.Unicode;
			goto IL_00C9;
			IL_00B3:
			return 2;
			IL_00C0:
			encoding = Encoding.ASCII;
			IL_00C9:
			Encoding encoding2 = encoding;
			return 3 + encoding2.GetByteCount(strValue);
		}

		// Token: 0x06002451 RID: 9297 RVA: 0x00152288 File Offset: 0x00151288
		public virtual void ClearData()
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
		}

		// Token: 0x06002452 RID: 9298 RVA: 0x001522C4 File Offset: 0x001512C4
		public virtual bool IsEqual(BiffRecordRaw raw)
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
			throw new NotImplementedException();
		}

		// Token: 0x06002453 RID: 9299 RVA: 0x00152304 File Offset: 0x00151304
		public virtual void CopyTo(BiffRecordRaw raw)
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
			throw new NotImplementedException();
		}

		// Token: 0x06002454 RID: 9300 RVA: 0x00152344 File Offset: 0x00151344
		public void CheckTypeCode(TBIFFRecord typeCode)
		{
			int num = 0;
			if (this.TypeCode != typeCode)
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
					throw new ArgumentOutOfRangeException(typeCode.ToString() + RecordTableEnumerator.b("ᘵ䨷弹弻儽㈿♁摃ㅅ⥇㥉汋⭍⡏≑ㅓ㕕ⱗ㽙㡛", num));
				}
			}
		}

		// Token: 0x06002455 RID: 9301 RVA: 0x001523B8 File Offset: 0x001513B8
		public static bool CompareArrays(byte[] array1, int iStartIndex1, byte[] array2, int iStartIndex2, int iLength)
		{
			for (;;)
			{
				int num = 0;
				int num2 = iStartIndex1;
				int num3 = iStartIndex2;
				int num4 = 5;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num == iLength)
						{
							num4 = 3;
							continue;
						}
						return false;
					case 1:
						if (num2 < array1.Length)
						{
							num4 = 11;
							continue;
						}
						goto IL_0053;
					case 2:
						if (array1[num2] != array2[num3])
						{
							num4 = 8;
							continue;
						}
						num++;
						num2++;
						num3++;
						num4 = 6;
						continue;
					case 3:
						num4 = 12;
						continue;
					case 4:
						if (num < iLength)
						{
							num4 = 9;
							continue;
						}
						goto IL_0053;
					case 5:
						goto IL_0119;
					case 6:
						goto IL_0119;
					case 7:
						goto IL_010A;
					case 8:
						return false;
					case 9:
						num4 = 1;
						continue;
					case 10:
						goto IL_00C2;
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_010A;
						default:
							if (false)
							{
							}
							num4 = 13;
							continue;
						}
						break;
					case 12:
						if (num != 0)
						{
							num4 = 10;
							continue;
						}
						return false;
					case 13:
						if (num3 >= array2.Length)
						{
							num4 = 7;
							continue;
						}
						num4 = 2;
						continue;
					}
					break;
					IL_0053:
					num4 = 0;
					continue;
					IL_0119:
					num4 = 4;
					continue;
					IL_010A:
					goto IL_0053;
				}
			}
			IL_00C2:
			if (true)
			{
			}
			return true;
		}

		// Token: 0x06002456 RID: 9302 RVA: 0x0015251C File Offset: 0x0015151C
		public static bool CompareArrays(byte[] array1, byte[] array2)
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 11;
					continue;
				case 1:
					if (array2 == null)
					{
						goto IL_00E3;
					}
					goto IL_0112;
				case 2:
					num = 8;
					continue;
				case 3:
					if (array1 != null)
					{
						num = 2;
						continue;
					}
					return false;
				case 4:
					return true;
				case 6:
					num = 1;
					continue;
				case 7:
					return true;
				case 8:
				{
					if (array2 == null)
					{
						num = 13;
						continue;
					}
					if (true)
					{
					}
					int num2 = array1.Length;
					int num3 = array2.Length;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E3;
					default:
						if (false)
						{
						}
						num = 9;
						continue;
					}
					break;
				}
				case 9:
				{
					int num2;
					int num3;
					if (num2 != num3)
					{
						num = 10;
						continue;
					}
					num = 12;
					continue;
				}
				case 10:
					return false;
				case 11:
				{
					int num3;
					if (num3 == 0)
					{
						num = 7;
						continue;
					}
					goto IL_0139;
				}
				case 12:
				{
					int num2;
					if (num2 == 0)
					{
						num = 0;
						continue;
					}
					goto IL_0139;
				}
				case 13:
					return false;
				}
				if (array1 == null)
				{
					num = 6;
					continue;
				}
				goto IL_0112;
				IL_00E3:
				num = 4;
				continue;
				IL_0112:
				num = 3;
			}
			return false;
			IL_0139:
			return BiffRecordRaw.CompareArrays(array1, 0, array2, 0, array1.Length);
		}

		// Token: 0x06002457 RID: 9303 RVA: 0x00152670 File Offset: 0x00151670
		internal void \u1717(int A_0)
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
			this.m_iCode = A_0;
		}

		// Token: 0x06002458 RID: 9304 RVA: 0x001526B4 File Offset: 0x001516B4
		public virtual object Clone()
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
			return base.MemberwiseClone();
		}

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06002459 RID: 9305 RVA: 0x001526F8 File Offset: 0x001516F8
		public static Encoding LatinEncoding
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
				return BiffRecordRaw.ᜄ;
			}
		}

		// Token: 0x0600245A RID: 9306 RVA: 0x00152738 File Offset: 0x00151738
		public static byte[] CombineArrays(int iCombinedLength, List<byte[]> arrCombined)
		{
			switch (0)
			{
			default:
			{
				int num = 7;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00EE;
					case 1:
					{
						if (arrCombined.Count == 0)
						{
							num = 0;
							continue;
						}
						int count = arrCombined.Count;
						byte[] array = new byte[iCombinedLength];
						int num2 = 0;
						int num3 = 0;
						num = 5;
						continue;
					}
					case 2:
						goto IL_0090;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0090;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					case 4:
					{
						byte[] array;
						return array;
					}
					case 5:
						goto IL_00F0;
					case 6:
					{
						int count;
						int num3;
						if (num3 >= count)
						{
							num = 4;
							continue;
						}
						byte[] array2 = arrCombined[num3];
						int num4 = array2.Length;
						byte[] array;
						int num2;
						Buffer.BlockCopy(array2, 0, array, num2, num4);
						num2 += num4;
						num3++;
						num = 2;
						continue;
					}
					case 7:
						if (true)
						{
						}
						break;
					}
					if (arrCombined != null)
					{
						num = 3;
						continue;
					}
					break;
					IL_00F0:
					num = 6;
					continue;
					IL_0090:
					goto IL_00F0;
				}
				IL_00EE:
				return new byte[0];
			}
			}
		}

		// Token: 0x0600245B RID: 9307 RVA: 0x00152860 File Offset: 0x00151860
		public static string GetString(byte[] arrData, int iOffset, int iLength, out int iReadBytes)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0180:
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					num2 = 1;
					break;
				}
				Encoding encoding;
				for (;;)
				{
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_009C;
					case 2:
						if (iOffset + iLength > arrData.Length)
						{
							num2 = 15;
							continue;
						}
						num2 = 6;
						continue;
					case 3:
						goto IL_0216;
					case 4:
						num3 = iLength;
						goto IL_01EE;
					case 5:
					{
						byte b;
						if (b == 0)
						{
							num2 = 13;
							continue;
						}
						iReadBytes = iLength * 2;
						encoding = Encoding.Unicode;
						num2 = 10;
						continue;
					}
					case 6:
					{
						if (iLength < 0)
						{
							num2 = 8;
							continue;
						}
						byte b = arrData[iOffset];
						num2 = 12;
						continue;
					}
					case 7:
						if (iOffset >= 0)
						{
							num2 = 9;
							continue;
						}
						goto IL_01AA;
					case 8:
						goto IL_00F5;
					case 9:
						goto IL_0180;
					case 10:
						goto IL_0199;
					case 11:
						if (num4 > arrData.Length)
						{
							num2 = 3;
							continue;
						}
						num2 = 5;
						continue;
					case 12:
					{
						byte b;
						if (b == 0)
						{
							num2 = 16;
							continue;
						}
						num2 = 14;
						continue;
					}
					case 13:
						iReadBytes = iLength;
						encoding = BiffRecordRaw.LatinEncoding;
						num2 = 17;
						continue;
					case 14:
						num3 = 2 * iLength;
						goto IL_01EE;
					case 15:
						goto IL_0162;
					case 16:
						num2 = 4;
						continue;
					case 17:
						goto IL_013D;
					}
					if (arrData == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 7;
					continue;
					IL_01EE:
					num4 = num3;
					num4 += iOffset + 1;
					num2 = 11;
				}
				IL_009C:
				throw new ArgumentNullException(RecordTableEnumerator.b("堸䤺似笾\u2040㝂⑄", num));
				IL_00F5:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("倸眺堼儾♀㝂ⵄ", num));
				IL_013D:
				goto IL_0218;
				IL_0162:
				goto IL_01AA;
				IL_0199:
				goto IL_0218;
				IL_01AA:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("倸琺嬼夾㉀♂ㅄ", num));
				IL_0216:
				throw new sprῩ(string.Format(RecordTableEnumerator.b("樸伺似嘾⽀⑂敄♆❈⽊浌≎๐㝒㑔⍖㡘筚㱜ⵞ፠ɢᱤ䝦൨Ѫ䵬ŮṰݲ啴ᅶၸ\u0f7a嵼\u1a7e\ue080\ue082\ued84Ꞇ\ue688ﾊ\ue58c\uea8e\ue390", num), new object[0]));
				IL_0218:
				if (true)
				{
				}
				string @string = encoding.GetString(arrData, iOffset + 1, iReadBytes);
				iReadBytes++;
				return @string;
			}
			}
		}

		// Token: 0x0600245C RID: 9308 RVA: 0x00152AAC File Offset: 0x00151AAC
		public static int SetStringNoLen(byte[] arrData, int iOffset, string strValue)
		{
			int num = 13;
			int num2 = 6;
			byte[] bytes;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						if (iOffset >= 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_00AA;
					}
					break;
				case 1:
					num2 = 9;
					continue;
				case 2:
					if (arrData == null)
					{
						num2 = 7;
						continue;
					}
					bytes = Encoding.Unicode.GetBytes(strValue);
					num2 = 0;
					continue;
				case 3:
					goto IL_010A;
				case 4:
					if (iOffset + bytes.Length + 1 > arrData.Length)
					{
						num2 = 3;
						continue;
					}
					goto IL_012D;
				case 5:
					num2 = 4;
					continue;
				case 7:
					goto IL_0128;
				case 8:
					goto IL_00DC;
				case 9:
					if (strValue.Length == 0)
					{
						num2 = 8;
						continue;
					}
					num2 = 2;
					continue;
				}
				if (strValue == null)
				{
					break;
				}
				num2 = 1;
			}
			return 0;
			IL_00AA:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⩂\u0a44ⅆ⽈㡊⡌㭎", num));
			IL_00DC:
			return 0;
			IL_010A:
			goto IL_00AA;
			IL_0128:
			throw new ArgumentNullException(RecordTableEnumerator.b("≂㝄㕆\u0d48⩊㥌⹎", num));
			IL_012D:
			arrData[iOffset] = 1;
			iOffset++;
			bytes.CopyTo(arrData, iOffset);
			return bytes.Length + 1;
		}

		// Token: 0x0600245D RID: 9309 RVA: 0x00152BFC File Offset: 0x00151BFC
		public static void SetString16BitUpdateOffset(byte[] arrData, ref int offset, string value)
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
			BiffRecordRaw.SetUInt16(arrData, offset, (ushort)value.Length);
			offset += 2;
			BiffRecordRaw.SetStringNoLenUpdateOffset(arrData, ref offset, value);
		}

		// Token: 0x0600245E RID: 9310 RVA: 0x00152C54 File Offset: 0x00151C54
		public static bool GetBitFromVar(byte btOptions, int bitPos)
		{
			int num = 11;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0075;
				case 2:
					if (bitPos >= 8)
					{
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0097;
					}
					break;
				case 3:
					num2 = 2;
					continue;
				}
				if (bitPos < 0)
				{
					break;
				}
				num2 = 3;
			}
			IL_0037:
			if (true)
			{
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⍀⩂ㅄᝆ♈㡊", num), RecordTableEnumerator.b("\u0340⩂ㅄ杆᥈⑊㹌♎═㩒㩔㥖祘㡚㱜ㅞའ\u0c62ᅤ䝦୨\u0e6a䵬\u036eᑰrٴ坶൸፺ᱼᅾꆀ뎂ꖄ\ue886ﮈꮊ\uea8cﶎ\uf490\uf292\ue194\uf296\ueb98뮚ꪜ놞", num));
			IL_0075:
			goto IL_0037;
			IL_0097:
			if (false)
			{
			}
			return BiffRecordRaw.GetBitFromVar((int)btOptions, bitPos);
		}

		// Token: 0x0600245F RID: 9311 RVA: 0x00152D08 File Offset: 0x00151D08
		public static bool GetBitFromVar(short sOptions, int bitPos)
		{
			int num = 1;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (bitPos == 15)
					{
						num2 = 4;
						continue;
					}
					goto IL_00C5;
				case 2:
					goto IL_00BE;
				case 3:
					goto IL_008A;
				case 4:
					goto IL_005C;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008A;
					default:
						if (false)
						{
						}
						if (bitPos >= 16)
						{
							num2 = 2;
							continue;
						}
						num2 = 0;
						continue;
					}
					break;
				}
				if (bitPos >= 0)
				{
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				goto IL_0068;
				IL_008A:
				num2 = 5;
			}
			IL_005C:
			return sOptions < 0;
			IL_0068:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("唶倸伺洼倾㉀", num), RecordTableEnumerator.b("甶倸伺ᴼ漾⹀あⱄ㍆⁈⑊⍌潎㉐㉒㭔㥖㙘⽚絜㵞Ѡ䍢।ɦ\u1a68ᡪ䵬\u1b6eᥰቲ᭴坶䥸孺ቼൾꆀ\ue482\uf784\ue286\ue888ﾊ\ue88cﶎ놐ꊒꂔ릖", num));
			IL_00BE:
			goto IL_0068;
			IL_00C5:
			return BiffRecordRaw.GetBitFromVar((int)sOptions, bitPos);
		}

		// Token: 0x06002460 RID: 9312 RVA: 0x00152DE4 File Offset: 0x00151DE4
		[CLSCompliant(false)]
		public static bool GetBitFromVar(ushort usOptions, int bitPos)
		{
			int num = 7;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0076;
				case 1:
					if (true)
					{
					}
					num2 = 3;
					continue;
				case 3:
					if (bitPos >= 16)
					{
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0098;
					}
					break;
				}
				if (bitPos < 0)
				{
					break;
				}
				num2 = 1;
			}
			IL_0037:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("弼嘾㕀ፂ⩄㑆", num), RecordTableEnumerator.b("缼嘾㕀捂ᕄ⡆㩈≊㥌♎㹐㵒畔㑖㡘㕚㍜ぞᕠ䍢ݤɦ䥨ݪ\u086cᱮɰ卲Ŵὶᡸᕺ嵼佾ꆀ\uec82\uf784Ꞇ\uee88力\ue88c\uee8e\ue590\uf692\ue794랖ꢘ꺚뎜", num));
			IL_0076:
			goto IL_0037;
			IL_0098:
			if (false)
			{
			}
			return BiffRecordRaw.GetBitFromVar((int)usOptions, bitPos);
		}

		// Token: 0x06002461 RID: 9313 RVA: 0x00152E98 File Offset: 0x00151E98
		public static bool GetBitFromVar(int iOptions, int bitPos)
		{
			int num = 10;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (bitPos == 31)
					{
						num2 = 1;
						continue;
					}
					goto IL_00C5;
				case 1:
					goto IL_0054;
				case 3:
					goto IL_008A;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008A;
					default:
						if (false)
						{
						}
						if (bitPos >= 32)
						{
							num2 = 5;
							continue;
						}
						num2 = 0;
						continue;
					}
					break;
				case 5:
					goto IL_00BE;
				}
				if (bitPos >= 0)
				{
					num2 = 3;
					continue;
				}
				goto IL_0068;
				IL_008A:
				num2 = 4;
			}
			IL_0054:
			if (true)
			{
			}
			return iOptions < 0;
			IL_0068:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("∿⭁ぃᙅ❇㥉", num), RecordTableEnumerator.b("ȿ⭁ぃ晅ᡇ╉㽋❍\u244f㭑㭓㡕硗㥙㵛そ\u0e5fൡ\u1063䙥੧ཀྵ䱫ɭᕯűݳ噵౷ቹᵻၽꁿ늁ꒃ\ue985慎ꪉ\ueb8bﲍ\uf58f\uf391\ue093\uf395\uea97몙꾛꾝躟", num));
			IL_00BE:
			goto IL_0068;
			IL_00C5:
			return (iOptions & (1 << bitPos)) != 0;
		}

		// Token: 0x06002462 RID: 9314 RVA: 0x00152F78 File Offset: 0x00151F78
		[CLSCompliant(false)]
		public static bool GetBitFromVar(uint uiOptions, int bitPos)
		{
			int num = 19;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					break;
				case 1:
					if (bitPos >= 32)
					{
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0098;
					}
					break;
				case 2:
					num2 = 1;
					continue;
				case 3:
					goto IL_0076;
				}
				if (bitPos < 0)
				{
					break;
				}
				num2 = 2;
			}
			IL_003F:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭈≊㥌\u1f4e㹐⁒", num), RecordTableEnumerator.b("\u0b48≊㥌潎Ő㱒♔㹖ⵘ㉚㉜ㅞ䅠bѤ०ݨѪᥬ佮፰ᙲ啴᭶ᱸࡺ\u0e7c彾\uf580\ueb82\ue484\ue986ꦈ뮊권\ue08e\ue390뎒\uf294\ue596ﲘ漢\ue99c爵펠莢隤隦螨", num));
			IL_0076:
			goto IL_003F;
			IL_0098:
			if (false)
			{
			}
			return ((ulong)uiOptions & (ulong)(1L << (bitPos & 31))) != 0UL;
		}

		// Token: 0x06002463 RID: 9315 RVA: 0x00153034 File Offset: 0x00152034
		public static int SetBit(int iValue, int bitPos, bool value)
		{
			int num = 8;
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (bitPos == 31)
					{
						num2 = 12;
						continue;
					}
					num2 = 10;
					continue;
				case 1:
					goto IL_0103;
				case 2:
					goto IL_008A;
				case 3:
					iValue |= 1 << bitPos;
					num2 = 7;
					continue;
				case 4:
					if (bitPos >= 32)
					{
						num2 = 1;
						continue;
					}
					num2 = 0;
					continue;
				case 5:
					if (!value)
					{
						num2 = 11;
						continue;
					}
					return iValue;
				case 7:
					return iValue;
				case 8:
					num2 = 4;
					continue;
				case 9:
					goto IL_00E3;
				case 10:
					if (value)
					{
						num2 = 3;
						continue;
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
						iValue &= ~(1 << bitPos);
						num2 = 9;
						continue;
					}
					break;
				case 11:
					iValue = -iValue;
					if (true)
					{
					}
					num2 = 2;
					continue;
				case 12:
					iValue = Math.Abs(iValue);
					num2 = 5;
					continue;
				}
				if (bitPos < 0)
				{
					goto IL_008F;
				}
				num2 = 8;
			}
			IL_008A:
			return iValue;
			IL_008F:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("尽⤿㙁ᑃ⥅㭇", num), RecordTableEnumerator.b("簽⤿㙁摃ᙅ❇㥉╋㩍㥏㵑㩓癕㭗㭙㉛そཟᙡ䑣ѥ൧䩩k୭\u036fű味ɵၷ᭹ቻ幽끿ꊁ\ueb83\uf485ꢇ\ued89ﺋ\ueb8d\uf18f\ue691\uf193\ue495뢗ꦙ꺛낝", num));
			IL_00E3:
			return iValue;
			IL_0103:
			goto IL_008F;
		}

		// Token: 0x06002464 RID: 9316 RVA: 0x001531B0 File Offset: 0x001521B0
		public static int ReadArray(byte[] arrSource, int iOffset, byte[] arrDest)
		{
			int num = 16;
			if (true)
			{
			}
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_003C;
				case 1:
					if (arrDest == null)
					{
						num2 = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0034;
					default:
						goto IL_009B;
					}
					break;
				case 2:
					goto IL_0065;
				}
				goto IL_0031;
				IL_0034:
				num2 = 0;
				continue;
				IL_0031:
				if (arrSource == null)
				{
					goto IL_0034;
				}
				num2 = 1;
			}
			IL_003C:
			throw new ArgumentNullException(RecordTableEnumerator.b("❅㩇㡉Ὃ⅍╏⁑㝓㍕", num));
			IL_0065:
			throw new ArgumentNullException(RecordTableEnumerator.b("❅㩇㡉ࡋ⭍⍏♑", num));
			IL_009B:
			if (false)
			{
			}
			int num3 = arrDest.Length;
			Buffer.BlockCopy(arrSource, iOffset, arrDest, 0, num3);
			return iOffset + num3;
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x00153270 File Offset: 0x00152270
		// Note: this type is marked as 'beforefieldinit'.
		static BiffRecordRaw()
		{
			int num = 5;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			BiffRecordRaw.ᜃ = new Dictionary<int, SortedList<spr\u2429, FieldInfo>>(100);
			BiffRecordRaw.ᜄ = Encoding.GetEncoding(RecordTableEnumerator.b("场尼䬾⡀ⵂ瑄", num));
		}

		// Token: 0x04001269 RID: 4713
		private const int ᜀ = 100;

		// Token: 0x0400126A RID: 4714
		public const int DEF_RECORD_MAX_SIZE = 8224;

		// Token: 0x0400126B RID: 4715
		private int \u2609\u00A0\u0081\u00AF;

		// Token: 0x0400126C RID: 4716
		public const int DEF_RECORD_MAX_SIZE_WITH_HADER = 8228;

		// Token: 0x0400126D RID: 4717
		private int[] \u2593\u0091\u0081\u0081;

		// Token: 0x0400126E RID: 4718
		public const int DEF_HEADER_SIZE = 4;

		// Token: 0x0400126F RID: 4719
		public const int DEF_BITS_IN_BYTE = 8;

		// Token: 0x04001270 RID: 4720
		private byte[] \u2460\u0085\u0097\u009E;

		// Token: 0x04001271 RID: 4721
		private const int ᜁ = 16;

		// Token: 0x04001272 RID: 4722
		private const int ᜂ = 32;

		// Token: 0x04001273 RID: 4723
		internal static Dictionary<int, SortedList<spr\u2429, FieldInfo>> ᜃ;

		// Token: 0x04001274 RID: 4724
		private static readonly Encoding ᜄ;

		// Token: 0x04001275 RID: 4725
		protected int m_iCode = -1;

		// Token: 0x04001276 RID: 4726
		protected int m_iLength = -1;

		// Token: 0x04001277 RID: 4727
		private bool ᜅ = true;
	}
}
