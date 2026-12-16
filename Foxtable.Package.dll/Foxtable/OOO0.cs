using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200005F RID: 95
	internal class OOO0 : StringConverter
	{
		// Token: 0x0600030E RID: 782 RVA: 0x00008C73 File Offset: 0x00006E73
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00008C76 File Offset: 0x00006E76
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00008C7C File Offset: 0x00006E7C
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			List<string> list = new List<string>();
			if (!(((Oo0000O_oO0)context.Instance).oOo0.0_O_oo_.() is o_o0OOOOo00oO))
			{
				if (((Oo0000O_oO0)context.Instance).oOo0.0_O_oo_.() is FormMenuProperty)
				{
					list.Add("(none)");
				}
				else if (((Oo0000O_oO0)context.Instance).oOo0.0_O_oo_.() is FormProperty)
				{
					list.Add("(none)");
				}
				list.Add("(default)");
			}
			list.AddRange(OO_00oOO.Themes);
			return new TypeConverter.StandardValuesCollection(list);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x00008D08 File Offset: 0x00006F08
		public virtual object <<EMPTY_NAME>>(ITypeDescriptorContext A_0, CultureInfo A_1, object A_2)
		{
			object result;
			if (A_2 != null && Operators.CompareString(A_2.ToString(), "默认", true) == 0)
			{
				result = "(default)";
			}
			else if (A_2 != null && Operators.CompareString(A_2.ToString(), "无", true) == 0)
			{
				result = "(none)";
			}
			else
			{
				result = base.ConvertFrom(A_0, A_1, RuntimeHelpers.GetObjectValue(A_2));
			}
			return result;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x00008D64 File Offset: 0x00006F64
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			object result;
			if (value != null && Operators.CompareString(value.ToString(), "(default)", true) == 0)
			{
				result = "默认";
			}
			else if (value != null && Operators.CompareString(value.ToString(), "(none)", true) == 0)
			{
				result = "无";
			}
			else
			{
				result = base.ConvertTo(context, culture, RuntimeHelpers.GetObjectValue(value), destinationType);
			}
			return result;
		}
	}
}
