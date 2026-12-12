using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the schema for contact groups.
	/// </summary>
	// Token: 0x020001B5 RID: 437
	[Schema]
	public class ContactGroupSchema : ItemSchema
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ContactGroupSchema" /> class.
		/// </summary>
		// Token: 0x060014CD RID: 5325 RVA: 0x000395B9 File Offset: 0x000385B9
		internal ContactGroupSchema()
		{
		}

		/// <summary>
		/// Registers properties.
		/// </summary>
		/// <remarks>
		/// IMPORTANT NOTE: PROPERTIES MUST BE REGISTERED IN SCHEMA ORDER (i.e. the same order as they are defined in types.xsd)
		/// </remarks>
		// Token: 0x060014CE RID: 5326 RVA: 0x000395C1 File Offset: 0x000385C1
		internal override void RegisterProperties()
		{
			base.RegisterProperties();
			base.RegisterProperty(ContactGroupSchema.DisplayName);
			base.RegisterProperty(ContactGroupSchema.FileAs);
			base.RegisterProperty(ContactGroupSchema.Members);
		}

		/// <summary>
		/// Defines the DisplayName property.
		/// </summary>
		// Token: 0x04000B53 RID: 2899
		public static readonly PropertyDefinition DisplayName = ContactSchema.DisplayName;

		/// <summary>
		/// Defines the FileAs property.
		/// </summary>
		// Token: 0x04000B54 RID: 2900
		public static readonly PropertyDefinition FileAs = ContactSchema.FileAs;

		/// <summary>
		/// Defines the Members property.
		/// </summary>
		// Token: 0x04000B55 RID: 2901
		public static readonly PropertyDefinition Members = new ComplexPropertyDefinition<GroupMemberCollection>("Members", "distributionlist:Members", PropertyDefinitionFlags.AutoInstantiateOnRead | PropertyDefinitionFlags.CanSet | PropertyDefinitionFlags.CanUpdate, ExchangeVersion.Exchange2010, () => new GroupMemberCollection());

		/// <summary>
		/// This must be declared after the property definitions.
		/// </summary>
		// Token: 0x04000B56 RID: 2902
		internal new static readonly ContactGroupSchema Instance = new ContactGroupSchema();

		/// <summary>
		/// Field URIs for Members.
		/// </summary>
		// Token: 0x020001B6 RID: 438
		private static class FieldUris
		{
			/// <summary>
			/// FieldUri for members.
			/// </summary>
			// Token: 0x04000B58 RID: 2904
			public const string Members = "distributionlist:Members";
		}
	}
}
