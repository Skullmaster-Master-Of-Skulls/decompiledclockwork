using System;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of attendees.
	/// </summary>
	// Token: 0x0200003C RID: 60
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class AttendeeCollection : ComplexPropertyCollection<Attendee>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.AttendeeCollection" /> class.
		/// </summary>
		// Token: 0x060002BD RID: 701 RVA: 0x0000B337 File Offset: 0x0000A337
		internal AttendeeCollection()
		{
		}

		/// <summary>
		/// Adds an attendee to the collection.
		/// </summary>
		/// <param name="attendee">The attendee to add.</param>
		// Token: 0x060002BE RID: 702 RVA: 0x0000B33F File Offset: 0x0000A33F
		public void Add(Attendee attendee)
		{
			base.InternalAdd(attendee);
		}

		/// <summary>
		/// Adds a attendee to the collection.
		/// </summary>
		/// <param name="smtpAddress">The SMTP address of the attendee.</param>
		/// <returns>An Attendee instance initialized with the provided SMTP address.</returns>
		// Token: 0x060002BF RID: 703 RVA: 0x0000B348 File Offset: 0x0000A348
		public Attendee Add(string smtpAddress)
		{
			Attendee attendee = new Attendee(smtpAddress);
			base.InternalAdd(attendee);
			return attendee;
		}

		/// <summary>
		/// Adds a attendee to the collection.
		/// </summary>
		/// <param name="name">The name of the attendee.</param>
		/// <param name="smtpAddress">The SMTP address of the attendee.</param>
		/// <returns>An Attendee instance initialized with the provided name and SMTP address.</returns>
		// Token: 0x060002C0 RID: 704 RVA: 0x0000B364 File Offset: 0x0000A364
		public Attendee Add(string name, string smtpAddress)
		{
			Attendee attendee = new Attendee(name, smtpAddress);
			base.InternalAdd(attendee);
			return attendee;
		}

		/// <summary>
		/// Clears the collection.
		/// </summary>
		// Token: 0x060002C1 RID: 705 RVA: 0x0000B381 File Offset: 0x0000A381
		public void Clear()
		{
			base.InternalClear();
		}

		/// <summary>
		/// Removes an attendee from the collection.
		/// </summary>
		/// <param name="index">The index of the attendee to remove.</param>
		// Token: 0x060002C2 RID: 706 RVA: 0x0000B389 File Offset: 0x0000A389
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= base.Count)
			{
				throw new ArgumentOutOfRangeException("index", Strings.IndexIsOutOfRange);
			}
			base.InternalRemoveAt(index);
		}

		/// <summary>
		/// Removes an attendee from the collection.
		/// </summary>
		/// <param name="attendee">The attendee to remove.</param>
		/// <returns>True if the attendee was successfully removed from the collection, false otherwise.</returns>
		// Token: 0x060002C3 RID: 707 RVA: 0x0000B3B4 File Offset: 0x0000A3B4
		public bool Remove(Attendee attendee)
		{
			EwsUtilities.ValidateParam(attendee, "attendee");
			return base.InternalRemove(attendee);
		}

		/// <summary>
		/// Creates an Attendee object from an XML element name.
		/// </summary>
		/// <param name="xmlElementName">The XML element name from which to create the attendee.</param>
		/// <returns>An Attendee object.</returns>
		// Token: 0x060002C4 RID: 708 RVA: 0x0000B3C8 File Offset: 0x0000A3C8
		internal override Attendee CreateComplexProperty(string xmlElementName)
		{
			if (xmlElementName == "Attendee")
			{
				return new Attendee();
			}
			return null;
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns></returns>
		// Token: 0x060002C5 RID: 709 RVA: 0x0000B3DE File Offset: 0x0000A3DE
		internal override Attendee CreateDefaultComplexProperty()
		{
			return new Attendee();
		}

		/// <summary>
		/// Retrieves the XML element name corresponding to the provided Attendee object.
		/// </summary>
		/// <param name="attendee">The Attendee object from which to determine the XML element name.</param>
		/// <returns>The XML element name corresponding to the provided Attendee object.</returns>
		// Token: 0x060002C6 RID: 710 RVA: 0x0000B3E5 File Offset: 0x0000A3E5
		internal override string GetCollectionItemXmlElementName(Attendee attendee)
		{
			return "Attendee";
		}
	}
}
