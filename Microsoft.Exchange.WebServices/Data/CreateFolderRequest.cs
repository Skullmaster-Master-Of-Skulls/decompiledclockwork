using System;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a CreateFolder request.
	/// </summary>
	// Token: 0x020000F4 RID: 244
	internal sealed class CreateFolderRequest : CreateRequest<Folder, ServiceResponse>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.CreateFolderRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="errorHandlingMode"> Indicates how errors should be handled.</param>
		// Token: 0x06000C4F RID: 3151 RVA: 0x00028D30 File Offset: 0x00027D30
		internal CreateFolderRequest(ExchangeService service, ServiceErrorHandling errorHandlingMode)
			: base(service, errorHandlingMode)
		{
		}

		/// <summary>
		/// Validate request.
		/// </summary>
		// Token: 0x06000C50 RID: 3152 RVA: 0x00028D3C File Offset: 0x00027D3C
		internal override void Validate()
		{
			base.Validate();
			EwsUtilities.ValidateParam(this.Folders, "Folders");
			foreach (Folder folder in this.Folders)
			{
				folder.Validate();
			}
		}

		/// <summary>
		/// Creates the service response.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="responseIndex">Index of the response.</param>
		/// <returns>Service response.</returns>
		// Token: 0x06000C51 RID: 3153 RVA: 0x00028DA0 File Offset: 0x00027DA0
		internal override ServiceResponse CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new CreateFolderResponse((Folder)EwsUtilities.GetEnumeratedObjectAt(this.Folders, responseIndex));
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000C52 RID: 3154 RVA: 0x00028DB8 File Offset: 0x00027DB8
		internal override string GetXmlElementName()
		{
			return "CreateFolder";
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000C53 RID: 3155 RVA: 0x00028DBF File Offset: 0x00027DBF
		internal override string GetResponseXmlElementName()
		{
			return "CreateFolderResponse";
		}

		/// <summary>
		/// Gets the name of the response message XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06000C54 RID: 3156 RVA: 0x00028DC6 File Offset: 0x00027DC6
		internal override string GetResponseMessageXmlElementName()
		{
			return "CreateFolderResponseMessage";
		}

		/// <summary>
		/// Gets the name of the parent folder XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000C55 RID: 3157 RVA: 0x00028DCD File Offset: 0x00027DCD
		internal override string GetParentFolderXmlElementName()
		{
			return "ParentFolderId";
		}

		/// <summary>
		/// Gets the name of the object collection XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000C56 RID: 3158 RVA: 0x00028DD4 File Offset: 0x00027DD4
		internal override string GetObjectCollectionXmlElementName()
		{
			return "Folders";
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06000C57 RID: 3159 RVA: 0x00028DDB File Offset: 0x00027DDB
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Gets or sets the folders.
		/// </summary>
		/// <value>The folders.</value>
		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x00028DDE File Offset: 0x00027DDE
		// (set) Token: 0x06000C59 RID: 3161 RVA: 0x00028DE6 File Offset: 0x00027DE6
		public IEnumerable<Folder> Folders
		{
			get
			{
				return base.Objects;
			}
			set
			{
				base.Objects = value;
			}
		}
	}
}
