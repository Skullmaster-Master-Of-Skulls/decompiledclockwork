using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a <see langword="catch" /> exception block of a <see langword="try/catch" /> statement.</summary>
	// Token: 0x02000621 RID: 1569
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeCatchClause
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCatchClause" /> class.</summary>
		// Token: 0x06003941 RID: 14657 RVA: 0x000F1FEA File Offset: 0x000F01EA
		public CodeCatchClause()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCatchClause" /> class using the specified local variable name for the exception.</summary>
		/// <param name="localName">The name of the local variable declared in the catch clause for the exception. This is optional.</param>
		// Token: 0x06003942 RID: 14658 RVA: 0x000F1FF2 File Offset: 0x000F01F2
		public CodeCatchClause(string localName)
		{
			this.localName = localName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCatchClause" /> class using the specified local variable name for the exception and exception type.</summary>
		/// <param name="localName">The name of the local variable declared in the catch clause for the exception. This is optional.</param>
		/// <param name="catchExceptionType">A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the type of exception to catch.</param>
		// Token: 0x06003943 RID: 14659 RVA: 0x000F2001 File Offset: 0x000F0201
		public CodeCatchClause(string localName, CodeTypeReference catchExceptionType)
		{
			this.localName = localName;
			this.catchExceptionType = catchExceptionType;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCatchClause" /> class using the specified local variable name for the exception, exception type and statement collection.</summary>
		/// <param name="localName">The name of the local variable declared in the catch clause for the exception. This is optional.</param>
		/// <param name="catchExceptionType">A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the type of exception to catch.</param>
		/// <param name="statements">An array of <see cref="T:System.CodeDom.CodeStatement" /> objects that represent the contents of the catch block.</param>
		// Token: 0x06003944 RID: 14660 RVA: 0x000F2017 File Offset: 0x000F0217
		public CodeCatchClause(string localName, CodeTypeReference catchExceptionType, params CodeStatement[] statements)
		{
			this.localName = localName;
			this.catchExceptionType = catchExceptionType;
			this.Statements.AddRange(statements);
		}

		/// <summary>Gets or sets the variable name of the exception that the <see langword="catch" /> clause handles.</summary>
		/// <returns>The name for the exception variable that the <see langword="catch" /> clause handles.</returns>
		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06003945 RID: 14661 RVA: 0x000F2039 File Offset: 0x000F0239
		// (set) Token: 0x06003946 RID: 14662 RVA: 0x000F204F File Offset: 0x000F024F
		public string LocalName
		{
			get
			{
				if (this.localName != null)
				{
					return this.localName;
				}
				return string.Empty;
			}
			set
			{
				this.localName = value;
			}
		}

		/// <summary>Gets or sets the type of the exception to handle with the catch block.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the type of the exception to handle.</returns>
		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06003947 RID: 14663 RVA: 0x000F2058 File Offset: 0x000F0258
		// (set) Token: 0x06003948 RID: 14664 RVA: 0x000F207D File Offset: 0x000F027D
		public CodeTypeReference CatchExceptionType
		{
			get
			{
				if (this.catchExceptionType == null)
				{
					this.catchExceptionType = new CodeTypeReference(typeof(Exception));
				}
				return this.catchExceptionType;
			}
			set
			{
				this.catchExceptionType = value;
			}
		}

		/// <summary>Gets the statements within the catch block.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatementCollection" /> containing the statements within the catch block.</returns>
		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06003949 RID: 14665 RVA: 0x000F2086 File Offset: 0x000F0286
		public CodeStatementCollection Statements
		{
			get
			{
				if (this.statements == null)
				{
					this.statements = new CodeStatementCollection();
				}
				return this.statements;
			}
		}

		// Token: 0x04002B8D RID: 11149
		private CodeStatementCollection statements;

		// Token: 0x04002B8E RID: 11150
		private CodeTypeReference catchExceptionType;

		// Token: 0x04002B8F RID: 11151
		private string localName;
	}
}
