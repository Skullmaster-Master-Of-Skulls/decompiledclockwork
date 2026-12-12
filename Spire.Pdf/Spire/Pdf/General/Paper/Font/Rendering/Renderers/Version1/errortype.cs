using System;

namespace Spire.Pdf.General.Paper.Font.Rendering.Renderers.Version1
{
	// Token: 0x02000E61 RID: 3681
	internal enum errortype
	{
		// Token: 0x04005957 RID: 22871
		FD_Err_Ok,
		// Token: 0x04005958 RID: 22872
		FD_Err_Cannot_Open_Resource,
		// Token: 0x04005959 RID: 22873
		FD_Err_Unknown_File_Format,
		// Token: 0x0400595A RID: 22874
		FD_Err_Invalid_File_Format,
		// Token: 0x0400595B RID: 22875
		FD_Err_Invalid_Version,
		// Token: 0x0400595C RID: 22876
		FD_Err_Lower_Module_Version,
		// Token: 0x0400595D RID: 22877
		FD_Err_Invalid_Argument,
		// Token: 0x0400595E RID: 22878
		FD_Err_Unimplemented_Feature,
		// Token: 0x0400595F RID: 22879
		FD_Err_Invalid_Table,
		// Token: 0x04005960 RID: 22880
		FD_Err_Invalid_Offset,
		// Token: 0x04005961 RID: 22881
		FD_Err_Invalid_Glyph_Index = 16,
		// Token: 0x04005962 RID: 22882
		FD_Err_Invalid_Character_Code,
		// Token: 0x04005963 RID: 22883
		FD_Err_Invalid_Glyph_Format,
		// Token: 0x04005964 RID: 22884
		FD_Err_Cannot_Render_Glyph,
		// Token: 0x04005965 RID: 22885
		FD_Err_Invalid_Outline,
		// Token: 0x04005966 RID: 22886
		FD_Err_Invalid_Composite,
		// Token: 0x04005967 RID: 22887
		FD_Err_Too_Many_Hints,
		// Token: 0x04005968 RID: 22888
		FD_Err_Invalid_Pixel_Size,
		// Token: 0x04005969 RID: 22889
		FD_Err_Invalid_Handle = 32,
		// Token: 0x0400596A RID: 22890
		FD_Err_Invalid_Library_Handle,
		// Token: 0x0400596B RID: 22891
		FD_Err_Invalid_Driver_Handle,
		// Token: 0x0400596C RID: 22892
		FD_Err_Invalid_Face_Handle,
		// Token: 0x0400596D RID: 22893
		FD_Err_Invalid_Size_Handle,
		// Token: 0x0400596E RID: 22894
		FD_Err_Invalid_Slot_Handle,
		// Token: 0x0400596F RID: 22895
		FD_Err_Invalid_CharMap_Handle,
		// Token: 0x04005970 RID: 22896
		FD_Err_Invalid_Cache_Handle,
		// Token: 0x04005971 RID: 22897
		FD_Err_Invalid_Stream_Handle,
		// Token: 0x04005972 RID: 22898
		FD_Err_Too_Many_Drivers = 48,
		// Token: 0x04005973 RID: 22899
		FD_Err_Too_Many_Extensions,
		// Token: 0x04005974 RID: 22900
		FD_Err_Out_Of_Memory = 64,
		// Token: 0x04005975 RID: 22901
		FD_Err_Unlisted_Object,
		// Token: 0x04005976 RID: 22902
		FD_Err_Cannot_Open_Stream = 81,
		// Token: 0x04005977 RID: 22903
		FD_Err_Invalid_Stream_Seek,
		// Token: 0x04005978 RID: 22904
		FD_Err_Invalid_Stream_Skip,
		// Token: 0x04005979 RID: 22905
		FD_Err_Invalid_Stream_Read,
		// Token: 0x0400597A RID: 22906
		FD_Err_Invalid_Stream_Operation,
		// Token: 0x0400597B RID: 22907
		FD_Err_Invalid_Frame_Operation,
		// Token: 0x0400597C RID: 22908
		FD_Err_Nested_Frame_Access,
		// Token: 0x0400597D RID: 22909
		FD_Err_Invalid_Frame_Read,
		// Token: 0x0400597E RID: 22910
		FD_Err_Raster_Uninitialized = 96,
		// Token: 0x0400597F RID: 22911
		FD_Err_Raster_Corrupted,
		// Token: 0x04005980 RID: 22912
		FD_Err_Raster_Overflow,
		// Token: 0x04005981 RID: 22913
		FD_Err_Raster_Negative_Height,
		// Token: 0x04005982 RID: 22914
		FD_Err_Too_Many_Caches = 112,
		// Token: 0x04005983 RID: 22915
		FD_Err_Invalid_Opcode = 128,
		// Token: 0x04005984 RID: 22916
		FD_Err_Too_Few_Arguments,
		// Token: 0x04005985 RID: 22917
		FD_Err_Stack_Overflow,
		// Token: 0x04005986 RID: 22918
		FD_Err_Code_Overflow,
		// Token: 0x04005987 RID: 22919
		FD_Err_Bad_Argument,
		// Token: 0x04005988 RID: 22920
		FD_Err_Divide_By_Zero,
		// Token: 0x04005989 RID: 22921
		FD_Err_Invalid_Reference,
		// Token: 0x0400598A RID: 22922
		FD_Err_Debug_OpCode,
		// Token: 0x0400598B RID: 22923
		FD_Err_ENDF_In_Exec_Stream,
		// Token: 0x0400598C RID: 22924
		FD_Err_Nested_DEFS,
		// Token: 0x0400598D RID: 22925
		FD_Err_Invalid_CodeRange,
		// Token: 0x0400598E RID: 22926
		FD_Err_Execution_Too_Long,
		// Token: 0x0400598F RID: 22927
		FD_Err_Too_Many_Function_Defs = 139,
		// Token: 0x04005990 RID: 22928
		FD_Err_Too_Many_Instruction_Defs = 141,
		// Token: 0x04005991 RID: 22929
		FD_Err_Table_Missing,
		// Token: 0x04005992 RID: 22930
		FD_Err_Horiz_Header_Missing,
		// Token: 0x04005993 RID: 22931
		FD_Err_Locations_Missing,
		// Token: 0x04005994 RID: 22932
		FD_Err_Name_Table_Missing,
		// Token: 0x04005995 RID: 22933
		FD_Err_CMap_Table_Missing,
		// Token: 0x04005996 RID: 22934
		FD_Err_Hmtx_Table_Missing,
		// Token: 0x04005997 RID: 22935
		FD_Err_Post_Table_Missing,
		// Token: 0x04005998 RID: 22936
		FD_Err_Invalid_Horiz_Metrics,
		// Token: 0x04005999 RID: 22937
		FD_Err_Invalid_CharMap_Format,
		// Token: 0x0400599A RID: 22938
		FD_Err_Invalid_PPem,
		// Token: 0x0400599B RID: 22939
		FD_Err_Invalid_Vert_Metrics,
		// Token: 0x0400599C RID: 22940
		FD_Err_Could_Not_Find_Context,
		// Token: 0x0400599D RID: 22941
		FD_Err_Invalid_Post_Table_Format,
		// Token: 0x0400599E RID: 22942
		FD_Err_Invalid_Post_Table,
		// Token: 0x0400599F RID: 22943
		FD_Err_Syntax_Error = 160,
		// Token: 0x040059A0 RID: 22944
		FD_Err_Stack_Underflow,
		// Token: 0x040059A1 RID: 22945
		FD_Err_Ignore,
		// Token: 0x040059A2 RID: 22946
		FD_Err_Missing_Startfont_Field = 176,
		// Token: 0x040059A3 RID: 22947
		FD_Err_Missing_Font_Field,
		// Token: 0x040059A4 RID: 22948
		FD_Err_Missing_Size_Field,
		// Token: 0x040059A5 RID: 22949
		FD_Err_Missing_Chars_Field,
		// Token: 0x040059A6 RID: 22950
		FD_Err_Missing_Startchar_Field,
		// Token: 0x040059A7 RID: 22951
		FD_Err_Missing_Encoding_Field,
		// Token: 0x040059A8 RID: 22952
		FD_Err_Missing_Bbx_Field
	}
}
