using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200006A RID: 106
	internal class OoOO0oO0OOO0 : StringConverter
	{
		// Token: 0x06000394 RID: 916 RVA: 0x0000C0B8 File Offset: 0x0000A2B8
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0000C0BB File Offset: 0x0000A2BB
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0000C0C0 File Offset: 0x0000A2C0
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			List<string> list = new List<string>();
			list.Add("");
			DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.0oO0oOOo00.()];
			if (dataTable != null)
			{
				foreach (DataRow dataRow in dataTable.Select("[Type] = " + Conversions.ToString(37), "Index", DataViewRowState.CurrentRows))
				{
					list.Add(dataRow["Name"].ToString());
				}
			}
			return new TypeConverter.StandardValuesCollection(list);
		}
	}
}
