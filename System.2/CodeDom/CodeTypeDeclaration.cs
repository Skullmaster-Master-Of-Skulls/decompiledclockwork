using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.CodeDom
{
	/// <summary>Represents a type declaration for a class, structure, interface, or enumeration.</summary>
	// Token: 0x0200065A RID: 1626
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeDeclaration : CodeTypeMember
	{
		/// <summary>Occurs when the <see cref="P:System.CodeDom.CodeTypeDeclaration.BaseTypes" /> collection is accessed for the first time.</summary>
		// Token: 0x14000070 RID: 112
		// (add) Token: 0x06003ACF RID: 15055 RVA: 0x000F3F14 File Offset: 0x000F2114
		// (remove) Token: 0x06003AD0 RID: 15056 RVA: 0x000F3F4C File Offset: 0x000F214C
		public event EventHandler PopulateBaseTypes;

		/// <summary>Occurs when the <see cref="P:System.CodeDom.CodeTypeDeclaration.Members" /> collection is accessed for the first time.</summary>
		// Token: 0x14000071 RID: 113
		// (add) Token: 0x06003AD1 RID: 15057 RVA: 0x000F3F84 File Offset: 0x000F2184
		// (remove) Token: 0x06003AD2 RID: 15058 RVA: 0x000F3FBC File Offset: 0x000F21BC
		public event EventHandler PopulateMembers;

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTypeDeclaration" /> class.</summary>
		// Token: 0x06003AD3 RID: 15059 RVA: 0x000F3FF1 File Offset: 0x000F21F1
		public CodeTypeDeclaration()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTypeDeclaration" /> class with the specified name.</summary>
		/// <param name="name">The name for the new type.</param>
		// Token: 0x06003AD4 RID: 15060 RVA: 0x000F4016 File Offset: 0x000F2216
		public CodeTypeDeclaration(string name)
		{
			base.Name = name;
		}

		/// <summary>Gets or sets the attributes of the type.</summary>
		/// <returns>A <see cref="T:System.Reflection.TypeAttributes" /> object that indicates the attributes of the type.</returns>
		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x06003AD5 RID: 15061 RVA: 0x000F4042 File Offset: 0x000F2242
		// (set) Token: 0x06003AD6 RID: 15062 RVA: 0x000F404A File Offset: 0x000F224A
		public TypeAttributes TypeAttributes
		{
			get
			{
				return this.attributes;
			}
			set
			{
				this.attributes = value;
			}
		}

		/// <summary>Gets the base types of the type.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReferenceCollection" /> object that indicates the base types of the type.</returns>
		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x06003AD7 RID: 15063 RVA: 0x000F4053 File Offset: 0x000F2253
		public CodeTypeReferenceCollection BaseTypes
		{
			get
			{
				if ((this.populated & 1) == 0)
				{
					this.populated |= 1;
					if (this.PopulateBaseTypes != null)
					{
						this.PopulateBaseTypes(this, EventArgs.Empty);
					}
				}
				return this.baseTypes;
			}
		}

		/// <summary>Gets or sets a value indicating whether the type is a class or reference type.</summary>
		/// <returns>
		///   <see langword="true" /> if the type is a class or reference type; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x06003AD8 RID: 15064 RVA: 0x000F408C File Offset: 0x000F228C
		// (set) Token: 0x06003AD9 RID: 15065 RVA: 0x000F40AC File Offset: 0x000F22AC
		public bool IsClass
		{
			get
			{
				return (this.attributes & TypeAttributes.ClassSemanticsMask) == TypeAttributes.NotPublic && !this.isEnum && !this.isStruct;
			}
			set
			{
				if (value)
				{
					this.attributes &= ~TypeAttributes.ClassSemanticsMask;
					this.attributes |= TypeAttributes.NotPublic;
					this.isStruct = false;
					this.isEnum = false;
				}
			}
		}

		/// <summary>Gets or sets a value indicating whether the type is a value type (struct).</summary>
		/// <returns>
		///   <see langword="true" /> if the type is a value type; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x06003ADA RID: 15066 RVA: 0x000F40DC File Offset: 0x000F22DC
		// (set) Token: 0x06003ADB RID: 15067 RVA: 0x000F40E4 File Offset: 0x000F22E4
		public bool IsStruct
		{
			get
			{
				return this.isStruct;
			}
			set
			{
				if (value)
				{
					this.attributes &= ~TypeAttributes.ClassSemanticsMask;
					this.isStruct = true;
					this.isEnum = false;
					return;
				}
				this.isStruct = false;
			}
		}

		/// <summary>Gets or sets a value indicating whether the type is an enumeration.</summary>
		/// <returns>
		///   <see langword="true" /> if the type is an enumeration; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x06003ADC RID: 15068 RVA: 0x000F410E File Offset: 0x000F230E
		// (set) Token: 0x06003ADD RID: 15069 RVA: 0x000F4116 File Offset: 0x000F2316
		public bool IsEnum
		{
			get
			{
				return this.isEnum;
			}
			set
			{
				if (value)
				{
					this.attributes &= ~TypeAttributes.ClassSemanticsMask;
					this.isStruct = false;
					this.isEnum = true;
					return;
				}
				this.isEnum = false;
			}
		}

		/// <summary>Gets or sets a value indicating whether the type is an interface.</summary>
		/// <returns>
		///   <see langword="true" /> if the type is an interface; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x06003ADE RID: 15070 RVA: 0x000F4140 File Offset: 0x000F2340
		// (set) Token: 0x06003ADF RID: 15071 RVA: 0x000F4150 File Offset: 0x000F2350
		public bool IsInterface
		{
			get
			{
				return (this.attributes & TypeAttributes.ClassSemanticsMask) == TypeAttributes.ClassSemanticsMask;
			}
			set
			{
				if (value)
				{
					this.attributes &= ~TypeAttributes.ClassSemanticsMask;
					this.attributes |= TypeAttributes.ClassSemanticsMask;
					this.isStruct = false;
					this.isEnum = false;
					return;
				}
				this.attributes &= ~TypeAttributes.ClassSemanticsMask;
			}
		}

		/// <summary>Gets or sets a value indicating whether the type declaration is complete or partial.</summary>
		/// <returns>
		///   <see langword="true" /> if the class or structure declaration is a partial representation of the implementation; <see langword="false" /> if the declaration is a complete implementation of the class or structure. The default is <see langword="false" />.</returns>
		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x06003AE0 RID: 15072 RVA: 0x000F419C File Offset: 0x000F239C
		// (set) Token: 0x06003AE1 RID: 15073 RVA: 0x000F41A4 File Offset: 0x000F23A4
		public bool IsPartial
		{
			get
			{
				return this.isPartial;
			}
			set
			{
				this.isPartial = value;
			}
		}

		/// <summary>Gets the collection of class members for the represented type.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeMemberCollection" /> object that indicates the class members.</returns>
		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x06003AE2 RID: 15074 RVA: 0x000F41AD File Offset: 0x000F23AD
		public CodeTypeMemberCollection Members
		{
			get
			{
				if ((this.populated & 2) == 0)
				{
					this.populated |= 2;
					if (this.PopulateMembers != null)
					{
						this.PopulateMembers(this, EventArgs.Empty);
					}
				}
				return this.members;
			}
		}

		/// <summary>Gets the type parameters for the type declaration.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeParameterCollection" /> that contains the type parameters for the type declaration.</returns>
		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x06003AE3 RID: 15075 RVA: 0x000F41E6 File Offset: 0x000F23E6
		[ComVisible(false)]
		public CodeTypeParameterCollection TypeParameters
		{
			get
			{
				if (this.typeParameters == null)
				{
					this.typeParameters = new CodeTypeParameterCollection();
				}
				return this.typeParameters;
			}
		}

		// Token: 0x04002C08 RID: 11272
		private TypeAttributes attributes = TypeAttributes.Public;

		// Token: 0x04002C09 RID: 11273
		private CodeTypeReferenceCollection baseTypes = new CodeTypeReferenceCollection();

		// Token: 0x04002C0A RID: 11274
		private CodeTypeMemberCollection members = new CodeTypeMemberCollection();

		// Token: 0x04002C0B RID: 11275
		private bool isEnum;

		// Token: 0x04002C0C RID: 11276
		private bool isStruct;

		// Token: 0x04002C0D RID: 11277
		private int populated;

		// Token: 0x04002C0E RID: 11278
		private const int BaseTypesCollection = 1;

		// Token: 0x04002C0F RID: 11279
		private const int MembersCollection = 2;

		// Token: 0x04002C10 RID: 11280
		[OptionalField]
		private CodeTypeParameterCollection typeParameters;

		// Token: 0x04002C11 RID: 11281
		[OptionalField]
		private bool isPartial;
	}
}
