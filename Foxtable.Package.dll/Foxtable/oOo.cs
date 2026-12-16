using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000058 RID: 88
	internal class oOo : StringConverter
	{
		// Token: 0x060002F0 RID: 752 RVA: 0x00008038 File Offset: 0x00006238
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000803B File Offset: 0x0000623B
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00008040 File Offset: 0x00006240
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			List<string> list = new List<string>();
			if (!(((Oo0000O_oO0)context.Instance).oOo0.0_O_oo_.() is o_o0OOOOo00oO))
			{
				list.Add("");
			}
			foreach (FontFamily fontFamily in FontFamily.Families)
			{
				list.Add(fontFamily.Name);
			}
			return new TypeConverter.StandardValuesCollection(list);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x000080A0 File Offset: 0x000062A0
		public virtual object <<EMPTY_NAME>>(ITypeDescriptorContext A_0, CultureInfo A_1, object A_2)
		{
			object result;
			if (A_2 == null || Operators.CompareString(A_2.ToString(), "默认", true) == 0)
			{
				result = "";
			}
			else
			{
				result = base.ConvertFrom(A_0, A_1, RuntimeHelpers.GetObjectValue(A_2));
			}
			return result;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x000080DC File Offset: 0x000062DC
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			object result;
			if (value == null || Operators.CompareString(value.ToString(), "", true) == 0)
			{
				result = "默认";
			}
			else
			{
				result = base.ConvertTo(context, culture, RuntimeHelpers.GetObjectValue(value), destinationType);
			}
			return result;
		}
	}
}
