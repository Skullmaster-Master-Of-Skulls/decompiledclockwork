using System;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Documents.XML;
using Spire.Doc.Interface;

namespace Spire.Doc.Formatting
{
	// Token: 0x02000478 RID: 1144
	public class OverrideLevelFormat : DocumentSerializable
	{
		// Token: 0x06003FEC RID: 16364 RVA: 0x003AF920 File Offset: 0x003AE920
		internal OverrideLevelFormat(Document A_0)
			: base(A_0, null)
		{
			this.ᜃ = new ListLevel(base.Document);
			this.ᜃ.ᜀ(this);
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06003FED RID: 16365 RVA: 0x003AF954 File Offset: 0x003AE954
		// (set) Token: 0x06003FEE RID: 16366 RVA: 0x003AF998 File Offset: 0x003AE998
		internal bool OverrideStartAtValue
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
				this.ᜁ = value;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06003FEF RID: 16367 RVA: 0x003AF9DC File Offset: 0x003AE9DC
		// (set) Token: 0x06003FF0 RID: 16368 RVA: 0x003AFA20 File Offset: 0x003AEA20
		internal bool OverrideFormatting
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
				return this.ᜂ;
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
				this.ᜂ = value;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06003FF1 RID: 16369 RVA: 0x003AFA64 File Offset: 0x003AEA64
		// (set) Token: 0x06003FF2 RID: 16370 RVA: 0x003AFAA8 File Offset: 0x003AEAA8
		internal int StartAt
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
				return this.ᜀ;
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
				this.ᜀ = value;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06003FF3 RID: 16371 RVA: 0x003AFAEC File Offset: 0x003AEAEC
		// (set) Token: 0x06003FF4 RID: 16372 RVA: 0x003AFB30 File Offset: 0x003AEB30
		internal ListLevel OverrideListLevel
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
				return this.ᜃ;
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
				this.ᜃ = value;
			}
		}

		// Token: 0x06003FF5 RID: 16373 RVA: 0x003AFB74 File Offset: 0x003AEB74
		protected override void InitXDLSHolder()
		{
			int num = 14;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.InitXDLSHolder();
			base.XDLSHolder.AddElement(ClipboardData.b("ᡳ፵\u0e77όၻ卽\uef7f\uf481\ue183\uf485慎\ue389\ue88b\ueb8d", num), this.ᜃ);
		}

