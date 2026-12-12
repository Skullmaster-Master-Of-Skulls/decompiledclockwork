using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Spire.CompoundFile.Doc;
using Spire.Doc.Interface;

namespace Spire.Doc.Fields
{
	// Token: 0x02000523 RID: 1315
	public class IfField : Field
	{
		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06004507 RID: 17671 RVA: 0x00405440 File Offset: 0x00404440
		internal spr\u23E3 Expression1
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_007B;
					case 1:
						goto IL_005A;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005A;
						}
						if (false)
						{
						}
						if (true)
						{
						}
						break;
					}
					if (this.ᜅ == null)
					{
						num = 1;
						continue;
					}
					break;
					IL_005A:
					this.ᜁ();
					this.ᜅ = new spr\u23E3(this.ᜀ);
					num = 0;
				}
				IL_007B:
				return this.ᜅ;
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06004508 RID: 17672 RVA: 0x004054D0 File Offset: 0x004044D0
		internal spr\u23E3 Expression2
		{
			get
			{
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
							goto IL_005A;
						}
						if (false)
						{
						}
						if (true)
						{
						}
						break;
					case 1:
						goto IL_005A;
					case 2:
						goto IL_007B;
					}
					if (this.ᜆ == null)
					{
						num = 1;
						continue;
					}
					break;
					IL_005A:
					this.ᜁ();
					this.ᜆ = new spr\u23E3(this.ᜁ);
					num = 2;
				}
				IL_007B:
				return this.ᜆ;
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06004509 RID: 17673 RVA: 0x00405560 File Offset: 0x00404560
		internal spr\u23E3 TrueTextField
		{
			get
			{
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
							goto IL_0052;
						}
						if (false)
						{
						}
						break;
					case 1:
						goto IL_007B;
					case 2:
						goto IL_0052;
					}
					if (this.ᜇ == null)
					{
						num = 2;
						continue;
					}
					break;
					IL_0052:
					this.ᜁ();
					this.ᜇ = new spr\u23E3(this.ᜃ);
					if (true)
					{
					}
					num = 1;
				}
				IL_007B:
				return this.ᜇ;
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x0600450A RID: 17674 RVA: 0x004055F0 File Offset: 0x004045F0
		internal spr\u23E3 FalseTextField
		{
			get
			{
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
							goto IL_0052;
						}
						if (false)
						{
						}
						break;
					case 1:
						goto IL_0052;
					case 2:
						goto IL_007B;
					}
					if (this.ᜈ == null)
					{
						num = 1;
						continue;
					}
					break;
					IL_0052:
					this.ᜁ();
					this.ᜈ = new spr\u23E3(this.ᜄ);
					if (true)
					{
					}
					num = 2;
				}
				IL_007B:
				return this.ᜈ;
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x0600450B RID: 17675 RVA: 0x00405680 File Offset: 0x00404680
		private Regex OperatorExpression
		{
			get
			{
				int num = 13;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0086;
					case 1:
						goto IL_005B;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005B;
						}
						if (false)
						{
						}
						break;
					}
					if (this.ᜉ == null)
					{
						num2 = 1;
						continue;
					}
					break;
					IL_005B:
					if (true)
					{
					}
					this.ᜉ = new Regex(ClipboardData.b("孲\u2e74䭶䝸䙺⁼呾\ua880", num));
					num2 = 0;
				}
				IL_0086:
				return this.ᜉ;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x0600450C RID: 17676 RVA: 0x0040571C File Offset: 0x0040471C
		private Regex FieldExpression
		{
			get
			{
				int num = 8;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0086;
					case 1:
						goto IL_0063;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0063;
						}
						if (false)
						{
						}
						if (true)
						{
						}
						break;
					}
					if (this.ᜊ == null)
					{
						num2 = 1;
						continue;
					}
					break;
					IL_0063:
					this.ᜊ = new Regex(ClipboardData.b("㉭\u036f奱噳䥵偷ⅹ≻屽\udd7f\ua881궃ꒅ", num));
					num2 = 0;
				}
				IL_0086:
				return this.ᜊ;
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x0600450D RID: 17677 RVA: 0x004057B8 File Offset: 0x004047B8
		internal List<spr\u23E3> MergeFields
		{
			get
			{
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
							goto IL_005A;
						}
						if (false)
						{
						}
						if (true)
						{
						}
						break;
					case 1:
						goto IL_0075;
					case 2:
						goto IL_005A;
					}
					if (this.ᜋ == null)
					{
						num = 2;
						continue;
					}
					break;
					IL_005A:
					this.ᜋ = new List<spr\u23E3>();
					this.ᜅ();
					num = 1;
				}
				IL_0075:
				return this.ᜋ;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Spire.Doc.Fields.IfField" /> class.
		/// </summary>
		// Token: 0x0600450E RID: 17678 RVA: 0x00405844 File Offset: 0x00404844
		public IfField(IDocument doc)
			: base(doc)
		{
		}

		// Token: 0x0600450F RID: 17679 RVA: 0x00405858 File Offset: 0x00404858
		protected internal override void ParseFieldCode(string fieldCode)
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
			this.UpdateFieldCode(fieldCode);
		}

		// Token: 0x06004510 RID: 17680 RVA: 0x0040589C File Offset: 0x0040489C
		protected internal override void UpdateFieldCode(string fieldCode)
		{
			int num = 2;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			char[] array = new char[] { '\\' };
			string[] array2 = fieldCode.Split(array);
			base.ParseFieldFormat(array2);
			this.m_fieldValue = array2[0].Replace(ClipboardData.b("ⅧⱩ", num), string.Empty);
		}

		// Token: 0x06004511 RID: 17681 RVA: 0x00405920 File Offset: 0x00404920
		private new void ᜁ()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0040;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					this.ᜀ();
					if (true)
					{
					}
					num = 0;
					continue;
				}
				goto IL_0038;
				IL_0040:
				num = 2;
				continue;
				IL_0038:
				if (this.ᜀ == null)
				{
					goto IL_0040;
				}
				break;
			}
		}

		// Token: 0x06004512 RID: 17682 RVA: 0x0040599C File Offset: 0x0040499C
		private new void ᜀ()
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				int num2 = 3;
				MatchCollection matchCollection;
				string text;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_011F;
					case 1:
						num2 = 5;
						continue;
					case 2:
						if (matchCollection.Count != 3)
						{
							num2 = 4;
							continue;
						}
						goto IL_016C;
					case 3:
						IL_0028:
						break;
					case 4:
						return;
					case 5:
					{
						if (this.m_fieldValue == string.Empty)
						{
							num2 = 0;
							continue;
						}
						Match match = this.OperatorExpression.Match(this.m_fieldValue);
						this.ᜂ = match.Groups[0].Value;
						int num3 = match.Index;
						this.ᜀ = this.m_fieldValue.Substring(0, num3).Replace(ClipboardData.b("\u2068\u2d6a", num), string.Empty);
						num3 += this.ᜂ.Length;
						text = this.m_fieldValue.Substring(num3, this.m_fieldValue.Length - num3);
						matchCollection = this.FieldExpression.Matches(text);
						num2 = 2;
						continue;
					}
					}
					if (this.m_fieldValue != null)
					{
						num2 = 1;
						continue;
					}
					IL_011F:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0028;
					default:
						goto IL_0135;
					}
				}
				return;
				IL_0135:
				if (false)
				{
				}
				return;
				IL_016C:
				int num4 = matchCollection[0].Index;
				int num5 = matchCollection[1].Index;
				this.ᜁ = text.Substring(num4, num5 - num4);
				num4 = matchCollection[1].Index;
				num5 = matchCollection[2].Index;
				this.ᜃ = text.Substring(num4, num5 - num4);
				num4 = num5;
				this.ᜄ = text.Substring(num4, text.Length - num4);
				return;
			}
			}
		}

		// Token: 0x06004513 RID: 17683 RVA: 0x00405B90 File Offset: 0x00404B90
		internal void ᜇ()
		{
			int num = 15;
			for (;;)
			{
				string text = ClipboardData.b("啴", num);
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.ᜅ != null)
						{
							num2 = 18;
							continue;
						}
						goto IL_0294;
					case 1:
						if (this.ᜀ != null)
						{
							num2 = 26;
							continue;
						}
						return;
					case 2:
						return;
					case 3:
						if (this.ᜃ != null)
						{
							num2 = 6;
							continue;
						}
						return;
					case 4:
						goto IL_00FC;
					case 5:
						num2 = 22;
						continue;
					case 6:
						num2 = 12;
						continue;
					case 7:
						this.ᜀ = ClipboardData.b("坴", num) + this.ᜅ.ᜃ() + ClipboardData.b("坴", num) + text;
						num2 = 16;
						continue;
					case 8:
						this.ᜃ = ClipboardData.b("坴", num) + this.ᜇ.ᜃ() + ClipboardData.b("坴", num) + text;
						num2 = 4;
						continue;
					case 9:
						goto IL_00BA;
					case 10:
						if (this.ᜇ.ᜃ() != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_00FC;
					case 11:
						if (this.ᜁ != null)
						{
							num2 = 21;
							continue;
						}
						return;
					case 12:
						if (this.ᜄ != null)
						{
							num2 = 25;
							continue;
						}
						return;
					case 13:
						IL_0107:
						if (this.ᜈ != null)
						{
							num2 = 24;
							continue;
						}
						goto IL_00BA;
					case 14:
						if (this.ᜆ != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_0303;
					case 15:
						this.ᜁ = ClipboardData.b("坴", num) + this.ᜆ.ᜃ() + ClipboardData.b("坴", num) + text;
						num2 = 27;
						continue;
					case 16:
						goto IL_0294;
					case 17:
						num2 = 10;
						continue;
					case 18:
						num2 = 28;
						continue;
					case 19:
						if (this.ᜈ.ᜃ() != null)
						{
							num2 = 23;
							continue;
						}
						goto IL_00BA;
					case 20:
						if (this.ᜇ != null)
						{
							num2 = 17;
							continue;
						}
						goto IL_00FC;
					case 21:
						if (true)
						{
						}
						num2 = 3;
						continue;
					case 22:
						if (this.ᜆ.ᜃ() != null)
						{
							num2 = 15;
							continue;
						}
						goto IL_0303;
					case 23:
						this.ᜄ = ClipboardData.b("坴", num) + this.ᜈ.ᜃ() + ClipboardData.b("坴", num);
						num2 = 9;
						continue;
					case 24:
						num2 = 19;
						continue;
					case 25:
						this.m_fieldValue = string.Concat(new string[] { this.ᜀ, this.ᜂ, text, this.ᜁ, this.ᜃ, this.ᜄ });
						num2 = 2;
						continue;
					case 26:
						num2 = 11;
						continue;
					case 27:
						goto IL_0303;
					case 28:
						if (this.ᜅ.ᜃ() != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_0294;
					}
					break;
					IL_00BA:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0107;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					IL_00FC:
					num2 = 13;
					continue;
					IL_0294:
					num2 = 14;
					continue;
					IL_0303:
					num2 = 20;
				}
			}
		}

		// Token: 0x06004514 RID: 17684 RVA: 0x00405F94 File Offset: 0x00404F94
		internal void ᜅ()
		{
			int num = 6;
			for (;;)
			{
				IL_000A:
				switch (num)
				{
				case 0:
					goto IL_0080;
				case 1:
					return;
				case 2:
					this.ᜋ.Add(this.Expression1);
					num = 9;
					continue;
				case 3:
					this.ᜋ.Add(this.TrueTextField);
					num = 8;
					continue;
				case 4:
					this.ᜋ.Add(this.Expression2);
					num = 0;
					continue;
				case 5:
					if (this.FalseTextField.ᜁ())
					{
						num = 11;
						continue;
					}
					return;
				case 7:
					while (this.TrueTextField.ᜁ())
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
							num = 3;
							goto IL_000A;
						}
					}
					goto IL_0122;
				case 8:
					if (true)
					{
					}
					goto IL_0122;
				case 9:
					goto IL_00C1;
				case 10:
					if (this.Expression2.ᜁ())
					{
						num = 4;
						continue;
					}
					goto IL_0080;
				case 11:
					this.ᜋ.Add(this.FalseTextField);
					num = 1;
					continue;
				}
				if (this.Expression1.ᜁ())
				{
					num = 2;
					continue;
				}
				goto IL_00C1;
				IL_0080:
				num = 7;
				continue;
				IL_00C1:
				num = 10;
				continue;
				IL_0122:
				num = 5;
			}
		}

		// Token: 0x06004515 RID: 17685 RVA: 0x00406114 File Offset: 0x00405114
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
			IfField ifField = base.CloneImpl() as IfField;
			ifField.ᜅ = null;
			ifField.ᜆ = null;
			ifField.ᜇ = null;
			ifField.ᜈ = null;
			return ifField;
		}

		// Token: 0x0400362C RID: 13868
		private new string ᜀ;

		// Token: 0x0400362D RID: 13869
		private byte[] \u2460\u0088\u0093\u008D;

		// Token: 0x0400362E RID: 13870
		private new string ᜁ;

		// Token: 0x0400362F RID: 13871
		private int[] \u2460\u00A9ª\u0087;

		// Token: 0x04003630 RID: 13872
		private string ᜂ;

		// Token: 0x04003631 RID: 13873
		private long[] \u2460\u009F\u009C\u009A;

		// Token: 0x04003632 RID: 13874
		private new string ᜃ;

		// Token: 0x04003633 RID: 13875
		private new string ᜄ;

		// Token: 0x04003634 RID: 13876
		private spr\u23E3 ᜅ;

		// Token: 0x04003635 RID: 13877
		private spr\u23E3 ᜆ;

		// Token: 0x04003636 RID: 13878
		private spr\u23E3 ᜇ;

		// Token: 0x04003637 RID: 13879
		private int[] \u2593\u009A\u008A\u0089;

		// Token: 0x04003638 RID: 13880
		private spr\u23E3 ᜈ;

		// Token: 0x04003639 RID: 13881
		private Regex ᜉ;

		// Token: 0x0400363A RID: 13882
		private Regex ᜊ;

		// Token: 0x0400363B RID: 13883
		private List<spr\u23E3> ᜋ;
	}
}
