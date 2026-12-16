using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000432 RID: 1074
	internal class o00000oOoo_0 : O0O0_O__0Ooo
	{
		// Token: 0x060048D2 RID: 18642 RVA: 0x001F5934 File Offset: 0x001F3B34
		internal o00000oOoo_0(string A_0, FormProperty A_1)
		{
			this.oo.o0O. = A_1;
			this.oo.o0O. = A_0;
			PropertyInfo property = A_1.GetType().GetProperty(A_0);
			this.oo.o0O. = RuntimeHelpers.GetObjectValue(property.GetValue(A_1, null));
		}

		// Token: 0x060048D3 RID: 18643 RVA: 0x001F5978 File Offset: 0x001F3B78
		internal void <<EMPTY_NAME>>()
		{
			this.oo.o0O..GetType().GetProperty(this.oo.o0O.).SetValue(this.oo.o0O., RuntimeHelpers.GetObjectValue(this.oo.o0O.), null);
			((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)this.oo.o0O..Form.MdiParent).Oo_.Oo_OO_0__O.().SelectedIndex = 0;
			((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)this.oo.o0O..Form.MdiParent).Oo_.Oo_OO_0__O.().Refresh();
		}

		// Token: 0x04001D69 RID: 7529
		private string <<EMPTY_NAME>>;

		// Token: 0x04001D6A RID: 7530
		private FormProperty <<EMPTY_NAME>>;

		// Token: 0x04001D6B RID: 7531
		private object <<EMPTY_NAME>>;
	}
}
