using System;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000422 RID: 1058
	internal class o00000oOoo_0 : O0O0_O__0Ooo
	{
		// Token: 0x06004623 RID: 17955 RVA: 0x001C5C48 File Offset: 0x001C3E48
		internal o00000oOoo_0(string A_0, FormProperty A_1)
		{
			this.oo.o0O. = A_1;
			this.oo.o0O. = A_0;
			PropertyInfo property = A_1.GetType().GetProperty(A_0);
			this.oo.o0O. = RuntimeHelpers.GetObjectValue(property.GetValue(A_1, null));
		}

		// Token: 0x06004624 RID: 17956 RVA: 0x001C5C8C File Offset: 0x001C3E8C
		internal void <<EMPTY_NAME>>()
		{
			this.oo.o0O..GetType().GetProperty(this.oo.o0O.).SetValue(this.oo.o0O., RuntimeHelpers.GetObjectValue(this.oo.o0O.), null);
			((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)this.oo.o0O..Form.MdiParent).Oo_.Oo_OO_0__O.().SelectedIndex = 0;
			((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)this.oo.o0O..Form.MdiParent).Oo_.Oo_OO_0__O.().Refresh();
		}

		// Token: 0x04001C94 RID: 7316
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C95 RID: 7317
		private FormProperty <<EMPTY_NAME>>;

		// Token: 0x04001C96 RID: 7318
		private object <<EMPTY_NAME>>;
	}
}
