using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents an expression that creates an array.</summary>
	// Token: 0x02000615 RID: 1557
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeArrayCreateExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class.</summary>
		// Token: 0x060038E3 RID: 14563 RVA: 0x000F18ED File Offset: 0x000EFAED
		public CodeArrayCreateExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type and initialization expressions.</summary>
		/// <param name="createType">A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type of the array to create.</param>
		/// <param name="initializers">An array of expressions to use to initialize the array.</param>
		// Token: 0x060038E4 RID: 14564 RVA: 0x000F1900 File Offset: 0x000EFB00
		public CodeArrayCreateExpression(CodeTypeReference createType, params CodeExpression[] initializers)
		{
			this.createType = createType;
			this.initializers.AddRange(initializers);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type name and initializers.</summary>
		/// <param name="createType">The name of the data type of the array to create.</param>
		/// <param name="initializers">An array of expressions to use to initialize the array.</param>
		// Token: 0x060038E5 RID: 14565 RVA: 0x000F1926 File Offset: 0x000EFB26
		public CodeArrayCreateExpression(string createType, params CodeExpression[] initializers)
		{
			this.createType = new CodeTypeReference(createType);
			this.initializers.AddRange(initializers);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type and initializers.</summary>
		/// <param name="createType">The data type of the array to create.</param>
		/// <param name="initializers">An array of expressions to use to initialize the array.</param>
		// Token: 0x060038E6 RID: 14566 RVA: 0x000F1951 File Offset: 0x000EFB51
		public CodeArrayCreateExpression(Type createType, params CodeExpression[] initializers)
		{
			this.createType = new CodeTypeReference(createType);
			this.initializers.AddRange(initializers);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type and number of indexes for the array.</summary>
		/// <param name="createType">A <see cref="T:System.CodeDom.CodeTypeReference" /> indicating the data type of the array to create.</param>
		/// <param name="size">The number of indexes of the array to create.</param>
		// Token: 0x060038E7 RID: 14567 RVA: 0x000F197C File Offset: 0x000EFB7C
		public CodeArrayCreateExpression(CodeTypeReference createType, int size)
		{
			this.createType = createType;
			this.size = size;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type name and number of indexes for the array.</summary>
		/// <param name="createType">The name of the data type of the array to create.</param>
		/// <param name="size">The number of indexes of the array to create.</param>
		// Token: 0x060038E8 RID: 14568 RVA: 0x000F199D File Offset: 0x000EFB9D
		public CodeArrayCreateExpression(string createType, int size)
		{
			this.createType = new CodeTypeReference(createType);
			this.size = size;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type and number of indexes for the array.</summary>
		/// <param name="createType">The data type of the array to create.</param>
		/// <param name="size">The number of indexes of the array to create.</param>
		// Token: 0x060038E9 RID: 14569 RVA: 0x000F19C3 File Offset: 0x000EFBC3
		public CodeArrayCreateExpression(Type createType, int size)
		{
			this.createType = new CodeTypeReference(createType);
			this.size = size;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type and code expression indicating the number of indexes for the array.</summary>
		/// <param name="createType">A <see cref="T:System.CodeDom.CodeTypeReference" /> indicating the data type of the array to create.</param>
		/// <param name="size">An expression that indicates the number of indexes of the array to create.</param>
		// Token: 0x060038EA RID: 14570 RVA: 0x000F19E9 File Offset: 0x000EFBE9
		public CodeArrayCreateExpression(CodeTypeReference createType, CodeExpression size)
		{
			this.createType = createType;
			this.sizeExpression = size;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type name and code expression indicating the number of indexes for the array.</summary>
		/// <param name="createType">The name of the data type of the array to create.</param>
		/// <param name="size">An expression that indicates the number of indexes of the array to create.</param>
		// Token: 0x060038EB RID: 14571 RVA: 0x000F1A0A File Offset: 0x000EFC0A
		public CodeArrayCreateExpression(string createType, CodeExpression size)
		{
			this.createType = new CodeTypeReference(createType);
			this.sizeExpression = size;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> class using the specified array data type and code expression indicating the number of indexes for the array.</summary>
		/// <param name="createType">The data type of the array to create.</param>
		/// <param name="size">An expression that indicates the number of indexes of the array to create.</param>
		// Token: 0x060038EC RID: 14572 RVA: 0x000F1A30 File Offset: 0x000EFC30
		public CodeArrayCreateExpression(Type createType, CodeExpression size)
		{
			this.createType = new CodeTypeReference(createType);
			this.sizeExpression = size;
		}

		/// <summary>Gets or sets the type of array to create.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the type of the array.</returns>
		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x060038ED RID: 14573 RVA: 0x000F1A56 File Offset: 0x000EFC56
		// (set) Token: 0x060038EE RID: 14574 RVA: 0x000F1A76 File Offset: 0x000EFC76
		public CodeTypeReference CreateType
		{
			get
			{
				if (this.createType == null)
				{
					this.createType = new CodeTypeReference("");
				}
				return this.createType;
			}
			set
			{
				this.createType = value;
			}
		}

		/// <summary>Gets the initializers with which to initialize the array.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpressionCollection" /> that indicates the initialization values.</returns>
		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x060038EF RID: 14575 RVA: 0x000F1A7F File Offset: 0x000EFC7F
		public CodeExpressionCollection Initializers
		{
			get
			{
				return this.initializers;
			}
		}

		/// <summary>Gets or sets the number of indexes in the array.</summary>
		/// <returns>The number of indexes in the array.</returns>
		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x060038F0 RID: 14576 RVA: 0x000F1A87 File Offset: 0x000EFC87
		// (set) Token: 0x060038F1 RID: 14577 RVA: 0x000F1A8F File Offset: 0x000EFC8F
		public int Size
		{
			get
			{
				return this.size;
			}
			set
			{
				this.size = value;
			}
		}

		/// <summary>Gets or sets the expression that indicates the size of the array.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the size of the array.</returns>
		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x060038F2 RID: 14578 RVA: 0x000F1A98 File Offset: 0x000EFC98
		// (set) Token: 0x060038F3 RID: 14579 RVA: 0x000F1AA0 File Offset: 0x000EFCA0
		public CodeExpression SizeExpression
		{
			get
			{
				return this.sizeExpression;
			}
			set
			{
				this.sizeExpression = value;
			}
		}

		// Token: 0x04002B67 RID: 11111
		private CodeTypeReference createType;

		// Token: 0x04002B68 RID: 11112
		private CodeExpressionCollection initializers = new CodeExpressionCollection();

		// Token: 0x04002B69 RID: 11113
		private CodeExpression sizeExpression;

		// Token: 0x04002B6A RID: 11114
		private int size;
	}
}
