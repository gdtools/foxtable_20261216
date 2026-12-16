using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000050 RID: 80
	internal class o0_oO__O0__ : StringConverter
	{
		// Token: 0x060002D2 RID: 722 RVA: 0x0000741C File Offset: 0x0000561C
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000741F File Offset: 0x0000561F
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00007424 File Offset: 0x00005624
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			List<string> list = new List<string>();
			list.Add("");
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (!table.IsRelation)
					{
						list.Add(table.Name);
					}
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
