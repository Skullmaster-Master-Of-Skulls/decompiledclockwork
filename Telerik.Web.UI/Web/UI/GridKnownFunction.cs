using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// Predefined filter expression enumeration. Used by <see cref="T:Telerik.Web.UI.GridFilterFunction" /> class.
	/// </summary>
	/// <seealso cref="!:http://www.telerik.com/demos/aspnet/Grid/Examples/GeneralFeatures/Filtering/DefaultCS.aspx" cat="Online demos">Basic Filtering</seealso>
	/// <remarks>
	/// 	<para>Some functions are applicable (and are not displayed on filterting) to all
	///     the data types:</para>
	/// 	<para><strong>String</strong> type supports all the functions.</para>
	/// 	<para><strong>Integer:</strong> NoFilter, EqualTo, NotEqualTo, GreaterThan,
	///     LessThan, GreaterThanOrEqualTo, LessThanOrEqualTo, Between, NotBetween, IsNull and
	///     NotIsNull are supported. <font color="blue"><em>Contains, DoesNotContain,
	///     StartsWith,</em>
	/// 			<em>EndsWith, IsEmpty <font color="#000040">and</font>
	///     NotIsEmpty</em></font>
	/// 		<strong>are not</strong> supported.</para>
	/// 	<para><strong>Date:</strong> same as Integer.</para>
	/// </remarks>
	/// <seealso cref="!:grdBasicFiltering.html" cat="RadGrid manual">Basic Filtering</seealso>
	/// <seealso cref="!:grdLocalizingFilteringMenuOptions.html" cat="RadGrid manual">How-To: Localizing filtering menu options</seealso>
	/// <seealso cref="!:grdReducingFilterMenuOptions.html" cat="RadGrid manual">How-To: Reducing filtering menu options</seealso>
	// Token: 0x020010FF RID: 4351
	public enum GridKnownFunction
	{
		/// <summary>
		/// No filter would be applied, filter controls would be cleared 
		/// </summary>
		// Token: 0x04002EC7 RID: 11975
		NoFilter,
		/// <summary>Same as: dataField LIKE '/%value/%'</summary>
		// Token: 0x04002EC8 RID: 11976
		Contains,
		/// <summary>Same as: dataField NOT LIKE '/%value/%'</summary>
		// Token: 0x04002EC9 RID: 11977
		DoesNotContain,
		/// <summary>Same as: dataField LIKE 'value/%'</summary>
		// Token: 0x04002ECA RID: 11978
		StartsWith,
		/// <summary>Same as: dataField LIKE '/%value'</summary>
		// Token: 0x04002ECB RID: 11979
		EndsWith,
		/// <summary>
		/// Same as: dataField = value
		/// </summary>
		// Token: 0x04002ECC RID: 11980
		EqualTo,
		/// <summary>Same as: dataField != value</summary>
		// Token: 0x04002ECD RID: 11981
		NotEqualTo,
		/// <summary>Same as: dataField &gt; value</summary>
		// Token: 0x04002ECE RID: 11982
		GreaterThan,
		/// <summary>
		/// Same as: dataField &lt; value
		/// </summary>
		// Token: 0x04002ECF RID: 11983
		LessThan,
		/// <summary>Same as: dataField &gt;= value</summary>
		// Token: 0x04002ED0 RID: 11984
		GreaterThanOrEqualTo,
		/// <summary>
		/// Same as: dataField &lt;= value
		/// </summary>
		// Token: 0x04002ED1 RID: 11985
		LessThanOrEqualTo,
		/// <summary>
		/// Same as: value1 &lt;= dataField &lt;= value2.<br />
		/// Note that value1 and value2 should be separated by [space] when entered as
		/// filter.
		/// </summary>
		// Token: 0x04002ED2 RID: 11986
		Between,
		/// <summary>
		/// Same as: dataField &lt;= value1 &amp;&amp; dataField &gt;= value2.<br />
		/// Note that value1 and value2 should be separated by [space] when entered as
		/// filter.
		/// </summary>
		// Token: 0x04002ED3 RID: 11987
		NotBetween,
		/// <summary>
		/// Same as: dataField = ''
		/// </summary>
		// Token: 0x04002ED4 RID: 11988
		IsEmpty,
		/// <summary>Same as: dataField != ''</summary>
		// Token: 0x04002ED5 RID: 11989
		NotIsEmpty,
		/// <summary>
		/// Only null values
		/// </summary>
		// Token: 0x04002ED6 RID: 11990
		IsNull,
		/// <summary>
		/// Only those records that does not contain null values within the corresponding column
		/// </summary>
		// Token: 0x04002ED7 RID: 11991
		NotIsNull,
		/// <summary>
		/// Custom function will be applied. The filter value should contain a valid filter expression, including DataField, operators and value
		/// </summary>
		// Token: 0x04002ED8 RID: 11992
		Custom
	}
}
