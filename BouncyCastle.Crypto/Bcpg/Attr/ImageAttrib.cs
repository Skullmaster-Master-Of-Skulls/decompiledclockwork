using System;
using System.IO;

namespace Org.BouncyCastle.Bcpg.Attr
{
	// Token: 0x02000204 RID: 516
	public class ImageAttrib : UserAttributeSubpacket
	{
		// Token: 0x06000CEF RID: 3311 RVA: 0x00032D5C File Offset: 0x00031D5C
		public ImageAttrib(byte[] data)
			: this(false, data)
		{
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x00032D74 File Offset: 0x00031D74
		public ImageAttrib(bool forceLongLength, byte[] data)
			: base(UserAttributeSubpacketTag.ImageAttribute, forceLongLength, data)
		{
			this.hdrLength = ((int)(data[1] & byte.MaxValue) << 8) | (int)(data[0] & byte.MaxValue);
			this._version = (int)(data[2] & byte.MaxValue);
			this._encoding = (int)(data[3] & byte.MaxValue);
			this.imageData = new byte[data.Length - this.hdrLength];
			Array.Copy(data, this.hdrLength, this.imageData, 0, this.imageData.Length);
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x00032DF4 File Offset: 0x00031DF4
		public ImageAttrib(ImageAttrib.Format imageType, byte[] imageData)
			: this(ImageAttrib.ToByteArray(imageType, imageData))
		{
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x00032E10 File Offset: 0x00031E10
		private static byte[] ToByteArray(ImageAttrib.Format imageType, byte[] imageData)
		{
			MemoryStream memoryStream = new MemoryStream();
			memoryStream.WriteByte(16);
			memoryStream.WriteByte(0);
			memoryStream.WriteByte(1);
			memoryStream.WriteByte((byte)imageType);
			memoryStream.Write(ImageAttrib.Zeroes, 0, ImageAttrib.Zeroes.Length);
			memoryStream.Write(imageData, 0, imageData.Length);
			return memoryStream.ToArray();
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000CF3 RID: 3315 RVA: 0x00032E64 File Offset: 0x00031E64
		public virtual int Version
		{
			get
			{
				return this._version;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x00032E78 File Offset: 0x00031E78
		public virtual int Encoding
		{
			get
			{
				return this._encoding;
			}
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x00032E8C File Offset: 0x00031E8C
		public virtual byte[] GetImageData()
		{
			return this.imageData;
		}

		// Token: 0x040007E2 RID: 2018
		private static readonly byte[] Zeroes = new byte[12];

		// Token: 0x040007E3 RID: 2019
		private int hdrLength;

		// Token: 0x040007E4 RID: 2020
		private int _version;

		// Token: 0x040007E5 RID: 2021
		private int _encoding;

		// Token: 0x040007E6 RID: 2022
		private byte[] imageData;

		// Token: 0x02000205 RID: 517
		public enum Format : byte
		{
			// Token: 0x040007E8 RID: 2024
			Jpeg = 1
		}
	}
}
