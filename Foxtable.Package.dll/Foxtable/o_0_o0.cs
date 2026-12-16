using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000057 RID: 87
	internal class o_0_o0 : StringConverter
	{
		// Token: 0x060002EC RID: 748 RVA: 0x00007FB8 File Offset: 0x000061B8
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00007FBB File Offset: 0x000061BB
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00007FC0 File Offset: 0x000061C0
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			List<string> list = new List<string>();
			list.Add("");
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					list.Add(table.Name);
				}
			}
			finally
			{
				IEnumerator<Table> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			list.Sort();
			return new TypeConverter.StandardValuesCollection(list);
		}
	}
}
