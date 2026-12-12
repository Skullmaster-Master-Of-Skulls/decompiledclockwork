using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Microsoft.Data.Edm.Csdl.Internal.Serialization;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.Edm.Validation;

namespace Microsoft.Data.Edm.Csdl
{
	/// <summary>
	/// Provides CSDL serialization services for EDM models.
	/// </summary>
	// Token: 0x020001B5 RID: 437
	public static class CsdlWriter
	{
		/// <summary>
		/// Outputs a CSDL artifact to the provided writer.
		/// </summary>
		/// <param name="model">Model to be written.</param>
		/// <param name="writer">XmlWriter the generated CSDL will be written to.</param>
		/// <param name="errors">Errors that prevented successful serialization, or no errors if serialization was successful. </param>
		/// <returns>A value indicating whether serialization was successful.</returns>
		// Token: 0x06000AA0 RID: 2720 RVA: 0x0001F314 File Offset: 0x0001D514
		public static bool TryWriteCsdl(this IEdmModel model, XmlWriter writer, out IEnumerable<EdmError> errors)
		{
			return CsdlWriter.TryWriteCsdl(model, (string x) => writer, true, out errors);
		}

		/// <summary>
		/// Outputs a CSDL artifact to the provided writers.
		/// </summary>
		/// <param name="model">Model to be written.</param>
		/// <param name="writerProvider">A delegate that takes in a schema namespace name and returns an XmlWriter to write the schema to.</param>
		/// <param name="errors">Errors that prevented successful serialization, or no errors if serialization was successful. </param>
		/// <returns>A value indicating whether serialization was successful.</returns>
		// Token: 0x06000AA1 RID: 2721 RVA: 0x0001F342 File Offset: 0x0001D542
		public static bool TryWriteCsdl(this IEdmModel model, Func<string, XmlWriter> writerProvider, out IEnumerable<EdmError> errors)
		{
			return CsdlWriter.TryWriteCsdl(model, writerProvider, false, out errors);
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x0001F350 File Offset: 0x0001D550
		internal static bool TryWriteCsdl(IEdmModel model, Func<string, XmlWriter> writerProvider, bool singleFileExpected, out IEnumerable<EdmError> errors)
		{
			EdmUtil.CheckArgumentNull<IEdmModel>(model, "model");
			EdmUtil.CheckArgumentNull<Func<string, XmlWriter>>(writerProvider, "writerProvider");
			errors = model.GetSerializationErrors();
			if (errors.FirstOrDefault<EdmError>() != null)
			{
				return false;
			}
			IEnumerable<EdmSchema> schemas = new EdmModelSchemaSeparationSerializationVisitor(model).GetSchemas();
			if (schemas.Count<EdmSchema>() > 1 && singleFileExpected)
			{
				errors = new EdmError[]
				{
					new EdmError(new CsdlLocation(0, 0), EdmErrorCode.SingleFileExpected, Strings.Serializer_SingleFileExpected)
				};
				return false;
			}
			if (schemas.Count<EdmSchema>() == 0)
			{
				errors = new EdmError[]
				{
					new EdmError(new CsdlLocation(0, 0), EdmErrorCode.NoSchemasProduced, Strings.Serializer_NoSchemasProduced)
				};
				return false;
			}
			CsdlWriter.WriteSchemas(model, schemas, writerProvider);
			errors = Enumerable.Empty<EdmError>();
			return true;
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x0001F404 File Offset: 0x0001D604
		internal static void WriteSchemas(IEdmModel model, IEnumerable<EdmSchema> schemas, Func<string, XmlWriter> writerProvider)
		{
			Version version = model.GetEdmVersion() ?? EdmConstants.EdmVersionLatest;
			foreach (EdmSchema edmSchema in schemas)
			{
				XmlWriter xmlWriter = writerProvider(edmSchema.Namespace);
				if (xmlWriter != null)
				{
					EdmModelCsdlSerializationVisitor edmModelCsdlSerializationVisitor = new EdmModelCsdlSerializationVisitor(model, xmlWriter, version);
					edmModelCsdlSerializationVisitor.VisitEdmSchema(edmSchema, model.GetNamespacePrefixMappings());
				}
			}
		}
	}
}
