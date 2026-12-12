using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Core.Common.CommandTrees
{
	/// <summary>Provides methods and properties for retrieving an instance property. This class cannot be inherited.</summary>
	// Token: 0x02000101 RID: 257
	public class DbPropertyExpression : DbExpression
	{
		// Token: 0x06000668 RID: 1640 RVA: 0x00025DD1 File Offset: 0x00023FD1
		internal DbPropertyExpression()
		{
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00025DD9 File Offset: 0x00023FD9
		internal DbPropertyExpression(TypeUsage resultType, EdmMember property, DbExpression instance)
			: base(DbExpressionKind.Property, resultType, true)
		{
			this._property = property;
			this._instance = instance;
		}

		/// <summary>Gets the property metadata for the property to retrieve.</summary>
		/// <returns>The property metadata for the property to retrieve.</returns>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00025DF3 File Offset: 0x00023FF3
		[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Property")]
		public virtual EdmMember Property
		{
			get
			{
				return this._property;
			}
		}

		/// <summary>
		/// Gets a <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that defines the instance from which the property should be retrieved.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpression" /> that defines the instance from which the property should be retrieved.
		/// </returns>
		/// <exception cref="T:System.ArgumentNullException">The expression is null.</exception>
		/// <exception cref="T:System.ArgumentException">
		/// The expression is not associated with the command tree of the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbPropertyExpression" />
		/// , or its result type is not equal or promotable to the type that defines the property.
		/// </exception>
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x00025DFB File Offset: 0x00023FFB
		public virtual DbExpression Instance
		{
			get
			{
				return this._instance;
			}
		}

		/// <summary>Implements the visitor pattern for expressions that do not produce a result value.</summary>
		/// <param name="visitor">
		/// An instance of <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x0600066C RID: 1644 RVA: 0x00025E03 File Offset: 0x00024003
		public override void Accept(DbExpressionVisitor visitor)
		{
			Check.NotNull<DbExpressionVisitor>(visitor, "visitor");
			visitor.Visit(this);
		}

		/// <summary>Implements the visitor pattern for expressions that produce a result value of a specific type.</summary>
		/// <returns>
		/// A result value of a specific type produced by
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" />
		/// .
		/// </returns>
		/// <param name="visitor">
		/// An instance of a typed <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbExpressionVisitor" /> that produces a result value of a specific type.
		/// </param>
		/// <typeparam name="TResultType">The type of the result produced by  visitor .</typeparam>
		/// <exception cref="T:System.ArgumentNullException"> visitor  is null.</exception>
		// Token: 0x0600066D RID: 1645 RVA: 0x00025E18 File Offset: 0x00024018
		public override TResultType Accept<TResultType>(DbExpressionVisitor<TResultType> visitor)
		{
			Check.NotNull<DbExpressionVisitor<TResultType>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		/// <summary>Creates a new key/value pair based on this property expression.</summary>
		/// <returns>
		/// A new key/value pair with the key and value derived from the
		/// <see cref="T:System.Data.Entity.Core.Common.CommandTrees.DbPropertyExpression" />
		/// .
		/// </returns>
		// Token: 0x0600066E RID: 1646 RVA: 0x00025E2D File Offset: 0x0002402D
		public KeyValuePair<string, DbExpression> ToKeyValuePair()
		{
			return new KeyValuePair<string, DbExpression>(this.Property.Name, this);
		}

		/// <summary>
		/// Enables implicit casting to <see cref="T:System.Collections.Generic.KeyValuePair`2" />.
		/// </summary>
		/// <param name="value">The expression to be converted.</param>
		/// <returns>The converted value.</returns>
		// Token: 0x0600066F RID: 1647 RVA: 0x00025E40 File Offset: 0x00024040
		public static implicit operator KeyValuePair<string, DbExpression>(DbPropertyExpression value)
		{
			Check.NotNull<DbPropertyExpression>(value, "value");
			return value.ToKeyValuePair();
		}

		// Token: 0x040001EC RID: 492
		private readonly EdmMember _property;

		// Token: 0x040001ED RID: 493
		private readonly DbExpression _instance;
	}
}
