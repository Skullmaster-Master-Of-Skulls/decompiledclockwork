using System;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Migrations.Model
{
	/// <summary>
	/// Represents creating a database index.
	///
	/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
	/// (such as the end user of an application). If input is accepted from such sources it should be validated 
	/// before being passed to these APIs to protect against SQL injection attacks etc.
	/// </summary>
	// Token: 0x02000708 RID: 1800
	public class CreateIndexOperation : IndexOperation
	{
		/// <summary>
		/// Initializes a new instance of the CreateIndexOperation class.
		/// The Table and Columns properties should also be populated.
		///
		/// Entity Framework Migrations APIs are not designed to accept input provided by untrusted sources 
		/// (such as the end user of an application). If input is accepted from such sources it should be validated 
		/// before being passed to these APIs to protect against SQL injection attacks etc.
		/// </summary>
		/// <param name="anonymousArguments"> Additional arguments that may be processed by providers. Use anonymous type syntax to specify arguments e.g. 'new { SampleArgument = "MyValue" }'. </param>
		// Token: 0x0600490B RID: 18699 RVA: 0x0015ED0E File Offset: 0x0015CF0E
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed")]
		public CreateIndexOperation(object anonymousArguments = null)
			: base(anonymousArguments)
		{
		}

		/// <summary>
		/// Gets or sets a value indicating if this is a unique index.
		/// </summary>
		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x0600490C RID: 18700 RVA: 0x0015ED17 File Offset: 0x0015CF17
		// (set) Token: 0x0600490D RID: 18701 RVA: 0x0015ED1F File Offset: 0x0015CF1F
		public bool IsUnique { get; set; }

		/// <summary>
		/// Gets an operation to drop this index.
		/// </summary>
		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x0600490E RID: 18702 RVA: 0x0015ED44 File Offset: 0x0015CF44
		public override MigrationOperation Inverse
		{
			get
			{
				DropIndexOperation dropIndexOperation = new DropIndexOperation(this, null)
				{
					Name = base.Name,
					Table = base.Table
				};
				base.Columns.Each<string>(delegate(string c)
				{
					dropIndexOperation.Columns.Add(c);
				});
				return dropIndexOperation;
			}
		}

		/// <inheritdoc />
		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x0600490F RID: 18703 RVA: 0x0015ED9B File Offset: 0x0015CF9B
		public override bool IsDestructiveChange
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Gets or sets whether this is a clustered index.
		/// </summary>
		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06004910 RID: 18704 RVA: 0x0015ED9E File Offset: 0x0015CF9E
		// (set) Token: 0x06004911 RID: 18705 RVA: 0x0015EDA6 File Offset: 0x0015CFA6
		public bool IsClustered { get; set; }
	}
}
