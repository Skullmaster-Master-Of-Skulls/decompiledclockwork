using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.CodeDom.Compiler
{
	/// <summary>Represents a compiler error or warning.</summary>
	// Token: 0x02000673 RID: 1651
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public class CompilerError
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.CompilerError" /> class.</summary>
		// Token: 0x06003CAA RID: 15530 RVA: 0x000FA25B File Offset: 0x000F845B
		public CompilerError()
		{
			this.line = 0;
			this.column = 0;
			this.errorNumber = string.Empty;
			this.errorText = string.Empty;
			this.fileName = string.Empty;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.CompilerError" /> class using the specified file name, line, column, error number, and error text.</summary>
		/// <param name="fileName">The file name of the file that the compiler was compiling when it encountered the error.</param>
		/// <param name="line">The line of the source of the error.</param>
		/// <param name="column">The column of the source of the error.</param>
		/// <param name="errorNumber">The error number of the error.</param>
		/// <param name="errorText">The error message text.</param>
		// Token: 0x06003CAB RID: 15531 RVA: 0x000FA292 File Offset: 0x000F8492
		public CompilerError(string fileName, int line, int column, string errorNumber, string errorText)
		{
			this.line = line;
			this.column = column;
			this.errorNumber = errorNumber;
			this.errorText = errorText;
			this.fileName = fileName;
		}

		/// <summary>Gets or sets the line number where the source of the error occurs.</summary>
		/// <returns>The line number of the source file where the compiler encountered the error.</returns>
		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x06003CAC RID: 15532 RVA: 0x000FA2BF File Offset: 0x000F84BF
		// (set) Token: 0x06003CAD RID: 15533 RVA: 0x000FA2C7 File Offset: 0x000F84C7
		public int Line
		{
			get
			{
				return this.line;
			}
			set
			{
				this.line = value;
			}
		}

		/// <summary>Gets or sets the column number where the source of the error occurs.</summary>
		/// <returns>The column number of the source file where the compiler encountered the error.</returns>
		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06003CAE RID: 15534 RVA: 0x000FA2D0 File Offset: 0x000F84D0
		// (set) Token: 0x06003CAF RID: 15535 RVA: 0x000FA2D8 File Offset: 0x000F84D8
		public int Column
		{
			get
			{
				return this.column;
			}
			set
			{
				this.column = value;
			}
		}

		/// <summary>Gets or sets the error number.</summary>
		/// <returns>The error number as a string.</returns>
		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x06003CB0 RID: 15536 RVA: 0x000FA2E1 File Offset: 0x000F84E1
		// (set) Token: 0x06003CB1 RID: 15537 RVA: 0x000FA2E9 File Offset: 0x000F84E9
		public string ErrorNumber
		{
			get
			{
				return this.errorNumber;
			}
			set
			{
				this.errorNumber = value;
			}
		}

		/// <summary>Gets or sets the text of the error message.</summary>
		/// <returns>The text of the error message.</returns>
		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x06003CB2 RID: 15538 RVA: 0x000FA2F2 File Offset: 0x000F84F2
		// (set) Token: 0x06003CB3 RID: 15539 RVA: 0x000FA2FA File Offset: 0x000F84FA
		public string ErrorText
		{
			get
			{
				return this.errorText;
			}
			set
			{
				this.errorText = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the error is a warning.</summary>
		/// <returns>
		///   <see langword="true" /> if the error is a warning; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06003CB4 RID: 15540 RVA: 0x000FA303 File Offset: 0x000F8503
		// (set) Token: 0x06003CB5 RID: 15541 RVA: 0x000FA30B File Offset: 0x000F850B
		public bool IsWarning
		{
			get
			{
				return this.warning;
			}
			set
			{
				this.warning = value;
			}
		}

		/// <summary>Gets or sets the file name of the source file that contains the code which caused the error.</summary>
		/// <returns>The file name of the source file that contains the code which caused the error.</returns>
		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06003CB6 RID: 15542 RVA: 0x000FA314 File Offset: 0x000F8514
		// (set) Token: 0x06003CB7 RID: 15543 RVA: 0x000FA31C File Offset: 0x000F851C
		public string FileName
		{
			get
			{
				return this.fileName;
			}
			set
			{
				this.fileName = value;
			}
		}

		/// <summary>Provides an implementation of Object's <see cref="M:System.Object.ToString" /> method.</summary>
		/// <returns>A string representation of the compiler error.</returns>
		// Token: 0x06003CB8 RID: 15544 RVA: 0x000FA328 File Offset: 0x000F8528
		public override string ToString()
		{
			if (this.FileName.Length > 0)
			{
				return string.Format(CultureInfo.InvariantCulture, "{0}({1},{2}) : {3} {4}: {5}", new object[]
				{
					this.FileName,
					this.Line,
					this.Column,
					this.IsWarning ? "warning" : "error",
					this.ErrorNumber,
					this.ErrorText
				});
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} {1}: {2}", new object[]
			{
				this.IsWarning ? "warning" : "error",
				this.ErrorNumber,
				this.ErrorText
			});
		}

		// Token: 0x04002C55 RID: 11349
		private int line;

		// Token: 0x04002C56 RID: 11350
		private int column;

		// Token: 0x04002C57 RID: 11351
		private string errorNumber;

		// Token: 0x04002C58 RID: 11352
		private bool warning;

		// Token: 0x04002C59 RID: 11353
		private string errorText;

		// Token: 0x04002C5A RID: 11354
		private string fileName;
	}
}
