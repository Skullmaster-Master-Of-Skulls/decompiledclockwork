using System;
using System.Runtime.InteropServices;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.fileformat
{
	// Token: 0x02000CFC RID: 3324
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public struct FileFormatBoxes
	{
		// Token: 0x04004AEC RID: 19180
		public const int READER_REQUIREMENTS_BOX = 1920099697;

		// Token: 0x04004AED RID: 19181
		public const int JP2_SIGNATURE_BOX = 1783636000;

		// Token: 0x04004AEE RID: 19182
		public const int FILE_TYPE_BOX = 1718909296;

		// Token: 0x04004AEF RID: 19183
		public const int JP2_HEADER_BOX = 1785737832;

		// Token: 0x04004AF0 RID: 19184
		public const int CONTIGUOUS_CODESTREAM_BOX = 1785737827;

		// Token: 0x04004AF1 RID: 19185
		public const int INTELLECTUAL_PROPERTY_BOX = 1685074537;

		// Token: 0x04004AF2 RID: 19186
		public const int XML_BOX = 2020437024;

		// Token: 0x04004AF3 RID: 19187
		public const int UUID_BOX = 1970628964;

		// Token: 0x04004AF4 RID: 19188
		public const int UUID_INFO_BOX = 1969843814;

		// Token: 0x04004AF5 RID: 19189
		public const int IMAGE_HEADER_BOX = 1768449138;

		// Token: 0x04004AF6 RID: 19190
		public const int BITS_PER_COMPONENT_BOX = 1651532643;

		// Token: 0x04004AF7 RID: 19191
		public const int COLOUR_SPECIFICATION_BOX = 1668246642;

		// Token: 0x04004AF8 RID: 19192
		public const int PALETTE_BOX = 1885564018;

		// Token: 0x04004AF9 RID: 19193
		public const int COMPONENT_MAPPING_BOX = 1668112752;

		// Token: 0x04004AFA RID: 19194
		public const int CHANNEL_DEFINITION_BOX = 1667523942;

		// Token: 0x04004AFB RID: 19195
		public const int RESOLUTION_BOX = 1919251232;

		// Token: 0x04004AFC RID: 19196
		public const int CAPTURE_RESOLUTION_BOX = 1919251299;

		// Token: 0x04004AFD RID: 19197
		public const int DEFAULT_DISPLAY_RESOLUTION_BOX = 1919251300;

		// Token: 0x04004AFE RID: 19198
		public const int UUID_LIST_BOX = 1969451892;

		// Token: 0x04004AFF RID: 19199
		public const int URL_BOX = 1970433056;

		// Token: 0x04004B00 RID: 19200
		public const int IMB_VERS = 256;

		// Token: 0x04004B01 RID: 19201
		public const int IMB_C = 7;

		// Token: 0x04004B02 RID: 19202
		public const int IMB_UnkC = 1;

		// Token: 0x04004B03 RID: 19203
		public const int IMB_IPR = 0;

		// Token: 0x04004B04 RID: 19204
		public const int CSB_METH = 1;

		// Token: 0x04004B05 RID: 19205
		public const int CSB_PREC = 0;

		// Token: 0x04004B06 RID: 19206
		private string \u2460\u00A4\u008F\u0093;

		// Token: 0x04004B07 RID: 19207
		public const int CSB_APPROX = 0;

		// Token: 0x04004B08 RID: 19208
		public const int CSB_ENUM_SRGB = 16;

		// Token: 0x04004B09 RID: 19209
		public const int CSB_ENUM_GREY = 17;

		// Token: 0x04004B0A RID: 19210
		public const int FT_BR = 1785737760;
	}
}
