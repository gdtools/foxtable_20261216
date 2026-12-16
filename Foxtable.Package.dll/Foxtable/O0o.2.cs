using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Gauge.Design;

namespace Foxtable
{
	// Token: 0x0200016C RID: 364
	public class O0o : ShapeCollectionEditor
	{
		// Token: 0x06001110 RID: 4368 RVA: 0x0006AD61 File Offset: 0x00068F61
		public O0o(Type A_0) : base(A_0)
		{
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x0006AD6C File Offset: 0x00068F6C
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
