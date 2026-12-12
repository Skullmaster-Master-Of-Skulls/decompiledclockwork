using System;
using System.Drawing;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Formatting;
using Spire.Doc.Interface;

namespace Spire.Doc.Fields
{
	// Token: 0x02000514 RID: 1300
	public class Symbol : ParagraphBase, spr\u2297
	{
		/// <summary>
		/// Gets the type of the document object.
		/// </summary>
		/// <value>The type of the document object.</value>
		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06004337 RID: 17207 RVA: 0x003F0230 File Offset: 0x003EF230
		public override DocumentObjectType DocumentObjectType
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
				return DocumentObjectType.Symbol;
			}
		}

		/// <summary>
		/// Gets character format for the symbol.
		/// </summary>
		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06004338 RID: 17208 RVA: 0x003F0270 File Offset: 0x003EF270
		public CharacterFormat CharacterFormat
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
				return this.m_charFormat;
			}
		}

		/// <summary>
		/// Returns or setssymbol font name.
		/// </summary>
		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06004339 RID: 17209 RVA: 0x003F02B4 File Offset: 0x003EF2B4
		// (set) Token: 0x0600433A RID: 17210 RVA: 0x003F02F8 File Offset: 0x003EF2F8
		public string FontName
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
				return this.ᜀ;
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
				this.ᜀ = value;
			}
		}

		/// <summary>
		/// Returns or sets symbol's character code.
		/// </summary>
		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x0600433B RID: 17211 RVA: 0x003F033C File Offset: 0x003EF33C
		// (set) Token: 0x0600433C RID: 17212 RVA: 0x003F0380 File Offset: 0x003EF380
		public byte CharacterCode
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

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x0600433D RID: 17213 RVA: 0x003F03C4 File Offset: 0x003EF3C4
		// (set) Token: 0x0600433E RID: 17214 RVA: 0x003F0408 File Offset: 0x003EF408
		internal byte CharCodeExt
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
				return this.ᜂ;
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
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// Initializing constructor.
		/// </summary>
		// Token: 0x0600433F RID: 17215 RVA: 0x003F044C File Offset: 0x003EF44C
		public Symbol(IDocument doc)
		{
			int num = 3;
			this.ᜀ = ClipboardData.b("㩨ቪl൮Ṱὲ", num);
			base..ctor((Document)doc);
			this.m_charFormat = new CharacterFormat(doc);
			this.m_charFormat.ᜀ(this);
		}

		// Token: 0x06004340 RID: 17216 RVA: 0x003F049C File Offset: 0x003EF49C
		protected override void CreateLayoutInfo()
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
			this.ᜀ = new spr\u22A8();
			this.ᜀ.ᜁ(false);
		}

		// Token: 0x06004341 RID: 17217 RVA: 0x003F04F0 File Offset: 0x003EF4F0
		protected override object CloneImpl()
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
			return (Symbol)base.CloneImpl();
		}

		// Token: 0x06004342 RID: 17218 RVA: 0x003F0538 File Offset: 0x003EF538
		protected override void InitXDLSHolder()
		{
			int num = 0;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			base.InitXDLSHolder();
			base.XDLSHolder.AddElement(ClipboardData.b("եg୩ṫ\u0f6d፯ٱᅳѵ啷ᱹ፻౽\ued7f\ue381\uf083", num), this.m_charFormat);
		}

		// Token: 0x06004343 RID: 17219 RVA: 0x003F05A4 File Offset: 0x003EF5A4
		protected override void WriteXmlAttributes(IXDLSAttributeWriter writer)
		{
			int num = 17;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.WriteXmlAttributes(writer);
			writer.WriteValue(ClipboardData.b("Ͷx\u0b7a\u187c", num), ParagraphItemType.Symbol);
			writer.WriteValue(ClipboardData.b("ㅶᙸᕺॼㅾ\ue080\uee82\ue084", num), this.FontName);
			writer.WriteValue(ClipboardData.b("㑶ᅸ\u1a7a\u0f7c㱾\uee80\ue782\ue084", num), (int)this.CharacterCode);
			writer.WriteValue(ClipboardData.b("㑶ᅸ\u1a7a\u0f7c㱾\uee80\ue782\ue084슆\uf188ﾊ", num), (int)this.CharCodeExt);
		}

		// Token: 0x06004344 RID: 17220 RVA: 0x003F0658 File Offset: 0x003EF658
		protected override void ReadXmlAttributes(IXDLSAttributeReader reader)
		{
			int num = 5;
			for (;;)
			{
				base.ReadXmlAttributes(reader);
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00CE;
						default:
							if (false)
							{
							}
							goto IL_0138;
						}
						break;
					case 1:
						if (reader.HasAttribute(ClipboardData.b("⡪լ\u0e6eͰひ\u1a74፶ᱸ㹺ռ\u0b7e", num)))
						{
							num2 = 2;
							continue;
						}
						return;
					case 2:
						this.CharCodeExt = reader.ReadByte(ClipboardData.b("⡪լ\u0e6eͰひ\u1a74፶ᱸ㹺ռ\u0b7e", num));
						num2 = 8;
						continue;
					case 3:
						goto IL_0071;
					case 4:
						goto IL_00CE;
					case 5:
						if (reader.HasAttribute(ClipboardData.b("⡪լ\u0e6eͰひ\u1a74፶ᱸ", num)))
						{
							num2 = 7;
							continue;
						}
						goto IL_0071;
					case 6:
						if (reader.HasAttribute(ClipboardData.b("\u2d6aɬŮհ㵲ᑴ\u1a76ᱸ", num)))
						{
							num2 = 4;
							continue;
						}
						goto IL_0138;
					case 7:
						this.CharacterCode = reader.ReadByte(ClipboardData.b("⡪լ\u0e6eͰひ\u1a74፶ᱸ", num));
						num2 = 3;
						continue;
					case 8:
						return;
					}
					break;
					IL_0071:
					if (true)
					{
					}
					num2 = 1;
					continue;
					IL_00CE:
					this.FontName = reader.ReadString(ClipboardData.b("\u2d6aɬŮհ㵲ᑴ\u1a76ᱸ", num));
					num2 = 0;
					continue;
					IL_0138:
					num2 = 5;
				}
			}
		}

		// Token: 0x06004345 RID: 17221 RVA: 0x003F07D4 File Offset: 0x003EF7D4
		SizeF spr\u2297.Measure(spr\u19E0 dc)
		{
			string text;
			CharacterFormat characterFormat;
			for (;;)
			{
				text = char.ConvertFromUtf32((int)this.CharacterCode);
				characterFormat = new CharacterFormat(base.Document);
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						characterFormat.ImportContainer(this.CharacterFormat);
						characterFormat.ᜃ(this.CharacterFormat);
						characterFormat.ApplyBase(base.OwnerParagraph.BreakCharacterFormat.BaseFormat);
						characterFormat.FontSize = this.CharacterFormat.FontSize;
						characterFormat.FontName = this.FontName;
						num = 5;
						continue;
					case 1:
						if (this.FontName != this.CharacterFormat.FontName)
						{
							goto IL_00B5;
						}
						goto IL_0126;
					case 2:
						num = 8;
						continue;
					case 3:
						if (!this.CharacterFormat.HasValue(0))
						{
							num = 2;
							continue;
						}
						goto IL_0126;
					case 4:
						if (true)
						{
						}
						num = 1;
						continue;
					case 5:
						if (characterFormat.IsSmallCaps)
						{
							num = 7;
							continue;
						}
						goto IL_006B;
					case 6:
						if (this.CharacterFormat.IsSmallCaps)
						{
							num = 9;
							continue;
						}
						goto IL_01CC;
					case 7:
						goto IL_01C7;
					case 8:
						if (!(this.FontName != string.Empty))
						{
							goto IL_0126;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B5;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					case 9:
						goto IL_014C;
					}
					break;
					IL_00B5:
					num = 0;
					continue;
					IL_0126:
					num = 6;
				}
			}
			IL_006B:
			return dc.ᜁ(text, characterFormat.Font, null);
			IL_014C:
			return dc.ᜀ(text, this.CharacterFormat.Font, null, true);
			IL_01C7:
			return dc.ᜀ(text, characterFormat.Font, null, true);
			IL_01CC:
			return dc.ᜁ(text, this.CharacterFormat.Font, null);
		}

		// Token: 0x06004346 RID: 17222 RVA: 0x003F09C0 File Offset: 0x003EF9C0
		void spr\u1AB8.Draw(spr\u19E0 dc, sprᦰ ltWidget)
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
			dc.ᜀ(this, ltWidget);
		}

		// Token: 0x0400356B RID: 13675
		private bool \u25D9\u009B\u00A5\u0099;

		// Token: 0x0400356C RID: 13676
		private new string ᜀ;

		// Token: 0x0400356D RID: 13677
		private new byte ᜁ;

		// Token: 0x0400356E RID: 13678
		private byte ᜂ;
	}
}
