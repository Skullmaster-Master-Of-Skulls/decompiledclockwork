using System;
using Spire.Pdf.General.Render.Font.OpenTypeFile;

namespace Spire.Pdf.General.Render.Font.OpenTypeLookup
{
	// Token: 0x02000E8F RID: 3727
	public class ClassDefTable
	{
		// Token: 0x06006DBC RID: 28092 RVA: 0x005920DC File Offset: 0x005910DC
		public ClassDefTable(uint offset, MBOBuffer bufTable)
		{
			this.m_offsetClassDefTable = offset;
			this.m_bufTable = bufTable;
		}

		// Token: 0x06006DBD RID: 28093 RVA: 0x00592100 File Offset: 0x00591100
		private ClassDefTable.ClassDefFormat1 ᜁ()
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
			return new ClassDefTable.ClassDefFormat1(this.m_offsetClassDefTable, this.m_bufTable);
		}

		// Token: 0x06006DBE RID: 28094 RVA: 0x0059214C File Offset: 0x0059114C
		private ClassDefTable.ClassDefFormat2 ᜀ()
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
			return new ClassDefTable.ClassDefFormat2(this.m_offsetClassDefTable, this.m_bufTable);
		}

		// Token: 0x06006DBF RID: 28095 RVA: 0x00592198 File Offset: 0x00591198
		public ushort GetClassValue(ushort nGlyph)
		{
			int num = 11;
			ClassDefTable.ClassDefFormat2.ClassRangeRecord classRangeRecord;
			for (;;)
			{
				uint num2;
				switch (num)
				{
				case 0:
					goto IL_0051;
				case 1:
					goto IL_00AC;
				case 2:
					goto IL_00AC;
				case 3:
					if (true)
					{
					}
					if (nGlyph >= classRangeRecord.Start)
					{
						num = 6;
						continue;
					}
					goto IL_00F6;
				case 4:
					if (this.ClassFormat == 2)
					{
						num = 5;
						continue;
					}
					return 0;
				case 5:
				{
					ClassDefTable.ClassDefFormat2 classDefFormat = this.ᜀ();
					num2 = 0U;
					num = 2;
					continue;
				}
				case 6:
					num = 10;
					continue;
				case 7:
					return 0;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F6;
					default:
					{
						if (false)
						{
						}
						ClassDefTable.ClassDefFormat2 classDefFormat;
						if (num2 >= (uint)classDefFormat.ClassRangeCount)
						{
							num = 7;
							continue;
						}
						classRangeRecord = classDefFormat.GetClassRangeRecord(num2);
						num = 3;
						continue;
					}
					}
					break;
				case 9:
					goto IL_0079;
				case 10:
					if (nGlyph <= classRangeRecord.End)
					{
						num = 9;
						continue;
					}
					goto IL_00F6;
				}
				if (this.ClassFormat == 1)
				{
					num = 0;
					continue;
				}
				num = 4;
				continue;
				IL_00AC:
				num = 8;
				continue;
				IL_00F6:
				num2 += 1U;
				num = 1;
			}
			IL_0051:
			return this.ᜁ().GetClassValue((uint)nGlyph);
			IL_0079:
			return classRangeRecord.Class;
		}

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x06006DC0 RID: 28096 RVA: 0x005922FC File Offset: 0x005912FC
		public ushort ClassFormat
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
				return this.m_bufTable.GetUshort(this.m_offsetClassDefTable);
			}
		}

		// Token: 0x04005B40 RID: 23360
		protected MBOBuffer m_bufTable;

		// Token: 0x04005B41 RID: 23361
		protected uint m_offsetClassDefTable;

		// Token: 0x02000E90 RID: 3728
		protected class ClassDefFormat1
		{
			// Token: 0x06006DC1 RID: 28097 RVA: 0x00592348 File Offset: 0x00591348
			public ClassDefFormat1(uint offset, MBOBuffer bufTable)
			{
				this.m_offsetClassDefFormat1 = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06006DC2 RID: 28098 RVA: 0x0059236C File Offset: 0x0059136C
			public ushort GetClassValue(uint i)
			{
				switch (0)
				{
				default:
				{
					ushort num;
					for (;;)
					{
						num = 0;
						ushort startGlyph = this.StartGlyph;
						ushort glyphCount = this.GlyphCount;
						if (true)
						{
						}
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (i >= (uint)startGlyph)
								{
									num2 = 3;
									continue;
								}
								return num;
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00AF;
								default:
								{
									if (false)
									{
									}
									uint num3 = i - (uint)startGlyph;
									uint num4 = this.m_offsetClassDefFormat1 + 6U;
									num = this.m_bufTable.GetUshort(num4 + num3 * 2U);
									num2 = 2;
									continue;
								}
								}
								break;
							case 2:
								return num;
							case 3:
								goto IL_00AF;
							case 4:
								if ((ulong)i < (ulong)((long)(startGlyph + glyphCount)))
								{
									num2 = 1;
									continue;
								}
								return num;
							}
							break;
							IL_00AF:
							num2 = 4;
						}
					}
					return num;
				}
				}
			}

			// Token: 0x170009F8 RID: 2552
			// (get) Token: 0x06006DC3 RID: 28099 RVA: 0x0059244C File Offset: 0x0059144C
			public ushort ClassFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetClassDefFormat1);
				}
			}

			// Token: 0x170009F9 RID: 2553
			// (get) Token: 0x06006DC4 RID: 28100 RVA: 0x00592498 File Offset: 0x00591498
			public ushort GlyphCount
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
					return this.m_bufTable.GetUshort(this.m_offsetClassDefFormat1 + 4U);
				}
			}

			// Token: 0x170009FA RID: 2554
			// (get) Token: 0x06006DC5 RID: 28101 RVA: 0x005924E8 File Offset: 0x005914E8
			public ushort StartGlyph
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
					return this.m_bufTable.GetUshort(this.m_offsetClassDefFormat1 + 2U);
				}
			}

			// Token: 0x04005B42 RID: 23362
			protected MBOBuffer m_bufTable;

			// Token: 0x04005B43 RID: 23363
			protected uint m_offsetClassDefFormat1;

			// Token: 0x02000E91 RID: 3729
			public enum FieldOffsets
			{
				// Token: 0x04005B45 RID: 23365
				ClassFormat,
				// Token: 0x04005B46 RID: 23366
				ClassValueArray = 6,
				// Token: 0x04005B47 RID: 23367
				GlyphCount = 4,
				// Token: 0x04005B48 RID: 23368
				StartGlyph = 2
			}
		}

		// Token: 0x02000E92 RID: 3730
		protected class ClassDefFormat2
		{
			// Token: 0x06006DC6 RID: 28102 RVA: 0x00592538 File Offset: 0x00591538
			public ClassDefFormat2(uint offset, MBOBuffer bufTable)
			{
				this.m_offsetClassDefFormat2 = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06006DC7 RID: 28103 RVA: 0x0059255C File Offset: 0x0059155C
			public ClassDefTable.ClassDefFormat2.ClassRangeRecord GetClassRangeRecord(uint i)
			{
				ClassDefTable.ClassDefFormat2.ClassRangeRecord classRangeRecord;
				for (;;)
				{
					classRangeRecord = null;
					if (true)
					{
					}
					int num = 0;
					for (;;)
					{
						switch (num)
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
								if (i < (uint)this.ClassRangeCount)
								{
									num = 2;
									continue;
								}
								return classRangeRecord;
							}
							break;
						case 1:
							return classRangeRecord;
						case 2:
						{
							classRangeRecord = new ClassDefTable.ClassDefFormat2.ClassRangeRecord();
							uint num2 = this.m_offsetClassDefFormat2 + 4U + i * 6U;
							classRangeRecord.Start = this.m_bufTable.GetUshort(num2);
							classRangeRecord.End = this.m_bufTable.GetUshort(num2 + 2U);
							classRangeRecord.Class = this.m_bufTable.GetUshort(num2 + 4U);
							num = 1;
							continue;
						}
						}
						break;
					}
				}
				return classRangeRecord;
			}

			// Token: 0x170009FB RID: 2555
			// (get) Token: 0x06006DC8 RID: 28104 RVA: 0x00592624 File Offset: 0x00591624
			public ushort ClassFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetClassDefFormat2);
				}
			}

			// Token: 0x170009FC RID: 2556
			// (get) Token: 0x06006DC9 RID: 28105 RVA: 0x00592670 File Offset: 0x00591670
			public ushort ClassRangeCount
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
					return this.m_bufTable.GetUshort(this.m_offsetClassDefFormat2 + 2U);
				}
			}

			// Token: 0x04005B49 RID: 23369
			protected MBOBuffer m_bufTable;

			// Token: 0x04005B4A RID: 23370
			protected uint m_offsetClassDefFormat2;

			// Token: 0x02000E93 RID: 3731
			public class ClassRangeRecord
			{
				// Token: 0x04005B4B RID: 23371
				private long \u25D8\u00AB\u00A0\u008E;

				// Token: 0x04005B4C RID: 23372
				private bool[] \u2593\u0099\u00A5\u00AC;

				// Token: 0x04005B4D RID: 23373
				private byte[] \u2609\u0083\u00B0\u0097;

				// Token: 0x04005B4E RID: 23374
				private long \u2460\u0098\u008B\u0085;

				// Token: 0x04005B4F RID: 23375
				public ushort Class;

				// Token: 0x04005B50 RID: 23376
				private long \u2609\u0084\u009E\u008A;

				// Token: 0x04005B51 RID: 23377
				public ushort End;

				// Token: 0x04005B52 RID: 23378
				public ushort Start;
			}

			// Token: 0x02000E94 RID: 3732
			public enum FieldOffsets
			{
				// Token: 0x04005B54 RID: 23380
				ClassFormat,
				// Token: 0x04005B55 RID: 23381
				ClassRangeCount = 2,
				// Token: 0x04005B56 RID: 23382
				ClassRangeRecordArray = 4
			}
		}

		// Token: 0x02000E95 RID: 3733
		public enum FieldOffsets
		{
			// Token: 0x04005B58 RID: 23384
			ClassFormat
		}
	}
}
