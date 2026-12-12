using System;
using System.Collections;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x020009A0 RID: 2464
internal class spr\u1ABC
{
	// Token: 0x06004BAB RID: 19371 RVA: 0x003C542C File Offset: 0x003C442C
	public spr\u1ABC()
	{
		this.ᜁ = new ArrayList();
		this.ᜂ = Guid.Empty;
		base..ctor();
	}

	// Token: 0x06004BAC RID: 19372 RVA: 0x003C5458 File Offset: 0x003C4458
	public spr\u1ABC(Stream A_0)
	{
		int num = 0;
		this.ᜁ = new ArrayList();
		this.ᜂ = Guid.Empty;
		base..ctor();
		A_0.Position = 0L;
		BinaryReader binaryReader = new BinaryReader(A_0, Encoding.Unicode);
		binaryReader.ReadUInt16();
		ushort num2 = binaryReader.ReadUInt16();
		if (num2 != 0)
		{
			throw new NotSupportedException(PdfNamedAction.b("㵽\ue17f\uec81\uea83\ue985ﲇꪉﺋ\ueb8d\uf18f\uf691뒓\ue695\uea97\uf599\uec9bﮝ튟횡\udda3蚥\udba7쾩\ud8ab躭\ud9af\udcb1钳습킷펹쾻麽ꚿ귁뛃ꯅ꧇뻉\ue2cb", num));
		}
		binaryReader.ReadUInt32();
		this.ᜂ = new Guid(binaryReader.ReadBytes(16));
		int num3 = binaryReader.ReadInt32();
		Guid[] array = new Guid[num3];
		int[] array2 = new int[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = new Guid(binaryReader.ReadBytes(16));
			array2[i] = binaryReader.ReadInt32();
		}
		for (int j = 0; j < num3; j++)
		{
			binaryReader.BaseStream.Position = (long)array2[j];
			this.ᜁ.Add(new spr\u1FCD(array[j], binaryReader));
		}
	}

	// Token: 0x06004BAD RID: 19373 RVA: 0x003C5578 File Offset: 0x003C4578
	public ArrayList ᜀ()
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

	// Token: 0x06004BAE RID: 19374 RVA: 0x003C55BC File Offset: 0x003C45BC
	public void ᜀ(Stream A_0)
	{
		switch (0)
		{
		default:
		{
			MemoryStream memoryStream;
			for (;;)
			{
				IL_0027:
				BinaryWriter binaryWriter = new BinaryWriter(A_0, Encoding.Unicode);
				binaryWriter.Write(65534);
				binaryWriter.Write(0);
				binaryWriter.Write(131333U);
				binaryWriter.Write(this.ᜂ.ToByteArray());
				binaryWriter.Write(this.ᜁ.Count);
				int num = (int)A_0.Position + 20 * this.ᜁ.Count;
				memoryStream = new MemoryStream();
				int num2 = 0;
				for (;;)
				{
					if (true)
					{
					}
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_00CD;
						case 1:
							goto IL_00A7;
						case 2:
							goto IL_00A7;
						case 3:
						{
							if (num2 >= this.ᜁ.Count)
							{
								num3 = 0;
								continue;
							}
							spr\u1FCD spr_u1FCD = (spr\u1FCD)this.ᜁ[num2];
							binaryWriter.Write(spr_u1FCD.ᜁ().ToByteArray());
							int num4 = num + (int)memoryStream.Length;
							binaryWriter.Write(num4);
							byte[] array = spr_u1FCD.ᜀ();
							memoryStream.Write(array, 0, array.Length);
							num2++;
							num3 = 2;
							continue;
						}
						}
						goto IL_0027;
						IL_00A7:
						num3 = 3;
					}
					IL_00CD:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00E3;
					}
				}
			}
			IL_00E3:
			if (false)
			{
			}
			A_0.Write(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
			return;
		}
		}
	}

	// Token: 0x04003616 RID: 13846
	private const int ᜀ = 20;

	// Token: 0x04003617 RID: 13847
	private readonly ArrayList ᜁ;

	// Token: 0x04003618 RID: 13848
	private Guid ᜂ;
}
