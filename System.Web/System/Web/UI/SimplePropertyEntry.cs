using System;
using System.CodeDom;
using System.Web.Compilation;

namespace System.Web.UI
{
	/// <summary>Represents the definition of the control property and its value.</summary>
	// Token: 0x020002F8 RID: 760
	public class SimplePropertyEntry : PropertyEntry
	{
		// Token: 0x0600231F RID: 8991 RVA: 0x00054F8B File Offset: 0x0005318B
		internal SimplePropertyEntry()
		{
		}

		/// <summary>Gets or sets the formatted string representation of the property entry.</summary>
		/// <returns>A <see cref="T:System.String" /> pertaining to the property entry.</returns>
		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x06002320 RID: 8992 RVA: 0x00072522 File Offset: 0x00070722
		// (set) Token: 0x06002321 RID: 8993 RVA: 0x0007252A File Offset: 0x0007072A
		public string PersistedValue
		{
			get
			{
				return this._persistedValue;
			}
			set
			{
				this._persistedValue = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="M:System.Web.UI.IAttributeAccessor.SetAttribute(System.String,System.String)" /> method should be called for the property during code creation.</summary>
		/// <returns>
		///     <see langword="true" /> if <see cref="M:System.Web.UI.IAttributeAccessor.SetAttribute(System.String,System.String)" /> should be called; otherwise, <see langword="false" />.</returns>
		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x06002322 RID: 8994 RVA: 0x00072533 File Offset: 0x00070733
		// (set) Token: 0x06002323 RID: 8995 RVA: 0x0007253B File Offset: 0x0007073B
		public bool UseSetAttribute
		{
			get
			{
				return this._useSetAttribute;
			}
			set
			{
				this._useSetAttribute = value;
			}
		}

		/// <summary>Gets or sets the value of the property entry.</summary>
		/// <returns>An <see cref="T:System.Object" /> containing the value of the property entry.</returns>
		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x06002324 RID: 8996 RVA: 0x00072544 File Offset: 0x00070744
		// (set) Token: 0x06002325 RID: 8997 RVA: 0x0007254C File Offset: 0x0007074C
		public object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x06002326 RID: 8998 RVA: 0x00072558 File Offset: 0x00070758
		internal CodeStatement GetCodeStatement(BaseTemplateCodeDomTreeGenerator generator, CodeExpression ctrlRefExpr)
		{
			if (this.UseSetAttribute)
			{
				return new CodeExpressionStatement(new CodeMethodInvokeExpression(new CodeCastExpression(typeof(IAttributeAccessor), ctrlRefExpr), "SetAttribute", new CodeExpression[0])
				{
					Parameters = 
					{
						new CodePrimitiveExpression(base.Name),
						new CodePrimitiveExpression(this.Value)
					}
				});
			}
			CodeExpression codeExpression;
			if (base.PropertyInfo != null)
			{
				codeExpression = CodeDomUtility.BuildPropertyReferenceExpression(ctrlRefExpr, base.Name);
			}
			else
			{
				codeExpression = new CodeFieldReferenceExpression(ctrlRefExpr, base.Name);
			}
			CodeExpression codeExpression2;
			if (base.Type == typeof(string))
			{
				codeExpression2 = generator.BuildStringPropertyExpression(this);
			}
			else
			{
				codeExpression2 = CodeDomUtility.GenerateExpressionForValue(base.PropertyInfo, this.Value, base.Type);
			}
			return new CodeAssignStatement(codeExpression, codeExpression2);
		}

		// Token: 0x04001C9D RID: 7325
		private string _persistedValue;

		// Token: 0x04001C9E RID: 7326
		private bool _useSetAttribute;

		// Token: 0x04001C9F RID: 7327
		private object _value;
	}
}
