using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using Spire.Xls.Core.Spreadsheet.Collections;

namespace Spire.Xls.Core.Spreadsheet
{
	// Token: 0x0200061D RID: 1565
	public class RtfTextWriter : TextWriter
	{
		// Token: 0x06005EDA RID: 24282 RVA: 0x003B3FD8 File Offset: 0x003B2FD8
		public RtfTextWriter()
			: this(new StringWriter(), true)
		{
		}

		// Token: 0x06005EDB RID: 24283 RVA: 0x003B3FF4 File Offset: 0x003B2FF4
		public RtfTextWriter(bool enableFormatting)
			: this(new StringWriter(), enableFormatting)
		{
		}

		// Token: 0x06005EDC RID: 24284 RVA: 0x003B4010 File Offset: 0x003B3010
		public RtfTextWriter(TextWriter underlyingWriter)
			: this(underlyingWriter, true)
		{
		}

		// Token: 0x06005EDD RID: 24285 RVA: 0x003B4028 File Offset: 0x003B3028
		public RtfTextWriter(TextWriter underlyingWriter, bool enableFormatting)
		{
			this.ᜊ = underlyingWriter;
			this.ᜉ = enableFormatting;
		}

		// Token: 0x06005EDE RID: 24286 RVA: 0x003B406C File Offset: 0x003B306C
		protected virtual void OutputTabs()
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
				if (!this.ᜋ)
				{
					return;
				}
				break;
			}
			this.ᜋ = false;
		}

		// Token: 0x06005EDF RID: 24287 RVA: 0x003B40BC File Offset: 0x003B30BC
		protected string GetImageRTF(string rtf)
		{
			int num = 16;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			int num2 = rtf.IndexOf(RecordTableEnumerator.b("㵅ᑇ㩉╋ⵍ\u244f", num));
			int num3 = rtf.IndexOf(RecordTableEnumerator.b("㭅", num), num2);
			return rtf.Substring(num2, num3 - num2 + 1);
		}

		// Token: 0x06005EE0 RID: 24288 RVA: 0x003B4138 File Offset: 0x003B3138
		private void ᜀ(Font A_0)
		{
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (!this.ᜇ.ContainsKey(A_0))
					{
						num2 = 4;
						continue;
					}
					int num3 = this.ᜇ[A_0];
					this.Escape = false;
					LOGFONT logfont = new LOGFONT();
					A_0.ToLogFont(logfont);
					this.Write(string.Format(RecordTableEnumerator.b("䴵䌷昹娻䔽瀿㽁ᡃ⁅♇⍉⁋ቍ㙏ㅑ㱓㝕⩗⥙㥛⩝᭟卡ᥣ䙥፧塩ᅫ啭൯\u0f71", num), num3, logfont.lfCharSet, A_0.Name));
					this.Escape = true;
					num2 = 1;
					continue;
				}
				case 1:
					goto IL_00FA;
				case 3:
					num2 = 0;
					continue;
				case 4:
					goto IL_0081;
				case 5:
					goto IL_004D;
				case 6:
					if (this.ᜉ)
					{
						num2 = 3;
						continue;
					}
					return;
				}
				if (A_0 == null)
				{
					num2 = 5;
				}
				else
				{
					if (true)
					{
					}
					num2 = 6;
				}
			}
			IL_004D:
			throw new ArgumentNullException(RecordTableEnumerator.b("倵圷吹䠻", num));
			IL_0081:
			throw new ApplicationException(RecordTableEnumerator.b("电圷嘹倻嬽⌿㙁ⵃ⥅♇橉⡋⅍㕏⅑瑓㡕㝗⹙籛㵝ཟౡ\u1063ݥŧѩ䱫\u086dὯᱱs", num));
			IL_00FA:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_004D;
			default:
				if (false)
				{
				}
				break;
			}
		}

		// Token: 0x06005EE1 RID: 24289 RVA: 0x003B4288 File Offset: 0x003B3288
		private void ᜀ(int A_0, int A_1)
		{
			int num = 7;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_004B;
			default:
				if (false)
				{
				}
				num2 = 0;
				break;
			}
			for (;;)
			{
				IL_0039:
				switch (num2)
				{
				case 1:
					goto IL_00A7;
				case 2:
					this.Escape = false;
					this.ᜊ.Write(string.Format(RecordTableEnumerator.b("愼夾㩀獂㡄ᭆ⽈㡊㙌繎ⱐ", num), A_0, A_1 * 2));
					this.Escape = true;
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				goto IL_004B;
			}
			IL_00A7:
			return;
			IL_004B:
			if (this.ᜉ)
			{
				num2 = 2;
				goto IL_0039;
			}
		}

		// Token: 0x06005EE2 RID: 24290 RVA: 0x003B4340 File Offset: 0x003B3340
		private void ᜀ(Color A_0)
		{
			int num = 5;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_004B;
			default:
				if (false)
				{
				}
				num2 = 2;
				break;
			}
			for (;;)
			{
				IL_0039:
				switch (num2)
				{
				case 0:
					goto IL_00B8;
				case 1:
					if (true)
					{
					}
					this.Escape = false;
					this.Write(string.Format(RecordTableEnumerator.b("机似娾╀㡂畄㩆ᕈⱊ㽌⩎㑐㵒⹔晖\u2458ݚ㽜㍞ᑠ٢Ṥ啦ᑨ偪", num), A_0.R, A_0.G, A_0.B));
					this.Escape = true;
					num2 = 0;
					continue;
				}
				goto IL_004B;
			}
			IL_00B8:
			return;
			IL_004B:
			if (this.ᜉ)
			{
				num2 = 1;
				goto IL_0039;
			}
		}

		// Token: 0x06005EE3 RID: 24291 RVA: 0x003B4408 File Offset: 0x003B3408
		private void ᜀ(char A_0)
		{
			int num = 9;
			int num2 = 4;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_0033;
				default:
					goto IL_0033;
				}
				IL_005F:
				if (this.ᜌ)
				{
					if (true)
					{
					}
					num2 = 7;
					continue;
				}
				goto IL_0160;
				IL_0033:
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					if (A_0 == '}')
					{
						num2 = 2;
						continue;
					}
					num2 = 1;
					continue;
				case 1:
					if (A_0 == '\\')
					{
						num2 = 3;
						continue;
					}
					goto IL_00D2;
				case 2:
					goto IL_015B;
				case 3:
					goto IL_0097;
				case 5:
					goto IL_0120;
				case 6:
					if (A_0 == '{')
					{
						num2 = 5;
						continue;
					}
					num2 = 0;
					continue;
				case 7:
					num2 = 6;
					continue;
				}
				goto IL_005F;
			}
			IL_0097:
			this.ᜊ.Write('\\');
			this.ᜊ.Write('\\');
			return;
			IL_00D2:
			this.ᜊ.Write(RecordTableEnumerator.b("挾㑀", num) + (int)A_0 + RecordTableEnumerator.b("ᔾ", num));
			return;
			IL_0120:
			this.ᜊ.Write('\\');
			this.ᜊ.Write('{');
			return;
			IL_015B:
			this.ᜊ.Write('\\');
			this.ᜊ.Write('}');
			return;
			IL_0160:
			this.ᜊ.Write(A_0);
		}

		// Token: 0x06005EE4 RID: 24292 RVA: 0x003B4584 File Offset: 0x003B3584
		private void ᜂ(string A_0)
		{
			int num = 7;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00C9;
				case 1:
					if (A_0.Length == 0)
					{
						num = 3;
						continue;
					}
					num = 8;
					continue;
				case 2:
				{
					int num2;
					int length;
					if (num2 >= length)
					{
						num = 5;
						continue;
					}
					this.Write(A_0[num2]);
					num2++;
					num = 0;
					continue;
				}
				case 3:
					goto IL_00C7;
				case 4:
				{
					int num2 = 0;
					int length = A_0.Length;
					goto IL_009A;
				}
				case 5:
					return;
				case 6:
					goto IL_00C9;
				case 8:
					if (this.ᜌ)
					{
						num = 4;
						continue;
					}
					goto IL_0105;
				case 9:
					if (true)
					{
					}
					num = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_009A:
					num = 6;
					continue;
				default:
					if (false)
					{
					}
					if (A_0 != null)
					{
						num = 9;
						continue;
					}
					return;
				}
				IL_00C9:
				num = 2;
			}
			return;
			IL_00C7:
			return;
			IL_0105:
			this.ᜊ.Write(A_0);
		}

		// Token: 0x06005EE5 RID: 24293 RVA: 0x003B46A4 File Offset: 0x003B36A4
		private void ᜁ(string A_0)
		{
			for (;;)
			{
				IL_0000:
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
							goto IL_0000;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 1:
						if (true)
						{
						}
						num = 3;
						continue;
					case 2:
						goto IL_0074;
					case 3:
						if (A_0.Length == 0)
						{
							num = 2;
							continue;
						}
						goto IL_0076;
					}
					if (A_0 == null)
					{
						return;
					}
					num = 1;
				}
			}
			return;
			IL_0074:
			return;
			IL_0076:
			this.ᜊ.Write(A_0);
		}

		// Token: 0x06005EE6 RID: 24294 RVA: 0x003B4734 File Offset: 0x003B3734
		private void ᜀ(string A_0, string A_1, string A_2)
		{
			int num = 9;
			for (;;)
			{
				int num2;
				int length;
				switch (num)
				{
				case 0:
					if (A_0[num2 + 1] == 'G')
					{
						num = 14;
						continue;
					}
					goto IL_016F;
				case 1:
					num2 = 0;
					length = A_0.Length;
					num = 10;
					continue;
				case 2:
					num = 13;
					continue;
				case 3:
					if (A_1 != null)
					{
						num = 5;
						continue;
					}
					goto IL_016F;
				case 4:
					num = 0;
					continue;
				case 5:
					this.ᜁ(this.GetImageRTF(A_1));
					num2 += 2;
					num = 11;
					continue;
				case 6:
					return;
				case 7:
					if (A_0[num2] == '&')
					{
						num = 4;
						continue;
					}
					goto IL_016F;
				case 8:
					return;
				case 10:
					goto IL_00B2;
				case 11:
					goto IL_0111;
				case 12:
					if (num2 < length)
					{
						num = 7;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0111;
					default:
						if (false)
						{
						}
						num = 8;
						continue;
					}
					break;
				case 13:
					if (A_0.Length == 0)
					{
						num = 16;
						continue;
					}
					num = 15;
					continue;
				case 14:
					num = 3;
					continue;
				case 15:
					if (true)
					{
					}
					if (this.ᜌ)
					{
						num = 1;
						continue;
					}
					goto IL_01D1;
				case 16:
					goto IL_016A;
				case 17:
					goto IL_00B2;
				}
				if (A_0 != null)
				{
					num = 2;
					continue;
				}
				return;
				IL_00B2:
				num = 12;
				continue;
				IL_0111:
				if (num2 == length)
				{
					num = 6;
					continue;
				}
				IL_016F:
				this.Write(A_0[num2]);
				num2++;
				num = 17;
			}
			return;
			IL_016A:
			return;
			IL_01D1:
			this.ᜊ.Write(A_0);
		}

		// Token: 0x06005EE7 RID: 24295 RVA: 0x003B4920 File Offset: 0x003B3920
		private void ᜀ()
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
				if (this.ᜌ)
				{
					if (true)
					{
					}
					this.ᜊ.Write(RtfTextWriter.ᜍ);
					return;
				}
				break;
			}
			this.ᜊ.WriteLine();
		}

		// Token: 0x06005EE8 RID: 24296 RVA: 0x003B4984 File Offset: 0x003B3984
		private void ᜀ(string A_0)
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
				if (this.ᜌ)
				{
					this.Write(A_0);
					this.ᜊ.Write(RtfTextWriter.ᜍ);
					return;
				}
				break;
			}
			this.ᜊ.WriteLine(A_0);
		}

		// Token: 0x06005EE9 RID: 24297 RVA: 0x003B49F0 File Offset: 0x003B39F0
		public override string ToString()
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
			return this.ᜊ.ToString();
		}

		// Token: 0x06005EEA RID: 24298 RVA: 0x003B4A38 File Offset: 0x003B3A38
		public override void Write(bool value)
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
			this.OutputTabs();
			this.ᜊ.Write(value);
		}

		// Token: 0x06005EEB RID: 24299 RVA: 0x003B4A88 File Offset: 0x003B3A88
		public override void Write(char value)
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
			this.OutputTabs();
			this.ᜀ(value);
		}

		// Token: 0x06005EEC RID: 24300 RVA: 0x003B4AD0 File Offset: 0x003B3AD0
		public override void Write(char[] buffer)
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
			this.OutputTabs();
			this.ᜊ.Write(buffer);
		}

		// Token: 0x06005EED RID: 24301 RVA: 0x003B4B20 File Offset: 0x003B3B20
		public override void Write(double value)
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
			this.OutputTabs();
			this.ᜊ.Write(value);
		}

		// Token: 0x06005EEE RID: 24302 RVA: 0x003B4B70 File Offset: 0x003B3B70
		public override void Write(int value)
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
			this.OutputTabs();
			this.ᜊ.Write(value);
		}

		// Token: 0x06005EEF RID: 24303 RVA: 0x003B4BC0 File Offset: 0x003B3BC0
		public override void Write(long value)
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
			this.OutputTabs();
			this.ᜊ.Write(value);
		}

		// Token: 0x06005EF0 RID: 24304 RVA: 0x003B4C10 File Offset: 0x003B3C10
		public override void Write(object value)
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
			this.OutputTabs();
			this.ᜊ.Write(value);
		}

		// Token: 0x06005EF1 RID: 24305 RVA: 0x003B4C60 File Offset: 0x003B3C60
		public override void Write(float value)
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
			this.OutputTabs();
			this.ᜊ.Write(value);
		}

		// Token: 0x06005EF2 RID: 24306 RVA: 0x003B4CB0 File Offset: 0x003B3CB0
		public override void Write(string s)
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
			this.OutputTabs();
			this.ᜂ(s);
		}

		// Token: 0x06005EF3 RID: 24307 RVA: 0x003B4CF8 File Offset: 0x003B3CF8
		internal void ᜁ(string A_0, string A_1, string A_2)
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
			this.OutputTabs();
			this.ᜀ(A_0, A_1, A_2);
		}

		// Token: 0x06005EF4 RID: 24308 RVA: 0x003B4D44 File Offset: 0x003B3D44
		[CLSCompliant(false)]
		public override void Write(uint value)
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
			this.OutputTabs();
			this.ᜊ.Write(value);
		}

		// Token: 0x06005EF5 RID: 24309 RVA: 0x003B4D94 File Offset: 0x003B3D94
		public override void Write(string format, object arg0)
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
			this.OutputTabs();
			this.ᜊ.Write(format, arg0);
		}

		// Token: 0x06005EF6 RID: 24310 RVA: 0x003B4DE4 File Offset: 0x003B3DE4
		public override void Write(string format, params object[] arg)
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
			this.OutputTabs();
			this.ᜊ.Write(format, arg);
		}

		// Token: 0x06005EF7 RID: 24311 RVA: 0x003B4E34 File Offset: 0x003B3E34
		public override void Write(string format, object arg0, object arg1)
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
			this.OutputTabs();
			this.ᜊ.Write(format, arg0, arg1);
		}

		// Token: 0x06005EF8 RID: 24312 RVA: 0x003B4E84 File Offset: 0x003B3E84
		public override void Write(char[] buffer, int index, int count)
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
			this.OutputTabs();
			this.ᜊ.Write(buffer, index, count);
		}

		// Token: 0x06005EF9 RID: 24313 RVA: 0x003B4ED4 File Offset: 0x003B3ED4
		public override void WriteLine()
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
			this.OutputTabs();
			this.ᜀ();
			this.ᜋ = true;
		}

		// Token: 0x06005EFA RID: 24314 RVA: 0x003B4F24 File Offset: 0x003B3F24
		public override void WriteLine(bool value)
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
			this.OutputTabs();
			this.ᜊ.WriteLine(value);
			this.ᜋ = true;
		}

		// Token: 0x06005EFB RID: 24315 RVA: 0x003B4F78 File Offset: 0x003B3F78
		public override void WriteLine(char value)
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
			this.OutputTabs();
			this.ᜊ.WriteLine(value);
			this.ᜋ = true;
		}

		// Token: 0x06005EFC RID: 24316 RVA: 0x003B4FCC File Offset: 0x003B3FCC
		public override void WriteLine(char[] buffer)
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
			this.OutputTabs();
			this.ᜊ.WriteLine(buffer);
			this.ᜋ = true;
		}

		// Token: 0x06005EFD RID: 24317 RVA: 0x003B5020 File Offset: 0x003B4020
		public override void WriteLine(double value)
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
			this.OutputTabs();
			this.ᜊ.WriteLine(value);
			this.ᜋ = true;
		}

		// Token: 0x06005EFE RID: 24318 RVA: 0x003B5074 File Offset: 0x003B4074
		public override void WriteLine(int value)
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
			this.OutputTabs();
			this.ᜊ.WriteLine(value);
			this.ᜋ = true;
		}

		// Token: 0x06005EFF RID: 24319 RVA: 0x003B50C8 File Offset: 0x003B40C8
		public override void WriteLine(long value)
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
			this.OutputTabs();
			this.ᜊ.WriteLine(value);
			this.ᜋ = true;
		}

		// Token: 0x06005F00 RID: 24320 RVA: 0x003B511C File Offset: 0x003B411C
		public override void WriteLine(object value)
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
			this.OutputTabs();
			this.ᜊ.WriteLine(value);
			this.ᜋ = true;
		}

		// Token: 0x06005F01 RID: 24321 RVA: 0x003B5170 File Offset: 0x003B4170
		public override void WriteLine(float value)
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
			this.OutputTabs();
			this.ᜊ.WriteLine(value);
			this.ᜋ = true;
		}

		// Token: 0x06005F02 RID: 24322 RVA: 0x003B51C4 File Offset: 0x003B41C4
		public override void WriteLine(string s)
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
			this.OutputTabs();
			this.ᜀ(s);
			this.ᜋ = true;
		}

		// Token: 0x06005F03 RID: 24323 RVA: 0x003B5214 File Offset: 0x003B4214
		[CLSCompliant(false)]
		public override void WriteLine(uint value)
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
			this.OutputTabs();
			this.ᜊ.WriteLine(value);
			this.ᜋ = true;
		}

		// Token: 0x06005F04 RID: 24324 RVA: 0x003B5268 File Offset: 0x003B4268
		public override void WriteLine(string format, params object[] arg)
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
			this.OutputTabs();
			this.ᜊ.WriteLine(format, arg);
			this.ᜋ = true;
		}

		// Token: 0x06005F05 RID: 24325 RVA: 0x003B52C0 File Offset: 0x003B42C0
		public override void WriteLine(string format, object arg0)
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
			this.OutputTabs();
			this.ᜊ.WriteLine(format, arg0);
			this.ᜋ = true;
		}

		// Token: 0x06005F06 RID: 24326 RVA: 0x003B5318 File Offset: 0x003B4318
		public override void WriteLine(string format, object arg0, object arg1)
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
			this.OutputTabs();
			this.ᜊ.WriteLine(format, arg0, arg1);
			this.ᜋ = true;
		}

		// Token: 0x06005F07 RID: 24327 RVA: 0x003B5370 File Offset: 0x003B4370
		public override void WriteLine(char[] buffer, int index, int count)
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
			this.OutputTabs();
			this.ᜊ.WriteLine(buffer, index, count);
			this.ᜋ = true;
		}

		// Token: 0x06005F08 RID: 24328 RVA: 0x003B53C8 File Offset: 0x003B43C8
		public int AddFont(Font font)
		{
			int num = 11;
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
					goto IL_005A;
				case 1:
					goto IL_008F;
				case 3:
					if (this.ᜇ.ContainsKey(font))
					{
						num2 = 1;
						continue;
					}
					goto IL_00A5;
				}
				if (font == null)
				{
					num2 = 0;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_005A:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("❀ⱂ⭄㍆", num));
			IL_008F:
			return this.ᜇ[font];
			IL_00A5:
			int num3 = this.ᜇ.Count + 1;
			this.ᜇ.Add(font, num3);
			return num3;
			IL_0029:
			if (false)
			{
			}
			num2 = 2;
			goto IL_0039;
		}

		// Token: 0x06005F09 RID: 24329 RVA: 0x003B5498 File Offset: 0x003B4498
		public int AddColor(Color color)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0092;
				case 1:
					this.ᜈ.Add(color, this.ᜈ.Count + 1);
					this.ᜆ.Add(color);
					num = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0094;
				}
				if (false)
				{
				}
				if (this.ᜈ.ContainsKey(color))
				{
					break;
				}
				if (true)
				{
				}
				num = 1;
			}
			IL_0092:
			IL_0094:
			return this.ᜈ[color];
		}

		// Token: 0x06005F0A RID: 24330 RVA: 0x003B5548 File Offset: 0x003B4548
		public void WriteFontTable()
		{
			int num = 2;
			for (;;)
			{
				Dictionary<Font, int>.KeyCollection.Enumerator enumerator;
				switch (num)
				{
				case 0:
					try
					{
						num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
							{
								if (!enumerator.MoveNext())
								{
									num = 4;
									continue;
								}
								Font font = enumerator.Current;
								this.ᜀ(font);
								num = 2;
								continue;
							}
							case 3:
								goto IL_00C9;
							case 4:
								num = 3;
								continue;
							}
							IL_00A6:
							num = 0;
							continue;
							goto IL_00A6;
						}
						IL_00C9:
						goto IL_0102;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					goto IL_00D9;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002C;
					default:
						goto IL_0054;
					}
					break;
				}
				goto IL_001C;
				IL_002C:
				num = 1;
				continue;
				IL_001C:
				if (this.ᜇ.Count == 0)
				{
					goto IL_002C;
				}
				IL_00D9:
				this.WriteTag(RtfTags.FontTableBegin);
				enumerator = this.ᜇ.Keys.GetEnumerator();
				num = 0;
			}
			IL_0054:
			if (true)
			{
			}
			if (false)
			{
			}
			return;
			IL_0102:
			this.WriteTag(RtfTags.FontTableEnd);
		}

		// Token: 0x06005F0B RID: 24331 RVA: 0x003B5670 File Offset: 0x003B4670
		public void WriteColorTable()
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00CC;
				case 1:
					return;
				case 2:
				{
					int num2;
					int count;
					if (num2 >= count)
					{
						num = 0;
						continue;
					}
					Color color = this.ᜆ[num2];
					this.ᜀ(color);
					num2++;
					if (true)
					{
					}
					num = 5;
					continue;
				}
				case 4:
					goto IL_00A8;
				case 5:
					goto IL_00A8;
				}
				if (this.ᜈ.Count == 0)
				{
					num = 1;
					continue;
				}
				for (;;)
				{
					this.WriteTag(RtfTags.ColorTableStart);
					int num2 = 0;
					int count = this.ᜆ.Count;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0094;
					}
				}
				IL_0094:
				if (false)
				{
				}
				num = 4;
				continue;
				IL_00A8:
				num = 2;
			}
			return;
			IL_00CC:
			this.WriteTag(RtfTags.ColorTableEnd);
		}

		// Token: 0x06005F0C RID: 24332 RVA: 0x003B5754 File Offset: 0x003B4754
		public void WriteText(Font font, string strText)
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
			this.WriteText(font, spr\u1D39.ᜂ, spr\u1D39.ᜂ, strText);
		}

		// Token: 0x06005F0D RID: 24333 RVA: 0x003B57A4 File Offset: 0x003B47A4
		public void WriteText(Font font, Color foreColor, string strText)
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
			this.WriteText(font, foreColor, spr\u1D39.ᜂ, strText);
		}

		// Token: 0x06005F0E RID: 24334 RVA: 0x003B57F0 File Offset: 0x003B47F0
		public void WriteText(Font font, Color foreColor, Color backColor, string strText)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2 = 5;
				for (;;)
				{
					int num3;
					bool flag;
					int num4;
					int length;
					switch (num2)
					{
					case 0:
						if (strText.Length == 0)
						{
							num2 = 10;
							continue;
						}
						this.WriteTag(RtfTags.GroupStart);
						this.WriteFont(font);
						num2 = 18;
						continue;
					case 1:
						goto IL_01BA;
					case 2:
						if (backColor != spr\u1D39.ᜂ)
						{
							num2 = 21;
							continue;
						}
						goto IL_00B0;
					case 3:
						goto IL_016B;
					case 4:
						num3 = strText.Length;
						flag = false;
						num2 = 13;
						continue;
					case 6:
						goto IL_0187;
					case 7:
						num2 = 0;
						continue;
					case 8:
						goto IL_00F6;
					case 9:
						if (num3 == -1)
						{
							num2 = 4;
							continue;
						}
						goto IL_01FF;
					case 10:
						goto IL_00F1;
					case 11:
						if (strText != null)
						{
							num2 = 7;
							continue;
						}
						return;
					case 12:
						goto IL_016B;
					case 13:
						goto IL_01FF;
					case 14:
						this.WriteForeColorAttribute(foreColor);
						num2 = 19;
						continue;
					case 15:
						goto IL_0090;
					case 16:
						goto IL_00B0;
					case 17:
						if (flag)
						{
							num2 = 8;
							continue;
						}
						goto IL_01BA;
					case 18:
						if (foreColor != spr\u1D39.ᜂ)
						{
							num2 = 14;
							continue;
						}
						goto IL_018C;
					case 19:
						goto IL_018C;
					case 20:
						if (num4 >= length)
						{
							num2 = 6;
							continue;
						}
						if (true)
						{
						}
						num3 = strText.IndexOf(this.NewLine, num4);
						num2 = 9;
						continue;
					case 21:
						this.WriteBackColorAttribute(backColor);
						num2 = 16;
						continue;
					}
					if (font == null)
					{
						num2 = 15;
						continue;
					}
					num2 = 11;
					continue;
					IL_00B0:
					num4 = 0;
					length = strText.Length;
					flag = true;
					num2 = 12;
					continue;
					IL_00F6:
					this.WriteTag(RtfTags.EndLine);
					num2 = 1;
					continue;
					IL_01BA:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F6;
					default:
						if (false)
						{
						}
						num4 = num3 + this.NewLine.Length;
						num2 = 3;
						continue;
					}
					IL_016B:
					num2 = 20;
					continue;
					IL_018C:
					num2 = 2;
					continue;
					IL_01FF:
					string text = strText.Substring(num4, num3 - num4);
					this.Write(text);
					num2 = 17;
				}
				IL_0090:
				throw new ArgumentNullException(RecordTableEnumerator.b("⑁⭃⡅㱇", num));
				IL_00F1:
				return;
				IL_0187:
				this.WriteTag(RtfTags.GroupEnd);
				return;
			}
			}
		}

		// Token: 0x06005F0F RID: 24335 RVA: 0x003B5AB8 File Offset: 0x003B4AB8
		public void WriteText(IFont font, string strText)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				int num2 = 9;
				for (;;)
				{
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
					{
						num3 = strText.Length;
						bool flag = false;
						num2 = 14;
						continue;
					}
					case 1:
						goto IL_0165;
					case 2:
						if (strText != null)
						{
							num2 = 5;
							continue;
						}
						return;
					case 3:
						if (num3 == -1)
						{
							num2 = 0;
							continue;
						}
						goto IL_007D;
					case 4:
						goto IL_011F;
					case 5:
						num2 = 7;
						continue;
					case 6:
					{
						int length;
						if (num4 >= length)
						{
							num2 = 8;
							continue;
						}
						num3 = strText.IndexOf(this.NewLine, num4);
						num2 = 3;
						continue;
					}
					case 7:
					{
						if (strText.Length == 0)
						{
							num2 = 15;
							continue;
						}
						this.WriteTag(RtfTags.GroupStart);
						this.WriteFont(font);
						num4 = 0;
						int length = strText.Length;
						bool flag = true;
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					case 8:
						goto IL_018E;
					case 10:
					{
						bool flag;
						if (flag)
						{
							num2 = 13;
							continue;
						}
						goto IL_011F;
					}
					case 11:
						goto IL_0165;
					case 12:
						goto IL_0078;
					case 13:
						this.WriteTag(RtfTags.EndLine);
						num2 = 4;
						continue;
					case 14:
						goto IL_007D;
					case 15:
						return;
					}
					if (font == null)
					{
						num2 = 12;
						continue;
					}
					num2 = 2;
					continue;
					IL_007D:
					string text = strText.Substring(num4, num3 - num4);
					this.Write(text);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num2 = 10;
						continue;
					}
					IL_011F:
					num4 = num3 + this.NewLine.Length;
					num2 = 11;
					continue;
					IL_0165:
					num2 = 6;
				}
				IL_0078:
				throw new ArgumentNullException(RecordTableEnumerator.b("崺刼儾㕀", num));
				IL_018E:
				this.WriteTag(RtfTags.GroupEnd);
				return;
			}
			}
		}

		// Token: 0x06005F10 RID: 24336 RVA: 0x003B5CCC File Offset: 0x003B4CCC
		internal void ᜀ(IFont A_0, string A_1, string A_2, string A_3)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 0;
				for (;;)
				{
					int num3;
					int num4;
					switch (num2)
					{
					case 1:
						goto IL_0168;
					case 2:
						num2 = 3;
						continue;
					case 3:
					{
						if (A_1.Length == 0)
						{
							num2 = 14;
							continue;
						}
						this.WriteTag(RtfTags.GroupStart);
						this.WriteFont(A_0);
						num3 = 0;
						int length = A_1.Length;
						bool flag = true;
						num2 = 9;
						continue;
					}
					case 4:
						goto IL_0078;
					case 5:
					{
						bool flag;
						if (flag)
						{
							num2 = 13;
							continue;
						}
						goto IL_0122;
					}
					case 6:
						if (num4 == -1)
						{
							num2 = 10;
							continue;
						}
						goto IL_007D;
					case 7:
						goto IL_007D;
					case 8:
						goto IL_0191;
					case 9:
						goto IL_0168;
					case 10:
					{
						num4 = A_1.Length;
						bool flag = false;
						num2 = 7;
						continue;
					}
					case 11:
						goto IL_0122;
					case 12:
						if (A_1 != null)
						{
							num2 = 2;
							continue;
						}
						return;
					case 13:
						this.WriteTag(RtfTags.EndLine);
						num2 = 11;
						continue;
					case 14:
						goto IL_01DB;
					case 15:
					{
						int length;
						if (num3 >= length)
						{
							num2 = 8;
							continue;
						}
						num4 = A_1.IndexOf(this.NewLine, num3);
						num2 = 6;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 12;
					continue;
					IL_007D:
					string text = A_1.Substring(num3, num4 - num3);
					this.ᜁ(text, A_2, A_3);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					IL_0122:
					num3 = num4 + this.NewLine.Length;
					num2 = 1;
					continue;
					IL_0168:
					num2 = 15;
				}
				IL_0078:
				throw new ArgumentNullException(RecordTableEnumerator.b("堽⼿ⱁぃ", num));
				IL_0191:
				this.WriteTag(RtfTags.GroupEnd);
				return;
				IL_01DB:
				if (true)
				{
				}
				return;
			}
			}
		}

		// Token: 0x06005F11 RID: 24337 RVA: 0x003B5EE4 File Offset: 0x003B4EE4
		public void WriteFontAttribute(Font font)
		{
			int num = 2;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					if (!this.ᜇ.ContainsKey(font))
					{
						num2 = 2;
						continue;
					}
					goto IL_00AF;
				case 2:
					goto IL_0099;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006E;
					default:
						goto IL_004A;
					}
					break;
				}
				if (font == null)
				{
					num2 = 3;
					continue;
				}
				IL_006E:
				num2 = 1;
			}
			IL_004A:
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("帷唹刻䨽", num));
			IL_0099:
			throw new ArgumentException(RecordTableEnumerator.b("洷吹圻倽⼿㕁⩃晅⹇╉≋㩍", num));
			IL_00AF:
			int num3 = this.ᜇ[font];
			int num4 = (int)font.Size;
			this.ᜀ(num3, num4);
		}

		// Token: 0x06005F12 RID: 24338 RVA: 0x003B5FC0 File Offset: 0x003B4FC0
		public void WriteFont(Font font)
		{
			for (;;)
			{
				if (true)
				{
				}
				this.WriteFontAttribute(font);
				this.WriteFontItalicBoldStriked(font);
				int num = 1;
				for (;;)
				{
					IL_0002:
					switch (num)
					{
					case 0:
						return;
					case 1:
						while (font.Underline)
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
								num = 2;
								goto IL_0002;
							}
						}
						return;
					case 2:
						this.WriteUnderlineAttribute();
						num = 0;
						continue;
					}
					break;
				}
			}
		}

		// Token: 0x06005F13 RID: 24339 RVA: 0x003B6048 File Offset: 0x003B5048
		public void WriteFont(IFont font)
		{
			int num = 14;
			int num2 = 6;
			XlsFont xlsFont;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (font is FontWrapper)
					{
						num2 = 4;
						continue;
					}
					goto IL_00B0;
				case 1:
					goto IL_0067;
				case 2:
					goto IL_007B;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0073;
					default:
						goto IL_0096;
					}
					break;
				case 4:
					xlsFont = ((FontWrapper)font).Wrapped;
					num2 = 1;
					continue;
				case 5:
					if (font is XlsFont)
					{
						num2 = 7;
						continue;
					}
					num2 = 0;
					continue;
				case 7:
					xlsFont = (XlsFont)font;
					goto IL_0073;
				}
				if (font == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 5;
				continue;
				IL_0073:
				num2 = 2;
			}
			IL_0067:
			IL_007B:
			goto IL_0107;
			IL_0096:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("≃⥅♇㹉", num));
			IL_00B0:
			throw new InvalidCastException(RecordTableEnumerator.b("\u0d43⡅㹇⭉⁋❍㑏牑⁓⽕⡗㽙牛", num));
			IL_0107:
			if (true)
			{
			}
			Font font2 = font.GenerateNativeFont();
			this.WriteFontAttribute(font2);
			this.WriteFontItalicBoldStriked(font2);
			this.WriteUnderline(xlsFont);
			this.WriteSubSuperScript(xlsFont);
			this.WriteForeColorAttribute(font.Color);
		}

		// Token: 0x06005F14 RID: 24340 RVA: 0x003B6194 File Offset: 0x003B5194
		public void WriteSubSuperScript(XlsFont font)
		{
			int num = 1;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B7;
				case 1:
					this.WriteTag(RtfTags.SuperScript);
					num2 = 0;
					continue;
				case 2:
					goto IL_00D7;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008B;
					}
					if (false)
					{
					}
					break;
				case 4:
					goto IL_0066;
				case 5:
					if (font.IsSubscript)
					{
						num2 = 2;
						continue;
					}
					num2 = 6;
					continue;
				case 6:
					if (font.IsSuperscript)
					{
						num2 = 1;
						continue;
					}
					return;
				}
				if (font == null)
				{
					num2 = 4;
				}
				else
				{
					num2 = 5;
				}
			}
			IL_0066:
			IL_008B:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("儶嘸唺䤼", num));
			IL_00B7:
			return;
			IL_00D7:
			this.WriteTag(RtfTags.SubScript);
		}

		// Token: 0x06005F15 RID: 24341 RVA: 0x003B627C File Offset: 0x003B527C
		public void WriteFontItalicBoldStriked(Font font)
		{
			int num = 16;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (font.Italic)
					{
						num2 = 6;
						continue;
					}
					goto IL_0082;
				case 2:
					if (font.Bold)
					{
						if (true)
						{
						}
						num2 = 10;
						continue;
					}
					goto IL_00EF;
				case 3:
					if (font.Strikeout)
					{
						num2 = 4;
						continue;
					}
					return;
				case 4:
					this.WriteStrikeThrough(StrikeThroughStyle.SingleOn);
					num2 = 9;
					continue;
				case 5:
					goto IL_00EF;
				case 6:
					this.WriteTag(RtfTags.ItalicOn);
					num2 = 7;
					continue;
				case 7:
					goto IL_0121;
				case 8:
					goto IL_0050;
				case 9:
					return;
				case 10:
					this.WriteTag(RtfTags.BoldOn);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0121;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				}
				if (font == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 0;
				continue;
				IL_0082:
				num2 = 2;
				continue;
				IL_0121:
				goto IL_0082;
				IL_00EF:
				num2 = 3;
			}
			IL_0050:
			throw new ArgumentNullException(RecordTableEnumerator.b("⁅❇⑉㡋", num));
		}

		// Token: 0x06005F16 RID: 24342 RVA: 0x003B63BC File Offset: 0x003B53BC
		public void WriteUnderline(XlsFont font)
		{
			int num = 3;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					FontUnderlineType underline;
					switch (underline)
					{
					case FontUnderlineType.SingleAccounting:
						goto IL_00E0;
					case FontUnderlineType.DoubleAccounting:
						goto IL_00A4;
					default:
						num2 = 5;
						continue;
					}
					break;
				}
				case 2:
				{
					FontUnderlineType underline;
					switch (underline)
					{
					case FontUnderlineType.None:
						return;
					case FontUnderlineType.Single:
						goto IL_00E0;
					case FontUnderlineType.Double:
						goto IL_00A4;
					default:
						num2 = 3;
						continue;
					}
					break;
				}
				case 3:
					num2 = 0;
					continue;
				case 4:
					goto IL_0044;
				case 5:
					goto IL_0068;
				}
				if (font == null)
				{
					if (true)
					{
					}
					num2 = 4;
				}
				else
				{
					FontUnderlineType underline = font.Underline;
					num2 = 2;
				}
			}
			IL_0044:
			throw new ArgumentNullException(RecordTableEnumerator.b("弸吺匼䬾", num));
			IL_0068:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00E0:
				this.WriteUnderlineAttribute(UnderlineStyle.Continuous);
				return;
			}
			if (false)
			{
			}
			return;
			IL_00A4:
			this.WriteUnderlineAttribute(UnderlineStyle.Double);
		}

		// Token: 0x06005F17 RID: 24343 RVA: 0x003B64B0 File Offset: 0x003B54B0
		public void WriteUnderlineAttribute()
		{
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					this.WriteUnderlineAttribute(UnderlineStyle.Continuous);
					num = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					if (!this.ᜉ)
					{
						return;
					}
					num = 2;
					break;
				}
			}
		}

		// Token: 0x06005F18 RID: 24344 RVA: 0x003B652C File Offset: 0x003B552C
		public void WriteUnderlineAttribute(UnderlineStyle style)
		{
			int num = 8;
			for (;;)
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (style < UnderlineStyle.Continuous)
						{
							goto IL_0055;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0055;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 1:
						if (style >= (UnderlineStyle)RtfTextWriter.ᜃ.Length)
						{
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						goto IL_009A;
					case 2:
						num2 = 1;
						continue;
					case 3:
						goto IL_0098;
					}
					break;
				}
			}
			IL_0055:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䴽㐿㭁⡃⍅", num));
			IL_0098:
			goto IL_0055;
			IL_009A:
			this.Escape = false;
			this.Write(RtfTextWriter.ᜃ[(int)style]);
			this.Escape = true;
		}

		// Token: 0x06005F19 RID: 24345 RVA: 0x003B65F0 File Offset: 0x003B55F0
		public void WriteStrikeThrough(StrikeThroughStyle style)
		{
			int num = 13;
			for (;;)
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						if (style >= (StrikeThroughStyle)RtfTextWriter.ᜄ.Length)
						{
							num2 = 3;
							continue;
						}
						goto IL_009A;
					case 1:
						IL_0037:
						num2 = 0;
						continue;
					case 2:
						if (style >= StrikeThroughStyle.SingleOn)
						{
							num2 = 1;
							continue;
						}
						goto IL_0039;
					case 3:
						goto IL_0039;
					}
					break;
					IL_0039:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0037;
					default:
						goto IL_004F;
					}
				}
			}
			IL_004F:
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("あㅄ㹆╈⹊", num));
			IL_009A:
			this.Escape = false;
			this.Write(RtfTextWriter.ᜄ[(int)style]);
			this.Escape = true;
		}

		// Token: 0x06005F1A RID: 24346 RVA: 0x003B66B4 File Offset: 0x003B56B4
		public void WriteBackColorAttribute(Color color)
		{
			int num = 19;
			if (true)
			{
			}
			if (this.ᜈ.ContainsKey(color))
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
					int num2 = this.ᜈ[color];
					this.WriteTag(RtfTags.BackColor, new object[] { num2 });
					return;
				}
				}
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⩈⑊⅌⁎⍐", num), RecordTableEnumerator.b("᱈╊♌ⅎ㹐\u2452㭔睖㩘㑚ㅜぞ፠", num));
		}

		// Token: 0x06005F1B RID: 24347 RVA: 0x003B6750 File Offset: 0x003B5750
		public void WriteForeColorAttribute(Color color)
		{
			int num = 4;
			if (this.ᜈ.ContainsKey(color))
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
				{
					if (false)
					{
					}
					int num2 = this.ᜈ[color];
					this.WriteTag(RtfTags.ForeColor, new object[] { num2 });
					return;
				}
				}
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("夹医刽⼿ぁ", num), RecordTableEnumerator.b("漹刻唽⸿ⵁ㍃⡅桇⥉⍋≍㽏⁑", num));
		}

		// Token: 0x06005F1C RID: 24348 RVA: 0x003B67EC File Offset: 0x003B57EC
		public void WriteLineNoTabs(string s)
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
			this.ᜊ.WriteLine(s);
		}

		// Token: 0x06005F1D RID: 24349 RVA: 0x003B6834 File Offset: 0x003B5834
		public void WriteTag(RtfTags tag)
		{
			int num = 15;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0076:
				num2 = 0;
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				num2 = 3;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (tag >= RtfTags.FontTableBegin)
					{
						num2 = 6;
						continue;
					}
					goto IL_0078;
				case 1:
					if (tag >= (RtfTags)RtfTextWriter.ᜅ.Length)
					{
						num2 = 2;
						continue;
					}
					this.Escape = false;
					this.ᜊ.Write(RtfTextWriter.ᜅ[(int)tag]);
					this.Escape = true;
					num2 = 4;
					continue;
				case 2:
					goto IL_00A6;
				case 4:
					return;
				case 5:
					goto IL_0076;
				case 6:
					num2 = 1;
					continue;
				}
				if (!this.ᜉ)
				{
					return;
				}
				num2 = 5;
			}
			IL_0078:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ㅄ♆⹈", num));
			IL_00A6:
			goto IL_0078;
		}

		// Token: 0x06005F1E RID: 24350 RVA: 0x003B6934 File Offset: 0x003B5934
		public void WriteTag(RtfTags tag, params object[] arrParams)
		{
			int num = 16;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0064:
				num2 = 1;
				break;
			default:
				if (false)
				{
				}
				num2 = 0;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 1:
					if (tag >= RtfTags.FontTableBegin)
					{
						if (true)
						{
						}
						num2 = 6;
						continue;
					}
					goto IL_0070;
				case 2:
					goto IL_009E;
				case 3:
					return;
				case 4:
					goto IL_0064;
				case 5:
					if (tag >= (RtfTags)RtfTextWriter.ᜅ.Length)
					{
						num2 = 2;
						continue;
					}
					this.Escape = false;
					this.ᜊ.Write(string.Format(RtfTextWriter.ᜅ[(int)tag], arrParams));
					this.Escape = true;
					num2 = 3;
					continue;
				case 6:
					num2 = 5;
					continue;
				}
				if (!this.ᜉ)
				{
					return;
				}
				num2 = 4;
			}
			IL_0070:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㉅⥇ⵉ", num));
			IL_009E:
			goto IL_0070;
		}

		// Token: 0x06005F1F RID: 24351 RVA: 0x003B6A38 File Offset: 0x003B5A38
		internal void ᜃ(string A_0)
		{
			int num = 13;
			string text;
			for (;;)
			{
				text = RecordTableEnumerator.b("㉂⥄", num);
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (A_0 != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_0198;
					case 1:
						goto IL_00BD;
					case 2:
						num2 = 7;
						continue;
					case 3:
						if (!(A_0 == RecordTableEnumerator.b("ག⁄ⅆ㵈", num)))
						{
							num2 = 2;
							continue;
						}
						text = RecordTableEnumerator.b("㉂⥄", num);
						num2 = 11;
						continue;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BD;
						default:
							goto IL_00AA;
						}
						break;
					case 5:
						num2 = 6;
						continue;
					case 6:
						if (!(A_0 == RecordTableEnumerator.b("B⁄⥆㵈⹊㽌", num)))
						{
							num2 = 1;
							continue;
						}
						text = RecordTableEnumerator.b("㉂♄", num);
						num2 = 9;
						continue;
					case 7:
						if (!(A_0 == RecordTableEnumerator.b("ᅂⱄ⁆ⅈ㽊", num)))
						{
							num2 = 10;
							continue;
						}
						text = RecordTableEnumerator.b("㉂㝄", num);
						num2 = 8;
						continue;
					case 8:
						goto IL_010F;
					case 9:
						goto IL_0084;
					case 10:
						num2 = 4;
						continue;
					case 11:
						goto IL_0162;
					}
					break;
					IL_00BD:
					num2 = 3;
				}
			}
			IL_0084:
			goto IL_0198;
			IL_00AA:
			if (true)
			{
			}
			if (false)
			{
			}
			IL_010F:
			IL_0162:
			IL_0198:
			this.Escape = false;
			this.ᜊ.Write(string.Format(RecordTableEnumerator.b("ὂ㕄♆㭈⽊ᅌ㑎慐⹒", num), text));
			this.Escape = true;
		}

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x06005F20 RID: 24352 RVA: 0x003B6C0C File Offset: 0x003B5C0C
		// (set) Token: 0x06005F21 RID: 24353 RVA: 0x003B6C50 File Offset: 0x003B5C50
		public bool Escape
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
				return this.ᜌ;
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
				this.ᜌ = value;
			}
		}

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x06005F22 RID: 24354 RVA: 0x003B6C94 File Offset: 0x003B5C94
		public override Encoding Encoding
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
				return this.ᜊ.Encoding;
			}
		}

		// Token: 0x06005F23 RID: 24355 RVA: 0x003B6CDC File Offset: 0x003B5CDC
		// Note: this type is marked as 'beforefieldinit'.
		static RtfTextWriter()
		{
			int num = 15;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			RtfTextWriter.ᜃ = new string[]
			{
				RecordTableEnumerator.b("᥄㉆╈", num),
				RecordTableEnumerator.b("᥄㉆╈筊", num),
				RecordTableEnumerator.b("᥄㉆╈⽊", num),
				RecordTableEnumerator.b("᥄㉆╈⽊ⱌ㱎㥐", num),
				RecordTableEnumerator.b("᥄㉆╈⽊ⱌ㱎㥐㝒", num),
				RecordTableEnumerator.b("᥄㉆╈⽊ⱌ㱎㥐㝒ㅔ", num),
				RecordTableEnumerator.b("᥄㉆╈⽊⽌", num),
				RecordTableEnumerator.b("᥄㉆╈⍊㩌⹎❐㙒", num),
				RecordTableEnumerator.b("᥄㉆╈❊⥌⹎≐㭒", num),
				RecordTableEnumerator.b("᥄㉆╈╊≌ⅎ㑐", num),
				RecordTableEnumerator.b("᥄㉆╈㽊╌", num),
				RecordTableEnumerator.b("᥄㉆╈㽊╌⭎", num),
				RecordTableEnumerator.b("᥄㉆╈㽊╌⭎ぐ⁒㵔", num),
				RecordTableEnumerator.b("᥄㉆╈㽊╌⭎ぐ⁒㵔㍖", num),
				RecordTableEnumerator.b("᥄㉆╈㽊╌⭎ぐ⁒㵔㍖㵘", num),
				RecordTableEnumerator.b("᥄㉆╈㽊╌⍎㕐㉒♔㽖", num),
				RecordTableEnumerator.b("᥄㉆╈㹊⅌⭎㍐\u2452㑔⅖㱘", num),
				RecordTableEnumerator.b("᥄㉆╈㱊", num),
				RecordTableEnumerator.b("᥄㉆╈㱊ⱌ㥎㑐", num)
			};
			RtfTextWriter.ᜄ = new string[]
			{
				RecordTableEnumerator.b("᥄㑆㵈㥊\u244c\u244e㑐扒", num),
				RecordTableEnumerator.b("᥄㑆㵈㥊\u244c\u244e㑐捒", num),
				RecordTableEnumerator.b("᥄㑆㵈㥊\u244c\u244e㑐㝒摔", num),
				RecordTableEnumerator.b("᥄㑆㵈㥊\u244c\u244e㑐㝒敔", num)
			};
			RtfTextWriter.ᜅ = new string[]
			{
				RecordTableEnumerator.b("㹄ᭆ⽈⑊⍌㭎═ㅒ㥔", num),
				RecordTableEnumerator.b("㡄", num),
				RecordTableEnumerator.b("㹄ᭆ⩈⑊⅌⁎⍐❒㝔㭖祘恚", num),
				RecordTableEnumerator.b("㡄", num),
				RecordTableEnumerator.b("᥄╆", num),
				RecordTableEnumerator.b("᥄╆祈", num),
				RecordTableEnumerator.b("᥄⹆", num),
				RecordTableEnumerator.b("᥄⹆祈", num),
				RecordTableEnumerator.b("㹄ᭆ㭈㽊⭌繎\u0d50㉒㭔\u2456じݚ㱜ㅞበ\u0a62٤ᝦ\u0e68婪彬婮䍰⽲ᅴቶὸᵺ䵼⍾\ue580\ue682\ue384\ueb86\ue888\ue58a\uea8c뺎ꆐꂒꚔ", num),
				RecordTableEnumerator.b("㡄", num),
				RecordTableEnumerator.b("㹄", num),
				RecordTableEnumerator.b("㡄", num),
				RecordTableEnumerator.b("᥄㝆⡈㥊", num),
				RecordTableEnumerator.b("᥄⑆⽈お経㉎", num),
				RecordTableEnumerator.b("᥄⑆⭈お経㉎", num),
				RecordTableEnumerator.b("᥄㑆㱈⥊", num),
				RecordTableEnumerator.b("᥄㑆㱈㭊⡌㵎", num),
				RecordTableEnumerator.b("᥄⥆♈㡊㡌㽎㑐⅒♔≖㭘", num)
			};
			RtfTextWriter.ᜍ = RecordTableEnumerator.b("᥄⭆⁈╊⡌䉎子", num).ToCharArray();
		}

		// Token: 0x04002D8B RID: 11659
		private const string ᜀ = "{{\\f{0}\\fnil\\fcharset{1} {2};}}";

		// Token: 0x04002D8C RID: 11660
		private const string ᜁ = "\\f{0}\\fs{1}";

		// Token: 0x04002D8D RID: 11661
		private const string ᜂ = "\\red{0}\\green{1}\\blue{2};";

		// Token: 0x04002D8E RID: 11662
		private static readonly string[] ᜃ;

		// Token: 0x04002D8F RID: 11663
		private static readonly string[] ᜄ;

		// Token: 0x04002D90 RID: 11664
		internal static readonly string[] ᜅ;

		// Token: 0x04002D91 RID: 11665
		private List<Color> ᜆ = new List<Color>();

		// Token: 0x04002D92 RID: 11666
		private bool[] \u2593\u00AC\u007F\u009E;

		// Token: 0x04002D93 RID: 11667
		private Dictionary<Font, int> ᜇ = new Dictionary<Font, int>();

		// Token: 0x04002D94 RID: 11668
		private Dictionary<Color, int> ᜈ = new Dictionary<Color, int>();

		// Token: 0x04002D95 RID: 11669
		private bool ᜉ;

		// Token: 0x04002D96 RID: 11670
		private TextWriter ᜊ;

		// Token: 0x04002D97 RID: 11671
		private bool ᜋ;

		// Token: 0x04002D98 RID: 11672
		private bool ᜌ;

		// Token: 0x04002D99 RID: 11673
		private static readonly char[] ᜍ;
	}
}
