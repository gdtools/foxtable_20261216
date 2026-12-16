using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Gauge.Design;

namespace Foxtable
{
	// Token: 0x02000179 RID: 377
	public class O0o : ShapeCollectionEditor
	{
		// Token: 0x06001216 RID: 4630 RVA: 0x00080195 File Offset: 0x0007E395
		public O0o(Type A_0) : base(A_0)
		{
		}

		// Token: 0x06001217 RID: 4631 RVA: 0x000801A0 File Offset: 0x0007E3A0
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
