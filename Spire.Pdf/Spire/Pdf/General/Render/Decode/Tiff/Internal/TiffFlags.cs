using System;

namespace Spire.Pdf.General.Render.Decode.Tiff.Internal
{
	// Token: 0x02000012 RID: 18
	[Flags]
	internal enum TiffFlags
	{
		// Token: 0x04000092 RID: 146
		MSB2LSB = 1,
		// Token: 0x04000093 RID: 147
		LSB2MSB = 2,
		// Token: 0x04000094 RID: 148
		FILLORDER = 3,
		// Token: 0x04000095 RID: 149
		DIRTYDIRECT = 8,
		// Token: 0x04000096 RID: 150
		BUFFERSETUP = 16,
		// Token: 0x04000097 RID: 151
		CODERSETUP = 32,
		// Token: 0x04000098 RID: 152
		BEENWRITING = 64,
		// Token: 0x04000099 RID: 153
		SWAB = 128,
		// Token: 0x0400009A RID: 154
		NOBITREV = 256,
		// Token: 0x0400009B RID: 155
		MYBUFFER = 512,
		// Token: 0x0400009C RID: 156
		ISTILED = 1024,
		// Token: 0x0400009D RID: 157
		POSTENCODE = 4096,
		// Token: 0x0400009E RID: 158
		INSUBIFD = 8192,
		// Token: 0x0400009F RID: 159
		UPSAMPLED = 16384,
		// Token: 0x040000A0 RID: 160
		STRIPCHOP = 32768,
		// Token: 0x040000A1 RID: 161
		HEADERONLY = 65536,
		// Token: 0x040000A2 RID: 162
		NOREADRAW = 131072
	}
}
