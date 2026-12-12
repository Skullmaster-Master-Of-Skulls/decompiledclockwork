using System;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Provides an abstract definition of data passed by an XML Web service. This class cannot be inherited.</summary>
	// Token: 0x02000063 RID: 99
	[XmlFormatExtensionPoint("Extensions")]
	public sealed class Message : NamedItem
	{
		// Token: 0x060002D2 RID: 722 RVA: 0x0000AF79 File Offset: 0x00009179
		internal void SetParent(ServiceDescription parent)
		{
			this.parent = parent;
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.Message" />.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.Message" />.</returns>
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000AF82 File Offset: 0x00009182
		[XmlIgnore]
		public override ServiceDescriptionFormatExtensionCollection Extensions
		{
			get
			{
				if (this.extensions == null)
				{
					this.extensions = new ServiceDescriptionFormatExtensionCollection(this);
				}
				return this.extensions;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.ServiceDescription" /> of which the current <see cref="T:System.Web.Services.Description.Message" /> is a member.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.ServiceDescription" />.</returns>
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x0000AF9E File Offset: 0x0000919E
		public ServiceDescription ServiceDescription
		{
			get
			{
				return this.parent;
			}
		}

		/// <summary>Gets the collection of the <see cref="T:System.Web.Services.Description.MessagePart" /> objects contained in the <see cref="T:System.Web.Services.Description.Message" />.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.MessagePartCollection" />.</returns>
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000AFA6 File Offset: 0x000091A6
		[XmlElement("part")]
		public MessagePartCollection Parts
		{
			get
			{
				if (this.parts == null)
				{
					this.parts = new MessagePartCollection(this);
				}
				return this.parts;
			}
		}

		/// <summary>Searches the <see cref="T:System.Web.Services.Description.MessagePartCollection" /> returned by the <see cref="P:System.Web.Services.Description.Message.Parts" /> property and returns an array of type <see cref="T:System.Web.Services.Description.MessagePart" /> that contains the named instances.</summary>
		/// <param name="partNames">An array of names of the <see cref="T:System.Web.Services.Description.MessagePart" /> instances to be returned. </param>
		/// <returns>An array of type <see cref="T:System.Web.Services.Description.MessagePart" />.</returns>
		/// <exception cref="T:System.ArgumentException">No <see cref="T:System.Web.Services.Description.MessagePart" /> instances with the specified names exist within the collection. </exception>
		// Token: 0x060002D6 RID: 726 RVA: 0x0000AFC4 File Offset: 0x000091C4
		public MessagePart[] FindPartsByName(string[] partNames)
		{
			MessagePart[] array = new MessagePart[partNames.Length];
			for (int i = 0; i < partNames.Length; i++)
			{
				array[i] = this.FindPartByName(partNames[i]);
			}
			return array;
		}

		/// <summary>Searches the <see cref="T:System.Web.Services.Description.MessagePartCollection" /> returned by the <see cref="P:System.Web.Services.Description.Message.Parts" /> property, and returns the named <see cref="T:System.Web.Services.Description.MessagePart" />.</summary>
		/// <param name="partName">A string that names the <see cref="T:System.Web.Services.Description.MessagePart" /> to be returned.</param>
		/// <returns>A <see cref="T:System.Web.Services.Description.MessagePart" />.</returns>
		/// <exception cref="T:System.ArgumentException">No <see cref="T:System.Web.Services.Description.MessagePart" /> with the specified name exists within the collection.</exception>
		// Token: 0x060002D7 RID: 727 RVA: 0x0000AFF8 File Offset: 0x000091F8
		public MessagePart FindPartByName(string partName)
		{
			for (int i = 0; i < this.parts.Count; i++)
			{
				MessagePart messagePart = this.parts[i];
				if (messagePart.Name == partName)
				{
					return messagePart;
				}
			}
			throw new ArgumentException(Res.GetString("MissingMessagePartForMessageFromNamespace3", new object[]
			{
				partName,
				base.Name,
				this.ServiceDescription.TargetNamespace
			}), "partName");
		}

		// Token: 0x040002DC RID: 732
		private MessagePartCollection parts;

		// Token: 0x040002DD RID: 733
		private ServiceDescription parent;

		// Token: 0x040002DE RID: 734
		private ServiceDescriptionFormatExtensionCollection extensions;
	}
}
