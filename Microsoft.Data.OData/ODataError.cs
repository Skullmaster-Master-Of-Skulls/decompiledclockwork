using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class representing an error payload.
	/// </summary>
	// Token: 0x02000291 RID: 657
	[DebuggerDisplay("{ErrorCode}: {Message}")]
	[Serializable]
	public sealed class ODataError : ODataAnnotatable
	{
		/// <summary>Gets or sets the error code to be used in payloads.</summary>
		/// <returns>The error code to be used in payloads.</returns>
		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06001622 RID: 5666 RVA: 0x0005138D File Offset: 0x0004F58D
		// (set) Token: 0x06001623 RID: 5667 RVA: 0x00051395 File Offset: 0x0004F595
		public string ErrorCode { get; set; }

		/// <summary>Gets or sets the error message.</summary>
		/// <returns>The error message.</returns>
		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06001624 RID: 5668 RVA: 0x0005139E File Offset: 0x0004F59E
		// (set) Token: 0x06001625 RID: 5669 RVA: 0x000513A6 File Offset: 0x0004F5A6
		public string Message { get; set; }

		/// <summary>Gets or sets the language for the exception Message.</summary>
		/// <returns>The language for the exception Message.</returns>
		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06001626 RID: 5670 RVA: 0x000513AF File Offset: 0x0004F5AF
		// (set) Token: 0x06001627 RID: 5671 RVA: 0x000513B7 File Offset: 0x0004F5B7
		public string MessageLanguage { get; set; }

		/// <summary>Gets or sets the implementation specific debugging information to help determine the cause of the error.</summary>
		/// <returns>The implementation specific debugging information.</returns>
		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06001628 RID: 5672 RVA: 0x000513C0 File Offset: 0x0004F5C0
		// (set) Token: 0x06001629 RID: 5673 RVA: 0x000513C8 File Offset: 0x0004F5C8
		public ODataInnerError InnerError { get; set; }

		/// <summary>
		/// Collection of custom instance annotations.
		/// </summary>
		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x0600162A RID: 5674 RVA: 0x000513D1 File Offset: 0x0004F5D1
		// (set) Token: 0x0600162B RID: 5675 RVA: 0x000513D9 File Offset: 0x0004F5D9
		public ICollection<ODataInstanceAnnotation> InstanceAnnotations
		{
			get
			{
				return base.GetInstanceAnnotations();
			}
			set
			{
				base.SetInstanceAnnotations(value);
			}
		}

		/// <summary>
		/// Verifies that <paramref name="annotation" /> can be added as an annotation of this.
		/// </summary>
		/// <param name="annotation">Annotation instance.</param>
		// Token: 0x0600162C RID: 5676 RVA: 0x000513E2 File Offset: 0x0004F5E2
		internal override void VerifySetAnnotation(object annotation)
		{
		}

		/// <summary>
		/// Gets the collection of instance annotations from this <see cref="T:Microsoft.Data.OData.ODataError" /> instance.
		/// </summary>
		/// <returns>The collection of instance annotations </returns>
		// Token: 0x0600162D RID: 5677 RVA: 0x000513FC File Offset: 0x0004F5FC
		internal IEnumerable<ODataInstanceAnnotation> GetInstanceAnnotationsForWriting()
		{
			if (this.InstanceAnnotations.Count > 0)
			{
				return this.InstanceAnnotations;
			}
			InstanceAnnotationCollection annotation = base.GetAnnotation<InstanceAnnotationCollection>();
			if (annotation != null && annotation.Count > 0)
			{
				return annotation.Select<KeyValuePair<string, ODataValue>, ODataInstanceAnnotation>((KeyValuePair<string, ODataValue> ia) => new ODataInstanceAnnotation(ia.Key, ia.Value));
			}
			return Enumerable.Empty<ODataInstanceAnnotation>();
		}

		/// <summary>
		/// Adds an instance annotation from the payload to this <see cref="T:Microsoft.Data.OData.ODataError" /> instance.
		/// </summary>
		/// <param name="instanceAnnotationName">The name of the instance annotation.</param>
		/// <param name="instanceAnnotationValue">The value of the instance annotation.</param>
		// Token: 0x0600162E RID: 5678 RVA: 0x0005145C File Offset: 0x0004F65C
		internal void AddInstanceAnnotationForReading(string instanceAnnotationName, object instanceAnnotationValue)
		{
			ODataValue odataValue = instanceAnnotationValue.ToODataValue();
			base.GetOrCreateAnnotation<InstanceAnnotationCollection>().Add(instanceAnnotationName, odataValue);
			this.InstanceAnnotations.Add(new ODataInstanceAnnotation(instanceAnnotationName, odataValue));
		}
	}
}
