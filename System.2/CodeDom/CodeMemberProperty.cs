using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a declaration for a property of a type.</summary>
	// Token: 0x0200063E RID: 1598
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeMemberProperty : CodeTypeMember
	{
		/// <summary>Gets or sets the data type of the interface, if any, this property, if private, implements.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type of the interface, if any, the property, if private, implements.</returns>
		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06003A0B RID: 14859 RVA: 0x000F2F03 File Offset: 0x000F1103
		// (set) Token: 0x06003A0C RID: 14860 RVA: 0x000F2F0B File Offset: 0x000F110B
		public CodeTypeReference PrivateImplementationType
		{
			get
			{
				return this.privateImplements;
			}
			set
			{
				this.privateImplements = value;
			}
		}

		/// <summary>Gets the data types of any interfaces that the property implements.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReferenceCollection" /> that indicates the data types the property implements.</returns>
		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x06003A0D RID: 14861 RVA: 0x000F2F14 File Offset: 0x000F1114
		public CodeTypeReferenceCollection ImplementationTypes
		{
			get
			{
				if (this.implementationTypes == null)
				{
					this.implementationTypes = new CodeTypeReferenceCollection();
				}
				return this.implementationTypes;
			}
		}

		/// <summary>Gets or sets the data type of the property.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type of the property.</returns>
		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06003A0E RID: 14862 RVA: 0x000F2F2F File Offset: 0x000F112F
		// (set) Token: 0x06003A0F RID: 14863 RVA: 0x000F2F4F File Offset: 0x000F114F
		public CodeTypeReference Type
		{
			get
			{
				if (this.type == null)
				{
					this.type = new CodeTypeReference("");
				}
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the property has a <see langword="get" /> method accessor.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see langword="Count" /> property of the <see cref="P:System.CodeDom.CodeMemberProperty.GetStatements" /> collection is non-zero, or if the value of this property has been set to <see langword="true" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06003A10 RID: 14864 RVA: 0x000F2F58 File Offset: 0x000F1158
		// (set) Token: 0x06003A11 RID: 14865 RVA: 0x000F2F72 File Offset: 0x000F1172
		public bool HasGet
		{
			get
			{
				return this.hasGet || this.getStatements.Count > 0;
			}
			set
			{
				this.hasGet = value;
				if (!value)
				{
					this.getStatements.Clear();
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the property has a <see langword="set" /> method accessor.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="P:System.Collections.CollectionBase.Count" /> property of the <see cref="P:System.CodeDom.CodeMemberProperty.SetStatements" /> collection is non-zero; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x06003A12 RID: 14866 RVA: 0x000F2F89 File Offset: 0x000F1189
		// (set) Token: 0x06003A13 RID: 14867 RVA: 0x000F2FA3 File Offset: 0x000F11A3
		public bool HasSet
		{
			get
			{
				return this.hasSet || this.setStatements.Count > 0;
			}
			set
			{
				this.hasSet = value;
				if (!value)
				{
					this.setStatements.Clear();
				}
			}
		}

		/// <summary>Gets the collection of <see langword="get" /> statements for the property.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatementCollection" /> that contains the <see langword="get" /> statements for the member property.</returns>
		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06003A14 RID: 14868 RVA: 0x000F2FBA File Offset: 0x000F11BA
		public CodeStatementCollection GetStatements
		{
			get
			{
				return this.getStatements;
			}
		}

		/// <summary>Gets the collection of <see langword="set" /> statements for the property.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatementCollection" /> that contains the <see langword="set" /> statements for the member property.</returns>
		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06003A15 RID: 14869 RVA: 0x000F2FC2 File Offset: 0x000F11C2
		public CodeStatementCollection SetStatements
		{
			get
			{
				return this.setStatements;
			}
		}

		/// <summary>Gets the collection of declaration expressions for the property.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeParameterDeclarationExpressionCollection" /> that indicates the declaration expressions for the property.</returns>
		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06003A16 RID: 14870 RVA: 0x000F2FCA File Offset: 0x000F11CA
		public CodeParameterDeclarationExpressionCollection Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x04002BCB RID: 11211
		private CodeTypeReference type;

		// Token: 0x04002BCC RID: 11212
		private CodeParameterDeclarationExpressionCollection parameters = new CodeParameterDeclarationExpressionCollection();

		// Token: 0x04002BCD RID: 11213
		private bool hasGet;

		// Token: 0x04002BCE RID: 11214
		private bool hasSet;

		// Token: 0x04002BCF RID: 11215
		private CodeStatementCollection getStatements = new CodeStatementCollection();

		// Token: 0x04002BD0 RID: 11216
		private CodeStatementCollection setStatements = new CodeStatementCollection();

		// Token: 0x04002BD1 RID: 11217
		private CodeTypeReference privateImplements;

		// Token: 0x04002BD2 RID: 11218
		private CodeTypeReferenceCollection implementationTypes;
	}
}
