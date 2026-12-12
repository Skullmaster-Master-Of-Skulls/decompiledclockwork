using System;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000253 RID: 595
	public class OTTag
	{
		// Token: 0x06000F9C RID: 3996 RVA: 0x000E011C File Offset: 0x000DF11C
		public OTTag(byte[] tagbuf)
		{
			this.ᜀ = new byte[4];
			for (int i = 0; i < 4; i++)
			{
				this.ᜀ[i] = tagbuf[i];
			}
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x000E0158 File Offset: 0x000DF158
		public OTTag(byte[] tagbuf, uint offset)
		{
			this.ᜀ = new byte[4];
			for (int i = 0; i < 4; i++)
			{
				this.ᜀ[i] = tagbuf[(int)((IntPtr)((long)i + (long)((ulong)offset)))];
			}
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x000E01A0 File Offset: 0x000DF1A0
		public override bool Equals(object obj)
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
			return this == (OTTag)obj;
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x000E01E8 File Offset: 0x000DF1E8
		public byte[] GetBytes()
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

		// Token: 0x06000FA0 RID: 4000 RVA: 0x000E022C File Offset: 0x000DF22C
		public override int GetHashCode()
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
			return base.GetHashCode();
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x000E0270 File Offset: 0x000DF270
		public bool IsValid()
		{
			for (;;)
			{
				int num = 0;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_007E;
					case 1:
						goto IL_00CE;
					case 2:
						return true;
					case 3:
						if (num >= 4)
						{
							num2 = 2;
							continue;
						}
						num2 = 7;
						continue;
					case 4:
						if (true)
						{
						}
						num2 = 6;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007E;
						default:
							if (false)
							{
							}
							goto IL_007E;
						}
						break;
					case 6:
						if (this.ᜀ[num] > 126)
						{
							num2 = 1;
							continue;
						}
						num++;
						num2 = 0;
						continue;
					case 7:
						if (this.ᜀ[num] >= 32)
						{
							num2 = 4;
							continue;
						}
						return false;
					}
					break;
					IL_007E:
					num2 = 3;
				}
			}
			return false;
			IL_00CE:
			return false;
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x000E0350 File Offset: 0x000DF350
		public static bool operator ==(OTTag t1, OTTag t2)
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
			uint num = t1;
			uint num2 = t2;
			return num == num2;
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x000E03A0 File Offset: 0x000DF3A0
		public static implicit operator string(OTTag tag)
		{
			string text;
			for (;;)
			{
				byte[] bytes = tag.GetBytes();
				text = "";
				int num = 0;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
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
							goto IL_0039;
						}
						break;
					case 1:
						return text;
					case 2:
						if (num >= 4)
						{
							num2 = 1;
							continue;
						}
						text += (char)bytes[num];
						num++;
						num2 = 0;
						continue;
					case 3:
						if (true)
						{
						}
						goto IL_0039;
					}
					break;
					IL_0039:
					num2 = 2;
				}
			}
			return text;
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x000E0440 File Offset: 0x000DF440
		public static implicit operator uint(OTTag tag)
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
			byte[] bytes = tag.GetBytes();
			uint num = 0U;
			num += (uint)((uint)bytes[0] << 24);
			num += (uint)((uint)bytes[1] << 16);
			num += (uint)((uint)bytes[2] << 8);
			return num + (uint)bytes[3];
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x000E04A4 File Offset: 0x000DF4A4
		public static implicit operator byte[](OTTag tag)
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
			return tag.GetBytes();
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x000E04E8 File Offset: 0x000DF4E8
		public static implicit operator OTTag(string value)
		{
			byte[] array;
			for (;;)
			{
				array = new byte[4];
				int num = 0;
				if (true)
				{
				}
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0033;
					case 1:
						goto IL_0047;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							goto IL_0033;
						}
						break;
					case 3:
						if (num >= 4)
						{
							num2 = 1;
							continue;
						}
						array[num] = (byte)value[num];
						num++;
						num2 = 2;
						continue;
					}
					break;
					IL_0033:
					num2 = 3;
				}
			}
			IL_0047:
			return new OTTag(array);
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x000E0584 File Offset: 0x000DF584
		public static implicit operator OTTag(uint tagvalue)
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
			return new OTTag(new byte[]
			{
				(byte)(((ulong)tagvalue & 18446744073692774400UL) >> 24),
				(byte)((tagvalue & 16711680U) >> 16),
				(byte)((tagvalue & 65280U) >> 8),
				(byte)(tagvalue & 255U)
			});
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x000E0604 File Offset: 0x000DF604
		public static bool operator !=(OTTag t1, OTTag t2)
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
			return !(t1 == t2);
		}

		// Token: 0x04001014 RID: 4116
		private int \u2460\u0099\u009A\u0088;

		// Token: 0x04001015 RID: 4117
		private byte[] \u2460\u00AB\u0086\u00A7;

		// Token: 0x04001016 RID: 4118
		private byte[] ᜀ;
	}
}
