using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000261 RID: 609
	public class Table_maxp : OpenTypeTable
	{
		// Token: 0x06001010 RID: 4112 RVA: 0x000E5E4C File Offset: 0x000E4E4C
		public Table_maxp(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x000E5E64 File Offset: 0x000E4E64
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 2;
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
						this.m_cache = new Table_maxp.maxp_cache(this);
						num = 1;
						continue;
					}
					break;
				case 1:
					goto IL_0070;
				}
				IL_0026:
				if (true)
				{
				}
				if (this.m_cache == null)
				{
					num = 0;
					continue;
				}
				break;
				goto IL_0026;
			}
			IL_0070:
			return this.m_cache;
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06001012 RID: 4114 RVA: 0x000E5EEC File Offset: 0x000E4EEC
		public ushort maxComponentDepth
		{
			get
			{
				if (this.TableVersionNumber.GetUint() == 65536U)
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
						return this.m_bufTable.GetUshort(30U);
					}
				}
				if (true)
				{
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x000E5F54 File Offset: 0x000E4F54
		public ushort maxComponentElements
		{
			get
			{
				if (this.TableVersionNumber.GetUint() == 65536U)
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
						return this.m_bufTable.GetUshort(28U);
					}
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06001014 RID: 4116 RVA: 0x000E5FBC File Offset: 0x000E4FBC
		public ushort maxCompositeContours
		{
			get
			{
				if (this.TableVersionNumber.GetUint() == 65536U)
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
						return this.m_bufTable.GetUshort(12U);
					}
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x000E6024 File Offset: 0x000E5024
		public ushort maxCompositePoints
		{
			get
			{
				if (this.TableVersionNumber.GetUint() == 65536U)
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
						return this.m_bufTable.GetUshort(10U);
					}
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06001016 RID: 4118 RVA: 0x000E608C File Offset: 0x000E508C
		public ushort maxContours
		{
			get
			{
				if (this.TableVersionNumber.GetUint() == 65536U)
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
						return this.m_bufTable.GetUshort(8U);
					}
				}
				if (true)
				{
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06001017 RID: 4119 RVA: 0x000E60F0 File Offset: 0x000E50F0
		public ushort maxFunctionDefs
		{
			get
			{
				if (this.TableVersionNumber.GetUint() == 65536U)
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
						return this.m_bufTable.GetUshort(20U);
					}
				}
				if (true)
				{
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06001018 RID: 4120 RVA: 0x000E6158 File Offset: 0x000E5158
		public ushort maxInstructionDefs
		{
			get
			{
				if (this.TableVersionNumber.GetUint() == 65536U)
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
						return this.m_bufTable.GetUshort(22U);
					}
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06001019 RID: 4121 RVA: 0x000E61C0 File Offset: 0x000E51C0
		public ushort maxPoints
		{
			get
			{
				if (this.TableVersionNumber.GetUint() == 65536U)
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
						return this.m_bufTable.GetUshort(6U);
					}
				}
				if (true)
				{
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x0600101A RID: 4122 RVA: 0x000E6224 File Offset: 0x000E5224
		public ushort maxSizeOfInstructions
		{
			get
			{
				if (this.TableVersionNumber.GetUint() == 65536U)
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
						return this.m_bufTable.GetUshort(26U);
					}
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x0600101B RID: 4123 RVA: 0x000E628C File Offset: 0x000E528C
		public ushort maxStackElements
		{
			get
			{
				if (true)
				{
				}
				if (this.TableVersionNumber.GetUint() == 65536U)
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
						return this.m_bufTable.GetUshort(24U);
					}
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x0600101C RID: 4124 RVA: 0x000E62F4 File Offset: 0x000E52F4
		public ushort maxStorage
		{
			get
			{
				if (this.TableVersionNumber.GetUint() == 65536U)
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
						return this.m_bufTable.GetUshort(18U);
					}
				}
				if (true)
				{
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x000E635C File Offset: 0x000E535C
		public ushort maxTwilightPoints
		{
			get
			{
				if (this.TableVersionNumber.GetUint() == 65536U)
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
						return this.m_bufTable.GetUshort(16U);
					}
				}
				if (true)
				{
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x0600101E RID: 4126 RVA: 0x000E63C4 File Offset: 0x000E53C4
		public ushort maxZones
		{
			get
			{
				if (this.TableVersionNumber.GetUint() == 65536U)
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
						return this.m_bufTable.GetUshort(14U);
					}
				}
				if (true)
				{
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x000E642C File Offset: 0x000E542C
		public ushort NumGlyphs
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
				return this.m_bufTable.GetUshort(4U);
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06001020 RID: 4128 RVA: 0x000E6474 File Offset: 0x000E5474
		public OTFixed TableVersionNumber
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
				return this.m_bufTable.GetFixed(0U);
			}
		}

		// Token: 0x02000262 RID: 610
		public enum FieldOffsets
		{
			// Token: 0x04001083 RID: 4227
			maxComponentDepth = 30,
			// Token: 0x04001084 RID: 4228
			maxComponentElements = 28,
			// Token: 0x04001085 RID: 4229
			maxCompositeContours = 12,
			// Token: 0x04001086 RID: 4230
			maxCompositePoints = 10,
			// Token: 0x04001087 RID: 4231
			maxContours = 8,
			// Token: 0x04001088 RID: 4232
			maxFunctionDefs = 20,
			// Token: 0x04001089 RID: 4233
			maxInstructionDefs = 22,
			// Token: 0x0400108A RID: 4234
			maxPoints = 6,
			// Token: 0x0400108B RID: 4235
			maxSizeOfInstructions = 26,
			// Token: 0x0400108C RID: 4236
			maxStackElements = 24,
			// Token: 0x0400108D RID: 4237
			maxStorage = 18,
			// Token: 0x0400108E RID: 4238
			maxTwilightPoints = 16,
			// Token: 0x0400108F RID: 4239
			maxZones = 14,
			// Token: 0x04001090 RID: 4240
			NumGlyphs = 4,
			// Token: 0x04001091 RID: 4241
			TableVersionNumber = 0
		}

		// Token: 0x02000263 RID: 611
		public class maxp_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06001021 RID: 4129 RVA: 0x000E64BC File Offset: 0x000E54BC
			public maxp_cache(Table_maxp OwnerTable)
			{
				this.m_TableVersionNumber = OwnerTable.TableVersionNumber;
				this.m_NumGlyphs = OwnerTable.NumGlyphs;
				if (this.m_TableVersionNumber.GetUint() == 65536U)
				{
					this.m_maxPoints = OwnerTable.maxPoints;
					this.m_maxContours = OwnerTable.maxContours;
					this.m_maxCompositePoints = OwnerTable.maxCompositePoints;
					this.m_maxCompositeContours = OwnerTable.maxCompositeContours;
					this.m_maxZones = OwnerTable.maxZones;
					this.m_maxTwilightPoints = OwnerTable.maxTwilightPoints;
					this.m_maxStorage = OwnerTable.maxStorage;
					this.m_maxFunctionDefs = OwnerTable.maxFunctionDefs;
					this.m_maxInstructionDefs = OwnerTable.maxInstructionDefs;
					this.m_maxStackElements = OwnerTable.maxStackElements;
					this.m_maxSizeOfInstructions = OwnerTable.maxSizeOfInstructions;
					this.m_maxComponentElements = OwnerTable.maxComponentElements;
					this.m_maxComponentDepth = OwnerTable.maxComponentDepth;
				}
			}

			// Token: 0x06001022 RID: 4130 RVA: 0x000E659C File Offset: 0x000E559C
			public override OpenTypeTable GenerateTable()
			{
				int num = 16;
				MBOBuffer mbobuffer;
				for (;;)
				{
					IL_0009:
					int num2 = 2;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							switch (num2)
							{
							case 0:
								goto IL_0148;
							case 1:
								goto IL_0176;
							case 3:
								mbobuffer = new MBOBuffer(6U);
								mbobuffer.SetFixed(this.m_TableVersionNumber, 0U);
								mbobuffer.SetUshort(this.m_NumGlyphs, 4U);
								num2 = 1;
								continue;
							}
							if (this.m_TableVersionNumber.GetUint() == 0U)
							{
								num2 = 3;
							}
							else
							{
								mbobuffer = new MBOBuffer(32U);
								mbobuffer.SetFixed(this.m_TableVersionNumber, 0U);
								mbobuffer.SetUshort(this.m_NumGlyphs, 4U);
								mbobuffer.SetUshort(this.m_maxPoints, 6U);
								mbobuffer.SetUshort(this.m_maxContours, 8U);
								mbobuffer.SetUshort(this.m_maxCompositePoints, 10U);
								mbobuffer.SetUshort(this.m_maxCompositeContours, 12U);
								mbobuffer.SetUshort(this.m_maxZones, 14U);
								mbobuffer.SetUshort(this.m_maxTwilightPoints, 16U);
								mbobuffer.SetUshort(this.m_maxStorage, 18U);
								mbobuffer.SetUshort(this.m_maxFunctionDefs, 20U);
								mbobuffer.SetUshort(this.m_maxInstructionDefs, 22U);
								mbobuffer.SetUshort(this.m_maxStackElements, 24U);
								mbobuffer.SetUshort(this.m_maxSizeOfInstructions, 26U);
								mbobuffer.SetUshort(this.m_maxComponentElements, 28U);
								mbobuffer.SetUshort(this.m_maxComponentDepth, 30U);
								num2 = 0;
							}
							break;
						}
					}
				}
				IL_0148:
				IL_0176:
				return new Table_maxp(PdfNamedAction.b("\ue38d\uf18f\uea91\ue493", num), mbobuffer);
			}

			// Token: 0x17000536 RID: 1334
			// (get) Token: 0x06001023 RID: 4131 RVA: 0x000E6748 File Offset: 0x000E5748
			// (set) Token: 0x06001024 RID: 4132 RVA: 0x000E67A4 File Offset: 0x000E57A4
			public ushort maxComponentDepth
			{
				get
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							return this.m_maxComponentDepth;
						}
					}
					if (true)
					{
					}
					throw new InvalidOperationException();
				}
				set
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							this.m_maxComponentDepth = value;
							this.m_bDirty = true;
							return;
						}
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x17000537 RID: 1335
			// (get) Token: 0x06001025 RID: 4133 RVA: 0x000E6808 File Offset: 0x000E5808
			// (set) Token: 0x06001026 RID: 4134 RVA: 0x000E6864 File Offset: 0x000E5864
			public ushort maxComponentElements
			{
				get
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							return this.m_maxComponentElements;
						}
					}
					throw new InvalidOperationException();
				}
				set
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							this.m_maxComponentElements = value;
							this.m_bDirty = true;
							return;
						}
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x17000538 RID: 1336
			// (get) Token: 0x06001027 RID: 4135 RVA: 0x000E68C8 File Offset: 0x000E58C8
			// (set) Token: 0x06001028 RID: 4136 RVA: 0x000E6924 File Offset: 0x000E5924
			public ushort maxCompositeContours
			{
				get
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							return this.m_maxCompositeContours;
						}
					}
					if (true)
					{
					}
					throw new InvalidOperationException();
				}
				set
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							this.m_maxCompositeContours = value;
							this.m_bDirty = true;
							return;
						}
					}
					if (true)
					{
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x17000539 RID: 1337
			// (get) Token: 0x06001029 RID: 4137 RVA: 0x000E6988 File Offset: 0x000E5988
			// (set) Token: 0x0600102A RID: 4138 RVA: 0x000E69E4 File Offset: 0x000E59E4
			public ushort maxCompositePoints
			{
				get
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							return this.m_maxCompositePoints;
						}
					}
					throw new InvalidOperationException();
				}
				set
				{
					if (this.m_TableVersionNumber.GetUint() != 65536U)
					{
						if (true)
						{
						}
					}
					else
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
							this.m_maxCompositePoints = value;
							this.m_bDirty = true;
							return;
						}
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x1700053A RID: 1338
			// (get) Token: 0x0600102B RID: 4139 RVA: 0x000E6A48 File Offset: 0x000E5A48
			// (set) Token: 0x0600102C RID: 4140 RVA: 0x000E6AA4 File Offset: 0x000E5AA4
			public ushort maxContours
			{
				get
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							return this.m_maxContours;
						}
					}
					throw new InvalidOperationException();
				}
				set
				{
					if (true)
					{
					}
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							this.m_maxContours = value;
							this.m_bDirty = true;
							return;
						}
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x1700053B RID: 1339
			// (get) Token: 0x0600102D RID: 4141 RVA: 0x000E6B08 File Offset: 0x000E5B08
			// (set) Token: 0x0600102E RID: 4142 RVA: 0x000E6B64 File Offset: 0x000E5B64
			public ushort maxFunctionDefs
			{
				get
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							return this.m_maxFunctionDefs;
						}
					}
					if (true)
					{
					}
					throw new InvalidOperationException();
				}
				set
				{
					if (this.m_TableVersionNumber.GetUint() != 65536U)
					{
						if (true)
						{
						}
					}
					else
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
							this.m_maxFunctionDefs = value;
							this.m_bDirty = true;
							return;
						}
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x1700053C RID: 1340
			// (get) Token: 0x0600102F RID: 4143 RVA: 0x000E6BC8 File Offset: 0x000E5BC8
			// (set) Token: 0x06001030 RID: 4144 RVA: 0x000E6C24 File Offset: 0x000E5C24
			public ushort maxInstructionDefs
			{
				get
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							return this.m_maxInstructionDefs;
						}
					}
					if (true)
					{
					}
					throw new InvalidOperationException();
				}
				set
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							this.m_maxInstructionDefs = value;
							this.m_bDirty = true;
							return;
						}
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x1700053D RID: 1341
			// (get) Token: 0x06001031 RID: 4145 RVA: 0x000E6C88 File Offset: 0x000E5C88
			// (set) Token: 0x06001032 RID: 4146 RVA: 0x000E6CE4 File Offset: 0x000E5CE4
			public ushort maxPoints
			{
				get
				{
					if (true)
					{
					}
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							return this.m_maxPoints;
						}
					}
					throw new InvalidOperationException();
				}
				set
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							this.m_maxPoints = value;
							this.m_bDirty = true;
							return;
						}
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x1700053E RID: 1342
			// (get) Token: 0x06001033 RID: 4147 RVA: 0x000E6D48 File Offset: 0x000E5D48
			// (set) Token: 0x06001034 RID: 4148 RVA: 0x000E6DA4 File Offset: 0x000E5DA4
			public ushort maxSizeOfInstructions
			{
				get
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							return this.m_maxSizeOfInstructions;
						}
					}
					if (true)
					{
					}
					throw new InvalidOperationException();
				}
				set
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							this.m_maxSizeOfInstructions = value;
							this.m_bDirty = true;
							return;
						}
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x1700053F RID: 1343
			// (get) Token: 0x06001035 RID: 4149 RVA: 0x000E6E08 File Offset: 0x000E5E08
			// (set) Token: 0x06001036 RID: 4150 RVA: 0x000E6E64 File Offset: 0x000E5E64
			public ushort maxStackElements
			{
				get
				{
					if (this.m_TableVersionNumber.GetUint() != 65536U)
					{
						if (true)
						{
						}
					}
					else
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
							return this.m_maxStackElements;
						}
					}
					throw new InvalidOperationException();
				}
				set
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							this.m_maxStackElements = value;
							this.m_bDirty = true;
							return;
						}
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x17000540 RID: 1344
			// (get) Token: 0x06001037 RID: 4151 RVA: 0x000E6EC8 File Offset: 0x000E5EC8
			// (set) Token: 0x06001038 RID: 4152 RVA: 0x000E6F24 File Offset: 0x000E5F24
			public ushort maxStorage
			{
				get
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							return this.m_maxStorage;
						}
					}
					throw new InvalidOperationException();
				}
				set
				{
					if (true)
					{
					}
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							this.m_maxStorage = value;
							this.m_bDirty = true;
							return;
						}
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x17000541 RID: 1345
			// (get) Token: 0x06001039 RID: 4153 RVA: 0x000E6F88 File Offset: 0x000E5F88
			// (set) Token: 0x0600103A RID: 4154 RVA: 0x000E6FE4 File Offset: 0x000E5FE4
			public ushort maxTwilightPoints
			{
				get
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							return this.m_maxTwilightPoints;
						}
					}
					throw new InvalidOperationException();
				}
				set
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							this.m_maxTwilightPoints = value;
							this.m_bDirty = true;
							return;
						}
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x17000542 RID: 1346
			// (get) Token: 0x0600103B RID: 4155 RVA: 0x000E7048 File Offset: 0x000E6048
			// (set) Token: 0x0600103C RID: 4156 RVA: 0x000E70A4 File Offset: 0x000E60A4
			public ushort maxZones
			{
				get
				{
					if (this.m_TableVersionNumber.GetUint() == 65536U)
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
							return this.m_maxZones;
						}
					}
					throw new InvalidOperationException();
				}
				set
				{
					if (this.m_TableVersionNumber.GetUint() != 65536U)
					{
						if (true)
						{
						}
					}
					else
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
							this.m_maxZones = value;
							this.m_bDirty = true;
							return;
						}
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x17000543 RID: 1347
			// (get) Token: 0x0600103D RID: 4157 RVA: 0x000E7108 File Offset: 0x000E6108
			// (set) Token: 0x0600103E RID: 4158 RVA: 0x000E714C File Offset: 0x000E614C
			public ushort NumGlyphs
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
					return this.m_NumGlyphs;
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
					this.m_NumGlyphs = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x17000544 RID: 1348
			// (get) Token: 0x0600103F RID: 4159 RVA: 0x000E7198 File Offset: 0x000E6198
			// (set) Token: 0x06001040 RID: 4160 RVA: 0x000E71DC File Offset: 0x000E61DC
			public OTFixed TableVersionNumber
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
					return this.m_TableVersionNumber;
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
					this.m_TableVersionNumber = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x04001092 RID: 4242
			protected ushort m_maxComponentDepth;

			// Token: 0x04001093 RID: 4243
			private long[] \u25D9\u0086\u0097\u0086;

			// Token: 0x04001094 RID: 4244
			protected ushort m_maxComponentElements;

			// Token: 0x04001095 RID: 4245
			protected ushort m_maxCompositeContours;

			// Token: 0x04001096 RID: 4246
			protected ushort m_maxCompositePoints;

			// Token: 0x04001097 RID: 4247
			protected ushort m_maxContours;

			// Token: 0x04001098 RID: 4248
			protected ushort m_maxFunctionDefs;

			// Token: 0x04001099 RID: 4249
			protected ushort m_maxInstructionDefs;

			// Token: 0x0400109A RID: 4250
			protected ushort m_maxPoints;

			// Token: 0x0400109B RID: 4251
			protected ushort m_maxSizeOfInstructions;

			// Token: 0x0400109C RID: 4252
			protected ushort m_maxStackElements;

			// Token: 0x0400109D RID: 4253
			protected ushort m_maxStorage;

			// Token: 0x0400109E RID: 4254
			protected ushort m_maxTwilightPoints;

			// Token: 0x0400109F RID: 4255
			protected ushort m_maxZones;

			// Token: 0x040010A0 RID: 4256
			protected ushort m_NumGlyphs;

			// Token: 0x040010A1 RID: 4257
			private float[] \u25D9\u00AB\u00A2\u00A0;

			// Token: 0x040010A2 RID: 4258
			protected OTFixed m_TableVersionNumber;
		}
	}
}
