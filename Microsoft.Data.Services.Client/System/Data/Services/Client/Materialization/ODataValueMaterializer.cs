using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData;

namespace System.Data.Services.Client.Materialization
{
	/// <summary>
	/// Used to materialize a value from an <see cref="T:Microsoft.Data.OData.ODataMessageReader" />.
	/// </summary>
	// Token: 0x02000073 RID: 115
	internal sealed class ODataValueMaterializer : ODataMessageReaderMaterializer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Services.Client.Materialization.ODataValueMaterializer" /> class.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <param name="materializerContext">The materializer context.</param>
		/// <param name="expectedType">The expected type.</param>
		/// <param name="singleResult">Is a single result expected.</param>
		// Token: 0x060003D4 RID: 980 RVA: 0x0001055F File Offset: 0x0000E75F
		public ODataValueMaterializer(ODataMessageReader reader, IODataMaterializerContext materializerContext, Type expectedType, bool? singleResult)
			: base(reader, materializerContext, expectedType, singleResult)
		{
		}

		/// <summary>
		/// Current value being materialized; possibly null.
		/// </summary>
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x0001056C File Offset: 0x0000E76C
		internal override object CurrentValue
		{
			get
			{
				return this.currentValue;
			}
		}

		/// <summary>
		/// Reads a value from the message reader.
		/// </summary>
		/// <param name="expectedClientType">The expected client type being materialized into.</param>
		/// <param name="expectedReaderType">The expected type for the underlying reader.</param>
		// Token: 0x060003D6 RID: 982 RVA: 0x00010574 File Offset: 0x0000E774
		protected override void ReadWithExpectedType(IEdmTypeReference expectedClientType, IEdmTypeReference expectedReaderType)
		{
			object obj = this.messageReader.ReadValue(expectedReaderType);
			this.currentValue = base.PrimitiveValueMaterializier.MaterializePrimitiveDataValue(base.ExpectedType, null, obj);
		}

		/// <summary>Current value being materialized; possibly null.</summary>
		// Token: 0x040002B6 RID: 694
		private object currentValue;
	}
}
