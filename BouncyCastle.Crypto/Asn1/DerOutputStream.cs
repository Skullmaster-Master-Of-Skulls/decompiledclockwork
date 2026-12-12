using System;
using System.IO;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001BD RID: 445
	public class DerOutputStream : FilterStream
	{
		// Token: 0x06000B25 RID: 2853 RVA: 0x0002D3C8 File Offset: 0x0002C3C8
		public DerOutputStream(Stream os)
			: base(os)
		{
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x0002D3DC File Offset: 0x0002C3DC
		private void WriteLength(int length)
		{
			if (length > 127)
			{
				int num = 1;
				uint num2 = (uint)length;
				while ((num2 >>= 8) != 0U)
				{
					num++;
				}
				this.WriteByte((byte)(num | 128));
				for (int i = (num - 1) * 8; i >= 0; i -= 8)
				{
					this.WriteByte((byte)(length >> i));
				}
				return;
			}
			this.WriteByte((byte)length);
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x0002D434 File Offset: 0x0002C434
		internal void WriteEncoded(int tag, byte[] bytes)
		{
			this.WriteByte((byte)tag);
			this.WriteLength(bytes.Length);
			this.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0002D460 File Offset: 0x0002C460
		internal void WriteEncoded(int tag, byte first, byte[] bytes)
		{
			this.WriteByte((byte)tag);
			this.WriteLength(bytes.Length + 1);
			this.WriteByte(first);
			this.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x06000B29 RID: 2857 RVA: 0x0002D494 File Offset: 0x0002C494
		internal void WriteEncoded(int tag, byte[] bytes, int offset, int length)
		{
			this.WriteByte((byte)tag);
			this.WriteLength(length);
			this.Write(bytes, offset, length);
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0002D4BC File Offset: 0x0002C4BC
		internal void WriteTag(int flags, int tagNo)
		{
			if (tagNo < 31)
			{
				this.WriteByte((byte)(flags | tagNo));
				return;
			}
			this.WriteByte((byte)(flags | 31));
			if (tagNo < 128)
			{
				this.WriteByte((byte)tagNo);
				return;
			}
			byte[] array = new byte[5];
			int num = array.Length;
			array[--num] = (byte)(tagNo & 127);
			do
			{
				tagNo >>= 7;
				array[--num] = (byte)((tagNo & 127) | 128);
			}
			while (tagNo > 127);
			this.Write(array, num, array.Length - num);
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x0002D538 File Offset: 0x0002C538
		internal void WriteEncoded(int flags, int tagNo, byte[] bytes)
		{
			this.WriteTag(flags, tagNo);
			this.WriteLength(bytes.Length);
			this.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0002D564 File Offset: 0x0002C564
		protected void WriteNull()
		{
			this.WriteByte(5);
			this.WriteByte(0);
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x0002D580 File Offset: 0x0002C580
		[Obsolete("Use version taking an Asn1Encodable arg instead")]
		public virtual void WriteObject(object obj)
		{
			if (obj == null)
			{
				this.WriteNull();
				return;
			}
			if (obj is Asn1Object)
			{
				((Asn1Object)obj).Encode(this);
				return;
			}
			if (obj is Asn1Encodable)
			{
				((Asn1Encodable)obj).ToAsn1Object().Encode(this);
				return;
			}
			throw new IOException("object not Asn1Object");
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x0002D5D0 File Offset: 0x0002C5D0
		public virtual void WriteObject(Asn1Encodable obj)
		{
			if (obj == null)
			{
				this.WriteNull();
				return;
			}
			obj.ToAsn1Object().Encode(this);
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x0002D5F4 File Offset: 0x0002C5F4
		public virtual void WriteObject(Asn1Object obj)
		{
			if (obj == null)
			{
				this.WriteNull();
				return;
			}
			obj.Encode(this);
		}
	}
}
