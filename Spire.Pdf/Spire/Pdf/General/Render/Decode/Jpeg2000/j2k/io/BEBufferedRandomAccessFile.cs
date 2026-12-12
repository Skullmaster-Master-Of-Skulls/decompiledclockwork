using System;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io
{
	// Token: 0x02000D8A RID: 3466
	public class BEBufferedRandomAccessFile : BufferedRandomAccessFile, RandomAccessIO, EndianType
	{
		// Token: 0x060067CB RID: 26571 RVA: 0x00543214 File Offset: 0x00542214
		public BEBufferedRandomAccessFile(FileInfo file, string mode, int bufferSize)
			: base(file, mode, bufferSize)
		{
			this.byte_Ordering = 0;
		}

		// Token: 0x060067CC RID: 26572 RVA: 0x00543234 File Offset: 0x00542234
		public BEBufferedRandomAccessFile(FileInfo file, string mode)
			: base(file, mode)
		{
			this.byte_Ordering = 0;
		}

		// Token: 0x060067CD RID: 26573 RVA: 0x00543250 File Offset: 0x00542250
		public BEBufferedRandomAccessFile(string name, string mode, int bufferSize)
			: base(name, mode, bufferSize)
		{
			this.byte_Ordering = 0;
		}

		// Token: 0x060067CE RID: 26574 RVA: 0x00543270 File Offset: 0x00542270
		public BEBufferedRandomAccessFile(string name, string mode)
			: base(name, mode)
		{
			this.byte_Ordering = 0;
		}

		// Token: 0x060067CF RID: 26575 RVA: 0x0054328C File Offset: 0x0054228C
		public override void writeShort(int v)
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
			base.write(spr\u238D.ᜀ(v, 8));
			base.write(v);
		}

		// Token: 0x060067D0 RID: 26576 RVA: 0x005432DC File Offset: 0x005422DC
		public override void writeInt(int v)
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
			base.write(spr\u238D.ᜀ(v, 24));
			base.write(spr\u238D.ᜀ(v, 16));
			base.write(spr\u238D.ᜀ(v, 8));
			base.write(v);
		}

		// Token: 0x060067D1 RID: 26577 RVA: 0x00543348 File Offset: 0x00542348
		public override void writeLong(long v)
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
			base.write((int)spr\u238D.ᜀ(v, 56));
			base.write((int)spr\u238D.ᜀ(v, 48));
			base.write((int)spr\u238D.ᜀ(v, 40));
			base.write((int)spr\u238D.ᜀ(v, 32));
			base.write((int)spr\u238D.ᜀ(v, 24));
			base.write((int)spr\u238D.ᜀ(v, 16));
			base.write((int)spr\u238D.ᜀ(v, 8));
			base.write((int)v);
		}

		// Token: 0x060067D2 RID: 26578 RVA: 0x005433F4 File Offset: 0x005423F4
		public override void writeFloat(float v)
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
			int num = BitConverter.ToInt32(BitConverter.GetBytes(v), 0);
			base.write(spr\u238D.ᜀ(num, 24));
			base.write(spr\u238D.ᜀ(num, 16));
			base.write(spr\u238D.ᜀ(num, 8));
			base.write(num);
		}

		// Token: 0x060067D3 RID: 26579 RVA: 0x0054346C File Offset: 0x0054246C
		public override void writeDouble(double v)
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
			long num = BitConverter.ToInt64(BitConverter.GetBytes(v), 0);
			base.write((int)spr\u238D.ᜀ(num, 56));
			base.write((int)spr\u238D.ᜀ(num, 48));
			base.write((int)spr\u238D.ᜀ(num, 40));
			base.write((int)spr\u238D.ᜀ(num, 32));
			base.write((int)spr\u238D.ᜀ(num, 24));
			base.write((int)spr\u238D.ᜀ(num, 16));
			base.write((int)spr\u238D.ᜀ(num, 8));
			base.write((int)num);
		}

		// Token: 0x060067D4 RID: 26580 RVA: 0x00543524 File Offset: 0x00542524
		public override short readShort()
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
			return (short)(((int)base.read() << 8) | (int)base.read());
		}

		// Token: 0x060067D5 RID: 26581 RVA: 0x00543570 File Offset: 0x00542570
		public override int readUnsignedShort()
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
			return ((int)base.read() << 8) | (int)base.read();
		}

		// Token: 0x060067D6 RID: 26582 RVA: 0x005435BC File Offset: 0x005425BC
		public override int readInt()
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
			return ((int)base.read() << 24) | ((int)base.read() << 16) | ((int)base.read() << 8) | (int)base.read();
		}

		// Token: 0x060067D7 RID: 26583 RVA: 0x0054361C File Offset: 0x0054261C
		public override long readUnsignedInt()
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
			return (long)(((int)base.read() << 24) | ((int)base.read() << 16) | ((int)base.read() << 8) | (int)base.read());
		}

		// Token: 0x060067D8 RID: 26584 RVA: 0x0054367C File Offset: 0x0054267C
		public override long readLong()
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
			return (long)(((ulong)base.read() << 56) | ((ulong)base.read() << 48) | ((ulong)base.read() << 40) | ((ulong)base.read() << 32) | ((ulong)base.read() << 24) | ((ulong)base.read() << 16) | ((ulong)base.read() << 8) | (ulong)base.read());
		}

		// Token: 0x060067D9 RID: 26585 RVA: 0x0054370C File Offset: 0x0054270C
		public override float readFloat()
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
			return BitConverter.ToSingle(BitConverter.GetBytes(((int)base.read() << 24) | ((int)base.read() << 16) | ((int)base.read() << 8) | (int)base.read()), 0);
		}

		// Token: 0x060067DA RID: 26586 RVA: 0x00543778 File Offset: 0x00542778
		public override double readDouble()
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
			return BitConverter.ToDouble(BitConverter.GetBytes((long)(((ulong)base.read() << 56) | ((ulong)base.read() << 48) | ((ulong)base.read() << 40) | ((ulong)base.read() << 32) | ((ulong)base.read() << 24) | ((ulong)base.read() << 16) | ((ulong)base.read() << 8) | (ulong)base.read())), 0);
		}

		// Token: 0x060067DB RID: 26587 RVA: 0x00543814 File Offset: 0x00542814
		public override string ToString()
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
			return base.ToString() + PdfNamedAction.b("詿삁\ued83\ue185ꖇ쾉\ue28b\uea8d憐\uf391望뚕\uf797\ue899\uf89bﮝ튟쮡쪣솥", num);
		}
	}
}
