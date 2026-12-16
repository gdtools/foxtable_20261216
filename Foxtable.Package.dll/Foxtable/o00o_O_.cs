using System;
using System.Collections.Generic;
using System.ComponentModel;
using Neodynamic.WinControls.BarcodeProfessional;

namespace Foxtable
{
	// Token: 0x0200003B RID: 59
	internal class o00o_O_ : StringConverter
	{
		// Token: 0x0600028D RID: 653 RVA: 0x00005B6E File Offset: 0x00003D6E
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00005B71 File Offset: 0x00003D71
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00005B74 File Offset: 0x00003D74
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			List<string> list = new List<string>();
			list.AddRange(Enum.GetNames(typeof(Symbology)));
			list.Sort();
			return new TypeConverter.StandardValuesCollection(list);
		}
	}
}
