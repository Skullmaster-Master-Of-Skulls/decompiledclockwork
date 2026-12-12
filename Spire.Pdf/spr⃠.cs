using System;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base.FileSystem;

// Token: 0x02000619 RID: 1561
internal class spr\u20E0
{
	// Token: 0x06002CAE RID: 11438 RVA: 0x00226654 File Offset: 0x00225654
	internal spr\u20E0()
	{
		this.ᜉ = DirEntryType.Invalid;
		this.ᜈ = DirEntryColor.Black;
		this.ᜋ = uint.MaxValue;
		this.ᜎ = uint.MaxValue;
		this.ᜅ = uint.MaxValue;
		this.ᜆ = Guid.Empty;
	}

	// Token: 0x06002CAF RID: 11439 RVA: 0x00226698 File Offset: 0x00225698
	internal spr\u20E0(string A_0, bool A_1, Guid A_2)
		: this()
	{
		this.ᜍ = A_0;
		this.ᜉ = (A_1 ? DirEntryType.Root : DirEntryType.Storage);
		this.ᜆ = A_2;
		this.ᜏ = (A_1 ? uint.MaxValue : 0U);
	}

	// Token: 0x06002CB0 RID: 11440 RVA: 0x002266DC File Offset: 0x002256DC
	internal spr\u20E0(string A_0, DirEntryType A_1, long A_2)
		: this()
	{
		this.ᜍ = A_0;
		this.ᜉ = A_1;
		this.ᜐ = A_2;
		this.ᜏ = uint.MaxValue;
	}

	// Token: 0x06002CB1 RID: 11441 RVA: 0x0022670C File Offset: 0x0022570C
	internal spr\u20E0(BinaryReader A_0)
	{
		int num = 12;
		base..ctor();
		int num2 = (int)A_0.BaseStream.Position;
		byte[] array = A_0.ReadBytes(64);
		if (array.Length < 64)
		{
			return;
		}
		int num3 = (int)A_0.ReadUInt16();
		if (num3 > 64)
		{
			return;
		}
		if (num3 > 0)
		{
			if (num3 > array.Length)
			{
				throw new InvalidOperationException(PdfNamedAction.b("\ude89\ue48b\ueb8d낏\ue191\ue093\ue495\ued97蓮\ue89b\ueb9d튟잡삣蚥\udba7\udea9쎫\udcad톯햱톳隵\udbb7햹캻첽떿닁냃ꏅ곇\ue4c9", num));
			}
			this.ᜍ = Encoding.Unicode.GetString(array, 0, num3 - 2);
		}
		else
		{
			this.ᜍ = null;
		}
		this.ᜉ = (DirEntryType)A_0.ReadByte();
		if (this.ᜉ == DirEntryType.Invalid)
		{
			A_0.BaseStream.Position = (long)(num2 + 128);
			return;
		}
		this.ᜈ = (DirEntryColor)A_0.ReadByte();
		this.ᜋ = A_0.ReadUInt32();
		this.ᜎ = A_0.ReadUInt32();
		this.ᜅ = A_0.ReadUInt32();
		this.ᜆ = new Guid(A_0.ReadBytes(16));
		this.ᜑ = A_0.ReadUInt32();
		this.ᜇ = A_0.ReadInt64();
		if (spr\u1CC6.ᜀ(A_0, 20))
		{
			this.ᜌ = A_0.ReadInt64();
			this.ᜏ = A_0.ReadUInt32();
			this.ᜐ = (long)((ulong)A_0.ReadUInt32());
			A_0.ReadInt32();
		}
	}

	// Token: 0x06002CB2 RID: 11442 RVA: 0x0022686C File Offset: 0x0022586C
	internal void ᜀ(BinaryWriter A_0)
	{
		int num = 5;
		byte[] array;
		int num3;
		for (;;)
		{
			array = new byte[64];
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00FF;
				case 1:
					goto IL_0075;
				case 2:
					goto IL_00F0;
				case 3:
					if (spr\u1CC6.ᜋ(this.ᜍ))
					{
						num2 = 4;
						continue;
					}
					num3 = 0;
					num2 = 0;
					continue;
				case 4:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0075;
					default:
					{
						if (false)
						{
						}
						byte[] bytes = Encoding.Unicode.GetBytes(this.ᜍ);
						num2 = 5;
						continue;
					}
					}
					break;
				case 5:
				{
					byte[] bytes;
					if (bytes.Length > 62)
					{
						num2 = 2;
						continue;
					}
					Array.Copy(bytes, 0, array, 0, bytes.Length);
					num3 = bytes.Length + 2;
					num2 = 1;
					continue;
				}
				}
				break;
			}
		}
		IL_0075:
		goto IL_0101;
		IL_00F0:
		throw new InvalidOperationException(string.Format(PdfNamedAction.b("힂\ued84\ue286ꦈ\ue58a\uec8c\ue28e\uf490뎒는\uec96ꦘ\ue69a몜뾞좠킢薤펦욨쒪趬쎮\udeb0\uddb2튴馶", num), this.ᜍ));
		IL_00FF:
		IL_0101:
		A_0.Write(array);
		A_0.Write((ushort)num3);
		A_0.Write((byte)this.ᜉ);
		A_0.Write((byte)this.ᜈ);
		A_0.Write(this.ᜋ);
		A_0.Write(this.ᜎ);
		A_0.Write(this.ᜅ);
		A_0.Write(this.ᜆ.ToByteArray());
		A_0.Write(this.ᜑ);
		A_0.Write(this.ᜇ);
		A_0.Write(this.ᜌ);
		A_0.Write(this.ᜏ);
		A_0.Write((uint)this.ᜐ);
		A_0.Write(0);
	}

	// Token: 0x0400233F RID: 9023
	internal const int ᜀ = 128;

	// Token: 0x04002340 RID: 9024
	internal const uint ᜁ = 4294967295U;

	// Token: 0x04002341 RID: 9025
	private const int ᜂ = 64;

	// Token: 0x04002342 RID: 9026
	private const int ᜃ = 16;

	// Token: 0x04002343 RID: 9027
	private const int ᜄ = 20;

	// Token: 0x04002344 RID: 9028
	internal uint ᜅ;

	// Token: 0x04002345 RID: 9029
	internal Guid ᜆ;

	// Token: 0x04002346 RID: 9030
	internal long ᜇ;

	// Token: 0x04002347 RID: 9031
	internal DirEntryColor ᜈ;

	// Token: 0x04002348 RID: 9032
	internal DirEntryType ᜉ;

	// Token: 0x04002349 RID: 9033
	internal bool ᜊ;

	// Token: 0x0400234A RID: 9034
	internal uint ᜋ;

	// Token: 0x0400234B RID: 9035
	internal long ᜌ;

	// Token: 0x0400234C RID: 9036
	internal string ᜍ;

	// Token: 0x0400234D RID: 9037
	internal uint ᜎ;

	// Token: 0x0400234E RID: 9038
	internal uint ᜏ;

	// Token: 0x0400234F RID: 9039
	internal long ᜐ;

	// Token: 0x04002350 RID: 9040
	internal uint ᜑ;
}
