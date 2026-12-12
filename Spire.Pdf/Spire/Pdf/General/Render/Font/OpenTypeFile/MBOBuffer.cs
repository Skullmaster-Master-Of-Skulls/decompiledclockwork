using System;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x0200028D RID: 653
	public class MBOBuffer
	{
		// Token: 0x0600110F RID: 4367 RVA: 0x000ECFCC File Offset: 0x000EBFCC
		public MBOBuffer()
		{
			this.ᜃ = -1L;
			this.ᜄ = 0U;
			this.ᜅ = 0U;
			this.ᜀ = null;
			this.ᜂ = 0U;
			this.ᜁ = false;
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x000ED00C File Offset: 0x000EC00C
		public MBOBuffer(uint length)
		{
			this.ᜃ = -1L;
			this.ᜄ = length;
			this.ᜅ = (uint)MBOBuffer.CalcPadBytes((int)length, 4);
			this.ᜀ = new byte[this.ᜄ + this.ᜅ];
			this.ᜂ = 0U;
			this.ᜁ = false;
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x000ED064 File Offset: 0x000EC064
		public MBOBuffer(uint filepos, uint length)
		{
			this.ᜃ = (long)((ulong)filepos);
			this.ᜄ = length;
			this.ᜅ = (uint)MBOBuffer.CalcPadBytes((int)length, 4);
			this.ᜀ = new byte[this.ᜄ + this.ᜅ];
			this.ᜂ = 0U;
			this.ᜁ = false;
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x000ED0BC File Offset: 0x000EC0BC
		public static bool BinaryEqual(MBOBuffer buf1, MBOBuffer buf2)
		{
			int num = 4;
			for (;;)
			{
				byte[] buffer;
				int num2;
				byte[] buffer2;
				switch (num)
				{
				case 0:
					return true;
				case 1:
					if (buffer[num2] == buffer2[num2])
					{
						if (true)
						{
						}
						num2++;
						num = 7;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return false;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 2:
					goto IL_00A6;
				case 3:
					goto IL_00A2;
				case 5:
					return false;
				case 6:
					if (num2 >= buffer.Length)
					{
						num = 0;
						continue;
					}
					num = 1;
					continue;
				case 7:
					goto IL_00A6;
				}
				if (buf1.GetLength() != buf2.GetLength())
				{
					num = 5;
					continue;
				}
				buffer = buf1.GetBuffer();
				buffer2 = buf2.GetBuffer();
				num2 = 0;
				num = 2;
				continue;
				IL_00A6:
				num = 6;
			}
			return false;
			IL_00A2:
			return false;
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x000ED1B0 File Offset: 0x000EC1B0
		public uint CalcChecksum()
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0077;
				case 1:
					this.ᜂ = this.ᜀ();
					this.ᜁ = true;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
				if (true)
				{
				}
				if (this.ᜁ)
				{
					break;
				}
				num = 1;
			}
			IL_0077:
			return this.ᜂ;
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x000ED23C File Offset: 0x000EC23C
		public static int CalcPadBytes(int nLength, int nByteAlignment)
		{
			int num2;
			for (;;)
			{
				int num;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0048:
					if (num == 0)
					{
						return num2;
					}
					num3 = 2;
					break;
				default:
					if (false)
					{
					}
					num2 = 0;
					num = nLength % nByteAlignment;
					num3 = 0;
					break;
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0048;
					case 1:
						return num2;
					case 2:
						num2 = nByteAlignment - num;
						if (true)
						{
						}
						num3 = 1;
						continue;
					}
					break;
				}
			}
			return num2;
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x000ED2B8 File Offset: 0x000EC2B8
		private uint ᜀ()
		{
			uint num;
			for (;;)
			{
				num = 0U;
				uint num2 = (this.ᜄ + 3U) / 4U;
				uint num3 = 0U;
				int num4;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0063:
					num += this.GetUint(num3 * 4U);
					num3 += 1U;
					if (true)
					{
					}
					num4 = 2;
					break;
				default:
					if (false)
					{
					}
					num4 = 1;
					break;
				}
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num3 >= num2)
						{
							num4 = 3;
							continue;
						}
						goto IL_0063;
					case 1:
						goto IL_004D;
					case 2:
						goto IL_004D;
					case 3:
						return num;
					}
					break;
					IL_004D:
					num4 = 0;
				}
			}
			return num;
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x000ED358 File Offset: 0x000EC358
		public byte[] GetBuffer()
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

		// Token: 0x06001117 RID: 4375 RVA: 0x000ED39C File Offset: 0x000EC39C
		public byte GetByte(uint offset)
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
			return this.ᜀ[(int)((UIntPtr)offset)];
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x000ED3E0 File Offset: 0x000EC3E0
		public OTF2Dot14 GetF2Dot14(uint offset)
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
			return new OTF2Dot14(this.GetShort(offset));
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x000ED428 File Offset: 0x000EC428
		public long GetFilePos()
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

		// Token: 0x0600111A RID: 4378 RVA: 0x000ED46C File Offset: 0x000EC46C
		public OTFixed GetFixed(uint offset)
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
			OTFixed otfixed;
			otfixed.mantissa = this.GetShort(offset);
			otfixed.fraction = this.GetUshort(offset + 2U);
			return otfixed;
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x000ED4C8 File Offset: 0x000EC4C8
		public int GetInt(uint offset)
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
			return ((int)this.ᜀ[(int)((UIntPtr)offset)] << 24) | ((int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 1U))))] << 16) | ((int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 2U))))] << 8) | (int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 3U))))];
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x000ED558 File Offset: 0x000EC558
		public uint GetLength()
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
			return this.ᜄ;
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x000ED59C File Offset: 0x000EC59C
		public long GetLong(uint offset)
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
			return (long)(((int)this.ᜀ[(int)((UIntPtr)offset)] << 24) | ((int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 1U))))] << 16) | ((int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 2U))))] << 8) | (int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 3U))))] | ((int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 4U))))] << 24) | ((int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 5U))))] << 16) | ((int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 6U))))] << 8) | (int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 7U))))]);
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x000ED68C File Offset: 0x000EC68C
		public static int GetMBOint(byte[] buf, uint offset)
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
			return ((int)buf[(int)((UIntPtr)offset)] << 24) | ((int)buf[(int)((IntPtr)((long)((ulong)(offset + 1U))))] << 16) | ((int)buf[(int)((IntPtr)((long)((ulong)(offset + 2U))))] << 8) | (int)buf[(int)((IntPtr)((long)((ulong)(offset + 3U))))];
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x000ED708 File Offset: 0x000EC708
		public static short GetMBOshort(byte[] buf, uint offset)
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
			return (short)(((int)buf[(int)((UIntPtr)offset)] << 8) | (int)buf[(int)((IntPtr)((long)((ulong)(offset + 1U))))]);
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x000ED75C File Offset: 0x000EC75C
		public static uint GetMBOuint(byte[] buf, uint offset)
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
			return (uint)(((int)buf[(int)((UIntPtr)offset)] << 24) | ((int)buf[(int)((IntPtr)((long)((ulong)(offset + 1U))))] << 16) | ((int)buf[(int)((IntPtr)((long)((ulong)(offset + 2U))))] << 8) | (int)buf[(int)((IntPtr)((long)((ulong)(offset + 3U))))]);
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x000ED7D8 File Offset: 0x000EC7D8
		public static ushort GetMBOushort(byte[] buf, uint offset)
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
			return (ushort)(((int)buf[(int)((UIntPtr)offset)] << 8) | (int)buf[(int)((IntPtr)((long)((ulong)(offset + 1U))))]);
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x000ED82C File Offset: 0x000EC82C
		public uint GetPaddedLength()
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
			return this.ᜄ + this.ᜅ;
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x000ED874 File Offset: 0x000EC874
		public sbyte GetSbyte(uint offset)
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
			return (sbyte)this.ᜀ[(int)((UIntPtr)offset)];
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x000ED8BC File Offset: 0x000EC8BC
		public short GetShort(uint offset)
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
			return (short)(((int)this.ᜀ[(int)((UIntPtr)offset)] << 8) | (int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 1U))))]);
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x000ED91C File Offset: 0x000EC91C
		public OTTag GetTag(uint offset)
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
			return new OTTag(this.GetBuffer(), offset);
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x000ED964 File Offset: 0x000EC964
		public uint GetUint(uint offset)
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
			return (uint)(((int)this.ᜀ[(int)((UIntPtr)offset)] << 24) | ((int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 1U))))] << 16) | ((int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 2U))))] << 8) | (int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 3U))))]);
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x000ED9F4 File Offset: 0x000EC9F4
		public ulong GetUlong(uint offset)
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
			return (ulong)((long)(((int)this.ᜀ[(int)((UIntPtr)offset)] << 24) | ((int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 1U))))] << 16) | ((int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 2U))))] << 8) | (int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 3U))))] | ((int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 4U))))] << 24) | ((int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 5U))))] << 16) | ((int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 6U))))] << 8) | (int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 7U))))]));
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x000EDAE4 File Offset: 0x000ECAE4
		public ushort GetUshort(uint offset)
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
			return (ushort)(((int)this.ᜀ[(int)((UIntPtr)offset)] << 8) | (int)this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 1U))))]);
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x000EDB44 File Offset: 0x000ECB44
		public void SetBuf(byte[] buf)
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
			this.ᜄ = (uint)buf.Length;
			this.ᜅ = (uint)MBOBuffer.CalcPadBytes((int)this.ᜄ, 4);
			this.ᜀ = new byte[this.ᜄ + this.ᜅ];
			buf.CopyTo(this.ᜀ, 0);
			this.ᜄ = (uint)buf.Length;
			this.ᜁ = false;
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x000EDBD0 File Offset: 0x000ECBD0
		public void SetByte(byte value, uint offset)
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
			this.ᜀ[(int)((UIntPtr)offset)] = value;
			this.ᜁ = false;
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x000EDC1C File Offset: 0x000ECC1C
		public void SetFixed(OTFixed value, uint offset)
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
			uint @uint = value.GetUint();
			this.SetUint(@uint, offset);
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x000EDC68 File Offset: 0x000ECC68
		public void SetInt(int value, uint offset)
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
			this.ᜀ[(int)((UIntPtr)offset)] = (byte)(value >> 24);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 1U))))] = (byte)(value >> 16);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 2U))))] = (byte)(value >> 8);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 3U))))] = (byte)value;
			this.ᜁ = false;
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x000EDD04 File Offset: 0x000ECD04
		public void SetLong(long value, uint offset)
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
			this.ᜀ[(int)((UIntPtr)offset)] = (byte)(value >> 56);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 1U))))] = (byte)(value >> 48);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 2U))))] = (byte)(value >> 40);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 3U))))] = (byte)(value >> 32);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 4U))))] = (byte)(value >> 24);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 5U))))] = (byte)(value >> 16);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 6U))))] = (byte)(value >> 8);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 7U))))] = (byte)value;
			this.ᜁ = false;
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x000EDE08 File Offset: 0x000ECE08
		public void SetSbyte(sbyte value, uint offset)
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
			this.ᜀ[(int)((UIntPtr)offset)] = (byte)value;
			this.ᜁ = false;
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x000EDE58 File Offset: 0x000ECE58
		public void SetShort(short value, uint offset)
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
			this.ᜀ[(int)((UIntPtr)offset)] = (byte)(value >> 8);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 1U))))] = (byte)value;
			this.ᜁ = false;
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x000EDEC0 File Offset: 0x000ECEC0
		public void SetTag(OTTag tag, uint offset)
		{
			if (true)
			{
			}
			for (;;)
			{
				byte[] bytes = tag.GetBytes();
				int num = 0;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0065:
					this.ᜀ[(int)((IntPtr)((long)((ulong)offset + (ulong)((long)num))))] = bytes[num];
					num++;
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					num2 = 1;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0063;
					case 1:
						goto IL_004F;
					case 2:
						goto IL_004F;
					case 3:
						if (num >= 4)
						{
							num2 = 0;
							continue;
						}
						goto IL_0065;
					}
					break;
					IL_004F:
					num2 = 3;
				}
			}
			IL_0063:
			this.ᜁ = false;
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x000EDF70 File Offset: 0x000ECF70
		public void SetUint(uint value, uint offset)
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
			this.ᜀ[(int)((UIntPtr)offset)] = (byte)(value >> 24);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 1U))))] = (byte)(value >> 16);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 2U))))] = (byte)(value >> 8);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 3U))))] = (byte)value;
			this.ᜁ = false;
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x000EE00C File Offset: 0x000ED00C
		public void SetUlong(ulong value, uint offset)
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
			this.ᜀ[(int)((UIntPtr)offset)] = (byte)(value >> 56);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 1U))))] = (byte)(value >> 48);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 2U))))] = (byte)(value >> 40);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 3U))))] = (byte)(value >> 32);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 4U))))] = (byte)(value >> 24);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 5U))))] = (byte)(value >> 16);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 6U))))] = (byte)(value >> 8);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 7U))))] = (byte)value;
			this.ᜁ = false;
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x000EE110 File Offset: 0x000ED110
		public void SetUshort(ushort value, uint offset)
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
			this.ᜀ[(int)((UIntPtr)offset)] = (byte)(value >> 8);
			this.ᜀ[(int)((IntPtr)((long)((ulong)(offset + 1U))))] = (byte)value;
			this.ᜁ = false;
		}

		// Token: 0x0400113F RID: 4415
		private byte[] ᜀ;

		// Token: 0x04001140 RID: 4416
		private bool ᜁ;

		// Token: 0x04001141 RID: 4417
		private uint ᜂ;

		// Token: 0x04001142 RID: 4418
		private long[] \u25D8\u009D\u008F\u00A6;

		// Token: 0x04001143 RID: 4419
		private long ᜃ;

		// Token: 0x04001144 RID: 4420
		private byte \u2609\u0095\u009B\u0084;

		// Token: 0x04001145 RID: 4421
		private long \u2609\u008C\u009A\u008B;

		// Token: 0x04001146 RID: 4422
		private uint ᜄ;

		// Token: 0x04001147 RID: 4423
		private uint ᜅ;
	}
}
