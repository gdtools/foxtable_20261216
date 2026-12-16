using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000051 RID: 81
	internal class Oo0O0O0O : StringConverter
	{
		// Token: 0x060002D6 RID: 726 RVA: 0x000074A4 File Offset: 0x000056A4
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000074A7 File Offset: 0x000056A7
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x000074AC File Offset: 0x000056AC
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			List<string> list = new List<string>();
			list.Add("");
			try
			{
				foreach (UserInfo userInfo in OO_00oOO.Users)
				{
					list.Add(userInfo.Name);
				}
			}
			finally
			{
				IEnumerator<UserInfo> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			return new TypeConverter.StandardValuesCollection(list);
		}
	}
}
