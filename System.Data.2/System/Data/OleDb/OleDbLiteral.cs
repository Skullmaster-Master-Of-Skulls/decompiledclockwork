using System;

namespace System.Data.OleDb
{
	/// <summary>Returns information about literals used in text commands, data values, and database objects.</summary>
	// Token: 0x02000255 RID: 597
	public enum OleDbLiteral
	{
		/// <summary>An invalid value. Maps to DBLITERAL_INVALID.</summary>
		// Token: 0x04001726 RID: 5926
		Invalid,
		/// <summary>A binary literal in a text command. Maps to DBLITERAL_BINARY_LITERAL.</summary>
		// Token: 0x04001727 RID: 5927
		Binary_Literal,
		/// <summary>A catalog name in a text command. Maps to DBLITERAL_CATALOG_NAME.</summary>
		// Token: 0x04001728 RID: 5928
		Catalog_Name,
		/// <summary>The character that separates the catalog name from the rest of the identifier in a text command. Maps to DBLITERAL_CATALOG_SEPARATOR.</summary>
		// Token: 0x04001729 RID: 5929
		Catalog_Separator,
		/// <summary>A character literal in a text command. Maps to DBLITERAL_CHAR_LITERAL.</summary>
		// Token: 0x0400172A RID: 5930
		Char_Literal,
		/// <summary>A column alias in a text command. Maps to DBLITERAL_COLUMN_ALIAS.</summary>
		// Token: 0x0400172B RID: 5931
		Column_Alias,
		/// <summary>A column name used in a text command or in a data-definition interface. Maps to DBLITERAL_COLUMN_NAME.</summary>
		// Token: 0x0400172C RID: 5932
		Column_Name,
		/// <summary>A correlation name (table alias) in a text command. Maps to DBLITERAL_CORRELATION_NAME.</summary>
		// Token: 0x0400172D RID: 5933
		Correlation_Name,
		/// <summary>A cursor name in a text command. Maps to DBLITERAL_CURSOR_NAME.</summary>
		// Token: 0x0400172E RID: 5934
		Cursor_Name,
		/// <summary>The character used in a LIKE clause to escape the character returned for the DBLITERAL_LIKE_PERCENT literal. For example, if a percent sign (%) is used to match zero or more characters and this is a backslash (\), the characters "abc\%%" match all character values that start with "abc%". Some SQL dialects support a clause (the ESCAPE clause) that can be used to override this value. Maps to DBLITERAL_ESCAPE_PERCENT_PREFIX.</summary>
		// Token: 0x0400172F RID: 5935
		Escape_Percent_Prefix,
		/// <summary>The character used in a LIKE clause to escape the character returned for the DBLITERAL_LIKE_UNDERSCORE literal. For example, if an underscore () is used to match exactly one character and this is a backslash (\), the characters "abc\\ " match all character values that are five characters long and start with "abc\". Some SQL dialects support a clause (the ESCAPE clause) that can be used to override this value. Maps to DBLITERAL_ESCAPE_UNDERSCORE_PREFIX.</summary>
		// Token: 0x04001730 RID: 5936
		Escape_Underscore_Prefix,
		/// <summary>An index name used in a text command or in a data-definition interface. Maps to DBLITERAL_INDEX_NAME.</summary>
		// Token: 0x04001731 RID: 5937
		Index_Name,
		/// <summary>The character used in a LIKE clause to match zero or more characters. For example, if this is a percent sign (%), the characters "abc%" match all character values that start with "abc". Maps to DBLITERAL_LIKE_PERCENT.</summary>
		// Token: 0x04001732 RID: 5938
		Like_Percent,
		/// <summary>The character used in a LIKE clause to match exactly one character. For example, if this is an underscore (), the characters "abc\" match all character values that are four characters long and start with "abc". Maps to DBLITERAL_LIKE_UNDERSCORE.</summary>
		// Token: 0x04001733 RID: 5939
		Like_Underscore,
		/// <summary>A procedure name in a text command. Maps to DBLITERAL_PROCEDURE_NAME.</summary>
		// Token: 0x04001734 RID: 5940
		Procedure_Name,
		/// <summary>The character used in a text command as the opening quote for quoting identifiers that contain special characters. Maps to DBLITERAL_QUOTE_PREFIX.</summary>
		// Token: 0x04001735 RID: 5941
		Quote_Prefix,
		/// <summary>A schema name in a text command. Maps to DBLITERAL_SCHEMA_NAME.</summary>
		// Token: 0x04001736 RID: 5942
		Schema_Name,
		/// <summary>A table name used in a text command or in a data-definition interface. Maps to DBLITERAL_TABLE_NAME.</summary>
		// Token: 0x04001737 RID: 5943
		Table_Name,
		/// <summary>A text command, such as an SQL statement. Maps to DBLITERAL_TEXT_COMMAND.</summary>
		// Token: 0x04001738 RID: 5944
		Text_Command,
		/// <summary>A user name in a text command. Maps to DBLITERAL_USER_NAME.</summary>
		// Token: 0x04001739 RID: 5945
		User_Name,
		/// <summary>A view name in a text command. Maps to DBLITERAL_VIEW_NAME.</summary>
		// Token: 0x0400173A RID: 5946
		View_Name,
		/// <summary>The name of a cube in a schema (or the catalog if the provider does not support schemas).</summary>
		// Token: 0x0400173B RID: 5947
		Cube_Name,
		/// <summary>The name of the dimension. If a dimension is part of more than one cube, there is one row for each cube/dimension combination.</summary>
		// Token: 0x0400173C RID: 5948
		Dimension_Name,
		/// <summary>The name of the hierarchy. If the dimension does not contain a hierarchy or has only one hierarchy, the current column contains a null value.</summary>
		// Token: 0x0400173D RID: 5949
		Hierarchy_Name,
		/// <summary>Name of the cube to which the current level belongs.</summary>
		// Token: 0x0400173E RID: 5950
		Level_Name,
		/// <summary>The name of the member.</summary>
		// Token: 0x0400173F RID: 5951
		Member_Name,
		/// <summary>The name of the property.</summary>
		// Token: 0x04001740 RID: 5952
		Property_Name,
		/// <summary>The character that separates the schema name from the rest of the identifier in a text command. Maps to DBLITERAL_SCHEMA_SEPARATOR.</summary>
		// Token: 0x04001741 RID: 5953
		Schema_Separator,
		/// <summary>The character used in a text command as the closing quote for quoting identifiers that contain special characters. 1.x providers that use the same character as the prefix and suffix may not return this literal value and can set the member of the DBLITERAL structure to DBLITERAL_INVALID if requested. Maps to DBLITERAL_QUOTE_SUFFIX.</summary>
		// Token: 0x04001742 RID: 5954
		Quote_Suffix,
		/// <summary>The escape character, if any, used to suffix the character returned for the DBLITERAL_LIKE_PERCENT literal. For example, if a percent sign (%) is used to match zero or more characters and percent signs are escaped by enclosing in open and close square brackets, DBLITERAL_ESCAPE_PERCENT_PREFIX is "[", DBLITERAL_ESCAPE_PERCENT_SUFFIX is "]", and the characters "abc[%]%" match all character values that start with "abc%". Providers that do not use a suffix character to escape the DBLITERAL_ESCAPE_PERCENT character do not return this literal value and can set the lt member of the DBLITERAL structure to DBLITERAL_INVALID if requested. Maps to DBLITERAL_ESCAPE_PERCENT_SUFFIX.</summary>
		// Token: 0x04001743 RID: 5955
		Escape_Percent_Suffix,
		/// <summary>The character used in a LIKE clause to escape the character returned for the DBLITERAL_LIKE_UNDERSCORE literal. For example, if an underscore () is used to match exactly one character and this is a backslash (\), the characters "abc\\ " match all character values that are five characters long and start with "abc\". Some SQL dialects support a clause (the ESCAPE clause) that can be used to override this value. Maps to DBLITERAL_ESCAPE_UNDERSCORE_SUFFIX.</summary>
		// Token: 0x04001744 RID: 5956
		Escape_Underscore_Suffix
	}
}
