using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// A specific type of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPath" /> which can only contain instances of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.TypeSegment" />, <see cref="T:Microsoft.Data.OData.Query.SemanticAst.NavigationPropertySegment" />,
	/// <see cref="T:Microsoft.Data.OData.Query.SemanticAst.PropertySegment" />, <see cref="T:Microsoft.Data.OData.Query.SemanticAst.OperationSegment" />, or <see cref="T:Microsoft.Data.OData.Query.SemanticAst.OpenPropertySegment" />.
	/// </summary>
	// Token: 0x02000071 RID: 113
	public class ODataSelectPath : ODataPath
	{
		/// <summary>
		/// Create an ODataSelectPath
		/// </summary>
		/// <param name="segments">The list of segments that makes up this path.</param>
		/// <exception cref="T:Microsoft.Data.OData.ODataException">Throws if the list of segments doesn't match the requirements for a path in $select</exception>
		// Token: 0x060002B0 RID: 688 RVA: 0x0000A616 File Offset: 0x00008816
		public ODataSelectPath(IEnumerable<ODataPathSegment> segments)
			: base(segments)
		{
			this.ValidatePath();
		}

		/// <summary>
		/// Create an ODataPath object based on a single segment
		/// </summary>
		/// <param name="segments">The list of segments that makes up this path.</param>
		/// <exception cref="T:Microsoft.Data.OData.ODataException">Throws if the list of segments doesn't match the requirements for a path in $select</exception>
		// Token: 0x060002B1 RID: 689 RVA: 0x0000A625 File Offset: 0x00008825
		public ODataSelectPath(params ODataPathSegment[] segments)
			: base(segments)
		{
			this.ValidatePath();
		}

		/// <summary>
		/// Ensure that the segments given to us are valid select segments.
		/// </summary>
		/// <exception cref="T:Microsoft.Data.OData.ODataException">Throws if the list of segments doesn't match the requirements for a path in $select</exception>
		// Token: 0x060002B2 RID: 690 RVA: 0x0000A634 File Offset: 0x00008834
		private void ValidatePath()
		{
			int num = 0;
			foreach (ODataPathSegment odataPathSegment in this)
			{
				if (odataPathSegment is NavigationPropertySegment)
				{
					if (num != base.Count - 1)
					{
						throw new ODataException(Strings.ODataSelectPath_NavPropSegmentCanOnlyBeLastSegment);
					}
				}
				else if (odataPathSegment is OperationSegment)
				{
					if (num != base.Count - 1)
					{
						throw new ODataException(Strings.ODataSelectPath_OperationSegmentCanOnlyBeLastSegment);
					}
				}
				else if (odataPathSegment is TypeSegment)
				{
					if (num == base.Count - 1)
					{
						throw new ODataException(Strings.ODataSelectPath_CannotEndInTypeSegment);
					}
				}
				else
				{
					if (!(odataPathSegment is OpenPropertySegment) && !(odataPathSegment is PropertySegment))
					{
						throw new ODataException(Strings.ODataSelectPath_InvalidSelectPathSegmentType(odataPathSegment.GetType().Name));
					}
					continue;
				}
				num++;
			}
		}
	}
}
