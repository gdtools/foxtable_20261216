using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Gauge.Design;

namespace Foxtable
{
	// Token: 0x0200015B RID: 347
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class oOo0_o0 : GaugeCollectionEditor
	{
		// Token: 0x06000FD4 RID: 4052 RVA: 0x0006955A File Offset: 0x0006775A
		public oOo0_o0(Type A_0) : base(A_0)
		{
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x00069564 File Offset: 0x00067764
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			try
			{
				foreach (object obj in Application.OpenForms)
				{
					Form form = (Form)obj;
					if (form is O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)
					{
						((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)form).O0._0_. = true;
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			return base.EditValue(context, provider, RuntimeHelpers.GetObjectValue(value));
		}
	}
}