		// Token: 0x06003FF6 RID: 16374 RVA: 0x003AFBE0 File Offset: 0x003AEBE0
		protected override void WriteXmlAttributes(IXDLSAttributeWriter writer)
		{
			int num = 14;
			for (;;)
			{
				base.WriteXmlAttributes(writer);
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_01C7;
					case 1:
						if (this.ᜄ != 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_016B;
					case 2:
						goto IL_00C2;
					case 3:
						if (this.ᜂ)
						{
							num2 = 7;
							continue;
						}
						goto IL_01C7;
					case 4:
						writer.WriteValue(ClipboardData.b("♳፵୷ό\u0e7bࡽ\ue57f\ue681떃", num), this.ᜄ);
						num2 = 10;
						continue;
					case 5:
						if (this.ᜅ != 0)
						{
							goto IL_017E;
						}
						goto IL_0104;
					case 6:
						writer.WriteValue(ClipboardData.b("㝳ṵ\u1977ᑹ᭻᭽퍿\uf681\ue583\uf485ﲇ쮉\uf88b", num), this.ᜁ);
						writer.WriteValue(ClipboardData.b("❳ɵ\u1977ࡹࡻ㽽\uf47f", num), this.ᜀ);
						num2 = 2;
						continue;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_017E;
						default:
							if (false)
							{
							}
							writer.WriteValue(ClipboardData.b("㝳ṵ\u1977ᑹ᭻᭽왿\ued81\uf683\ueb85\ue987ﺉ", num), this.ᜂ);
							num2 = 0;
							continue;
						}
						break;
					case 8:
						if (this.ᜁ)
						{
							num2 = 6;
							continue;
						}
						goto IL_00C2;
					case 9:
						writer.WriteValue(ClipboardData.b("♳፵୷ό\u0e7bࡽ\ue57f\ue681랃", num), this.ᜆ);
						num2 = 12;
						continue;
					case 10:
						goto IL_016B;
					case 11:
						writer.WriteValue(ClipboardData.b("♳፵୷ό\u0e7bࡽ\ue57f\ue681뚃", num), this.ᜅ);
						num2 = 13;
						continue;
					case 12:
						goto IL_01B3;
					case 13:
						goto IL_0104;
					case 14:
						if (this.ᜆ != 0)
						{
							num2 = 9;
							continue;
						}
						return;
					}
					break;
					IL_00C2:
					num2 = 3;
					continue;
					IL_0104:
					num2 = 14;
					continue;
					IL_016B:
					num2 = 5;
					continue;
					IL_017E:
					num2 = 11;
					continue;
					IL_01C7:
					num2 = 1;
				}
			}
			IL_01B3:
			if (true)
			{
			}
		}

		// Token: 0x06003FF7 RID: 16375 RVA: 0x003AFE00 File Offset: 0x003AEE00
		protected override void ReadXmlAttributes(IXDLSAttributeReader reader)
		{
			int num = 17;
			for (;;)
			{
				if (true)
				{
				}
				base.ReadXmlAttributes(reader);
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00F8;
					case 1:
						this.ᜁ = reader.ReadBoolean(ClipboardData.b("㑶ᅸ\u1a7a፼\u187e\ue480킂\uf184\ue686ﮈﾊ첌ﮎ", num));
						num2 = 4;
						continue;
					case 2:
						if (reader.HasAttribute(ClipboardData.b("㑶ᅸ\u1a7a፼\u187e\ue480얂\uea84\uf586\ue488\uea8a歷", num)))
						{
							num2 = 9;
							continue;
						}
						goto IL_00F8;
					case 3:
						if (reader.HasAttribute(ClipboardData.b("╶ᱸࡺ\u187cൾ\uf780\ue682\ue184떆", num)))
						{
							num2 = 10;
							continue;
						}
						goto IL_012C;
					case 4:
						goto IL_0260;
					case 5:
						if (reader.HasAttribute(ClipboardData.b("⑶൸\u1a7a\u0f7c\u0b7e삀\uf782", num)))
						{
							num2 = 8;
							continue;
						}
						goto IL_00C7;
					case 6:
						goto IL_012C;
					case 7:
						if (reader.HasAttribute(ClipboardData.b("㑶ᅸ\u1a7a፼\u187e\ue480킂\uf184\ue686ﮈﾊ첌ﮎ", num)))
						{
							num2 = 1;
							continue;
						}
						goto IL_0260;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0187;
						default:
							if (false)
							{
							}
							this.ᜀ = reader.ReadInt(ClipboardData.b("⑶൸\u1a7a\u0f7c\u0b7e삀\uf782", num));
							num2 = 12;
							continue;
						}
						break;
					case 9:
						this.ᜂ = reader.ReadBoolean(ClipboardData.b("㑶ᅸ\u1a7a፼\u187e\ue480얂\uea84\uf586\ue488\uea8a歷", num));
						num2 = 0;
						continue;
					case 10:
						goto IL_0187;
					case 11:
						this.ᜄ = reader.ReadInt(ClipboardData.b("╶ᱸࡺ\u187cൾ\uf780\ue682\ue184뚆", num));
						num2 = 17;
						continue;
					case 12:
						goto IL_00C7;
					case 13:
						if (reader.HasAttribute(ClipboardData.b("╶ᱸࡺ\u187cൾ\uf780\ue682\ue184뒆", num)))
						{
							num2 = 15;
							continue;
						}
						return;
					case 14:
						if (reader.HasAttribute(ClipboardData.b("╶ᱸࡺ\u187cൾ\uf780\ue682\ue184뚆", num)))
						{
							num2 = 11;
							continue;
						}
						goto IL_0096;
					case 15:
						this.ᜆ = reader.ReadInt(ClipboardData.b("╶ᱸࡺ\u187cൾ\uf780\ue682\ue184뒆", num));
						num2 = 16;
						continue;
					case 16:
						return;
					case 17:
						goto IL_0096;
					}
					break;
					IL_0096:
					num2 = 3;
					continue;
					IL_00C7:
					num2 = 14;
					continue;
					IL_00F8:
					num2 = 7;
					continue;
					IL_012C:
					num2 = 13;
					continue;
					IL_0187:
					this.ᜅ = reader.ReadInt(ClipboardData.b("╶ᱸࡺ\u187cൾ\uf780\ue682\ue184떆", num));
					num2 = 6;
					continue;
					IL_0260:
					num2 = 5;
				}
			}
		}

		// Token: 0x06003FF8 RID: 16376 RVA: 0x003B00C0 File Offset: 0x003AF0C0
		protected override object CloneImpl()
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
			OverrideLevelFormat overrideLevelFormat = (OverrideLevelFormat)base.CloneImpl();
			overrideLevelFormat.OverrideListLevel = this.OverrideListLevel.Clone();
			return overrideLevelFormat;
		}

		// Token: 0x06003FF9 RID: 16377 RVA: 0x003B011C File Offset: 0x003AF11C
		internal void ᜁ()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0036;
					default:
						if (false)
						{
						}
						this.ᜃ.ᜁ();
						this.ᜃ = null;
						num = 2;
						continue;
					}
					break;
				case 2:
					return;
				}
				goto IL_0026;
				IL_0036:
				num = 1;
				continue;
				IL_0026:
				if (true)
				{
				}
				if (this.ᜃ != null)
				{
					goto IL_0036;
				}
				break;
			}
		}

		// Token: 0x04002E4A RID: 11850
		private new int ᜀ;

		// Token: 0x04002E4B RID: 11851
		private byte[] \u2460\u0092\u0085\u00A0;

		// Token: 0x04002E4C RID: 11852
		private bool ᜁ;

		// Token: 0x04002E4D RID: 11853
		private float[] \u25D8\u0096\u009D\u00A0;

		// Token: 0x04002E4E RID: 11854
		private byte[] \u2609\u008C\u008A\u009D;

		// Token: 0x04002E4F RID: 11855
		private bool ᜂ;

		// Token: 0x04002E50 RID: 11856
		private bool \u25D9\u0099ª\u00A8;

		// Token: 0x04002E51 RID: 11857
		private float[] \u25D8\u00A1\u008A\u0081;

		// Token: 0x04002E52 RID: 11858
		private ListLevel ᜃ;

		// Token: 0x04002E53 RID: 11859
		internal int ᜄ;

		// Token: 0x04002E54 RID: 11860
		internal int ᜅ;

		// Token: 0x04002E55 RID: 11861
		private string \u25D9\u0092\u0081\u008E;

		// Token: 0x04002E56 RID: 11862
		internal int ᜆ;
	}
}
