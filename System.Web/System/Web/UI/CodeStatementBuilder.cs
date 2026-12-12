using System;
using System.CodeDom;

namespace System.Web.UI
{
	/// <summary>Generates Code DOM statements.</summary>
	// Token: 0x02000256 RID: 598
	public abstract class CodeStatementBuilder : ControlBuilder
	{
		/// <summary>Builds a <see cref="T:System.CodeDom.CodeStatement" /> object for a generated Render method.</summary>
		/// <param name="writerReferenceExpression">Represents a reference to the value of an argument.</param>
		/// <returns>An object that represents a code statement.</returns>
		// Token: 0x06001B9E RID: 7070
		public abstract CodeStatement BuildStatement(CodeArgumentReferenceExpression writerReferenceExpression);
	}
}
