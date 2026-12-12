using System;

namespace System.Web.UI
{
	/// <summary>Defines the method that ASP.NET server controls must implement to recognize when elements, either HTML or XML, are parsed.</summary>
	// Token: 0x020002AF RID: 687
	public interface IParserAccessor
	{
		/// <summary>When implemented by an ASP.NET server control, notifies the server control that an element, either XML or HTML, was parsed.</summary>
		/// <param name="obj">The <see cref="T:System.Object" /> that was parsed. </param>
		// Token: 0x06001FA8 RID: 8104
		void AddParsedSubObject(object obj);
	}
}
