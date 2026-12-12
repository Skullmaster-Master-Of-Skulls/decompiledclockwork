using System;
using System.Collections.Generic;
using Microsoft.Data.Edm.Expressions;

namespace Microsoft.Data.Edm.Library.Expressions
{
	/// <summary>
	/// Represents an EDM path expression.
	/// </summary>
	// Token: 0x020000BA RID: 186
	public class EdmPathExpression : EdmElement, IEdmPathExpression, IEdmExpression, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Expressions.EdmPathExpression" /> class.
		/// </summary>
		/// <param name="path">Path string containing segments seperated by '/'. For example: "A.B/C/D.E/Func1(NS.T,NS.T2)/P1".</param>
		// Token: 0x06000355 RID: 853 RVA: 0x00008A6C File Offset: 0x00006C6C
		public EdmPathExpression(string path)
			: this(EdmUtil.CheckArgumentNull<string>(path, "path").Split(new char[] { '/' }))
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Expressions.EdmPathExpression" /> class.
		/// </summary>
		/// <param name="path">Path segments.</param>
		// Token: 0x06000356 RID: 854 RVA: 0x00008A9C File Offset: 0x00006C9C
		public EdmPathExpression(params string[] path)
			: this((IEnumerable<string>)path)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Expressions.EdmPathExpression" /> class.
		/// </summary>
		/// <param name="path">Path segments.</param>
		// Token: 0x06000357 RID: 855 RVA: 0x00008AAC File Offset: 0x00006CAC
		public EdmPathExpression(IEnumerable<string> path)
		{
			EdmUtil.CheckArgumentNull<IEnumerable<string>>(path, "path");
			foreach (string text in path)
			{
				if (text.Contains("/"))
				{
					throw new ArgumentException(Strings.PathSegmentMustNotContainSlash);
				}
			}
			this.path = path;
		}

		/// <summary>
		/// Gets the path as a decomposed qualified name. "A.B/C/D.E/Func1(NS.T,NS.T2)/P1" is { "A.B", "C", "D.E", "Func1(NS.T,NS.T2)", "P1" }.
		/// </summary>
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00008B20 File Offset: 0x00006D20
		public IEnumerable<string> Path
		{
			get
			{
				return this.path;
			}
		}

		/// <summary>
		/// Gets the kind of this expression.
		/// </summary>
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000359 RID: 857 RVA: 0x00008B28 File Offset: 0x00006D28
		public EdmExpressionKind ExpressionKind
		{
			get
			{
				return EdmExpressionKind.Path;
			}
		}

		// Token: 0x04000178 RID: 376
		private readonly IEnumerable<string> path;
	}
}
