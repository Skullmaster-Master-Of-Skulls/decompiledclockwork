using System;
using System.Drawing.Imaging;
using System.IO;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x02000B9D RID: 2973
internal class spr\u251E
{
	// Token: 0x06005D0E RID: 23822 RVA: 0x004A3D4C File Offset: 0x004A2D4C
	public spr\u251E(sprὯ A_0, sprᰅ A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x06005D0F RID: 23823 RVA: 0x004A3D70 File Offset: 0x004A2D70
	public sprᡐ ᜃ(long A_0)
	{
		for (;;)
		{
			for (;;)
			{
				this.ᜀ.ReadInt32();
				EmfPlusImageDataType emfPlusImageDataType = (EmfPlusImageDataType)this.ᜀ.ReadInt32();
				EmfPlusImageDataType emfPlusImageDataType2 = emfPlusImageDataType;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0095;
					case 1:
						if (true)
						{
						}
						switch (emfPlusImageDataType2)
						{
						case EmfPlusImageDataType.ImageDataTypeUnknown:
							goto IL_0088;
						case EmfPlusImageDataType.ImageDataTypeBitmap:
							goto IL_0080;
						case EmfPlusImageDataType.ImageDataTypeMetafile:
							goto IL_0097;
						default:
							num = 2;
							continue;
						}
						break;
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
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
		}
		IL_0080:
		return this.ᜂ(A_0);
		IL_0088:
		return null;
		IL_0095:
		throw new ArgumentOutOfRangeException();
		IL_0097:
		return this.ᜀ(A_0);
	}

	// Token: 0x06005D10 RID: 23824 RVA: 0x004A3E24 File Offset: 0x004A2E24
	private sprἰ ᜂ(long A_0)
	{
		int num;
		int num2;
		int num3;
		PixelFormat pixelFormat;
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
				for (;;)
				{
					num = this.ᜀ.ReadInt32();
					num2 = this.ᜀ.ReadInt32();
					num3 = this.ᜀ.ReadInt32();
					pixelFormat = (PixelFormat)this.ᜀ.ReadInt32();
					EmfPlusBitmapDataType emfPlusBitmapDataType = (EmfPlusBitmapDataType)this.ᜀ.ReadInt32();
					EmfPlusBitmapDataType emfPlusBitmapDataType2 = emfPlusBitmapDataType;
					if (true)
					{
					}
					int num4 = 1;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							goto IL_00E1;
						case 1:
							switch (emfPlusBitmapDataType2)
							{
							case EmfPlusBitmapDataType.BitmapDataTypePixel:
								goto IL_00C5;
							case EmfPlusBitmapDataType.BitmapDataTypeCompressed:
								goto IL_00B8;
							default:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0000;
								default:
									if (false)
									{
									}
									num4 = 2;
									continue;
								}
								break;
							}
							break;
						case 2:
							num4 = 0;
							continue;
						}
						break;
					}
				}
				break;
			}
		}
		IL_00B8:
		return new sprἰ(this.ᜁ(A_0));
		IL_00C5:
		return new sprἰ(this.ᜀ(num, num2, num3, pixelFormat));
		IL_00E1:
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x06005D11 RID: 23825 RVA: 0x004A3F1C File Offset: 0x004A2F1C
	private byte[] ᜁ(long A_0)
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
		return this.ᜀ.ReadBytes((int)(A_0 - this.ᜀ.BaseStream.Position));
	}

	// Token: 0x06005D12 RID: 23826 RVA: 0x004A3F78 File Offset: 0x004A2F78
	private byte[] ᜀ(int A_0, int A_1, int A_2, PixelFormat A_3)
	{
		switch (0)
		{
		default:
		{
			for (;;)
			{
				spr\u2262[] array = null;
				int num = 2;
				for (;;)
				{
					spr\u2091 spr_u;
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						array = this.ᜀ();
						num = 1;
						continue;
					case 1:
						goto IL_0114;
					case 2:
						if ((A_3 & PixelFormat.Indexed) != PixelFormat.Indexed)
						{
							goto IL_0114;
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
							num = 0;
							continue;
						}
						break;
					case 3:
						try
						{
							MemoryStream memoryStream = new MemoryStream();
							try
							{
								spr_u.ᜂ(memoryStream);
								memoryStream.Position = 0L;
								return memoryStream.ToArray();
							}
							finally
							{
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_00D3;
									case 2:
										((IDisposable)memoryStream).Dispose();
										num = 0;
										continue;
									}
									if (memoryStream == null)
									{
										break;
									}
									num = 2;
								}
								IL_00D3:;
							}
						}
						finally
						{
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									((IDisposable)spr_u).Dispose();
									num = 2;
									continue;
								case 2:
									goto IL_0111;
								}
								if (spr_u == null)
								{
									break;
								}
								num = 0;
							}
							IL_0111:;
						}
						goto IL_0114;
					}
					break;
					IL_0114:
					int num2 = A_1 * A_2;
					byte[] array2 = this.ᜀ.ReadBytes(num2);
					spr_u = new spr\u2091(A_0, A_1, A_2, A_3, array2, array);
					num = 3;
				}
			}
			byte[] array3;
			return array3;
		}
		}
	}

	// Token: 0x06005D13 RID: 23827 RVA: 0x004A4110 File Offset: 0x004A3110
	private spr\u2262[] ᜀ()
	{
		spr\u2262[] array;
		for (;;)
		{
			for (;;)
			{
				this.ᜀ.ReadInt32();
				int num = this.ᜀ.ReadInt32();
				array = new spr\u2262[num];
				int num2 = 0;
				int num3 = 3;
				for (;;)
				{
					switch (num3)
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
							if (num2 >= num)
							{
								if (true)
								{
								}
								num3 = 1;
								continue;
							}
							array[num2] = this.ᜀ.ᜄ();
							num2++;
							num3 = 2;
							continue;
						}
						break;
					case 1:
						return array;
					case 2:
						goto IL_004D;
					case 3:
						goto IL_004D;
					}
					break;
					IL_004D:
					num3 = 0;
				}
			}
		}
		return array;
	}

	// Token: 0x06005D14 RID: 23828 RVA: 0x004A41C8 File Offset: 0x004A31C8
	private sprỐ ᜀ(long A_0)
	{
		EmfPlusMetafileDataType emfPlusMetafileDataType;
		byte[] array;
		for (;;)
		{
			emfPlusMetafileDataType = (EmfPlusMetafileDataType)this.ᜀ.ReadInt32();
			this.ᜀ.ReadInt32();
			int num = (int)(A_0 - this.ᜀ.BaseStream.Position);
			int num2;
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
				num2 = 1;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (array == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_00CB;
				case 1:
					if (emfPlusMetafileDataType == EmfPlusMetafileDataType.WmfPlaceable)
					{
						num2 = 2;
						continue;
					}
					array = this.ᜀ.ReadBytes(num);
					num2 = 4;
					continue;
				case 2:
					array = this.ᜀ(num);
					num2 = 0;
					continue;
				case 3:
					goto IL_00C9;
				case 4:
					goto IL_00A4;
				}
				break;
			}
		}
		IL_00A4:
		goto IL_00CB;
		IL_00C9:
		return null;
		IL_00CB:
		return new sprỐ(array, emfPlusMetafileDataType, this.ᜁ);
	}

	// Token: 0x06005D15 RID: 23829 RVA: 0x004A42B0 File Offset: 0x004A32B0
	private byte[] ᜀ(int A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_005A:
			if (A_0 >= 24)
			{
				goto IL_00FA;
			}
			num = 2;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num = 0;
				break;
			}
			break;
		}
		IL_0047:
		MemoryStream memoryStream;
		switch (num)
		{
		case 0:
			if (true)
			{
			}
			break;
		case 1:
			try
			{
				byte[] array = this.ᜀ.ReadBytes(22);
				memoryStream.Write(array, 0, array.Length);
				this.ᜀ.ReadBytes(2);
				byte[] array2 = this.ᜀ.ReadBytes(A_0 - 22 - 2);
				memoryStream.Write(array2, 0, array2.Length);
				return memoryStream.ToArray();
			}
			finally
			{
				num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00F7;
					case 2:
						((IDisposable)memoryStream).Dispose();
						num = 0;
						continue;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 2;
				}
				IL_00F7:;
			}
			goto IL_00FA;
		case 2:
			return null;
		}
		goto IL_005A;
		IL_00FA:
		memoryStream = new MemoryStream(A_0 - 2);
		num = 1;
		goto IL_0047;
	}

	// Token: 0x0400400D RID: 16397
	private readonly sprὯ ᜀ;

	// Token: 0x0400400E RID: 16398
	private readonly sprᰅ ᜁ;
}
