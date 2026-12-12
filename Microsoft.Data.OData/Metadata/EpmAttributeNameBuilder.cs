using System;
using System.Globalization;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Builder class for the name of EPM attributes as serialized in CSDL.
	/// This class keeps track of the number of mappings for a given type/property and appends post fixes to the names as needed.
	/// </summary>
	// Token: 0x02000204 RID: 516
	internal sealed class EpmAttributeNameBuilder
	{
		/// <summary>Constructor</summary>
		// Token: 0x06000FCE RID: 4046 RVA: 0x00039D73 File Offset: 0x00037F73
		internal EpmAttributeNameBuilder()
		{
			this.suffix = string.Empty;
		}

		/// <summary>Current keep-in-content attribute name.</summary>
		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000FCF RID: 4047 RVA: 0x00039D86 File Offset: 0x00037F86
		internal string EpmKeepInContent
		{
			get
			{
				return "FC_KeepInContent" + this.suffix;
			}
		}

		/// <summary>Current source path attribute name.</summary>
		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x00039D98 File Offset: 0x00037F98
		internal string EpmSourcePath
		{
			get
			{
				return "FC_SourcePath" + this.suffix;
			}
		}

		/// <summary>Current target path attribute name.</summary>
		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000FD1 RID: 4049 RVA: 0x00039DAA File Offset: 0x00037FAA
		internal string EpmTargetPath
		{
			get
			{
				return "FC_TargetPath" + this.suffix;
			}
		}

		/// <summary>Current content kind attribute name.</summary>
		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000FD2 RID: 4050 RVA: 0x00039DBC File Offset: 0x00037FBC
		internal string EpmContentKind
		{
			get
			{
				return "FC_ContentKind" + this.suffix;
			}
		}

		/// <summary>Current namespace prefix attribute name.</summary>
		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000FD3 RID: 4051 RVA: 0x00039DCE File Offset: 0x00037FCE
		internal string EpmNsPrefix
		{
			get
			{
				return "FC_NsPrefix" + this.suffix;
			}
		}

		/// <summary>Current namespace Uri attribute name.</summary>
		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x00039DE0 File Offset: 0x00037FE0
		internal string EpmNsUri
		{
			get
			{
				return "FC_NsUri" + this.suffix;
			}
		}

		/// <summary>Move to next attribute name generation.</summary>
		// Token: 0x06000FD5 RID: 4053 RVA: 0x00039DF2 File Offset: 0x00037FF2
		internal void MoveNext()
		{
			this.index++;
			this.suffix = "_" + this.index.ToString(CultureInfo.InvariantCulture);
		}

		/// <summary>Separator character for building attribute names.</summary>
		// Token: 0x040005B9 RID: 1465
		private const string Separator = "_";

		/// <summary>Current index.</summary>
		/// <remarks>The first time the name builder is used the names have no suffix. 
		/// The second time (after calling MoveNext once)
		/// the name builder will use suffix '_1', then suffix '_2' and so on.
		/// </remarks>
		// Token: 0x040005BA RID: 1466
		private int index;

		/// <summary>Suffix for current attribute names.</summary>
		// Token: 0x040005BB RID: 1467
		private string suffix;
	}
}
